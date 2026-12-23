using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Net;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;

[assembly: AssemblyTitle("Kisaan Sathi")]
[assembly: AssemblyDescription("Kisaan Sathi — Native Windows Smart Farming App")]
[assembly: AssemblyCompany("Kisaan Sathi (Group 11 IDT)")]
[assembly: AssemblyProduct("Kisaan Sathi Desktop")]
[assembly: AssemblyVersion("2.0.0.0")]
[assembly: AssemblyFileVersion("2.0.0.0")]

namespace KisaanSathiNative
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            // Ensure TLS 1.2 works on older Windows / .NET 4.x setups for Open-Meteo, FormSubmit, and Gemini APIs.
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            if (args.Length > 0 && string.Equals(args[0], "--verify", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("OK native crops=" + KisaanData.Crops.Count + " schemes=" + KisaanData.Schemes.Count + " team=" + KisaanData.Team.Count);
                return;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Screenshot mode used to visually test the native UI without blocking
            if (args.Length >= 2 && string.Equals(args[0], "--screenshot", StringComparison.OrdinalIgnoreCase))
            {
                string outPath = args[1];
                string page = args.Length >= 3 ? args[2] : "home";
                using (var form = new MainForm())
                {
                    form.Show();
                    form.ShowPage(page);
                    Application.DoEvents();
                    Thread.Sleep(250);
                    Application.DoEvents();
                    using (var bmp = new Bitmap(form.Width, form.Height))
                    {
                        form.DrawToBitmap(bmp, new Rectangle(0, 0, form.Width, form.Height));
                        bmp.Save(outPath, ImageFormat.Png);
                    }
                    form.Close();
                }
                return;
            }

            bool createdNew;
            using (var mutex = new Mutex(true, "Local\\KisaanSathiNativeApp", out createdNew))
            {
                if (!createdNew)
                {
                    MessageBox.Show("Kisaan Sathi is already open.", "Kisaan Sathi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                Application.Run(new MainForm());
            }
        }
    }
}
