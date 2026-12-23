using System;
using System.Collections.Generic;

namespace KisaanSathiNative
{
    public static class KisaanData
    {
        public static readonly string[] Districts = new string[]
        {
            "Karnal, Haryana",
            "Ludhiana, Punjab",
            "Jaipur, Rajasthan",
            "Indore, Madhya Pradesh",
            "Lucknow, Uttar Pradesh",
            "Nagpur, Maharashtra",
            "Patna, Bihar",
            "Guntur, Andhra Pradesh",
            "Rajkot, Gujarat",
            "Hisar, Haryana",
            "Varanasi, Uttar Pradesh",
            "Greater Noida, Uttar Pradesh"
        };

        public static readonly List<CropGuide> Crops = new List<CropGuide>
        {
            new CropGuide
            {
                Id = "wheat",
                NameEn = "Wheat (Gehun)", NameHi = "गेहूं (Wheat)",
                SeasonEn = "Rabi (Winter)", SeasonHi = "रबी (सर्दियों का मौसम)",
                SoilEn = "Well-drained loamy soil, pH 6.0 - 7.5",
                SoilHi = "अच्छी जल निकासी वाली दोमट मिट्टी, pH 6.0 - 7.5",
                WaterEn = "Moderate (4-6 irrigations at critical stages)",
                WaterHi = "मध्यम (प्रमुख चरणों में 4-6 सिंचाइयां)",
                SowingEn = "November 1 - November 25 (Timely sown)",
                SowingHi = "1 नवंबर से 25 नवंबर (समय पर बुवाई)",
                SpacingEn = "Row to row: 20-22.5 cm; Depth: 4-5 cm",
                SpacingHi = "पंक्ति से पंक्ति: 20-22.5 सेमी; गहराई: 4-5 सेमी",
                TipsEn = new[] {
                    "First irrigation is critical at CRI stage (20-25 days after sowing).",
                    "Base NPK fertilization on a soil test (commonly around 120:60:40 kg/ha).",
                    "Complete weed control before 35 days after sowing."
                },
                TipsHi = new[] {
                    "पहली सिंचाई ताज जड़ निकलने (CRI) के समय (20-25 दिन बाद) बहुत जरूरी है।",
                    "मिट्टी परीक्षण के आधार पर संतुलित NPK दें (सामान्यतः 120:60:40 किग्रा/हेक्टेयर)।",
                    "35 दिनों से पहले खरपतवार नियंत्रण पूरा करें।"
                },
                DiseasesEn = new[] { "Yellow Rust (Puccinia striiformis)", "Karnal Bunt", "Loose Smut" },
                DiseasesHi = new[] { "पीला रतुआ (Yellow Rust)", "करनाल बंट", "कंडुआ रोग" }
            },
            new CropGuide
            {
                Id = "rice",
                NameEn = "Paddy / Rice (Dhan)", NameHi = "धान / चावल (Paddy)",
                SeasonEn = "Kharif (Monsoon)", SeasonHi = "खरीफ (मानसून मौसम)",
                SoilEn = "Clayey or heavy loamy soil with good water retention",
                SoilHi = "चिकनी या भारी दोमट मिट्टी जो जल रोक सके",
                WaterEn = "High (2-5 cm standing moisture during tillering)",
                WaterHi = "अधिक (कल्ले फूटने के समय 2-5 सेमी नमी/पानी)",
                SowingEn = "Nursery: May-June; Transplanting: June-July",
                SowingHi = "नर्सरी: मई-जून; रोपाई: जून-जुलाई",
                SpacingEn = "20 cm x 15 cm spacing, 2-3 seedlings per hill",
                SpacingHi = "20 सेमी x 15 सेमी की दूरी, प्रति स्थान 2-3 पौधे",
                TipsEn = new[] {
                    "Adopt Alternate Wetting and Drying (AWD) to save up to 30% water.",
                    "Green manuring with Dhaincha improves soil organic nitrogen.",
                    "Avoid excessive urea to lower risk of leaf blast and bacterial blight."
                },
                TipsHi = new[] {
                    "वैकल्पिक गीला और सूखा (AWD) तकनीक से 30% तक पानी बचाएं।",
                    "ढैंचा की हरी खाद से मिट्टी में जैविक नाइट्रोजन बढ़ता है।",
                    "ब्लास्ट रोग से बचाव हेतु जरूरत से ज्यादा यूरिया न डालें।"
                },
                DiseasesEn = new[] { "Paddy Blast", "Bacterial Leaf Blight", "Brown Planthopper" },
                DiseasesHi = new[] { "धान का झुलसा (Blast)", "जीवाणु पत्ती अंगमारी", "भूरा फुदका" }
            },
            new CropGuide
            {
                Id = "mustard",
                NameEn = "Mustard (Sarson)", NameHi = "सरसों (Mustard)",
                SeasonEn = "Rabi (Winter)", SeasonHi = "रबी (सर्दियों का मौसम)",
                SoilEn = "Light to medium loam with good drainage",
                SoilHi = "हल्की से मध्यम दोमट, अच्छी जल निकासी वाली",
                WaterEn = "Low to Medium (2-3 irrigations: flowering & pod stage)",
                WaterHi = "कम से मध्यम (फूल व फली बनते समय 2-3 सिंचाई)",
                SowingEn = "October 1 - October 20",
                SowingHi = "1 अक्टूबर से 20 अक्टूबर",
                SpacingEn = "Row to row: 30-45 cm; Plant to plant: 10-15 cm",
                SpacingHi = "पंक्ति से पंक्ति: 30-45 सेमी; पौधे से पौधा: 10-15 सेमी",
                TipsEn = new[] {
                    "Thinning at 15-20 days builds stronger branching.",
                    "Check sulfur needs via soil test to support oil content.",
                    "Monitor for aphids (Mahu) during cloudy January weather."
                },
                TipsHi = new[] {
                    "बुवाई के 15-20 दिन बाद छंटाई (Thinning) मजबूत शाखाओं के लिए जरूरी है।",
                    "तेल की मात्रा के लिए मिट्टी जांच अनुसार सल्फर की पूर्ति करें।",
                    "जनवरी में बादलों वाले मौसम में माहू (Aphids) कीट से सतर्क रहें।"
                },
                DiseasesEn = new[] { "White Rust", "Alternaria Blight", "Mustard Aphid" },
                DiseasesHi = new[] { "सफेद रतुआ (White Rust)", "अल्टरनेरिया ब्लाइट", "माहू (चेपा)" }
            },
            new CropGuide
            {
                Id = "cotton",
                NameEn = "Cotton (Kapas)", NameHi = "कपास (Cotton)",
                SeasonEn = "Kharif", SeasonHi = "खरीफ",
                SoilEn = "Deep black soil (Regur) or alluvial loam, pH 7.0-8.5",
                SoilHi = "गहरी काली मिट्टी (रेगुर) या दोमट मिट्टी, pH 7.0-8.5",
                WaterEn = "Medium (drip irrigation strongly recommended)",
                WaterHi = "मध्यम (ड्रिप सिंचाई सर्वोत्तम)",
                SowingEn = "April 15 - May 15 (North), June-July (Central/South)",
                SowingHi = "15 अप्रैल से 15 मई (उत्तर), जून-जुलाई (मध्य/दक्षिण)",
                SpacingEn = "67.5 x 60 cm for hybrid cotton",
                SpacingHi = "संकर कपास के लिए 67.5 x 60 सेमी",
                TipsEn = new[] {
                    "Install pheromone traps (5 traps/acre) to monitor Pink Bollworm.",
                    "Avoid waterlogging during flowering and boll development.",
                    "Rotate crops and follow label-approved IPM practices."
                },
                TipsHi = new[] {
                    "गुलाबी सुंडी की निगरानी के लिए फेरोमोन ट्रैप (5 प्रति एकड़) लगाएं।",
                    "फूल और गूलर बनते समय खेत में पानी जमा न होने दें।",
                    "फसल चक्र अपनाएं और एकीकृत कीट प्रबंधन (IPM) करें।"
                },
                DiseasesEn = new[] { "Pink Bollworm", "Whitefly", "Cotton Leaf Curl Virus" },
                DiseasesHi = new[] { "गुलाबी सुंडी (Pink Bollworm)", "सफेद मक्खी", "पत्ता मरोड़ रोग" }
            },
            new CropGuide
            {
                Id = "pulses",
                NameEn = "Chickpea / Gram (Chana)", NameHi = "चना / दालें (Chickpea)",
                SeasonEn = "Rabi", SeasonHi = "रबी",
                SoilEn = "Sandy loam to clay loam, avoids saline soils",
                SoilHi = "बलुई दोमट से चिकनी दोमट",
                WaterEn = "Low (1-2 protective irrigations)",
                WaterHi = "कम (1-2 सुरक्षात्मक सिंचाई)",
                SowingEn = "October 15 - November 10",
                SowingHi = "15 अक्टूबर से 10 नवंबर",
                SpacingEn = "30 cm x 10 cm; Depth: 8-10 cm to reduce wilt risk",
                SpacingHi = "30 x 10 सेमी; उकठा रोग से बचाव हेतु 8-10 सेमी गहरी बुवाई",
                TipsEn = new[] {
                    "Consider Rhizobium & Trichoderma seed treatment per local guidance.",
                    "Avoid irrigating during peak flowering to prevent flower drop.",
                    "Nipping apex buds at 30-40 days encourages pod-bearing branches."
                },
                TipsHi = new[] {
                    "स्थानीय सलाह अनुसार राइजोबियम और ट्राइकोडर्मा से बीज उपचार करें।",
                    "पूर्ण फूल आने पर सिंचाई से बचें ताकि फूल न झड़ें।",
                    "30-40 दिन बाद ऊपरी कलियां तोड़ने (Nipping) से फलियां बढ़ती हैं।"
                },
                DiseasesEn = new[] { "Fusarium Wilt", "Pod Borer (Helicoverpa)", "Ascochyta Blight" },
                DiseasesHi = new[] { "उकठा रोग (Wilt)", "फली छेदक (Pod Borer)", "झुलसा" }
            }
        };

