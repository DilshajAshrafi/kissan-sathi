using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Web.Script.Serialization;
using System.Xml.Serialization;

namespace KisaanSathiNative
{
    public static class LocalStore
    {
        private static string AppDir
        {
            get
            {
                string dir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "KisaanSathiNative"
                );
                Directory.CreateDirectory(dir);
                return dir;
            }
        }

        private static string SettingsPath { get { return Path.Combine(AppDir, "settings.xml"); } }
        private static string RemindersPath { get { return Path.Combine(AppDir, "reminders.xml"); } }

        public static AppSettings LoadSettings()
        {
            try
            {
                if (File.Exists(SettingsPath))
                {
                    var xs = new XmlSerializer(typeof(AppSettings));
                    using (var fs = File.OpenRead(SettingsPath))
                    {
                        return (AppSettings)xs.Deserialize(fs);
                    }
                }
            }
            catch { }
            return new AppSettings();
        }

        public static void SaveSettings(AppSettings settings)
        {
            try
            {
                var xs = new XmlSerializer(typeof(AppSettings));
                using (var fs = File.Create(SettingsPath))
                {
                    xs.Serialize(fs, settings);
                }
            }
            catch { }
        }

        public static string ProtectSecret(string plain)
        {
            if (string.IsNullOrWhiteSpace(plain)) return "";
            try
            {
                byte[] bytes = Encoding.UTF8.GetBytes(plain.Trim());
                byte[] enc = ProtectedData.Protect(bytes, null, DataProtectionScope.CurrentUser);
                return Convert.ToBase64String(enc);
            }
            catch { return ""; }
        }

        public static string UnprotectSecret(string protectedB64)
        {
            if (string.IsNullOrWhiteSpace(protectedB64)) return "";
            try
            {
                byte[] enc = Convert.FromBase64String(protectedB64);
                byte[] dec = ProtectedData.Unprotect(enc, null, DataProtectionScope.CurrentUser);
                return Encoding.UTF8.GetString(dec);
            }
            catch { return ""; }
        }

        public static List<CropReminder> LoadReminders()
        {
            try
            {
                if (File.Exists(RemindersPath))
                {
                    var xs = new XmlSerializer(typeof(List<CropReminder>));
                    using (var fs = File.OpenRead(RemindersPath))
                    {
                        return (List<CropReminder>)xs.Deserialize(fs);
                    }
                }
            }
            catch { }
            return new List<CropReminder>
            {
                new CropReminder {
                    Crop = "Wheat (Gehun)",
                    Title = "Check root-zone soil moisture (CRI stage)",
                    DueDate = DateTime.Today.AddDays(2).ToString("yyyy-MM-dd"),
                    Notes = "Plan first irrigation if top soil feels dry."
                }
            };
        }

