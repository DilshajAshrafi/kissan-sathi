using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace KisaanSathiDesktop
{
    public class AppSettings
    {
        public bool IsDarkMode { get; set; }
        public bool IsHindi { get; set; }
        public bool UseFahrenheit { get; set; }
        public double FontScale { get; set; } = 1.0;
        public string LastCity { get; set; } = "Karnal, Haryana";
    }

    public class CropReminder
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N");
        public string Crop { get; set; } = "Wheat (Gehun)";
        public string Title { get; set; } = "";
        public string DueDate { get; set; } = DateTime.Today.AddDays(2).ToString("yyyy-MM-dd");
        public bool Done { get; set; }
    }

    public class FarmExpense
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N");
        public string Title { get; set; } = "";
        public string Crop { get; set; } = "Farm";
        public double Amount { get; set; }
        public bool IsIncome { get; set; }
        public string Date { get; set; } = DateTime.Today.ToString("dd MMM yyyy");
    }

    public class FarmDiaryEntry
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N");
        public string Crop { get; set; } = "Field";
        public string Note { get; set; } = "";
        public string Date { get; set; } = DateTime.Today.ToString("dd MMM yyyy");
    }

    public class MspItem
    {
        public string CropEn, CropHi, Season, Rate;
    }

    public class CropGuide
    {
        public string Id, NameEn, NameHi, SeasonEn, SeasonHi, SoilEn, SoilHi, WaterEn, WaterHi, SowingEn, SowingHi, SpacingEn, SpacingHi;
        public string[] TipsEn, TipsHi, DiseasesEn, DiseasesHi;
    }

    public class PestItem
    {
        public string CropEn, CropHi, NameEn, NameHi, SymptomsEn, SymptomsHi, RemedyEn, RemedyHi, PrecautionEn, PrecautionHi;
    }

    public class SchemeItem
    {
        public string TitleEn, TitleHi, MinistryEn, MinistryHi, BenefitEn, BenefitHi, ApplyEn, ApplyHi, PortalUrl;
        public string[] DocsEn, DocsHi;
    }

    public class TeamMember
    {
        public string Name, RoleEn, RoleHi, Phone, AssetName;
        public float FocusY = 0.25f;
    }

    public class DailyForecast
    {
        public string DateLabel { get; set; } = "";
        public string Condition { get; set; } = "";
        public double MaxC { get; set; }
        public double MinC { get; set; }
        public int RainChance { get; set; }
    }

    public class WeatherData
    {
        public string Location { get; set; } = "";
        public double TempC { get; set; }
        public double FeelsLikeC { get; set; }
        public int Humidity { get; set; }
        public double WindKmh { get; set; }
        public double PrecipMm { get; set; }
        public string Condition { get; set; } = "";
        public string SprayStatus { get; set; } = "SAFE";
        public string UpdatedAt { get; set; } = "";
        public List<DailyForecast> Forecast { get; set; } = new();
    }

    public static class KisaanData
    {
        public static readonly string[] Districts =
        {
            "Karnal, Haryana", "Ludhiana, Punjab", "Jaipur, Rajasthan", "Indore, Madhya Pradesh",
            "Lucknow, Uttar Pradesh", "Nagpur, Maharashtra", "Patna, Bihar", "Guntur, Andhra Pradesh",
            "Rajkot, Gujarat", "Hisar, Haryana", "Varanasi, Uttar Pradesh", "Greater Noida, Uttar Pradesh"
        };

        public static readonly List<CropGuide> Crops = new()
        {
            new CropGuide { Id = "wheat", NameEn = "Wheat (Gehun)", NameHi = "गेहूं (Wheat)",
                SeasonEn = "Rabi (Winter)", SeasonHi = "रबी (सर्दियों का मौसम)",
                SoilEn = "Well-drained loamy soil, pH 6.0 - 7.5", SoilHi = "अच्छी जल निकासी वाली दोमट मिट्टी, pH 6.0 - 7.5",
                WaterEn = "Moderate (4-6 irrigations at critical stages)", WaterHi = "मध्यम (प्रमुख चरणों में 4-6 सिंचाइयां)",
                SowingEn = "Nov 1 - Nov 25 (Timely sown)", SowingHi = "1 नवंबर से 25 नवंबर",
                SpacingEn = "Row: 20-22.5 cm; Depth: 4-5 cm", SpacingHi = "पंक्ति: 20-22.5 सेमी; गहराई: 4-5 सेमी",
                TipsEn = new[] { "First irrigation at CRI stage (20-25 days).", "Base NPK on soil test (commonly 120:60:40 kg/ha).", "Complete weed control before 35 days." },
                TipsHi = new[] { "पहली सिंचाई CRI चरण (20-25 दिन) पर करें।", "मिट्टी जांच अनुसार NPK दें।", "35 दिन से पहले खरपतवार नियंत्रण करें।" },
                DiseasesEn = new[] { "Yellow Rust", "Karnal Bunt", "Loose Smut" }, DiseasesHi = new[] { "पीला रतुआ", "करनाल बंट", "कंडुआ रोग" } },
            new CropGuide { Id = "rice", NameEn = "Paddy / Rice (Dhan)", NameHi = "धान / चावल (Paddy)",
                SeasonEn = "Kharif (Monsoon)", SeasonHi = "खरीफ (मानसून)",
                SoilEn = "Clayey or heavy loamy soil", SoilHi = "चिकनी या भारी दोमट मिट्टी",
                WaterEn = "High (2-5 cm standing moisture)", WaterHi = "अधिक (2-5 सेमी नमी/पानी)",
                SowingEn = "Nursery: May-Jun; Transplant: Jun-Jul", SowingHi = "नर्सरी: मई-जून; रोपाई: जून-जुलाई",
                SpacingEn = "20 cm x 15 cm, 2-3 seedlings/hill", SpacingHi = "20 x 15 सेमी, 2-3 पौधे/स्थान",
                TipsEn = new[] { "Use AWD irrigation to save up to 30% water.", "Green manuring with Dhaincha adds nitrogen.", "Avoid excess urea to reduce blast risk." },
                TipsHi = new[] { "AWD तकनीक से 30% तक पानी बचाएं।", "ढैंचा की हरी खाद उपयोगी है।", "अधिक यूरिया न डालें।" },
                DiseasesEn = new[] { "Paddy Blast", "Bacterial Blight", "Brown Planthopper" }, DiseasesHi = new[] { "धान झुलसा", "जीवाणु अंगमारी", "भूरा फुदका" } },
            new CropGuide { Id = "mustard", NameEn = "Mustard (Sarson)", NameHi = "सरसों (Mustard)",
                SeasonEn = "Rabi (Winter)", SeasonHi = "रबी (सर्दियों का मौसम)",
                SoilEn = "Light to medium loam, well drained", SoilHi = "हल्की से मध्यम दोमट",
                WaterEn = "Low to Medium (2-3 irrigations)", WaterHi = "कम से मध्यम (2-3 सिंचाइयां)",
                SowingEn = "Oct 1 - Oct 20", SowingHi = "1 अक्टूबर से 20 अक्टूबर",
                SpacingEn = "Row: 30-45 cm; Plant: 10-15 cm", SpacingHi = "पंक्ति: 30-45 सेमी; पौधा: 10-15 सेमी",
                TipsEn = new[] { "Thinning at 15-20 days builds branching.", "Check sulfur needs via soil test.", "Watch for aphids in January." },
                TipsHi = new[] { "15-20 दिन बाद छंटाई करें।", "सल्फर की जांच कराएं।", "जनवरी में माहू से सतर्क रहें।" },
                DiseasesEn = new[] { "White Rust", "Alternaria Blight", "Mustard Aphid" }, DiseasesHi = new[] { "सफेद रतुआ", "अल्टरनेरिया ब्लाइट", "माहू कीट" } },
            new CropGuide { Id = "cotton", NameEn = "Cotton (Kapas)", NameHi = "कपास (Cotton)",
                SeasonEn = "Kharif", SeasonHi = "खरीफ",
                SoilEn = "Deep black soil (Regur) or loam", SoilHi = "गहरी काली या दोमट मिट्टी",
                WaterEn = "Medium (drip recommended)", WaterHi = "मध्यम (ड्रिप सर्वोत्तम)",
                SowingEn = "Apr 15 - May 15 (North)", SowingHi = "15 अप्रैल से 15 मई (उत्तर)",
                SpacingEn = "67.5 x 60 cm (hybrid cotton)", SpacingHi = "67.5 x 60 सेमी (संकर)",
                TipsEn = new[] { "Install 5 pheromone traps/acre.", "Avoid waterlogging at flowering.", "Rotate crops and follow IPM." },
                TipsHi = new[] { "5 फेरोमोन ट्रैप/एकड़ लगाएं।", "जलभराव से बचें।", "IPM अपनाएं।" },
                DiseasesEn = new[] { "Pink Bollworm", "Whitefly", "Leaf Curl Virus" }, DiseasesHi = new[] { "गुलाबी सुंडी", "सफेद मक्खी", "पत्ता मरोड़" } },
            new CropGuide { Id = "gram", NameEn = "Chickpea / Gram (Chana)", NameHi = "चना / दालें",
                SeasonEn = "Rabi", SeasonHi = "रबी",
                SoilEn = "Sandy loam to clay loam", SoilHi = "बलुई दोमट से चिकनी दोमट",
                WaterEn = "Low (1-2 protective irrigations)", WaterHi = "कम (1-2 सुरक्षात्मक सिंचाई)",
                SowingEn = "Oct 15 - Nov 10", SowingHi = "15 अक्टूबर से 10 नवंबर",
                SpacingEn = "30 x 10 cm; Depth: 8-10 cm", SpacingHi = "30 x 10 सेमी; गहराई: 8-10 सेमी",
                TipsEn = new[] { "Avoid watering at peak flowering.", "Seed treatment per local guidance.", "Nip buds at 30-40 days." },
                TipsHi = new[] { "पूर्ण फूल आने पर सिंचाई से बचें।", "बीज उपचार करें।", "30-40 दिन पर ऊपरी कलियां तोड़ें।" },
                DiseasesEn = new[] { "Fusarium Wilt", "Pod Borer", "Ascochyta Blight" }, DiseasesHi = new[] { "उकठा रोग", "फली छेदक", "झुलसा" } }
        };

        public static readonly List<PestItem> Pests = new()
        {
            new PestItem { CropEn = "Wheat", CropHi = "गेहूं", NameEn = "Yellow Rust (Pila Ratua)", NameHi = "पीला रतुआ",
                SymptomsEn = "Yellow powdery stripes on leaves that rub off on fingers.", SymptomsHi = "पत्तियों पर पीली धारियां व पाउडर।",
                RemedyEn = "Use resistant varieties and consult local KVK before spraying.", RemedyHi = "प्रतिरोधी किस्में चुनें और KVK से सलाह लें।",
                PrecautionEn = "Check shaded field edges on cool Jan mornings.", PrecautionHi = "जनवरी की ठंडी सुबह छायादार कोनों की जांच करें।" },
            new PestItem { CropEn = "Cotton", CropHi = "कपास", NameEn = "Pink Bollworm (Gulabi Sundi)", NameHi = "गुलाबी सुंडी",
                SymptomsEn = "Rosetted flowers and bored bolls plugged with excreta.", SymptomsHi = "बंद फूल और गूलर में छेद।",
                RemedyEn = "Install 5-8 pheromone traps/acre and neem-based IPM.", RemedyHi = "5-8 फेरोमोन ट्रैप लगाएं व नीम IPM अपनाएं।",
                PrecautionEn = "Destroy fallen rosette flowers promptly.", PrecautionHi = "गिरे प्रभावित फूल व गूलर नष्ट करें।" },
            new PestItem { CropEn = "Paddy / Rice", CropHi = "धान", NameEn = "Blast Disease", NameHi = "धान झुलसा",
                SymptomsEn = "Spindle-shaped grey/white spots with brown borders.", SymptomsHi = "आंख के आकार के धूसर-भूरे धब्बे।",
                RemedyEn = "Healthy treated seed; avoid excess nitrogen.", RemedyHi = "उपचारित बीज और संतुलित नाइट्रोजन उपयोग करें।",
                PrecautionEn = "Keep drainage clear during high humidity.", PrecautionHi = "अधिक नमी में जल निकासी ठीक रखें।" },
            new PestItem { CropEn = "Mustard", CropHi = "सरसों", NameEn = "Mustard Aphid (Mahu)", NameHi = "माहू / चेपा",
                SymptomsEn = "Tiny greenish-yellow clusters on shoots and pods.", SymptomsHi = "फूलों व फलियों पर कीड़ों का झुंड।",
                RemedyEn = "Protect ladybird beetles; label-approved sprays only.", RemedyHi = "मित्र कीट बचाएं और स्वीकृत दवा ही डालें।",
                PrecautionEn = "Sow before Oct 20 to avoid peak buildup.", PrecautionHi = "20 अक्टूबर से पहले बुवाई करें।" },
            new PestItem { CropEn = "Chickpea / Pulses", CropHi = "चना", NameEn = "Pod Borer (Helicoverpa)", NameHi = "फली छेदक",
                SymptomsEn = "Greenish caterpillars boring round holes into pods.", SymptomsHi = "हरी सुंडी जो फलियों में गोल छेद करती है।",
                RemedyEn = "Set 20 T-shaped bird perches/acre; consult KVK.", RemedyHi = "20 T-आकार खूंटियां/एकड़ लगाएं।",
                PrecautionEn = "Intercrop with coriander or mustard.", PrecautionHi = "धनिया या सरसों के साथ अंतर-फसल लें।" }
        };

        public static readonly List<SchemeItem> Schemes = new()
        {
            new SchemeItem { TitleEn = "PM-KISAN", TitleHi = "पीएम-किसान सम्मान निधि", MinistryEn = "Ministry of Agriculture & Farmers Welfare", MinistryHi = "कृषि एवं किसान कल्याण मंत्रालय",
                BenefitEn = "₹6,000/year paid in 3 equal DBT installments of ₹2,000.", BenefitHi = "₹6,000/वर्ष 3 किस्तों (₹2,000) में DBT सहायता।",
                DocsEn = new[] { "Aadhaar", "Land Records", "Bank Passbook", "Mobile" }, DocsHi = new[] { "आधार", "खसरा/खतौनी", "बैंक पासबुक", "मोबाइल" },
                ApplyEn = "pmkisan.gov.in → New Farmer Registration", ApplyHi = "pmkisan.gov.in → नया किसान पंजीकरण", PortalUrl = "https://pmkisan.gov.in/" },
            new SchemeItem { TitleEn = "PMFBY Crop Insurance", TitleHi = "प्रधानमंत्री फसल बीमा योजना", MinistryEn = "Ministry of Agriculture & Farmers Welfare", MinistryHi = "कृषि एवं किसान कल्याण मंत्रालय",
                BenefitEn = "Crop insurance (typical premium: 2% Kharif, 1.5% Rabi).", BenefitHi = "कम प्रीमियम पर फसल बीमा सुरक्षा (खरीफ 2%, रबी 1.5%)।",
                DocsEn = new[] { "Land Record", "Sowing Declaration", "Bank Details", "Aadhaar" }, DocsHi = new[] { "भू-अभिलेख", "बुवाई घोषणा", "बैंक विवरण", "आधार" },
                ApplyEn = "Bank, CSC center, or pmfby.gov.in before cut-off date.", ApplyHi = "बैंक, CSC या pmfby.gov.in पर आवेदन करें।", PortalUrl = "https://pmfby.gov.in/" },
            new SchemeItem { TitleEn = "PM-KUSUM Solar Pumps", TitleHi = "पीएम कुसुम सौर पंप", MinistryEn = "Ministry of New & Renewable Energy", MinistryHi = "नवीन और नवीकरणीय ऊर्जा मंत्रालय",
                BenefitEn = "Subsidized standalone solar water pumps & solar farm support.", BenefitHi = "सौर जल पंप व सौर ऊर्जा संयंत्रों पर सब्सिडी।",
                DocsEn = new[] { "Aadhaar", "Land Docs", "Bank Details", "Photo" }, DocsHi = new[] { "आधार", "भूमि कागज", "बैंक विवरण", "फोटो" },
                ApplyEn = "State agency portals linked from pmkusum.mnre.gov.in.", ApplyHi = "pmkusum.mnre.gov.in से जुड़े राज्य पोर्टल।", PortalUrl = "https://pmkusum.mnre.gov.in/" },
            new SchemeItem { TitleEn = "PMKSY - Per Drop More Crop", TitleHi = "पीएमकेएसवाई - प्रति बूंद अधिक फसल", MinistryEn = "Dept. of Agriculture & Farmers Welfare", MinistryHi = "कृषि एवं किसान कल्याण विभाग",
                BenefitEn = "Up to 55% subsidy (small/marginal) & 45% (others) on drip/sprinkler.", BenefitHi = "ड्रिप व स्प्रिंकलर पर 45-55% तक सब्सिडी।",
                DocsEn = new[] { "Land Extract", "Water Proof", "Bank Passbook", "Aadhaar" }, DocsHi = new[] { "खतौनी", "जल स्रोत प्रमाण", "बैंक पासबुक", "आधार" },
                ApplyEn = "State agriculture/horticulture portal or District Office.", ApplyHi = "राज्य कृषि पोर्टल या जिला कार्यालय।", PortalUrl = "https://pmksy.gov.in/" },
            new SchemeItem { TitleEn = "Soil Health Card Scheme", TitleHi = "मृदा स्वास्थ्य कार्ड योजना", MinistryEn = "Ministry of Agriculture & Farmers Welfare", MinistryHi = "कृषि एवं किसान कल्याण मंत्रालय",
                BenefitEn = "Testing of 12 soil parameters with nutrient advice.", BenefitHi = "12 मिट्टी मापदंडों की जांच और खाद सुझाव।",
                DocsEn = new[] { "Soil Sample", "Khasra No.", "Farmer ID / Aadhaar" }, DocsHi = new[] { "मिट्टी नमूना", "खसरा नंबर", "आधार" },
                ApplyEn = "Contact your nearest Krishi Vigyan Kendra (KVK).", ApplyHi = "नजदीकी कृषि विज्ञान केंद्र (KVK) से संपर्क करें।", PortalUrl = "https://soilhealth.dac.gov.in/" }
        };

        public static readonly List<MspItem> MspRates = new()
        {
            new MspItem { CropEn = "Wheat", CropHi = "गेहूं", Season = "Rabi", Rate = "₹2,425 / qtl" },
            new MspItem { CropEn = "Paddy (Common)", CropHi = "धान (सामान्य)", Season = "Kharif", Rate = "₹2,300 / qtl" },
            new MspItem { CropEn = "Mustard", CropHi = "सरसों", Season = "Rabi", Rate = "₹5,950 / qtl" },
            new MspItem { CropEn = "Cotton (Medium)", CropHi = "कपास (मध्यम)", Season = "Kharif", Rate = "₹7,121 / qtl" },
            new MspItem { CropEn = "Gram / Chana", CropHi = "चना", Season = "Rabi", Rate = "₹5,650 / qtl" },
            new MspItem { CropEn = "Maize", CropHi = "मक्का", Season = "Kharif", Rate = "₹2,225 / qtl" },
            new MspItem { CropEn = "Bajra", CropHi = "बाजरा", Season = "Kharif", Rate = "₹2,625 / qtl" },
            new MspItem { CropEn = "Soybean (Yellow)", CropHi = "सोयाबीन", Season = "Kharif", Rate = "₹4,892 / qtl" }
        };

        public static readonly List<TeamMember> Team = new()
        {
            new TeamMember { Name = "Dr. Pushpendra Tyagi", RoleEn = "Project Coordinator", RoleHi = "परियोजना समन्वयक", Phone = "+919560070254", AssetName = "drPushpendra Tyagi.jpeg", FocusY = 0.20f },
            new TeamMember { Name = "Kaushal Dubey", RoleEn = "Team Lead", RoleHi = "टीम लीड", Phone = "+918081392456", AssetName = "Kaushal Dubey.jpeg", FocusY = 0.22f },
            new TeamMember { Name = "Dilshaj Ashrafi", RoleEn = "Full-Stack AI Engineer", RoleHi = "फुल-स्टैक एआई इंजीनियर", Phone = "+918292992959", AssetName = "Dilshaj Ashrafi.jpeg", FocusY = 0.48f },
            new TeamMember { Name = "Abhishek Kumar Singh", RoleEn = "Documentation Writer", RoleHi = "दस्तावेज़ लेखक", Phone = "+917905110769", AssetName = "Abhishek Kumar Singh.jpeg", FocusY = 0.28f },
            new TeamMember { Name = "Gaurav Raj", RoleEn = "Agricultural Researcher", RoleHi = "कृषि शोधकर्ता", Phone = "+919341055203", AssetName = "Gaurrav Raj.jpeg", FocusY = 0.28f }
        };
    }

    public static class CrossStore
    {
        private static string Dir
        {
            get
            {
                string baseDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                if (string.IsNullOrWhiteSpace(baseDir)) baseDir = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                string dir = Path.Combine(baseDir, "KisaanSathi");
                Directory.CreateDirectory(dir);
                return dir;
            }
        }

        private static string SettingsPath => Path.Combine(Dir, "settings.json");
        private static string RemindersPath => Path.Combine(Dir, "reminders.json");
        private static string ExpensesPath => Path.Combine(Dir, "expenses.json");
        private static string DiaryPath => Path.Combine(Dir, "diary.json");

        public static List<FarmExpense> LoadExpenses()
        {
            try { if (File.Exists(ExpensesPath)) return JsonSerializer.Deserialize<List<FarmExpense>>(File.ReadAllText(ExpensesPath)) ?? new List<FarmExpense>(); }
            catch { }
            return new List<FarmExpense>();
        }

        public static void SaveExpenses(List<FarmExpense> list)
        {
            try { File.WriteAllText(ExpensesPath, JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true })); }
            catch { }
        }

        public static List<FarmDiaryEntry> LoadDiary()
        {
            try { if (File.Exists(DiaryPath)) return JsonSerializer.Deserialize<List<FarmDiaryEntry>>(File.ReadAllText(DiaryPath)) ?? new List<FarmDiaryEntry>(); }
            catch { }
            return new List<FarmDiaryEntry>();
        }

        public static void SaveDiary(List<FarmDiaryEntry> list)
        {
            try { File.WriteAllText(DiaryPath, JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true })); }
            catch { }
        }

        public static AppSettings LoadSettings()
        {
            try { if (File.Exists(SettingsPath)) return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(SettingsPath)) ?? new AppSettings(); }
            catch { }
            return new AppSettings();
        }

        public static void SaveSettings(AppSettings s)
        {
            try { File.WriteAllText(SettingsPath, JsonSerializer.Serialize(s, new JsonSerializerOptions { WriteIndented = true })); }
            catch { }
        }

        public static List<CropReminder> LoadReminders()
        {
            try { if (File.Exists(RemindersPath)) return JsonSerializer.Deserialize<List<CropReminder>>(File.ReadAllText(RemindersPath)) ?? new List<CropReminder>(); }
            catch { }
            return new List<CropReminder>
            {
                new CropReminder { Crop = "Wheat (Gehun)", Title = "Check root-zone soil moisture (CRI stage)", DueDate = DateTime.Today.AddDays(2).ToString("yyyy-MM-dd") }
            };
        }

        public static void SaveReminders(List<CropReminder> list)
        {
            try { File.WriteAllText(RemindersPath, JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true })); }
            catch { }
        }
    }

    public static class CrossServices
    {
        private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(18) };

        public static async Task<WeatherData> FetchWeatherAsync(string city)
        {
            string clean = (city ?? "Karnal").Split(',')[0].Trim();
            if (clean.Length < 2) clean = "Karnal";
            string geoJson = await Http.GetStringAsync($"https://geocoding-api.open-meteo.com/v1/search?count=1&language=en&format=json&name={Uri.EscapeDataString(clean)}");
            using var geoDoc = JsonDocument.Parse(geoJson);
            if (!geoDoc.RootElement.TryGetProperty("results", out var results) || results.GetArrayLength() == 0)
                throw new Exception("City not found: " + clean);
            var first = results[0];
            double lat = first.GetProperty("latitude").GetDouble();
            double lon = first.GetProperty("longitude").GetDouble();
            string name = first.GetProperty("name").GetString() ?? clean;
            string admin = first.TryGetProperty("admin1", out var adm) ? adm.GetString() : "";
            string label = string.IsNullOrWhiteSpace(admin) ? name : $"{name}, {admin}";

            string wUrl = string.Format(CultureInfo.InvariantCulture,
                "https://api.open-meteo.com/v1/forecast?latitude={0}&longitude={1}&current=temperature_2m,apparent_temperature,relative_humidity_2m,precipitation,wind_speed_10m,weather_code&daily=weather_code,temperature_2m_max,temperature_2m_min,precipitation_probability_max&forecast_days=7&timezone=auto",
                lat, lon);
            string wJson = await Http.GetStringAsync(wUrl);
            using var wDoc = JsonDocument.Parse(wJson);
            var cur = wDoc.RootElement.GetProperty("current");
            var daily = wDoc.RootElement.GetProperty("daily");
            int code = cur.GetProperty("weather_code").GetInt32();
            double wind = cur.GetProperty("wind_speed_10m").GetDouble();
            int hum = cur.GetProperty("relative_humidity_2m").GetInt32();
            double precip = cur.GetProperty("precipitation").GetDouble();
            bool rain = precip > 0 || (code >= 51 && code <= 67) || (code >= 80 && code <= 82) || code >= 95;

            var wd = new WeatherData
            {
                Location = label,
                TempC = cur.GetProperty("temperature_2m").GetDouble(),
                FeelsLikeC = cur.GetProperty("apparent_temperature").GetDouble(),
                Humidity = hum,
                WindKmh = wind,
                PrecipMm = precip,
                Condition = DescribeWmo(code),
                SprayStatus = (rain || wind > 22) ? "UNSAFE" : ((wind > 15 || hum > 80) ? "CAUTION" : "SAFE"),
                UpdatedAt = DateTime.Now.ToString("hh:mm tt")
            };

            var times = daily.GetProperty("time");
            var codes = daily.GetProperty("weather_code");
            var maxs = daily.GetProperty("temperature_2m_max");
            var mins = daily.GetProperty("temperature_2m_min");
            var probs = daily.GetProperty("precipitation_probability_max");
            for (int i = 0; i < times.GetArrayLength() && i < 7; i++)
            {
                string rawDate = times[i].GetString();
                string dLabel = DateTime.TryParse(rawDate, out var dt) ? dt.ToString("ddd, dd MMM") : rawDate;
                wd.Forecast.Add(new DailyForecast
                {
                    DateLabel = dLabel,
                    Condition = DescribeWmo(codes[i].GetInt32()),
                    MaxC = maxs[i].GetDouble(),
                    MinC = mins[i].GetDouble(),
                    RainChance = probs[i].ValueKind == JsonValueKind.Number ? probs[i].GetInt32() : 0
                });
            }
            return wd;
        }

        public static string DescribeWmo(int code) => code switch
        {
            0 => "Clear Sky",
            >= 1 and <= 3 => "Partly Cloudy",
            45 or 48 => "Foggy",
            >= 51 and <= 55 => "Drizzle",
            56 or 57 or 66 or 67 => "Freezing Rain",
            >= 61 and <= 65 => "Rain",
            (>= 71 and <= 77) or 85 or 86 => "Snow",
            >= 80 and <= 82 => "Showers",
            >= 95 => "Thunderstorm",
            _ => "Fair"
        };

        public static async Task<string> SubmitSupportAsync(string name, string phone, string email, string crop, string message)
        {
            string ticketId = "KSD-" + DateTime.Now.ToString("yyMMdd") + "-" + Guid.NewGuid().ToString("N")[..5].ToUpperInvariant();
            using var form = new MultipartFormDataContent
            {
                { new StringContent("Kisaan Sathi Desktop Request " + ticketId), "_subject" },
                { new StringContent("table"), "_template" },
                { new StringContent("false"), "_captcha" },
                { new StringContent(ticketId), "Ticket ID" },
                { new StringContent(name), "name" },
                { new StringContent(phone), "phone" },
                { new StringContent(string.IsNullOrWhiteSpace(email) ? "Not provided" : email), "email" },
                { new StringContent(crop), "crop" },
                { new StringContent(message), "message" },
                { new StringContent("Kisaan Sathi Cross-Platform Desktop App"), "source" }
            };
            using var req = new HttpRequestMessage(HttpMethod.Post, "https://formsubmit.co/group11idt@outlook.com") { Content = form };
            req.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            using var res = await Http.SendAsync(req);
            if (!res.IsSuccessStatusCode) throw new Exception("HTTP " + (int)res.StatusCode);
            return ticketId;
        }
    }
}