        public static readonly List<PestItem> Pests = new List<PestItem>
        {
            new PestItem {
                Id = "yellow_rust", CropEn = "Wheat", CropHi = "गेहूं",
                NameEn = "Yellow Rust (Pila Ratua)", NameHi = "पीला रतुआ",
                SymptomsEn = "Yellow powdery pustules arranged in linear stripes on leaves that rub off on fingers.",
                SymptomsHi = "पत्तियों पर पीले रंग की धारियां और पाउडर जैसी फफूंद जो उंगलियों पर लग जाती है।",
                RemedyEn = "Preventive monitoring, resistant varieties, and consult local KVK before chemical treatment.",
                RemedyHi = "प्रतिरोधी किस्में चुनें, नियमित निगरानी करें और उपचार से पहले स्थानीय KVK से सलाह लें।",
                PrecautionEn = "Inspect shaded northern edges on cool humid mornings in Dec-Jan.",
                PrecautionHi = "दिसंबर-जनवरी में सुबह के समय खेत के ठंडे/छायादार कोनों की जांच करें।"
            },
            new PestItem {
                Id = "pink_bollworm", CropEn = "Cotton", CropHi = "कपास",
                NameEn = "Pink Bollworm (Gulabi Sundi)", NameHi = "गुलाबी सुंडी",
                SymptomsEn = "Rosetted flowers, bore holes in bolls plugged with excreta, stained lint.",
                SymptomsHi = "फूलों का गुलाब जैसा बंद होना, गूलर में छेद और खराब रूई।",
                RemedyEn = "Install 5-8 pheromone traps/acre and use Neem-based IPM support per label.",
                RemedyHi = "प्रति एकड़ 5-8 फेरोमोन ट्रैप लगाएं और लेबल अनुसार नीम आधारित IPM अपनाएं।",
                PrecautionEn = "Collect and destroy fallen rosette flowers; avoid extending season past 150 days.",
                PrecautionHi = "गिरे हुए प्रभावित फूल व गूलर नष्ट करें और फसल को 150 दिन से अधिक न खींचें।"
            },
            new PestItem {
                Id = "paddy_blast", CropEn = "Paddy / Rice", CropHi = "धान",
                NameEn = "Blast Disease", NameHi = "धान का झुलसा रोग",
                SymptomsEn = "Spindle-shaped grey/white spots with brown borders on leaves; neck rot on panicles.",
                SymptomsHi = "पत्तियों पर आंख के आकार के धब्बे जिनका केंद्र धूसर व किनारे भूरे होते हैं; गर्दन सड़न।",
                RemedyEn = "Use healthy treated seed and avoid excess nitrogen; seek local extension advice.",
                RemedyHi = "स्वस्थ उपचारित बीज उपयोग करें, अतिरिक्त नाइट्रोजन से बचें और कृषि विशेषज्ञ से सलाह लें।",
                PrecautionEn = "Maintain proper drainage when humidity stays high.",
                PrecautionHi = "अधिक नमी के समय खेत में जल निकासी सही रखें।"
            },
            new PestItem {
                Id = "mustard_aphid", CropEn = "Mustard", CropHi = "सरसों",
                NameEn = "Mustard Aphid (Mahu / Chepa)", NameHi = "माहू / चेपा कीट",
                SymptomsEn = "Tiny greenish-yellow insects clustering on shoots and pods, causing curling.",
                SymptomsHi = "फूलों और फलियों पर छोटे हरे-पीले कीड़ों का झुंड जिससे पौधे मुड़ते व कमजोर होते हैं।",
                RemedyEn = "Protect natural enemies like ladybird beetles; use only label-approved sprays if threshold exceeded.",
                RemedyHi = "लेडीबर्ड बीटल जैसे मित्र कीट बचाएं और जरूरत पर केवल लेबल-स्वीकृत छिड़काव करें।",
                PrecautionEn = "Timely sowing before October 20 helps avoid peak infestation.",
                PrecautionHi = "20 अक्टूबर से पहले बुवाई करने से प्रकोप से बचाव में मदद मिलती है।"
            },
            new PestItem {
                Id = "gram_pod_borer", CropEn = "Chickpea / Pulses", CropHi = "चना / दालें",
                NameEn = "Pod Borer (Helicoverpa)", NameHi = "फली छेदक सुंडी",
                SymptomsEn = "Greenish caterpillars eating foliage and boring round holes into pods.",
                SymptomsHi = "हरी सुंडी जो पत्तियां खाती है और फलियों में गोल छेद करती है।",
                RemedyEn = "Set up T-shaped bird perches (20/acre) and consult KVK for IPM biological options.",
                RemedyHi = "खेत में 'T' आकार की खूंटियां (20/एकड़) लगाएं और जैविक IPM विकल्पों के लिए KVK से पूछें।",
                PrecautionEn = "Intercrop with coriander or mustard to encourage beneficial insects.",
                PrecautionHi = "धनिया या सरसों के साथ अंतर-फसली खेती से मित्र कीट आकर्षित होते हैं।"
            }
        };