        public static void SaveReminders(List<CropReminder> list)
        {
            try
            {
                var xs = new XmlSerializer(typeof(List<CropReminder>));
                using (var fs = File.Create(RemindersPath))
                {
                    xs.Serialize(fs, list);
                }
            }
            catch { }
        }
    }

    public static class WeatherClient
    {
        public static WeatherData Fetch(string query)
        {
            string cleanCity = (query ?? "Karnal").Split(',')[0].Trim();
            if (cleanCity.Length < 2) cleanCity = "Karnal";

            var ser = new JavaScriptSerializer();
            string geoUrl = "https://geocoding-api.open-meteo.com/v1/search?count=1&language=en&format=json&name="
                + Uri.EscapeDataString(cleanCity);
            string geoJson = HttpGet(geoUrl, 10000);
            var geo = ser.Deserialize<Dictionary<string, object>>(geoJson);
            if (!geo.ContainsKey("results")) throw new Exception("Place not found: " + cleanCity);
            var results = geo["results"] as ArrayList;
            if (results == null || results.Count == 0) throw new Exception("Place not found: " + cleanCity);
            var place = (Dictionary<string, object>)results[0];

            double lat = ToDouble(place["latitude"]);
            double lon = ToDouble(place["longitude"]);
            string name = GetStr(place, "name");
            string admin1 = GetStr(place, "admin1");
            string country = GetStr(place, "country");
            string label = string.Join(", ", FilterNonEmpty(new[] { name, admin1, country }));

            string wUrl = string.Format(
                CultureInfo.InvariantCulture,
                "https://api.open-meteo.com/v1/forecast?latitude={0}&longitude={1}&current=temperature_2m,relative_humidity_2m,apparent_temperature,precipitation,wind_speed_10m,weather_code&daily=weather_code,temperature_2m_max,temperature_2m_min,precipitation_probability_max&forecast_days=7&timezone=auto",
                lat, lon
            );
            string wJson = HttpGet(wUrl, 12000);
            var w = ser.Deserialize<Dictionary<string, object>>(wJson);
            var cur = (Dictionary<string, object>)w["current"];
            var daily = (Dictionary<string, object>)w["daily"];

            int code = ToInt(cur["weather_code"]);
            double wind = ToDouble(cur["wind_speed_10m"]);
            int humidity = ToInt(cur["relative_humidity_2m"]);
            double precip = ToDouble(cur["precipitation"]);
            bool isRain = precip > 0 || (code >= 51 && code <= 67) || (code >= 80 && code <= 82) || code >= 95;

            var data = new WeatherData
            {
                LocationLabel = label,
                TempC = ToDouble(cur["temperature_2m"]),
                FeelsLikeC = ToDouble(cur["apparent_temperature"]),
                Humidity = humidity,
                WindKmh = wind,
                PrecipMm = precip,
                WmoCode = code,
                Condition = DescribeWmo(code),
                SprayStatus = (isRain || wind > 22.0) ? "UNSAFE" : ((wind > 15.0 || humidity > 80) ? "CAUTION" : "SAFE"),
                UpdatedAt = DateTime.Now.ToString("hh:mm tt")
            };

            var times = daily["time"] as ArrayList;
            var codes = daily["weather_code"] as ArrayList;
            var maxs = daily["temperature_2m_max"] as ArrayList;
            var mins = daily["temperature_2m_min"] as ArrayList;
            var probs = daily["precipitation_probability_max"] as ArrayList;

            for (int i = 0; i < times.Count && i < 7; i++)
            {
                DateTime dt;
                string dLabel = DateTime.TryParse(Convert.ToString(times[i]), out dt)
                    ? dt.ToString("ddd, dd MMM")
                    : Convert.ToString(times[i]);
                int rainChance = (probs != null && i < probs.Count && probs[i] != null) ? ToInt(probs[i]) : 0;
                data.Forecast.Add(new DailyForecast
                {
                    DateLabel = dLabel,
                    Condition = DescribeWmo(ToInt(codes[i])),
                    MaxC = ToDouble(maxs[i]),
                    MinC = ToDouble(mins[i]),
                    RainChance = rainChance
                });
            }
            return data;
        }

        private static string HttpGet(string url, int timeoutMs)
        {
            var req = (HttpWebRequest)WebRequest.Create(url);
            req.Method = "GET";
            req.Timeout = timeoutMs;
            req.ReadWriteTimeout = timeoutMs;
            req.UserAgent = "KisaanSathiDesktop/1.0";
            using (var res = (HttpWebResponse)req.GetResponse())
            using (var sr = new StreamReader(res.GetResponseStream(), Encoding.UTF8))
            {
                return sr.ReadToEnd();
            }
        }

        public static string DescribeWmo(int code)
        {
            if (code == 0) return "Clear Sky";
            if (code >= 1 && code <= 3) return "Partly Cloudy";
            if (code == 45 || code == 48) return "Foggy";
            if (code >= 51 && code <= 55) return "Drizzle";
            if (code == 56 || code == 57 || code == 66 || code == 67) return "Freezing Rain";
            if (code >= 61 && code <= 65) return "Rain";
            if ((code >= 71 && code <= 77) || code == 85 || code == 86) return "Snow";
            if (code >= 80 && code <= 82) return "Showers";
            if (code >= 95) return "Thunderstorm";
            return "Fair";
        }

        private static double ToDouble(object o) { return Convert.ToDouble(o, CultureInfo.InvariantCulture); }
        private static int ToInt(object o) { return Convert.ToInt32(Convert.ToDouble(o, CultureInfo.InvariantCulture)); }
        private static string GetStr(Dictionary<string, object> d, string k) { return d.ContainsKey(k) && d[k] != null ? Convert.ToString(d[k]) : ""; }
        private static List<string> FilterNonEmpty(string[] items)
        {
            var list = new List<string>();
            foreach (var s in items) if (!string.IsNullOrWhiteSpace(s)) list.Add(s);
            return list;
        }
    }

    public static class SupportClient
    {
        public static string Submit(string name, string phone, string email, string address, string crop, string issue, string attachmentPath)
        {
            string ticketId = "KSW-" + DateTime.Now.ToString("yyMMdd") + "-" + Guid.NewGuid().ToString("N").Substring(0, 5).ToUpperInvariant();
            string boundary = "KisaanSathiWin" + Guid.NewGuid().ToString("N");
            var fields = new Dictionary<string, string>
            {
                { "_subject", "Kisaan Sathi Windows app request " + ticketId },
                { "_template", "table" },
                { "_captcha", "false" },
                { "Ticket ID", ticketId },
                { "name", name },
                { "phone", phone },
                { "email", string.IsNullOrWhiteSpace(email) ? "Not provided" : email },
                { "address", address },
                { "crop", crop },
                { "message", issue },
                { "source", "Kisaan Sathi Windows Native App" }
            };

            var body = new MemoryStream();
            Action<string> write = s => { byte[] b = Encoding.UTF8.GetBytes(s); body.Write(b, 0, b.Length); };
            foreach (var kv in fields)
            {
                write("--" + boundary + "\r\nContent-Disposition: form-data; name=\"" + kv.Key + "\"\r\n\r\n" + kv.Value + "\r\n");
            }
            if (!string.IsNullOrEmpty(attachmentPath) && File.Exists(attachmentPath))
            {
                byte[] fileBytes = File.ReadAllBytes(attachmentPath);
                if (fileBytes.Length > 5 * 1024 * 1024)
                {
                    throw new Exception("Attachment must be smaller than 5 MB.");
                }
                string fileName = Path.GetFileName(attachmentPath).Replace("\"", "");
                write("--" + boundary + "\r\nContent-Disposition: form-data; name=\"attachment\"; filename=\"" + fileName + "\"\r\nContent-Type: application/octet-stream\r\n\r\n");
                body.Write(fileBytes, 0, fileBytes.Length);
                write("\r\n");
            }
            write("--" + boundary + "--\r\n");

            var req = (HttpWebRequest)WebRequest.Create("https://formsubmit.co/group11idt@outlook.com");
            req.Method = "POST";
            req.Timeout = 30000;
            req.ReadWriteTimeout = 30000;
            req.ContentType = "multipart/form-data; boundary=" + boundary;
            req.Accept = "application/json";
            req.Headers.Add("Origin", "https://kissansathiindia.vercel.app");
            req.Referer = "https://kissansathiindia.vercel.app/";
            req.ContentLength = body.Length;

            using (var rs = req.GetRequestStream())
            {
                body.Position = 0;
                body.CopyTo(rs);
            }
            using (var res = (HttpWebResponse)req.GetResponse())
            {
                if ((int)res.StatusCode < 200 || (int)res.StatusCode >= 300)
                {
                    throw new Exception("Server returned HTTP " + (int)res.StatusCode);
                }
            }
            return ticketId;
        }
    }

    public static class AiClient
    {
        public static string ResolveApiKey(AppSettings settings)
        {
            if (settings != null && !string.IsNullOrWhiteSpace(settings.EncryptedApiKey))
            {
                string saved = LocalStore.UnprotectSecret(settings.EncryptedApiKey);
                if (!string.IsNullOrWhiteSpace(saved)) return saved;
            }
            string envKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
            return string.IsNullOrWhiteSpace(envKey) ? "" : envKey.Trim();
        }

        public static string Ask(string question, bool hindi, AppSettings settings)
        {
            string apiKey = ResolveApiKey(settings);
            if (!string.IsNullOrWhiteSpace(apiKey))
            {
                string model = (settings != null && !string.IsNullOrWhiteSpace(settings.AiModel))
                    ? settings.AiModel.Trim()
                    : Environment.GetEnvironmentVariable("GEMINI_MODEL");
                return AskGemini(question, hindi, apiKey, model);
            }
            return BuildOfflineAnswer(question, hindi);
        }

        private static string AskGemini(string question, bool hindi, string apiKey, string model)
        {
            if (string.IsNullOrWhiteSpace(model)) model = "gemini-2.5-flash";

            string url = "https://generativelanguage.googleapis.com/v1beta/models/" + Uri.EscapeDataString(model) + ":generateContent";
            var ser = new JavaScriptSerializer();
            var payload = new Dictionary<string, object>
            {
                { "systemInstruction", new Dictionary<string, object> {
                    { "parts", new object[] { new Dictionary<string, object> {
                        { "text", "You are Kisaan Sathi, a concise, careful agricultural assistant for Indian farmers. Never prescribe exact pesticide doses; recommend checking labels and local KVK. Respond in " + (hindi ? "Hindi" : "English") + "." }
                    } } }
                } },
                { "contents", new object[] { new Dictionary<string, object> {
                    { "role", "user" },
                    { "parts", new object[] { new Dictionary<string, object> { { "text", question } } } }
                } } },
                { "generationConfig", model.StartsWith("gemini-2.5-flash")
                    ? (object)new Dictionary<string, object> { { "maxOutputTokens", 1000 }, { "thinkingConfig", new Dictionary<string, object> { { "thinkingBudget", 0 } } } }
                    : (object)new Dictionary<string, object> { { "maxOutputTokens", 1000 } }
                }
            };
            byte[] data = Encoding.UTF8.GetBytes(ser.Serialize(payload));
            var req = (HttpWebRequest)WebRequest.Create(url);
            req.Method = "POST";
            req.Timeout = 35000;
            req.ContentType = "application/json";
            req.Headers.Add("x-goog-api-key", apiKey);
            req.ContentLength = data.Length;
            using (var rs = req.GetRequestStream()) rs.Write(data, 0, data.Length);
            try
            {
                using (var res = (HttpWebResponse)req.GetResponse())
                using (var sr = new StreamReader(res.GetResponseStream(), Encoding.UTF8))
                {
                    var json = ser.Deserialize<Dictionary<string, object>>(sr.ReadToEnd());
                    var cands = json["candidates"] as ArrayList;
                    var first = (Dictionary<string, object>)cands[0];
                    var content = (Dictionary<string, object>)first["content"];
                    var parts = content["parts"] as ArrayList;
                    var sb = new StringBuilder();
                    foreach (Dictionary<string, object> p in parts)
                    {
                        if (p.ContainsKey("text")) sb.AppendLine(Convert.ToString(p["text"]));
                    }
                    return sb.ToString().Trim();
                }
            }
            catch (WebException wex)
            {
                string detail = wex.Message;
                if (wex.Response != null)
                {
                    using (var er = wex.Response.GetResponseStream())
                    using (var sr = new StreamReader(er, Encoding.UTF8))
                    {
                        string body = sr.ReadToEnd();
                        if (!string.IsNullOrWhiteSpace(body)) detail = body.Length > 320 ? body.Substring(0, 320) : body;
                    }
                }
                throw new Exception(detail);
            }
        }

        private static string BuildOfflineAnswer(string q, bool hi)
        {
            string l = (q ?? "").ToLowerInvariant();
            if (l.Contains("soil") || l.Contains("मिट्टी") || l.Contains("yellow") || l.Contains("पीली"))
            {
                return hi
                    ? "मिट्टी स्वास्थ्य और पीली पत्तियों के लिए:\n• सबसे पहले मिट्टी जांच (Soil Health Card) कराएं।\n• जांच रिपोर्ट के आधार पर ही खाद/जिप्सम डालें।\n• पीली पत्तियां पानी की अधिकता/कमी, पोषक कमी या कीट से हो सकती हैं — उपचार से पहले स्थानीय KVK से पुष्टि करें।\n\n(लाइव Gemini उत्तर के लिए ऊपर '⚙ AI Settings' में अपनी API की जोड़ें।)"
                    : "Soil health & yellow-leaf checklist:\n• Start with a soil test (Soil Health Card) before adding fertilizers.\n• Check root-zone moisture (both waterlogging and drought cause yellowing).\n• Inspect leaf undersides for pests/spots and confirm treatment with your local KVK.\n\n(Tip: Click '⚙ AI Settings' above to add your API key safely for live Gemini AI answers.)";
            }
            if (l.Contains("water") || l.Contains("irrigat") || l.Contains("सिंचाई") || l.Contains("पानी"))
            {
                return hi
                    ? "सिंचाई मार्गदर्शन:\n• तय कैलेंडर के बजाय जड़-क्षेत्र की नमी देखकर पानी दें।\n• कपास/गन्ना में ड्रिप और गेहूं/सरसों में स्प्रिंकलर से 35–55% पानी बचता है।\n• सही अनुमान के लिए बाईं ओर 'Irrigation' टैब खोलें।\n\n(लाइव Gemini उत्तर के लिए ऊपर '⚙ AI Settings' में अपनी API की जोड़ें।)"
                    : "Irrigation guidance:\n• Water based on root-zone moisture and crop stage, not only a fixed calendar.\n• Drip saves 50–60% water on cotton/sugarcane; sprinklers save 35–40% on wheat/mustard.\n• Open the Irrigation Planner tab on the left for field-size estimates.\n\n(Tip: Click '⚙ AI Settings' above to add your API key safely for live Gemini AI answers.)";
            }
            if (l.Contains("scheme") || l.Contains("pm") || l.Contains("subsid") || l.Contains("योजना"))
            {
                return hi
                    ? "प्रमुख सरकारी योजनाएं:\n• PM-KISAN: ₹6,000/वर्ष प्रत्यक्ष सहायता।\n• PMFBY: फसल बीमा सुरक्षा।\n• PMKSY: ड्रिप/स्प्रिंकलर पर 45–55% सब्सिडी।\n• पूरी जानकारी के लिए बाईं ओर 'Schemes' टैब खोलें।"
                    : "Key farmer schemes:\n• PM-KISAN: ₹6,000/year direct income support.\n• PMFBY: Crop insurance cover.\n• PMKSY: 45–55% micro-irrigation subsidy.\n• Open the Schemes tab on the left for eligibility, documents, and official portals.";
            }
            return hi
                ? "ऑफ़लाइन सहायक मोड सक्रिय है। आप पूछ सकते हैं:\n• मिट्टी स्वास्थ्य या पीली पत्तियां\n• सिंचाई की योजना\n• सरकारी योजनाएं\n• या बाईं ओर से Crop Guides, Weather, Reminders, और Schemes टैब खोलें।\n\n(लाइव Gemini AI के लिए ऊपर '⚙ AI Settings' में अपनी API की जोड़ें।)"
                : "Offline assistant mode is active. Try asking about:\n• Soil health or yellow leaves\n• Irrigation planning\n• Government schemes\n• Or open Crop Guides, Weather, Pest Care, and Reminders from the sidebar.\n\n(Click '⚙ AI Settings' above to add your API key safely for live Gemini AI replies.)";
        }
    }
}
