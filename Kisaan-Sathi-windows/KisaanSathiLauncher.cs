using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Windows.Forms;

[assembly: AssemblyTitle("Kisaan Sathi")]
[assembly: AssemblyDescription("Kisaan Sathi — Smart Farming Support Desktop App")]
[assembly: AssemblyCompany("Kisaan Sathi (Group 11 IDT)")]
[assembly: AssemblyProduct("Kisaan Sathi")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]

namespace KisaanSathiDesktop
{
    internal static class Program
    {
        private static readonly Dictionary<string, byte[]> SiteFiles =
            new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);

        private static readonly Dictionary<string, string> MimeTypes =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { ".html", "text/html; charset=utf-8" },
                { ".css", "text/css; charset=utf-8" },
                { ".js", "text/javascript; charset=utf-8" },
                { ".mjs", "text/javascript; charset=utf-8" },
                { ".json", "application/json; charset=utf-8" },
                { ".svg", "image/svg+xml" },
                { ".png", "image/png" },
                { ".jpg", "image/jpeg" },
                { ".jpeg", "image/jpeg" },
                { ".webp", "image/webp" },
                { ".ico", "image/x-icon" },
                { ".mp4", "video/mp4" }
            };

        private static volatile bool _running = true;
        private static TcpListener _listener;

        [STAThread]
        private static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            bool createdNew;
            using (var mutex = new Mutex(true, "Local\\KisaanSathiDesktopApp", out createdNew))
            {
                try
                {
                    LoadEmbeddedSite();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Could not load bundled Kisaan Sathi resources:\n" + ex.Message,
                        "Kisaan Sathi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                    return;
                }

                // Self-test flag used during build verification
                if (args.Length > 0 && string.Equals(args[0], "--verify", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("OK files=" + SiteFiles.Count);
                    return;
                }

                if (!createdNew)
                {
                    MessageBox.Show(
                        "Kisaan Sathi is already open.",
                        "Kisaan Sathi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    return;
                }

                int port;
                try
                {
                    _listener = new TcpListener(IPAddress.Loopback, 0);
                    _listener.Start();
                    port = ((IPEndPoint)_listener.LocalEndpoint).Port;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Could not start the local Kisaan Sathi service:\n" + ex.Message,
                        "Kisaan Sathi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                    return;
                }

                var serverThread = new Thread(AcceptLoop);
                serverThread.IsBackground = true;
                serverThread.Start();

                string appUrl = "http://127.0.0.1:" + port + "/index.html";
                try
                {
                    LaunchAppWindow(appUrl);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Could not open Kisaan Sathi window:\n" + ex.Message + "\n\nOpen this address manually: " + appUrl,
                        "Kisaan Sathi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
                finally
                {
                    _running = false;
                    try { _listener.Stop(); } catch { }
                }
            }
        }

        private static void LoadEmbeddedSite()
        {
            var asm = Assembly.GetExecutingAssembly();
            using (Stream resource = asm.GetManifestResourceStream("site.zip"))
            {
                if (resource == null)
                {
                    throw new InvalidOperationException("Embedded site.zip resource is missing.");
                }
                using (var archive = new ZipArchive(resource, ZipArchiveMode.Read))
                {
                    foreach (ZipArchiveEntry entry in archive.Entries)
                    {
                        if (string.IsNullOrEmpty(entry.Name))
                        {
                            continue;
                        }
                        string key = "/" + entry.FullName.Replace('\\', '/').TrimStart('/');
                        using (Stream entryStream = entry.Open())
                        using (var ms = new MemoryStream())
                        {
                            entryStream.CopyTo(ms);
                            SiteFiles[key] = ms.ToArray();
                        }
                    }
                }
            }
        }

        private static void LaunchAppWindow(string url)
        {
            string browserPath = FindChromiumBrowser();
            if (!string.IsNullOrEmpty(browserPath))
            {
                string profileDir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "KisaanSathi",
                    "BrowserProfile"
                );
                Directory.CreateDirectory(profileDir);

                var psi = new ProcessStartInfo
                {
                    FileName = browserPath,
                    Arguments = string.Format(
                        "--app=\"{0}\" --user-data-dir=\"{1}\" --window-size=1280,820 --no-first-run --disable-sync --no-default-browser-check",
                        url,
                        profileDir
                    ),
                    UseShellExecute = false
                };

                using (Process proc = Process.Start(psi))
                {
                    if (proc != null)
                    {
                        proc.WaitForExit();
                        return;
                    }
                }
            }

            // Fallback to default browser if neither Edge nor Chrome is found
            Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true });
            Thread.Sleep(TimeSpan.FromMinutes(10));
        }

        private static string FindChromiumBrowser()
        {
            string programFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
            string programFilesX86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

            string[] candidates = new string[]
            {
                Path.Combine(programFilesX86, @"Microsoft\Edge\Application\msedge.exe"),
                Path.Combine(programFiles, @"Microsoft\Edge\Application\msedge.exe"),
                Path.Combine(localAppData, @"Microsoft\Edge\Application\msedge.exe"),
                Path.Combine(programFiles, @"Google\Chrome\Application\chrome.exe"),
                Path.Combine(programFilesX86, @"Google\Chrome\Application\chrome.exe"),
                Path.Combine(localAppData, @"Google\Chrome\Application\chrome.exe")
            };

            foreach (string path in candidates)
            {
                if (!string.IsNullOrEmpty(path) && File.Exists(path))
                {
                    return path;
                }
            }
            return null;
        }

        private static void AcceptLoop()
        {
            while (_running)
            {
                try
                {
                    TcpClient client = _listener.AcceptTcpClient();
                    ThreadPool.QueueUserWorkItem(HandleClient, client);
                }
                catch
                {
                    if (!_running)
                    {
                        break;
                    }
                }
            }
        }

        private static void HandleClient(object state)
        {
            using (var client = (TcpClient)state)
            {
                client.ReceiveTimeout = 10000;
                client.SendTimeout = 15000;
                try
                {
                    using (NetworkStream stream = client.GetStream())
                    {
                        string requestLine = ReadLineAscii(stream);
                        if (string.IsNullOrEmpty(requestLine))
                        {
                            return;
                        }

                        string[] parts = requestLine.Split(' ');
                        if (parts.Length < 2)
                        {
                            WriteSimpleResponse(stream, "400 Bad Request", "text/plain; charset=utf-8", Encoding.UTF8.GetBytes("Bad request"));
                            return;
                        }

                        string method = parts[0].ToUpperInvariant();
                        string rawTarget = parts[1];

                        var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                        string line;
                        while (!string.IsNullOrEmpty(line = ReadLineAscii(stream)))
                        {
                            int colon = line.IndexOf(':');
                            if (colon > 0)
                            {
                                headers[line.Substring(0, colon).Trim()] = line.Substring(colon + 1).Trim();
                            }
                        }

                        int qIndex = rawTarget.IndexOf('?');
                        string rawPath = qIndex >= 0 ? rawTarget.Substring(0, qIndex) : rawTarget;
                        string path;
                        try
                        {
                            path = Uri.UnescapeDataString(rawPath).Replace('\\', '/');
                        }
                        catch
                        {
                            WriteSimpleResponse(stream, "400 Bad Request", "text/plain; charset=utf-8", Encoding.UTF8.GetBytes("Bad request"));
                            return;
                        }

                        if (string.Equals(path, "/api/chat", StringComparison.OrdinalIgnoreCase))
                        {
                            // Drain small request bodies so Windows does not send TCP RST to Edge/Chrome.
                            string clValue;
                            int cl;
                            if (headers.TryGetValue("Content-Length", out clValue) && int.TryParse(clValue, out cl) && cl > 0 && cl <= 32768)
                            {
                                byte[] discard = new byte[Math.Min(cl, 4096)];
                                int remaining = cl;
                                while (remaining > 0)
                                {
                                    int read = stream.Read(discard, 0, Math.Min(discard.Length, remaining));
                                    if (read <= 0) break;
                                    remaining -= read;
                                }
                            }
                            byte[] errorJson = Encoding.UTF8.GetBytes(
                                "{\"code\":\"missing_api_key\",\"error\":\"AI chat requires the online Kisaan Sathi server or GEMINI_API_KEY configured on the host.\"}"
                            );
                            WriteSimpleResponse(stream, "503 Service Unavailable", "application/json; charset=utf-8", errorJson);
                            return;
                        }

                        if (method != "GET" && method != "HEAD")
                        {
                            WriteSimpleResponse(stream, "405 Method Not Allowed", "text/plain; charset=utf-8", Encoding.UTF8.GetBytes("Method not allowed"));
                            return;
                        }

                        if (path == "/" || string.IsNullOrEmpty(path))
                        {
                            path = "/index.html";
                        }

                        byte[] data;
                        if (!SiteFiles.TryGetValue(path, out data))
                        {
                            byte[] notFoundBytes;
                            if (SiteFiles.TryGetValue("/404.html", out notFoundBytes))
                            {
                                WriteResponse(stream, "404 Not Found", "text/html; charset=utf-8", notFoundBytes, method == "HEAD", null);
                            }
                            else
                            {
                                WriteSimpleResponse(stream, "404 Not Found", "text/plain; charset=utf-8", Encoding.UTF8.GetBytes("Not found"));
                            }
                            return;
                        }

                        string ext = Path.GetExtension(path);
                        string contentType;
                        if (!MimeTypes.TryGetValue(ext, out contentType))
                        {
                            contentType = "application/octet-stream";
                        }

                        string rangeHeader;
                        headers.TryGetValue("Range", out rangeHeader);
                        WriteResponse(stream, "200 OK", contentType, data, method == "HEAD", rangeHeader);
                    }
                }
                catch
                {
                    // Ignore client disconnect / reset errors
                }
            }
        }

        private static string ReadLineAscii(NetworkStream stream)
        {
            var bytes = new List<byte>(128);
            int prev = -1;
            while (bytes.Count < 8192)
            {
                int b = stream.ReadByte();
                if (b == -1)
                {
                    break;
                }
                if (b == '\n')
                {
                    if (prev == '\r' && bytes.Count > 0)
                    {
                        bytes.RemoveAt(bytes.Count - 1);
                    }
                    break;
                }
                bytes.Add((byte)b);
                prev = b;
            }
            return Encoding.ASCII.GetString(bytes.ToArray());
        }

        private static void WriteSimpleResponse(NetworkStream stream, string status, string contentType, byte[] body)
        {
            WriteResponse(stream, status, contentType, body, false, null);
        }

        private static void WriteResponse(NetworkStream stream, string status, string contentType, byte[] body, bool headOnly, string rangeHeader)
        {
            int start = 0;
            int end = body.Length - 1;
            string extraHeader = "";

            if (!string.IsNullOrEmpty(rangeHeader) && rangeHeader.StartsWith("bytes=", StringComparison.OrdinalIgnoreCase) && body.Length > 0)
            {
                string spec = rangeHeader.Substring(6).Trim();
                int dash = spec.IndexOf('-');
                if (dash >= 0)
                {
                    string startStr = spec.Substring(0, dash).Trim();
                    string endStr = spec.Substring(dash + 1).Trim();
                    int parsedStart;
                    int parsedEnd;
                    bool hasStart = int.TryParse(startStr, out parsedStart);
                    bool hasEnd = int.TryParse(endStr, out parsedEnd);

                    if (hasStart)
                    {
                        start = parsedStart;
                        end = hasEnd ? Math.Min(parsedEnd, body.Length - 1) : body.Length - 1;
                    }
                    else if (hasEnd && parsedEnd > 0)
                    {
                        start = Math.Max(0, body.Length - parsedEnd);
                        end = body.Length - 1;
                    }

                    if (start < 0 || start > end || start >= body.Length)
                    {
                        string errHeader = string.Format(
                            "HTTP/1.1 416 Range Not Satisfiable\r\nContent-Range: bytes */{0}\r\nContent-Length: 0\r\nConnection: close\r\n\r\n",
                            body.Length
                        );
                        byte[] errBytes = Encoding.ASCII.GetBytes(errHeader);
                        stream.Write(errBytes, 0, errBytes.Length);
                        return;
                    }

                    status = "206 Partial Content";
                    extraHeader = string.Format("Content-Range: bytes {0}-{1}/{2}\r\n", start, end, body.Length);
                }
            }

            int length = body.Length == 0 ? 0 : (end - start + 1);
            string header = string.Format(
                "HTTP/1.1 {0}\r\nContent-Type: {1}\r\nContent-Length: {2}\r\nAccept-Ranges: bytes\r\nX-Content-Type-Options: nosniff\r\nCache-Control: no-store\r\n{3}Connection: close\r\n\r\n",
                status,
                contentType,
                length,
                extraHeader
            );
            byte[] headerBytes = Encoding.ASCII.GetBytes(header);
            stream.Write(headerBytes, 0, headerBytes.Length);
            if (!headOnly && length > 0)
            {
                stream.Write(body, start, length);
            }
            stream.Flush();
        }
    }
}