        public static readonly List<SchemeItem> Schemes = new List<SchemeItem>
        {
            new SchemeItem {
                Id = "pm_kisan",
                TitleEn = "PM-KISAN (Pradhan Mantri Kisan Samman Nidhi)",
                TitleHi = "प्रधानमंत्री किसान सम्मान निधि (PM-KISAN)",
                MinistryEn = "Ministry of Agriculture & Farmers Welfare",
                MinistryHi = "कृषि एवं किसान कल्याण मंत्रालय",
                BenefitEn = "Direct income support of ₹6,000/year paid in 3 equal installments of ₹2,000 via DBT.",
                BenefitHi = "DBT द्वारा 3 समान किस्तों (₹2,000 प्रत्येक) में प्रति वर्ष ₹6,000 की आय सहायता।",
                EligibilityEn = new[] { "Landholding farmer families with cultivable land", "Aadhaar linking and eKYC mandatory" },
                EligibilityHi = new[] { "कृषि योग्य भूमि वाले पात्र किसान परिवार", "आधार लिंक और eKYC अनिवार्य" },
                DocsEn = new[] { "Aadhaar Card", "Land Records (Khasra/Khatauni)", "Bank Passbook (IFSC)", "Mobile Number" },
                DocsHi = new[] { "आधार कार्ड", "भूमि अभिलेख (खसरा/खतौनी)", "बैंक पासबुक (IFSC)", "मोबाइल नंबर" },
                ApplyEn = "Visit pmkisan.gov.in -> New Farmer Registration -> Verify Aadhaar & land details.",
                ApplyHi = "pmkisan.gov.in पर जाएं -> New Farmer Registration -> आधार व भूमि विवरण सत्यापित करें।",
                PortalUrl = "https://pmkisan.gov.in/"
            },
            new SchemeItem {
                Id = "pmfby",
                TitleEn = "PMFBY (Pradhan Mantri Fasal Bima Yojana)",
                TitleHi = "प्रधानमंत्री फसल बीमा योजना (PMFBY)",
                MinistryEn = "Ministry of Agriculture & Farmers Welfare",
                MinistryHi = "कृषि एवं किसान कल्याण मंत्रालय",
                BenefitEn = "Crop insurance against natural calamities & pests (typical premium: 2% Kharif, 1.5% Rabi, 5% commercial).",
                BenefitHi = "प्राकृतिक आपदाओं व कीटों से फसल नुकसान पर बीमा सुरक्षा (खरीफ 2%, रबी 1.5%, व्यावसायिक 5%)।",
                EligibilityEn = new[] { "Farmers (including tenant/sharecroppers) growing notified crops in notified areas" },
                EligibilityHi = new[] { "अधिसूचित क्षेत्रों में अधिसूचित फसल उगाने वाले सभी पात्र किसान" },
                DocsEn = new[] { "Land Record / RoR", "Sowing Declaration", "Bank Details", "Aadhaar" },
                DocsHi = new[] { "भू-अभिलेख", "बुवाई घोषणा", "बैंक खाता विवरण", "आधार" },
                ApplyEn = "Apply via bank, CSC center, or pmfby.gov.in before the seasonal cut-off date.",
                ApplyHi = "अंतिम तिथि से पहले बैंक, CSC केंद्र या pmfby.gov.in पर आवेदन करें।",
                PortalUrl = "https://pmfby.gov.in/"
            },
            new SchemeItem {
                Id = "pmkusum",
                TitleEn = "PM-KUSUM (Solar Water Pumps)",
                TitleHi = "पीएम कुसुम (सौर जल पंप)",
                MinistryEn = "Ministry of New and Renewable Energy",
                MinistryHi = "नवीन और नवीकरणीय ऊर्जा मंत्रालय",
                BenefitEn = "Subsidized standalone solar water pumps and grid-connected solar farm support.",
                BenefitHi = "स्वतंत्र सौर जल पंप और ग्रिड से जुड़े सौर ऊर्जा संयंत्रों पर सब्सिडी सहायता।",
                EligibilityEn = new[] { "Check state implementing agency notifications for current eligibility and quotas" },
                EligibilityHi = new[] { "वर्तमान पात्रता और कोटा के लिए राज्य एजेंसी की सूचना देखें" },
                DocsEn = new[] { "Aadhaar Card", "Land Documents", "Bank Details", "Passport Photo" },
                DocsHi = new[] { "आधार कार्ड", "जमीन दस्तावेज", "बैंक विवरण", "पासपोर्ट फोटो" },
                ApplyEn = "Apply through official state portals linked from pmkusum.mnre.gov.in.",
                ApplyHi = "pmkusum.mnre.gov.in से जुड़े आधिकारिक राज्य पोर्टल पर आवेदन करें।",
                PortalUrl = "https://pmkusum.mnre.gov.in/"
            },
            new SchemeItem {
                Id = "pmksy",
                TitleEn = "PMKSY - Per Drop More Crop",
                TitleHi = "पीएमकेएसवाई - प्रति बूंद अधिक फसल",
                MinistryEn = "Dept. of Agriculture & Farmers Welfare",
                MinistryHi = "कृषि एवं किसान कल्याण विभाग",
                BenefitEn = "Subsidy support (up to 55% small/marginal, 45% others) for drip & sprinkler irrigation.",
                BenefitHi = "ड्रिप और स्प्रिंकलर सिंचाई पर छोटे/सीमांत किसानों को 55% व अन्य को 45% तक सब्सिडी।",
                EligibilityEn = new[] { "Cultivable land with assured water source", "Follow state portal 7-year repeat rules" },
                EligibilityHi = new[] { "निश्चित जल स्रोत वाली कृषि भूमि", "राज्य पोर्टल की शर्तें लागू" },
                DocsEn = new[] { "Land Extract", "Water Source Proof", "Bank Passbook", "Aadhaar" },
                DocsHi = new[] { "खतौनी/फर्द", "जल स्रोत प्रमाण", "बैंक पासबुक", "आधार" },
                ApplyEn = "Apply on your state agriculture/horticulture portal or District Agriculture Office.",
                ApplyHi = "राज्य कृषि/उद्यान पोर्टल या जिला कृषि कार्यालय में आवेदन करें।",
                PortalUrl = "https://pmksy.gov.in/"
            },
            new SchemeItem {
                Id = "soil_health_card",
                TitleEn = "Soil Health Card Scheme",
                TitleHi = "मृदा स्वास्थ्य कार्ड योजना",
                MinistryEn = "Ministry of Agriculture & Farmers Welfare",
                MinistryHi = "कृषि एवं किसान कल्याण मंत्रालय",
                BenefitEn = "Scientific testing of 12 soil parameters with nutrient recommendations for your crop.",
                BenefitHi = "12 प्रमुख मिट्टी मापदंडों की जांच और फसल अनुसार संतुलित खाद की सलाह।",
                EligibilityEn = new[] { "Every farmer in India can request testing through local centres" },
                EligibilityHi = new[] { "देश का प्रत्येक किसान स्थानीय केंद्र के माध्यम से जांच करा सकता है" },
                DocsEn = new[] { "Soil Sample", "Survey / Khasra Number", "Farmer ID / Aadhaar" },
                DocsHi = new[] { "मिट्टी नमूना", "खसरा नंबर", "किसान पहचान / आधार" },
                ApplyEn = "Contact your local Krishi Vigyan Kendra (KVK) or Village Agriculture Assistant.",
                ApplyHi = "स्थानीय कृषि विज्ञान केंद्र (KVK) या ग्राम कृषि सहायक से संपर्क करें।",
                PortalUrl = "https://soilhealth.dac.gov.in/"
            }
        };

