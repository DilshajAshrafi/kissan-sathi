using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace KisaanSathiNative
{
    public class AppSettings
    {
        public bool IsDarkMode { get; set; }
        public bool IsHindi { get; set; }
        public bool UseFahrenheit { get; set; }
        public string LastCity { get; set; }
        public string EncryptedApiKey { get; set; }
        public string AiModel { get; set; }

        public AppSettings()
        {
            LastCity = "Karnal, Haryana";
            EncryptedApiKey = "";
            AiModel = "gemini-2.5-flash";
        }
    }

    public class CropReminder
    {
        public string Id { get; set; }
        public string Crop { get; set; }
        public string Title { get; set; }
        public string DueDate { get; set; }
        public string Notes { get; set; }
        public bool IsDone { get; set; }

        public CropReminder()
        {
            Id = Guid.NewGuid().ToString("N");
            DueDate = DateTime.Today.AddDays(3).ToString("yyyy-MM-dd");
            Crop = "";
            Title = "";
            Notes = "";
        }
    }

    public class CropGuide
    {
        public string Id;
        public string NameEn, NameHi;
        public string SeasonEn, SeasonHi;
        public string SoilEn, SoilHi;
        public string WaterEn, WaterHi;
        public string SowingEn, SowingHi;
        public string SpacingEn, SpacingHi;
        public string[] TipsEn, TipsHi;
        public string[] DiseasesEn, DiseasesHi;
    }

    public class PestItem
    {
        public string Id;
        public string CropEn, CropHi;
        public string NameEn, NameHi;
        public string SymptomsEn, SymptomsHi;
        public string RemedyEn, RemedyHi;
        public string PrecautionEn, PrecautionHi;
    }

    public class SchemeItem
    {
        public string Id;
        public string TitleEn, TitleHi;
        public string MinistryEn, MinistryHi;
        public string BenefitEn, BenefitHi;
        public string[] EligibilityEn, EligibilityHi;
        public string[] DocsEn, DocsHi;
        public string ApplyEn, ApplyHi;
        public string PortalUrl;
    }

    public class TeamMember
    {
        public string Name;
        public string RoleEn, RoleHi;
        public string Phone;
        public string ResourceName;
        public float FocusY = 0.22f;
    }

    public class DailyForecast
    {
        public string DateLabel;
        public string Condition;
        public double MaxC;
        public double MinC;
        public int RainChance;
    }

    public class WeatherData
    {
        public string LocationLabel;
        public double TempC;
        public double FeelsLikeC;
        public int Humidity;
        public double WindKmh;
        public double PrecipMm;
        public int WmoCode;
        public string Condition;
        public string SprayStatus;
        public string UpdatedAt;
        public List<DailyForecast> Forecast = new List<DailyForecast>();
    }
}
