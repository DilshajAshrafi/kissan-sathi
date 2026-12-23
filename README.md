# Kisaan Sathi (किसान साथी)

Smart farming support platform built by **Group 11 IDT** to help farmers with crop guidance, irrigation planning, soil & pest care, government schemes, offline tools, and multilingual helpline access — across **Web (PWA)**, **Android (Full & Lite)**, **Windows**, and **Linux**.

---

## Features

- **Multilingual Website & PWA** — English, Hindi, and 20+ Indian language packs (`translations/`), Day/Night theme, smooth motion, offline caching via `service-worker.js`, and installable `manifest.webmanifest`.
- **Farming Guides** — Dedicated pages for:
  - [Crop Consultation](crop-consultation.html)
  - [Irrigation Support](irrigation-support.html)
  - [Soil & Pest Care](soil-pest-care.html)
  - [Government Scheme Guidance](scheme-guidance.html)
- **Agri Assistant (Web)** — Optional AI chat proxy backed by `server.mjs`, Vercel (`api/chat.js`), or Netlify (`netlify/functions/chat.mjs`). See [AI-ASSISTANT-SETUP.md](AI-ASSISTANT-SETUP.md).
- **Android Dual APKs** — Separate **Full** (`minSdk 26`, rich motion) and **Lite** (`minSdk 21`, low-RAM RGB565 images, reduced animations for older devices) builds.
- **Unified Native Desktop App (Windows & Linux)** — Built with **.NET 8 + Avalonia UI 11.2.3** (`Kisaan-Sathi-desktop/`), featuring a sidebar layout (`Ctrl+1–5`, `Ctrl+D`, `Ctrl+L`), smooth transitions, light/dark mode, Hindi/English toggle, real photos, and **8 offline farm tools**:
  1. **Irrigation KPI Planner** — Daily/weekly liters & water saved %
  2. **Crop Reminders** — Add, complete & delete field tasks with crop selector (`reminders.json`)
  3. **MSP Prices** — Reference MSP rates per quintal for 8 major crops
  4. **Farm Profit Tracker** — Live Income, Expenses & Net Profit KPIs (`expenses.json`)
  5. **Soil Health Checker** — Instant pH & NPK quick guidance
  6. **Seed Rate Calculator** — Seed quantity (kg) and cost (`₹`) by crop & acres
  7. **Farm Field Diary** — Dated offline field notes (`diary.json`)
  8. **Scheme Eligibility Finder** — Checkbox matcher linking to official scheme guides
- **Support & Helpline** — Direct call, consultation form with photo/video upload (`request-sent.html`), and Group 11 IDT contacts.

---

## Downloads

All install guides are available on [`download-app.html`](download-app.html).

| Platform | File | Notes |
| --- | --- | --- |
| **Android (Full)** | `Kisaan-Sathi-Full.apk` (`2.28 MB`) | Android 8.0+ (`minSdk 26`), full animations |
| **Android (Lite)** | `Kisaan-Sathi-Lite.apk` (`2.31 MB`) | Android 5.0+ (`minSdk 21`), optimized for older/low-RAM phones |
| **Android (Default)** | `Kisaan-Sathi.apk` (`2.28 MB`) | Copy of Full APK |
| **Windows** | `Kisaan-Sathi.exe` (`89.23 MB`) | Self-contained `win-x64` native desktop app |
| **Linux** | `Kisaan-Sathi-Linux-x64.zip` (`38.01 MB`) | Self-contained `linux-x64` bundle (`chmod +x ./KisaanSathi && ./KisaanSathi`) |

> Note: The Android app source code is maintained in a separate repository: [DilshajAshrafi/Kisaan-Sathi-app](https://github.com/DilshajAshrafi/Kisaan-Sathi-app).

---

## Quick Start (Website)

Requires **Node.js >= 20.6**.

```bash
cp .env.example .env
# Optional: add your AI API key in .env for the web assistant
npm start
```

Open `http://localhost:3000`.

### Deployment
- **Vercel**: Configured via `vercel.json` and `api/chat.js` (`.vercelignore` excludes desktop/app source folders and large assets).
- **Netlify**: Configured via `netlify.toml` and `netlify/functions/chat.mjs`.

---

## Build Desktop App (Windows & Linux)

Requires **.NET 8 SDK**.

```powershell
# Windows (self-contained single file)
dotnet publish Kisaan-Sathi-desktop/KisaanSathiDesktop.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o Kisaan-Sathi-desktop/publish/win-x64

# Linux (self-contained single file)
dotnet publish Kisaan-Sathi-desktop/KisaanSathiDesktop.csproj -c Release -r linux-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o Kisaan-Sathi-desktop/publish/linux-x64
```

Verify the desktop build headlessly:

```powershell
./Kisaan-Sathi.exe --verify
```

---

## Repository Structure

```text
.
├── index.html                          # Main landing page
├── download-app.html                   # App downloads & step-by-step install guides
├── crop-consultation.html              # Crop guidance page
├── irrigation-support.html             # Irrigation planning page
├── soil-pest-care.html                 # Soil health & pest control page
├── scheme-guidance.html                # Government schemes page
├── request-sent.html                   # Support form confirmation page
├── 404.html                            # Fallback error page
├── server.mjs                          # Local Node.js server
├── chat-handler.mjs                    # Shared AI chat handler
├── api/                                # Vercel serverless endpoint
├── netlify/                            # Netlify serverless function
├── translations/                       # 22 regional language translation packs
├── service-worker.js                   # Offline PWA caching
├── manifest.webmanifest                # Web app manifest
├── Kisaan-Sathi-desktop/               # Unified Windows & Linux app (Avalonia UI + .NET 8)
├── Kisaan-Sathi-windows/               # Legacy WinForms Windows source
├── Kisaan-Sathi-Full.apk               # Android Full release APK
├── Kisaan-Sathi-Lite.apk               # Android Lite release APK
├── Kisaan-Sathi.apk                    # Default Android APK (Full)
├── Kisaan-Sathi.exe                    # Windows native executable
├── Kisaan-Sathi-Linux-x64.zip          # Linux native archive
├── Kisaan-Sathi-Technical-Report.pdf   # Full technical report
├── Kisaan-Sathi-Easy-Study-Guide.pdf   # Simplified study guide
└── Kisaan-Sathi-1Page-Speaking-Script.pdf # 1-page presentation script
```

---

## Documentation Reports

- [Kisaan-Sathi-Technical-Report.pdf](Kisaan-Sathi-Technical-Report.pdf) — Architecture, tools, and technologies used
- [Kisaan-Sathi-Easy-Study-Guide.pdf](Kisaan-Sathi-Easy-Study-Guide.pdf) — Simple explanation guide
- [Kisaan-Sathi-1Page-Speaking-Script.pdf](Kisaan-Sathi-1Page-Speaking-Script.pdf) — Concise 1-page presentation script
- [AI-ASSISTANT-SETUP.md](AI-ASSISTANT-SETUP.md) — Environment configuration for the web AI assistant

---

## Team — Group 11 IDT

| Name | Role | Contact |
| --- | --- | --- |
| **Dr. Pushpendra Tyagi** | Project Coordinator | +91 95600 70254 |
| **Kaushal Dubey** | Team Lead | +91 80813 92456 |
| **Dilshaj Ashrafi** | Full-Stack AI Engineer | +91 82929 92959 |
| **Abhishek Kumar Singh** | Presentation & Documentation Writer | +91 79051 10769 |
| **Gaurav Raj** | Agricultural Researcher | +91 93410 55203 |

---

## License & Credits

© Kisaan Sathi. All rights reserved to **Dilshaj Ashrafi**.