        public static readonly List<TeamMember> Team = new List<TeamMember>
        {
            new TeamMember { Name = "Dr. Pushpendra Tyagi", RoleEn = "Project Coordinator", RoleHi = "परियोजना समन्वयक", Phone = "+919560070254", ResourceName = "drPushpendra Tyagi.jpeg", FocusY = 0.20f },
            new TeamMember { Name = "Kaushal Dubey", RoleEn = "Team Lead", RoleHi = "टीम लीड", Phone = "+918081392456", ResourceName = "Kaushal Dubey.jpeg", FocusY = 0.22f },
            new TeamMember { Name = "Dilshaj Ashrafi", RoleEn = "Full-Stack AI Engineer", RoleHi = "फुल-स्टैक एआई इंजीनियर", Phone = "+918292992959", ResourceName = "Dilshaj Ashrafi.jpeg", FocusY = 0.48f },
            new TeamMember { Name = "Abhishek Kumar Singh", RoleEn = "Presentation & Documentation Writer", RoleHi = "प्रस्तुति और दस्तावेज़ लेखक", Phone = "+917905110769", ResourceName = "Abhishek Kumar Singh.jpeg", FocusY = 0.28f },
            new TeamMember { Name = "Gaurav Raj", RoleEn = "Agricultural Researcher", RoleHi = "कृषि शोधकर्ता", Phone = "+919341055203", ResourceName = "Gaurrav Raj.jpeg", FocusY = 0.28f }
        };
    }
}
