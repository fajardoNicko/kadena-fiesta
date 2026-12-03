namespace KadenaFiesta.Data;

public static class FestivalData
{
    public const int Version = 2;

    public static readonly FestivalResearch[] All =
    {
        new FestivalResearch(
            Name: "Sinulog",
            Overview: "Sinulog is a yearly festival in Cebu City held in honor of the Santo Niño (the Child Jesus). It combines a religious devotion with a large street parade of dancing contingents.",
            History: new[] { "Sinulog is the name of a Cebuano prayer dance. The word comes from sulog, meaning water current, which describes its forward and backward steps.", "Accounts say similar dances were performed before the arrival of Christianity, and later the dance was performed before the Santo Niño image.", "Tradition says Magellan gave the Santo Niño image to Hara Humamay as a baptismal gift in 1521. Wikipedia instead says the image was left by Magellan's expedition and found again by Legazpi's expedition in 1565.", "The modern street festival began in 1980. The first parade was held on January 20, 1980, organized by Dávid Odilao, to promote Cebu and tourism." },
            Highlights: new[] { "A fluvial (boat) procession carrying the Santo Niño, which retraces Magellan's 1521 arrival.", "The Grand Parade of costumed contingents performing choreographed dances about the Santo Niño story.", "The battle cry \"Pit Señor!\", a contraction of \"Sangpit sa Senyor\" (Call upon the Lord).", "Novena Masses, street dancing and street parties around the main day.", "Cebuano food such as lechon and dried mangoes." },
            Why: "The festival honors the Santo Niño and recalls the Christianization of Cebu, starting with the baptisms of 1521. It is also a major tourism event for Cebu City.",
            Practical: new[] { "Held on the third Sunday of January in Cebu City.", "The Grand Parade moved to the South Road Properties in 2023 after many years at the Cebu City Sports Center.", "Festival activities run for several days, with Masses and processions at the Basilica del Santo Niño." },
            DidYouKnow: new[] { "The festival was cancelled in 2021 (COVID-19) and 2022 (Typhoon Rai), according to Wikipedia.", "Wikipedia, citing a SunStar report, says the 2026 festival drew over 5.2 million attendees (figure not independently checked)." },
            Sources: new[]
            {
                new ResearchSource("Sinulog", "Wikipedia", "https://en.wikipedia.org/wiki/Sinulog"),
                new ResearchSource("Understanding the significance of Sinulog", "Manila Bulletin", "https://mb.com.ph/2024/1/21/understanding-the-significance-of-sinulog"),
                new ResearchSource("Sinulog: The prayer dance, the public festival", "Philstar", "https://www.philstar.com/cebu-lifestyle/2009/01/18/432402/sinulog-prayer-dance-public-festival"),
            },
            Confidence: "high",
            StatusNote: "",
            SourceNote: "Sources differ on how the Santo Niño image reached Cebu (Philstar and Manila Bulletin versus Wikipedia).",
            Photos: new[]
            {
                new ResearchPhoto("sinulog-1.jpg", "Jumelito Capilot", "CC BY-SA 4.0", "https://creativecommons.org/licenses/by-sa/4.0", "https://commons.wikimedia.org/wiki/File:Sinulog_Festival_(2023)_contingents_in_street_dance_01.jpg", "A contingent in costume at the Sinulog street dance, Cebu City (2023)."),
                new ResearchPhoto("sinulog-2.jpg", "Victor D. Kintanar", "CC BY-SA 4.0", "https://creativecommons.org/licenses/by-sa/4.0", "https://commons.wikimedia.org/wiki/File:Sinulog_Festival_Dancers_5.jpg", "Dancers at the Sinulog Festival in Cebu City."),
            }),
        new FestivalResearch(
            Name: "Ati-Atihan",
            Overview: "Ati-Atihan is a January festival in Kalibo, Aklan, held in honor of the Santo Niño (the Child Jesus). Participants dress in costumes, dance in the streets to drumbeats, and shout \"Hala Bira!\". It is often called the Mother of all Philippine Festivals.",
            History: new[] { "The festival is traditionally linked to the legend of ten Bornean datus who bought land on Panay from the Ati people, usually dated to about 1212. Modern historians question this epic, and one source reports the NCCA called the legend a myth.", "The Santo Niño feast in Kalibo dates to at least the 17th century, during the Spanish colonial fiesta system.", "A Business Mirror account says a Kalibo priest and local businessmen signed a document on June 11, 1871 to establish the annual Santo Niño Ati-atihan festival.", "The name means to imitate the Ati, and the festival has been called Ati-Atihan since the 1970s." },
            Highlights: new[] { "Sadsad, the street dancing led by drumbeats.", "Participants in black soot or paint, colorful costumes and tribal outfits.", "Opening Mass and procession, then a rosary procession and community Mass.", "Competition among tribal groups on the last day, with the Higante (giant puppet) contest.", "A final procession of Santo Niño images." },
            Why: "It honors the Santo Niño and is also tied to the memory of the Ati, the first people of Panay, in a celebration of thanksgiving and devotion.",
            Practical: new[] { "Held in January in Kalibo, Aklan, on Panay Island; Wikipedia gives the third Sunday of January.", "Festivities last several days and end with the tribal competition and a final procession.", "Similar festivals are held in other Aklan towns such as Ibajay." },
            DidYouKnow: new[] { "Wikipedia notes that the use of black soot is debated, and says there is no evidence that the Ati endorse it as a form of honor.", "It is described as the oldest Philippine festival of its kind and as the inspiration for Dinagyang and Sinulog." },
            Sources: new[]
            {
                new ResearchSource("Ati-Atihan", "Wikipedia", "https://en.wikipedia.org/wiki/Ati-Atihan"),
                new ResearchSource("Hala Bira! and the Santo Niño", "Philstar", "https://www.philstar.com/opinion/2010/01/16/540801/hala-bira-and-santo-nio/amp/"),
                new ResearchSource("Legend of the Ati-Atihan Fest in Aklan", "BusinessMirror", "https://businessmirror.com.ph/legend-of-the-ati-atihan-fest-in-aklan/"),
            },
            Confidence: "medium",
            StatusNote: "",
            SourceNote: "Origin accounts differ between sources. Wikipedia gives the third Sunday of January as the date.",
            Photos: new[]
            {
                new ResearchPhoto("ati-atihan-1.jpg", "Elisolidum", "CC BY-SA 4.0", "https://creativecommons.org/licenses/by-sa/4.0", "https://commons.wikimedia.org/wiki/File:Dancers_Kalibo_Ati-Atihan_Festival,_Philippines.jpg", "Dancers at the Kalibo Ati-Atihan Festival."),
                new ResearchPhoto("ati-atihan-2.jpg", "Elisolidum", "CC BY-SA 4.0", "https://creativecommons.org/licenses/by-sa/4.0", "https://commons.wikimedia.org/wiki/File:Festival-Goers_at_the_Kalibo_Ati-Atihan_Festival,_Philippines.jpg", "Festival-goers in costume at the Kalibo Ati-Atihan Festival."),
            }),
        new FestivalResearch(
            Name: "Dinagyang",
            Overview: "Dinagyang is a festival in Iloilo City held in honor of the Santo Niño. Its main event is a competition among tribes in Ati warrior costumes, performing choreographed dance and drum routines.",
            History: new[] { "The festival began after Fr. Ambrosio Galindez of San Jose Parish introduced devotion to the Santo Niño in November 1967, after seeing the Ati-Atihan in Aklan.", "A replica of the Santo Niño de Cebu was brought to Iloilo in 1968. The festival was first called the Iloilo Ati-Atihan.", "The name Dinagyang was coined in 1977 to distinguish it from the Aklan festival. It comes from Hiligaynon dagyang, meaning merrymaking.", "The performances are based on the legendary Barter of Panay, in which Bornean datus bargained with the Ati for the lowlands. One source notes this story has historical inaccuracies." },
            Highlights: new[] { "The Ati Tribes competition, the main highlight, with drummers and dancers in warrior costumes.", "The Kasadyahan Festival, a showcase of Western Visayas festivals added in the 1980s.", "Fluvial and street processions of the Santo Niño.", "Sadsad merrymaking during the highlight weekend.", "Fireworks, concerts, food festivals and a lighted float parade." },
            Why: "It honors the Santo Niño and commemorates the Ati and the legend of the Barter of Panay.",
            Practical: new[] { "Held on the fourth Sunday of January in Iloilo City.", "The Ati Tribes competition and the Kasadyahan are the main contests of the weekend.", "Festival activities run through the week before the main Sunday." },
            DidYouKnow: new[] { "Wikipedia lists awards including Best Festival in the Visayas at the 2024 Philippine LEAF Awards and wins at the Aliwan Fiesta.", "Dinagyang began as a copy of Kalibo's festival and was renamed after nearly a decade." },
            Sources: new[]
            {
                new ResearchSource("Dinagyang", "Wikipedia", "https://en.wikipedia.org/wiki/Dinagyang"),
                new ResearchSource("Folk stories and merrymaking in Iloilo's Dinagyang", "Manila Bulletin", "https://mb.com.ph/2019/01/13/folk-stories-and-merrymaking-in-iloilos-dinagyang"),
            },
            Confidence: "medium",
            StatusNote: "",
            SourceNote: "Sources give 1967 or 1968 as the first year (Wikipedia, Manila Bulletin).",
            Photos: new[]
            {
                new ResearchPhoto("dinagyang-1.jpg", "Bernardo 'Berniemack' Arellano III", "CC BY 3.0", "https://creativecommons.org/licenses/by/3.0", "https://commons.wikimedia.org/wiki/File:Dinagyang_Festival_Warrior.jpg", "An Ati dancer-warrior performing at the Dinagyang Festival in Iloilo City."),
                new ResearchPhoto("dinagyang-2.jpg", "Gelo Yap", "CC BY-SA 4.0", "https://creativecommons.org/licenses/by-sa/4.0", "https://commons.wikimedia.org/wiki/File:Dinagyang_2k26_-_13.jpg", "Performers at the Dinagyang Festival in Iloilo City (2026)."),
            }),
        new FestivalResearch(
            Name: "Feast of the Black Nazarene",
            Overview: "The Feast of the Black Nazarene, now officially the Feast of Jesús Nazareno, is held every January 9 in Quiapo, Manila. Its center is the Traslación, a procession of a dark wooden image of Christ carrying the cross, joined by millions of devotees.",
            History: new[] { "The Augustinian Recollects arrived in the Philippines in 1606, but Wikipedia says the Nazareno was not among their images and the date of its arrival is unknown.", "Pope Innocent X authorized the Confraternity of the Nazareno on April 20, 1650, so the image was likely in the Philippines by the mid-17th century.", "The image was first enshrined at the Recollect church in Bagumbayan. It is popularly believed to have been moved to Quiapo in 1787, but no surviving record verifies this.", "The January 9 feast commemorates this transfer, called the traslación." },
            Highlights: new[] { "The Traslación procession from the Quirino Grandstand to Quiapo Church.", "Pahalik (now also called Pagpupugay), where devotees queue to touch the image.", "Devotees touch the image with handkerchiefs or towels, since kissing it is prohibited for health reasons.", "The Dungaw rite at Plaza del Carmen, revived in 2014.", "Many devotees walk barefoot." },
            Why: "Devotees celebrate the feast as an act of faith and thanksgiving to Jesús Nazareno, and many join to fulfill a vow.",
            Practical: new[] { "Held every January 9 in Quiapo, Manila.", "The procession starts at the Quirino Grandstand and ends at Quiapo Church.", "The City of Manila has declared January 9 a holiday in recent years, and schools near the route usually close." },
            DidYouKnow: new[] { "The 2026 Traslación lasted about 30 hours and 50 minutes, the longest on record, according to Wikipedia.", "Wikipedia lists 9,640,290 participants in 2026 and 8,124,050 in 2025; the 2014 figure of 10 million in media was not matched by official estimates." },
            Sources: new[]
            {
                new ResearchSource("Feast of the Black Nazarene", "Wikipedia", "https://en.wikipedia.org/wiki/Feast_of_the_Black_Nazarene"),
            },
            Confidence: "medium",
            StatusNote: "",
            SourceNote: "Wikipedia notes that the 1787 date is unverified and that crowd figures vary between sources.",
            Photos: new[]
            {
                new ResearchPhoto("feast-of-the-black-nazarene-1.jpg", "Glendale Lapastora's Pictures (Official) from Pasay City, Philippines", "CC BY-SA 2.0", "https://creativecommons.org/licenses/by-sa/2.0", "https://commons.wikimedia.org/wiki/File:054_Black_Nazarene_Main_Traslacion_2019_1_(49389261676).jpg", "Devotees during the Traslacion of the Black Nazarene in Manila (2019)."),
                new ResearchPhoto("feast-of-the-black-nazarene-2.jpg", "Glendale Lapastora's Pictures (Official) from Pasay City, Philippines", "CC BY-SA 2.0", "https://creativecommons.org/licenses/by-sa/2.0", "https://commons.wikimedia.org/wiki/File:057_Black_Nazarene_Main_Traslacion_2019_1_(49389462427).jpg", "The Traslacion procession of the Black Nazarene in Manila (2019)."),
            }),
        new FestivalResearch(
            Name: "Moriones",
            Overview: "The Moriones Festival is a Holy Week tradition on Marinduque island. Men and women wear masks and costumes of Roman soldiers and re-enact the story of Longinus, the centurion said to have pierced the side of Christ.",
            History: new[] { "The festival re-enacts the legend of Longinus, a Roman centurion blind in one eye whose sight returned when blood from Christ's side touched it, leading to his conversion.", "Wikipedia traces the tradition to Mogpog, where parish priest Dionisio Santiago first organized it, giving the year as 1887.", "The masks are named after the morion, a 16th and 17th century helmet. Locals call the tradition Moryonan, and the term Moriones was popularized by media in the 1960s." },
            Highlights: new[] { "Masked Moriones roaming the towns each day searching for Longinus.", "The pugutan, the capture and beheading of Longinus, on Easter Sunday.", "The pabasa, a sung recitation of Christ's passion in verse.", "A Via Crucis reenactment and a Good Friday procession of religious images.", "Hand-carved wooden masks and costumes, some worn as a vow." },
            Why: "It is a Lenten devotion and a form of panata (vow) for many participants, who wear the heavy masks as penance.",
            Practical: new[] { "Held during Holy Week, from Holy Monday to Easter Sunday, with dates changing each year.", "Celebrated in the towns of Boac, Gasan, Santa Cruz, Buenavista and Mogpog.", "The pugutan takes place on Easter Sunday." },
            DidYouKnow: new[] { "The masks have only two small eyeholes, and wearing them in the heat is considered a form of penance." },
            Sources: new[]
            {
                new ResearchSource("Moriones Festival", "Wikipedia", "https://en.wikipedia.org/wiki/Moriones_Festival"),
                new ResearchSource("Story of faith: Marinduque's Moriones Festival takes place this Holy Week", "Philstar", "https://www.philstar.com/lifestyle/travel-and-tourism/2023/04/06/2257107/story-faith-marinduques-moriones-festival-takes-place-holy-week"),
            },
            Confidence: "medium",
            StatusNote: "",
            SourceNote: "The origin year differs between sources; Wikipedia gives 1887.",
            Photos: new[]
            {
                new ResearchPhoto("moriones-1.jpg", "EMMAN A. FORONDA", "CC BY-SA 4.0", "https://creativecommons.org/licenses/by-sa/4.0", "https://commons.wikimedia.org/wiki/File:Moriones_Longinus.jpg", "A Morion participant in the Moriones Lenten Rites, Marinduque."),
                new ResearchPhoto("moriones-2.jpg", "EMMAN A. FORONDA", "CC BY-SA 4.0", "https://creativecommons.org/licenses/by-sa/4.0", "https://commons.wikimedia.org/wiki/File:The_Moriones_Walk.jpg", "Moriones walking in the Lenten rites, Marinduque."),
            }),
        new FestivalResearch(
            Name: "Obando Fertility Rites",
            Overview: "The Obando Fertility Rites are a three-day feast in Obando, Bulacan, honoring three patron saints. Couples and others dance in processions and pray for children, a spouse or good fortune.",
            History: new[] { "The feast honors San Pascual Baylon on May 17, Santa Clara on May 18 and Nuestra Señora de Salambáo on May 19.", "The origins are uncertain. The dance is likely a Christianized form of an older ritual called kasilonawan, in which babaylans (priestesses) danced for nature deities.", "Our Lady of Salambáo is traditionally said to have been found by fishermen in 1763.", "The dance was banned for some years after World War II because of its association with pagan rituals. It was revived in 1972 with the help of Fr. Rome Fernandez and the local culture commission." },
            Highlights: new[] { "Processions each day led by the saint of that day.", "A dance performed in the streets, with a prayer in each of five basic steps.", "The hymn to Santa Clara sung by dancing devotees.", "Boiled eggs with colored ribbons, each color standing for an intention.", "Devotees touching Santa Clara's dress and lighting candles." },
            Why: "Devotees ask the saints for children, a spouse or good fortune, and many come to fulfill a panata (vow) of thanksgiving.",
            Practical: new[] { "Held every May 17 to 19 in Obando, Bulacan.", "Each day starts with a morning Mass and a procession.", "The feast centers on the San Pascual Baylon Church." },
            DidYouKnow: new[] { "The dance steps were formalized in 1993, according to Catholics & Cultures.", "The rites are mentioned in Rizal's Noli Me Tángere, according to Wikipedia." },
            Sources: new[]
            {
                new ResearchSource("Obando Fertility Rites", "Wikipedia", "https://en.wikipedia.org/wiki/Obando_Fertility_Rites"),
                new ResearchSource("Obando Feast of the Three Saints and Fertility Dance", "Catholics & Cultures", "https://catholicsandcultures.org/node/859"),
            },
            Confidence: "high",
            StatusNote: "",
            SourceNote: "Sources differ on the pre-Hispanic roots of the rites, so treat them as a likely theory.",
            Photos: new[]
            {
                new ResearchPhoto("obando-fertility-rites-1.jpg", "", "", "", "", "Obando Fertility Rites in Obando, Bulacan."),
                new ResearchPhoto("obando-fertility-rites-2.jpg", "", "", "", "", "Another scene from the Obando Fertility Rites in Obando, Bulacan."),
            }),
        new FestivalResearch(
            Name: "Peñafrancia",
            Overview: "The Peñafrancia Festival is a September celebration in Naga City, Camarines Sur, honoring Our Lady of Peñafrancia (Ina, the patroness of Bicol) and the Divino Rostro (Divine Face). It features processions, a novena and a river procession on the Naga River.",
            History: new[] { "The devotion began in Salamanca, Spain, after a statue of Mary was reportedly found on the Peña de Francia mountain in 1434.", "Wikipedia says that in 1712 a Manila seminarian, Miguel Robles de Covarrubias, recovered from illness after praying to the image, then built a chapel and later brought the devotion to Nueva Cáceres (Naga).", "In 1864, Bishop Francisco Gainza began the Traslación, a procession carrying the image from the shrine to the cathedral and back by river.", "The image was canonically crowned on September 20, 1924, and was stolen in 1981 and returned in 1982." },
            Highlights: new[] { "The Traslación on the second Friday of September, with barefoot male voyadores carrying the images to the cathedral.", "A nine-day novena at the cathedral with daily processions.", "The Fluvial Procession on the Naga River returning the image to the basilica.", "Marian, school, scout and civic parades during the novena.", "The feast day Mass on the Sunday after the octave of Mary's Nativity." },
            Why: "Bicolanos honor Ina as their patroness and give thanks, with many joining as a panata (vow).",
            Practical: new[] { "Held in September in Naga City; the Traslación is on the second Friday and the fluvial procession on the Saturday that follows.", "The 2025 fluvial procession was on September 20, with about 1.8 million devotees reported by the city.", "The original image stays in the Minor Basilica; a replica is used in major processions." },
            DidYouKnow: new[] { "The archdiocese marked the centennial of the image's canonical coronation in 2024.", "The Naga City government reported about 1.8 million devotees at the 2025 fluvial procession." },
            Sources: new[]
            {
                new ResearchSource("Our Lady of Peñafrancia", "Wikipedia", "https://en.wikipedia.org/wiki/Our_Lady_of_Pe%C3%B1afrancia"),
                new ResearchSource("The Peñafrancia Festival: For the love of Ina", "GMA News", "https://www.gmanetwork.com/news/lifestyle/artandculture/273412/the-penafrancia-festival-for-the-love-of-ina/story"),
                new ResearchSource("Devotees gather for fluvial procession 2025", "Naga City Government", "https://www2.naga.gov.ph/devotees-gather-for-filuvial-2025/"),
            },
            Confidence: "medium",
            StatusNote: "",
            SourceNote: "Sources differ on the founding year (1710 or 1712).",
            Photos: new[]
            {
                new ResearchPhoto("penafrancia-festival-1.jpg", "", "", "", "", "Peñafrancia in Naga City."),
                new ResearchPhoto("penafrancia-festival-2.jpg", "", "", "", "", "Another scene from the Peñafrancia in Naga City."),
            }),
        new FestivalResearch(
            Name: "Kabkaban",
            Overview: "The Kabkaban Festival is held in Carcar City, Cebu, during the town fiesta of its patron, St. Catherine of Alexandria (Santa Catalina). Local school and barangay contingents perform street dances and presentations of Carcar culture.",
            History: new[] { "The festival is named after Carcar's old name, Kabkab, from a fern that grew on old acacia trees in Barangay Perrelos (Philstar). Wikipedia says the old name was Kabkad and refers to an oakleaf fern.", "Philstar (2013) says it was first conceived as a yearly agro-industrial fair showing Carcar's products, as the local government's contribution to the fiesta.", "Philstar (2013) also says Kabkaban is a ritual dance believed to drive away bad spirits.", "The 2006 festival opened with a Festival of Lights procession for St. Catherine, with about 216 dancers from nine schools." },
            Highlights: new[] { "Street dance presentations by school contingents.", "Scenes of Filipino traditions such as courtship, wedding, harvest, fiesta and Flores de Mayo.", "A Festival of Lights during the religious procession of St. Catherine.", "Art auction and exhibit supporting Carcar heritage conservation (2005 and 2006 editions).", "Thanksgiving and devotion to Santa Catalina." },
            Why: "The festival adds color to the fiesta of the city's patron saint and showcases Carcar's culture, products and heritage.",
            Practical: new[] { "Held around the St. Catherine fiesta in late November; Philstar describes opening on November 24, and Wikipedia says November 23 to 25.", "Appendix A gives November 25, the feast day.", "Contingents come mostly from public high schools." },
            DidYouKnow: new[] { "In 2013 the street dance had no prizes, as a show of solidarity with areas hit by an earthquake and Typhoon Yolanda." },
            Sources: new[]
            {
                new ResearchSource("Festival of Lights to open Kabkaban festivity in Carcar", "Philstar", "https://philstar.com/cebu-news/2006/11/24/370994/festival-lights-open-kabkaban-festivity-carcar"),
                new ResearchSource("No prizes at Kabkaban this year", "Philstar", "https://www.philstar.com/metro-cebu/2013/11/24/1260320/no-prizes-kabkaban-year"),
                new ResearchSource("Carcar", "Wikipedia", "https://en.wikipedia.org/wiki/Carcar"),
            },
            Confidence: "low",
            StatusNote: "Coverage is thin and no official LGU, NCCA or DOT page was available.",
            SourceNote: "Fiesta dates vary by source and year (November 23 to 25), and sources differ on the meaning of the name.",
            Photos: new[]
            {
                new ResearchPhoto("kabkaban-festival-1.jpg", "", "", "", "", "Kabkaban in Carcar City, Cebu."),
            }),
        new FestivalResearch(
            Name: "Hermosa Festival",
            Overview: "The Zamboanga Hermosa Festival, also called Fiesta Pilar, is a month-long celebration in Zamboanga City honoring Our Lady of the Pillar (Nuestra Señora del Pilar). Its main religious day is October 12.",
            History: new[] { "Wikipedia says the festival is rooted in the city's devotion to Nuestra Señora del Pilar, the patroness of Zamboanga City and of Zaragoza, Spain.", "The Spaniards built the Real Fuerza de San José in 1635 to defend against attacks. In 1734 the image of the Lady was brought to the fort.", "The fort was rebuilt in 1860, and its western side became a shrine to the Lady (now known as Fort Pilar).", "Wikipedia's infobox lists October 12, 1926 as the start of the festival, but the article relies mostly on primary sources." },
            Highlights: new[] { "A street dance competition among city schools.", "Wow Zamboanga, a showcase of each barangay.", "Regatta de Zamboanga, a race of vintas (colorful sailboats).", "Cosechas de Zamboanga, concerts, trade fairs, a fashion show and a Chavacano song festival.", "The Miss Zamboanga pageant." },
            Why: "It honors Our Lady of the Pillar, whose devotion is central to the city's identity. In 2026 SunStar also described it as highlighting unity between Muslim and Christian communities.",
            Practical: new[] { "Held through October, with the feast day on October 12.", "In 2026 the Parade of Lights opened it on September 26.", "On October 12, Mass is held at the Fort Pilar Shrine, with a procession from the cathedral." },
            DidYouKnow: new[] { "Wikipedia calls it one of the oldest festivals in the country.", "Zamboanga's Chavacano is a Spanish-based creole language, and the festival features Chavacano songs." },
            Sources: new[]
            {
                new ResearchSource("Hermosa Festival", "Wikipedia", "https://en.wikipedia.org/wiki/Hermosa_Festival"),
                new ResearchSource("Fiesta Hermosa 2026 highlights Zamboanga culture, tradition, devotion", "SunStar", "https://www.sunstar.com.ph/zamboanga/fiesta-hermosa-2026-highlights-zamboanga-culture-tradition-devotion"),
                new ResearchSource("Zamboanga City celebrates feast day of patron saint", "Manila Bulletin", "https://mb.com.ph/2024/10/12/zamboanga-city-celebrates-feast-day-of-patron-saint"),
            },
            Confidence: "medium",
            StatusNote: "",
            SourceNote: "The length of the festival varies by year (Wikipedia, SunStar 2026).",
            Photos: new[]
            {
                new ResearchPhoto("hermosa-festival-1.jpg", "Zamboanga Tourism", "CC0", "http://creativecommons.org/publicdomain/zero/1.0/deed.en", "https://commons.wikimedia.org/wiki/File:Street_dancers_performing_at_the_Zamboanga_Hermosa_Festival_in_Zamboanga_City,_Philippines.jpg", "Street dancers at the Zamboanga Hermosa Festival."),
            }),
        new FestivalResearch(
            Name: "Pahiyas",
            Overview: "Pahiyas is a harvest festival in Lucban, Quezon, held every May 15 in honor of San Isidro Labrador, the patron saint of farmers. Houses along the streets are decorated with fruits, vegetables and kiping, colorful rice wafers.",
            History: new[] { "Rice Today (IRRI) says the festival began as a pre-Christian thanksgiving ritual to a rice god called Ampo't Paray, and that Spanish missionaries later introduced Saint Isidore in the 16th century.", "The same article says farmers displayed crops outside their homes so the priest could bless them during the procession, and households began competing to make displays more creative.", "The word pahiyas is said to mean precious offering." },
            Highlights: new[] { "Houses decorated with kiping, fruits, vegetables, rice stalks and handicrafts.", "Kiping, leaf-shaped rice wafers dyed in bright colors, which can be eaten fried or grilled.", "A contest where judges pick the best-decorated house.", "A Mass at Lucban Church in the morning and a procession of San Isidro.", "Lucban longganisa (sausage) hung on house fronts." },
            Why: "Farmers thank San Isidro Labrador for the harvest and pray for a good year ahead.",
            Practical: new[] { "Held every May 15 in Lucban, Quezon.", "The celebration now runs about a week (Wikipedia) or three days (Rice Today).", "Streets with decorated houses are open to visitors." },
            DidYouKnow: new[] { "About 40,000 Lucban longganisa were made for the 2014 festival, according to Wikipedia.", "In 2004 the government launched the Panagyaman Rice Festival, inspired by Pahiyas, per Rice Today." },
            Sources: new[]
            {
                new ResearchSource("Lucban", "Wikipedia", "https://en.wikipedia.org/wiki/Lucban"),
                new ResearchSource("Kiping the faith", "Rice Today (IRRI)", "https://ricetoday.irri.org/kiping-the-faith/"),
            },
            Confidence: "medium",
            StatusNote: "",
            SourceNote: "Sources differ on the length of the festival (one week or three days).",
            Photos: new[]
            {
                new ResearchPhoto("pahiyas-1.jpg", "Magicsdcar", "CC BY 4.0", "https://creativecommons.org/licenses/by/4.0", "https://commons.wikimedia.org/wiki/File:Pahiyas_Festival_Lucban,_Quezon_May_15_2026_Parade_Higantes.jpg", "Higantes (giant puppets) in the Pahiyas parade, Lucban, May 15, 2026."),
                new ResearchPhoto("pahiyas-2.jpg", "Magicsdcar", "CC BY 4.0", "https://creativecommons.org/licenses/by/4.0", "https://commons.wikimedia.org/wiki/File:Pahiyas_Festival_Lucban,_Quezon_May_15_2026_Night.jpg", "Pahiyas Festival in Lucban at night, May 15, 2026."),
            }),
        new FestivalResearch(
            Name: "Carabao Festival",
            Overview: "The Carabao Festival of Pulilan, Bulacan, also called the Kneeling Carabao Festival, is a parade of decorated carabaos (water buffaloes) that kneel before the church of San Isidro Labrador. It is a thanksgiving for the harvest.",
            History: new[] { "The festival honors San Isidro Labrador, the patron saint of farmers and of Pulilan.", "The place was named San Isidro in 1794 and officially called Pulilan on January 20, 1796, according to Wikipedia.", "Opus Dei's article says farmers from different barrios parade their carabaos pulling decorated carts, which stop in front of the church to kneel.", "No source I opened gives a founding date for the carabao-kneeling custom." },
            Highlights: new[] { "A street parade of carabaos, street dancers, marching bands and floats.", "Carts displaying freshly harvested vegetables, fruits and rice products.", "Carabaos kneeling in front of San Isidro Labrador Church as the crowd calls \"Luhod!\" (kneel).", "Farmers thanking their carabaos for their work in the farming season." },
            Why: "Farmers give thanks to San Isidro for the harvest and honor the carabao, their working animal.",
            Practical: new[] { "Sources say it is held on May 14, the eve of San Isidro's feast on May 15.", "The parade runs through the town center and ends at San Isidro Labrador Parish Church.", "In 2026, more than 300 carabaos took part, per Manila Bulletin." },
            DidYouKnow: new[] { "Manila Bulletin reports some residents worry the festival may lose vibrancy as fewer farmers use carabaos." },
            Sources: new[]
            {
                new ResearchSource("Pulilan", "Wikipedia", "https://en.wikipedia.org/wiki/Pulilan"),
                new ResearchSource("The Carabao Festival of Pulilan, Bulacan", "Opus Dei Philippines", "https://opusdei.org/en-ph/article/the-farm-carabao-festival-of-pulilan-bulacan/"),
                new ResearchSource("300 kneeling carabaos parade in Pulilan festival", "Manila Bulletin", "https://mb.com.ph/2026/05/15/300-kneeling-carabaos-parade-in-pulilan-festival"),
            },
            Confidence: "medium",
            StatusNote: "",
            SourceNote: "The sources place the carabao parade on May 14, the eve of the May 15 feast.",
            Photos: new[]
            {
                new ResearchPhoto("carabao-festival-1.jpg", "P1898", "CC BY 4.0", "https://creativecommons.org/licenses/by/4.0", "https://commons.wikimedia.org/wiki/File:Kneeling_Carabao_Festival_Pulilan_May_14_2026_Poblacion_02.jpg", "Carabaos in the Kneeling Carabao Festival in the poblacion of Pulilan (May 14, 2026)."),
                new ResearchPhoto("carabao-festival-2.jpg", "P1898", "CC BY 4.0", "https://creativecommons.org/licenses/by/4.0", "https://commons.wikimedia.org/wiki/File:Kneeling_Carabao_Festival_Pulilan_May_14_2026_Poblacion_03.jpg", "Carabaos at the Kneeling Carabao Festival, Pulilan (May 14, 2026)."),
            }),
        new FestivalResearch(
            Name: "Tinagba",
            Overview: "Tinagba is a festival in Iriga City, Camarines Sur, held every February 11, the feast of Our Lady of Lourdes. It is a harvest thanksgiving that honors farmers, featuring a parade of carabao-drawn carts loaded with produce.",
            History: new[] { "The name comes from the root word tagba. It recalls a pre-Hispanic ritual called atang, offering the first part of the harvest to the god Gugurang.", "Spanish colonization merged the ritual with Catholic practice.", "The modern festival was launched in 1974 by lawyer and businessman Jose Calleja Reyes to promote Iriga, honor Our Lady of Lourdes and celebrate Bicolano customs.", "In the 1990s, street dancing and decorated floats were added. In 2010 Iriga hosted the Gayon Bicol Festival of Festivals." },
            Highlights: new[] { "A bullcart parade of fruits, vegetables and farm produce pulled by carabaos.", "Produce blessed at Mass at the Lourdes grotto in Calvario Hills and then given to charity.", "Street dancing competition.", "Tinagba Agri and Food Fair and Farmers' Day.", "Opening with a gong called the patong." },
            Why: "It gives thanks for the harvest, honors farmers and indigenous people, and marks the feast of Our Lady of Lourdes.",
            Practical: new[] { "Held every February 11 in Iriga City, Camarines Sur.", "Usually about a week long.", "The city often declares it a non-working holiday." },
            DidYouKnow: new[] { "The 2024 edition was the 50th annual Tinagba, according to Bicol Mail.", "Festivalscape says a non-working holiday proclamation (Proclamation No. 2055) was issued as early as 1981." },
            Sources: new[]
            {
                new ResearchSource("Tinagba Festival", "Festivalscape", "https://festivalscape.com/?p=2445"),
                new ResearchSource("Tinagba fest pays homage to farmers", "Bicol Mail", "https://www.bicolmail.net/single-post/tinagba-fest-pays-homage-to-farmers"),
            },
            Confidence: "medium",
            StatusNote: "",
            SourceNote: "",
            Photos: new[]
            {
                new ResearchPhoto("tinagba-1.jpg", "Ralff Nestor Nacor", "CC BY-SA 4.0", "https://creativecommons.org/licenses/by-sa/4.0", "https://commons.wikimedia.org/wiki/File:Tinagba_Festival_2025,_Iriga_City,_Cam_Sur,_May_2025.jpg", "Tinagba Festival, Iriga City."),
            }),
        new FestivalResearch(
            Name: "Bonga",
            Overview: "The Bonga Festival is held in Sibonga, Cebu, around the town fiesta of St. Philomena. It is a harvest and thanksgiving festival, and its main event is a street dancing competition among high school students.",
            History: new[] { "Bonga means fruit in Cebuano, and the festival celebrates the town's harvest and agricultural products.", "Festivalscape says the festival's date coincides with the feast of St. Philomena, one of Sibonga's patrons, with Our Lady of the Pillar as the church's titular saint.", "A Festivalscape note says the 2015 celebration was reportedly its eleventh, so it may have begun around 2005 (an estimate, not confirmed).", "The festival is part of the provincial Pasigarbo sa Sugbo." },
            Highlights: new[] { "A street dancing competition among secondary school students.", "A procession, novena and Mass for St. Philomena.", "A display of the town's farm produce.", "A thanksgiving for the graces and blessings of the patron saints." },
            Why: "The town gives thanks to St. Philomena and Our Lady of the Pillar for a bountiful harvest.",
            Practical: new[] { "Held every August 9 in Sibonga, Cebu, per Festivalscape; Philstar's 2018 report places that year's festival on August 9.", "Programs include religious services and the street dance contest." },
            DidYouKnow: new[] { "Philstar's 2018 report says the 2018 festival drew national and local politicians and was tied to the Department of Tourism's farm tourism campaign." },
            Sources: new[]
            {
                new ResearchSource("Bonga Festival", "Festivalscape", "https://www.festivalscape.com/?p=3795"),
                new ResearchSource("Politicians grace Sibonga town fiesta", "The Freeman (Philstar)", "https://www.philstar.com/the-freeman/cebu-news/2018/08/10/1841317/politicians-grace-sibonga-town-fiesta"),
            },
            Confidence: "low",
            StatusNote: "Coverage is thin and no official LGU or NCCA page was available.",
            SourceNote: "",
            Photos: new[]
            {
                new ResearchPhoto("bonga-festival-1.jpg", "", "", "", "", "Bonga in Sibonga, Cebu."),
                new ResearchPhoto("bonga-festival-2.jpg", "", "", "", "", "Another scene from the Bonga in Sibonga, Cebu."),
            }),
        new FestivalResearch(
            Name: "Ani-anihan",
            Overview: "The Ani-anihan Festival is held in Tabuelan, Cebu, on the feast of St. John the Baptist, the town's patron saint. Its name comes from ani, meaning harvest, and it features street dancing about planting and harvesting.",
            History: new[] { "The festival is held on June 24, the feast of St. John the Baptist, patron of the San Juan Bautista Parish Church in Tabuelan.", "Festivalscape says it is unclear when the festival was first launched, and estimates it began in 2003 based on a seventh edition in 2009.", "The parish was a visita (chapel) of Tuburan for a long time and became a parish in 1940.", "Tabuelan became a separate town on September 23, 1953 under Executive Order No. 621." },
            Highlights: new[] { "Mardi Gras-style street dancing.", "Dance movements that show planting and harvesting.", "Religious feast of St. John the Baptist.", "Part of the provincial Pasigarbo sa Sugbo." },
            Why: "The town gives thanks for the harvest on the feast of its patron saint, since Tabuelan is a largely agricultural town.",
            Practical: new[] { "Held every June 24 in Tabuelan, Cebu, according to Festivalscape and The Old Churches.", "Organized by the Municipal Government of Tabuelan." },
            DidYouKnow: new[] { "Tabuelan lies about 94 kilometres from Cebu City (reported on a travel listing; not independently checked)." },
            Sources: new[]
            {
                new ResearchSource("Ani-anihan Festival of Tabuelan", "Festivalscape", "https://www.festivalscape.com/?p=4323"),
                new ResearchSource("San Juan Bautista Church, Tabuelan", "The Old Churches", "https://theoldchurches.com/?p=708"),
            },
            Confidence: "low",
            StatusNote: "Only two brief, non-official sources were found.",
            SourceNote: "One reference gives June 23 instead of June 24 (Festivalscape).",
            Photos: new[]
            {
                new ResearchPhoto("ani-anihan-festival-1.jpg", "", "", "", "", "Ani-anihan in Tabuelan, Cebu."),
                new ResearchPhoto("ani-anihan-festival-2.jpg", "", "", "", "", "Another scene from the Ani-anihan in Tabuelan, Cebu."),
            }),
        new FestivalResearch(
            Name: "Banayan",
            Overview: "Banayan is a cultural and harvest festival of Banaybanay, Davao Oriental. It is held every October 28 and centers on rice, the town's main crop.",
            History: new[] { "Banaybanay is described as the rice granary and gateway of Davao Oriental, with about 42,000 hectares planted to rice.", "The town is known for a local variety called Banaybanay Rice.", "The festival is organized by the Municipal Government of Banaybanay.", "No source found explains when or how the festival began or what the name means." },
            Highlights: new[] { "Cultural presentations by indigenous people", "Street dancing", "Beauty pageant called Search for Hiyas ng Banayan" },
            Why: "The festival celebrates rice, the main agricultural product of Banaybanay, and gives thanks for harvest.",
            Practical: new[] { "Held every October 28 in Banaybanay, Davao Oriental.", "Organized by the municipal government.", "Nearest airport is Davao International Airport." },
            DidYouKnow: new[] { "Banaybanay is called the rice granary and gateway of Davao Oriental." },
            Sources: new[]
            {
                new ResearchSource("Banayan Festival", "Festivalscape", "https://www.festivalscape.com/?p=3815"),
            },
            Confidence: "low",
            StatusNote: "Only one source, a travel site, was found.",
            SourceNote: "",
            Photos: new[]
            {
                new ResearchPhoto("banayan-festival-1.jpg", "", "", "", "", "Banayan in Banaybanay, Davao Oriental."),
                new ResearchPhoto("banayan-festival-2.jpg", "", "", "", "", "Another scene from the Banayan in Banaybanay, Davao Oriental."),
            }),
        new FestivalResearch(
            Name: "Lanzones Festival",
            Overview: "The Lanzones Festival is an annual harvest thanksgiving in Camiguin, celebrating the island's lanzones fruit. It is held in October and lasts about a week.",
            History: new[] { "The festival is believed to have started around 1979, when residents began celebrating the lanzones harvest.", "It is held in the third week of October, in step with the lanzones harvest season.", "The 2020 festival was held online because of COVID-19, and Camiguin reopened to tourists in October 2021 with health requirements.", "SunStar called the 2026 festival the 47th edition." },
            Highlights: new[] { "Grand parade and opening ceremonies", "Street dancing and ground presentation competitions", "Ugmad Agro-Industrial Trade Fair", "Mutya sa Buahanan, the province's main beauty pageant", "Kalanrakas sa Kabataan competition for elementary pupils" },
            Why: "It is a thanksgiving for the harvest of lanzones, the island's best-known fruit. Governor Xavier Jesus Romualdo said a good harvest is the core of the celebration.",
            Practical: new[] { "Held in October across Camiguin.", "The 2026 edition ran October 18 to 25, with pre-festival events on October 15 to 17.", "Earlier editions usually lasted about four days (GMA)." },
            DidYouKnow: new[] { "The 2026 festival added a 300-drone light show, described as the first of its kind in Camiguin." },
            Sources: new[]
            {
                new ResearchSource("What to know about the Lanzones Festival as Camiguin opens borders to outside visitors", "GMA Network", "https://www.gmanetwork.com/entertainment/showbiznews/what-to-know-about-the-lanzones-festival-as-camiguin-open-borders-to-outside-visitors/81712"),
                new ResearchSource("Camiguin set to stage 47th Lanzones Festival", "SunStar", "https://www.sunstar.com.ph/davao/camiguin-set-to-stage-47th-lanzones-festival"),
            },
            Confidence: "medium",
            StatusNote: "",
            SourceNote: "",
            Photos: new[]
            {
                new ResearchPhoto("lanzones-festival-1.jpg", "Theglennpalacio", "CC BY-SA 4.0", "https://creativecommons.org/licenses/by-sa/4.0/", "https://commons.wikimedia.org/wiki/File:Lanzones_Festival_-_Camiguin.jpg", "Lanzones Festival celebration in Camiguin."),
            }),
        new FestivalResearch(
            Name: "Kadayawan",
            Overview: "Kadayawan is Davao City's annual thanksgiving festival, held in August. It honors the city's indigenous tribes, its harvest, and its natural wonders.",
            History: new[] { "In the 1970s, Mayor Elias B. Lopez started tribal festivals showing Lumad and Muslim dances and rituals.", "In 1986, under Mayor Zafiro Respicio, the festival was called Apo Duwaling, after Mt. Apo, the durian, and the waling-waling orchid.", "In 1988 it was renamed Kadayawan sa Dabaw.", "The name comes from madayaw, a Mandaya word meaning good, valuable, or beautiful.", "Davao City says Mayor Rodrigo Duterte institutionalized the festival through Executive Order No. 10 in 1995." },
            Highlights: new[] { "Indak-Indak sa Kadalanan, the street dancing competition", "Pamulak sa Kadayawan, the floral float parade", "Tribal rituals and cultural showcases", "Month-long trade fairs, art exhibits, and concerts" },
            Why: "It grew from a ritual in which tribes near Mount Apo gave thanks to Manama, the Supreme Being, for a good harvest. Today it also celebrates the city's tribes and natural wonders.",
            Practical: new[] { "Held in August in Davao City; the main festivities fall in the third week, with activities across the month.", "The festival moved online in 2020 and 2021 because of the pandemic and returned to the streets in 2022." },
            DidYouKnow: new[] { "A 2014 Philstar article lists ten indigenous tribes honored by the festival, including the Ata, Matigsalug, Tagabawa, Kagan, and Sama.", "The 2020 festival went online as Kadayawan Digital Week." },
            Sources: new[]
            {
                new ResearchSource("35 years of celebrating Kadayawan", "Davao City Government", "https://davaocity.gov.ph/tourism/35-years-of-celebrating-kadayawan/"),
                new ResearchSource("Kadayawan through the years", "SunStar Davao", "https://www.sunstar.com.ph/davao/feature/kadayawan-through-the-years"),
                new ResearchSource("Kadayawan Festival: Davao City's biggest and grandest festival", "Philstar", "https://www.philstar.com/lifestyle/travel-and-tourism/2014/08/06/1354531/kadayawan-festival-davao-citys-biggest-and-grandest-festival"),
            },
            Confidence: "high",
            StatusNote: "",
            SourceNote: "Sources differ on who named the festival and on the number of tribes taking part (10 or 11).",
            Photos: new[]
            {
                new ResearchPhoto("kadayawan-1.jpg", "Fpj455", "CC BY-SA 4.0", "https://creativecommons.org/licenses/by-sa/4.0/", "https://commons.wikimedia.org/wiki/File:Indak_Boy_Kadayawan_Festival_1.jpg", "Street dancing (Indak-Indak sa Kadalanan) at the Kadayawan Festival."),
                new ResearchPhoto("kadayawan-2.png", "AWikiPepediaAccount", "CC BY-SA 4.0", "https://creativecommons.org/licenses/by-sa/4.0/", "https://commons.wikimedia.org/wiki/File:Kadayawan_Festival_2026_Parade_Performer_Wearing_Crab-inspired_Costume.png", "A parade performer in a crab-inspired costume at the 2026 Kadayawan Festival."),
            }),
        new FestivalResearch(
            Name: "Kaamulan",
            Overview: "Kaamulan is the cultural festival of the seven indigenous groups of Bukidnon, held in Malaybalay City. Its name comes from the Binukid word amul, meaning to gather.",
            History: new[] { "It began on May 15, 1974, when Vice Mayor Edilberto Mamawag invited indigenous Bukidnon people to dance at Malaybalay's town fiesta at Plaza Rizal.", "The seven groups are the Bukidnon, Higaonon, Talaandig, Manobo, Matigsalug, Tigwahanon, and Umayamnon.", "A kaamulan is a gathering held for a datuship ritual, wedding, harvest thanksgiving, or peace pact.", "Wikipedia says that since 1999 it has run from the second half of February to March 10, the anniversary of Bukidnon becoming a province in 1917." },
            Highlights: new[] { "Pamukaw, a pre-dawn wake-up call with homemade noisemakers", "Pamalas, a ritual in which elders offer fowls and farm products to their gods", "Street dancing in authentic tribal attire, with no costumes allowed", "Ground Performance Contest judged by anthropologists and citizens" },
            Why: "It is an expression of the history, heritage, and traditions of Bukidnon's indigenous peoples, including harvest thanksgiving and peace pacts.",
            Practical: new[] { "Held in Malaybalay City, Bukidnon.", "Usual schedule is late February to March 10 (Wikipedia), but dates have moved over the years.", "It is the culmination of a month-long celebration." },
            DidYouKnow: new[] { "Philstar's 2015 article said the festival was in its 41st year.", "Philstar noted that only five of the seven tribes were represented in the 2015 edition." },
            Sources: new[]
            {
                new ResearchSource("Kaamulan", "Wikipedia", "https://en.wikipedia.org/wiki/Kaamulan"),
                new ResearchSource("The soul of the Kaamulan Festival", "Philstar", "https://www.philstar.com/lifestyle/travel-and-tourism/2015/12/05/1529470/soul-kaamulan-festival"),
            },
            Confidence: "medium",
            StatusNote: "",
            SourceNote: "Actual dates vary by year (Philstar covered a December parade in 2015).",
            Photos: new[]
            {
                new ResearchPhoto("kaamulan-1.jpg", "Constantine Agustin", "CC BY-SA 2.0", "https://creativecommons.org/licenses/by-sa/2.0/", "https://commons.wikimedia.org/wiki/File:Kaamulan_Festival_2016.jpg", "Kaamulan Festival in Malaybalay, Bukidnon, 2016."),
                new ResearchPhoto("kaamulan-2.jpg", "Theglennpalacio", "CC BY-SA 4.0", "https://creativecommons.org/licenses/by-sa/4.0/", "https://commons.wikimedia.org/wiki/File:Kaamulan_Festival_-_Tableau_Presentation.jpg", "A tableau presentation at the Kaamulan Festival."),
            }),
        new FestivalResearch(
            Name: "T'nalak Festival",
            Overview: "The T'nalak Festival is the foundation anniversary celebration of South Cotabato, held in Koronadal City each July. It is named after t'nalak, the abaca cloth woven by T'boli women.",
            History: new[] { "The festival is named for t'nalak, a handwoven abaca cloth associated with the T'boli of Lake Sebu.", "South Cotabato promotes itself as the Land of the Dreamweavers.", "The festival culminates on July 18, the province's founding anniversary (the 59th in 2025).", "The 2025 edition was reported as the 26th T'nalak Festival." },
            Highlights: new[] { "Civic-military parade", "Street, float, and thematic dance competitions", "Food crawl and live bands along Alunan Avenue", "Best bahay kubo competition" },
            Why: "It celebrates the province's founding and the cultural heritage of its T'boli and other tribal, Christian, and Muslim communities.",
            Practical: new[] { "Held in Koronadal City, the provincial capital of South Cotabato.", "About a week in July; in 2025 it ran July 11 to 18.", "Ends on July 18, the foundation anniversary." },
            DidYouKnow: new[] { "Governor Reynaldo Tamayo Jr. credited the province's peace to unity among Lumads, Christians, and Muslims." },
            Sources: new[]
            {
                new ResearchSource("T'nalak Festival's 26th edition opens", "MindaNews", "https://mindanews.com/top-stories/2025/07/tnalak-festivals-26th-edition-opens/"),
            },
            Confidence: "medium",
            StatusNote: "",
            SourceNote: "",
            Photos: new[]
            {
                new ResearchPhoto("t-nalak-festival-1.jpg", "mark navales", "CC BY 2.0", "https://creativecommons.org/licenses/by/2.0/", "https://commons.wikimedia.org/wiki/File:T%27nalak_Festival_T%27boli.jpg", "T'boli dancers in the street dancing competition at the T'nalak Festival, Koronadal."),
                new ResearchPhoto("t-nalak-festival-2.jpg", "Constantine Agustin", "CC BY-SA 2.0", "https://creativecommons.org/licenses/by-sa/2.0/", "https://commons.wikimedia.org/wiki/File:T%27nalak_Festival_2015_Koronadal_City,_South_Cotabato_(4).jpg", "T'nalak Festival 2015 in Koronadal City, South Cotabato."),
            }),
        new FestivalResearch(
            Name: "Kamgbegu",
            Overview: "Kamgbegu is a harvest festival of the Subanen people in Lapuyan, Zamboanga del Sur. The name means Feast of the Harvest, and it is held every October 16.",
            History: new[] { "Festivalscape says it was launched in 2015 for the 58th Araw ng Lapuyan, the town's foundation day, under Mayor Daylinda P. Sulong.", "October 16 is also the town's foundation day.", "The Lapuyan municipal site describes it as the Subanen harvest celebration." },
            Highlights: new[] { "Subanen rituals", "Subanen music and dance", "Shelayan", "Beauty contest (Search for Miss Lapuyan)", "Parade, dance contest, and street dancing" },
            Why: "It is an expression of thanksgiving for a bountiful harvest by the Subanen.",
            Practical: new[] { "Celebrated every October 16 in Lapuyan, Zamboanga del Sur.", "Held together with the town's foundation day." },
            DidYouKnow: new[] { "It was launched only in 2015, which makes it one of the newer festivals in this set." },
            Sources: new[]
            {
                new ResearchSource("Kamgbegu Festival", "Municipality of Lapuyan", "https://www.lapuyan.gov.ph/festival/"),
                new ResearchSource("Kamgbegu Festival", "Festivalscape", "https://www.festivalscape.com/?p=3753"),
            },
            Confidence: "low",
            StatusNote: "Only the Lapuyan LGU page and one travel site were found.",
            SourceNote: "",
            Photos: new[]
            {
                new ResearchPhoto("kamgbegu-festival-1.jpg", "", "", "", "", "Kamgbegu in Lapuyan, Zamboanga del Sur."),
                new ResearchPhoto("kamgbegu-festival-2.jpg", "", "", "", "", "Another scene from the Kamgbegu in Lapuyan, Zamboanga del Sur."),
            }),
        new FestivalResearch(
            Name: "Kalinga Festival",
            Overview: "The Kalinga Festival marks the founding anniversary of Kalinga province together with the Bodong Festival, a celebration of the Kalinga peace pact. It is held in Tabuk City in February.",
            History: new[] { "Bodong is a Kalinga peace pact, especially between warring tribes, that settles conflict through healing and reconciliation. The word refers to joining hands.", "The festival was earlier called the Ullalim Festival and was renamed Bodong Festival under Provincial Ordinance No. 2016-029.", "The renaming aimed to revive the custom of peacemaking through the Bodong.", "Search-result summaries of PIA and Inquirer reports say Kalinga became a separate province from Apayao on February 14, 1995." },
            Highlights: new[] { "Street dancing with teams from the province's municipalities", "Lonok, a cultural performance welcoming visitors", "Laga, a show of Kalinga attire and handcrafts", "Parade of tribes through Tabuk City" },
            Why: "It celebrates the province's founding and honors the Bodong peace system that ancestors used to resolve tribal conflict.",
            Practical: new[] { "Held in Tabuk City, Kalinga, around February 14.", "The 2025 festival marked the 30th founding anniversary and 6th Bodong Festival, with the theme Rooted in Culture, United in Progress." },
            DidYouKnow: new[] { "Pagta refers to the unwritten rules and agreements that strengthen the Bodong.", "The province plans a yearly Bodong Congress to strengthen peace pacts between sub-tribes." },
            Sources: new[]
            {
                new ResearchSource("Kalinga celebrates its culture of peace", "Daily Tribune", "https://tribune.net.ph/2025/02/13/kalinga-celebrates-culture-of-peace"),
                new ResearchSource("Kalinga celebrates first Bodong fest", "SunStar", "https://www.sunstar.com.ph/more-articles/kalinga-celebrates-first-bodong-fest"),
            },
            Confidence: "medium",
            StatusNote: "",
            SourceNote: "Sources call it the Bodong Festival, held with the founding anniversary of the province.",
            Photos: new[]
            {
                new ResearchPhoto("kalinga-festival-1.jpg", "Jophel Botero Ybiosa", "CC BY-SA 4.0", "https://creativecommons.org/licenses/by-sa/4.0/", "https://commons.wikimedia.org/wiki/File:FASHION_OF_BODONG_KALINGA_FESTIVAL.jpg", "Fashion show at the Bodong Kalinga Festival."),
            }),
        new FestivalResearch(
            Name: "Dalit Festival",
            Overview: "The Dalit Festival is Tangub City's thanksgiving festival for its patron, the Archangel Michael. Dalit means to offer.",
            History: new[] { "The city describes Dalit as an offering of thanks for a year of good health, harvest, and protection.", "Under the Asenso Administration the festival was rebranded as Halad Sayaw Pasalamat kang Sr. San Miguel, expressing gratitude to the patron saint.", "The 2023 celebration was held on September 29 at the Tangub City Global College grounds.", "No source found describes how the festival began." },
            Highlights: new[] { "Morning street parade with local and invited contingents and drumming", "Afternoon showdown at the sports complex", "Ms. Tangub City Tourism pageant, usually in the third week of September" },
            Why: "It is a thanksgiving offered to Archangel Michael for the year's health, harvest, and protection.",
            Practical: new[] { "Held every September 29, the feast of St. Michael, in Tangub City, Misamis Occidental.", "Parade in the morning, showdown in the afternoon." },
            DidYouKnow: new[] { "The 2023 edition highlighted the city's history, Catholic faith, and environmental conservation." },
            Sources: new[]
            {
                new ResearchSource("Dalit Festival", "Tangub City Government", "https://www.tangubcity.gov.ph/culture-and-arts-1/dalit-festival"),
                new ResearchSource("Halad Sayaw Pasalamat kang Sr. San Miguel", "Tangub City Government", "https://www.tangubcity.gov.ph/latest-articles/halad-sayaw-pasalamat-kang-sr-san-miguel"),
            },
            Confidence: "medium",
            StatusNote: "",
            SourceNote: "The city pages give September 29, the feast of St. Michael. Since 2023 it is called Halad Sayaw Pasalamat kang Sr. San Miguel.",
            Photos: new[]
            {
                new ResearchPhoto("dalit-festival-1.jpg", "Theglennpalacio", "CC BY-SA 4.0", "https://creativecommons.org/licenses/by-sa/4.0/", "https://commons.wikimedia.org/wiki/File:Dalit_Festival.jpg", "Dalit Festival in Tangub City, Misamis Occidental."),
            }),
        new FestivalResearch(
            Name: "Panagbenga",
            Overview: "Panagbenga, the Baguio Flower Festival, is a month-long celebration of flowers held every February in Baguio City. Panagbenga is a Kankanaey term meaning season of blooming.",
            History: new[] { "A magnitude 7.7 earthquake struck Northern Luzon on July 16, 1990, and Baguio was among the hardest-hit areas.", "The festival was conceived in 1995 by Damaso Bangaoet Jr. and the Baguio Flower Festival Foundation to celebrate the city's flowers and recovery.", "Wikipedia says it first ran in February 1996 as the Baguio Flower Festival and took the Panagbenga name by 1997.", "The first festival introduced street dancing and floral floats, blended with Cordilleran music and dance." },
            Highlights: new[] { "Grand Float Parade of flower-covered floats", "Grand Street Dance Competition, with costumes inspired by the Ibaloi bendian dance", "Session Road in Bloom, a week of stalls on closed Session Road", "Closing fireworks display" },
            Why: "It celebrates Baguio's flowers and the city's recovery from the 1990 earthquake.",
            Practical: new[] { "Held every February in Baguio City.", "Per Wikipedia, it opens with a parade on February 1 and ends with fireworks in the first weekend of March.", "The 2026 edition marked 30 years, with the theme Blooming Without End." },
            DidYouKnow: new[] { "The 2024 float parade had a record 34 floats (Wikipedia).", "Baguio was named a UNESCO Creative City of Crafts and Folk Art in 2017." },
            Sources: new[]
            {
                new ResearchSource("Panagbenga marks 30 years of Baguio's resilience and culture", "Daily Tribune", "https://tribune.net.ph/2026/03/04/panagbenga-marks-30-years-of-baguios-resilience-and-culture"),
                new ResearchSource("Panagbenga Festival", "Wikipedia", "https://en.wikipedia.org/wiki/Panagbenga_Festival"),
            },
            Confidence: "high",
            StatusNote: "",
            SourceNote: "Sources give 1995 or 1996 as the starting year (Tribune, Wikipedia).",
            Photos: new[]
            {
                new ResearchPhoto("panagbenga-1.jpg", "Valelo Aldrich", "CC BY-SA 4.0", "https://creativecommons.org/licenses/by-sa/4.0/", "https://commons.wikimedia.org/wiki/File:Panagbenga_2024.jpg", "Float parade at the 2024 Panagbenga Festival."),
                new ResearchPhoto("panagbenga-2.jpg", "Markadan", "CC BY-SA 4.0", "https://creativecommons.org/licenses/by-sa/4.0/", "https://commons.wikimedia.org/wiki/File:Panagbenga_10.jpg", "Panagbenga Festival, Baguio City."),
            }),
        new FestivalResearch(
            Name: "Bicol Arts Festival",
            Overview: "The Bikol Arts Festival is a month-long February celebration in Legazpi City that showcases Bicol's arts, culture, and local talent. It is held as part of National Arts Month.",
            History: new[] { "It runs during National Arts Month, which has been held every February since 1991.", "A travel guide says the region marks the festival's 30th year, but the page is undated.", "The Kintab Artist Group, Inc., formed in 2013, organized exhibits, workshops, and cultural tours during arts months.", "During the pandemic the festival ran online as a week-long series of events." },
            Highlights: new[] { "Exhibits, competitions, and performances", "Festival parade", "Poster-making and essay-writing contests", "Fashion show", "Traditional and contemporary music, dance, theater, and literature" },
            Why: "It promotes Bicol's arts and culture and regional products during National Arts Month.",
            Practical: new[] { "Listed as February 1 to 28 in Legazpi City (Tourism Promotions Board listing, seen in search results only).", "Part of the national February observance led by the NCCA." },
            DidYouKnow: new[] { "The festival also promotes agro-industrial products from Bicol's provinces and cities." },
            Sources: new[]
            {
                new ResearchSource("Bikol Arts Festival: What You Need to Know", "Camella", "https://camella.com.ph/?p=90865"),
                new ResearchSource("NCCA sets Philippine Arts Festival 2013", "Philstar", "https://www.philstar.com/other-sections/the-good-news/2012/12/31/891766/ncca-sets-philippine-arts-festival-2013"),
            },
            Confidence: "low",
            StatusNote: "Only one source specific to the festival was found.",
            SourceNote: "",
            Photos: new[]
            {
                new ResearchPhoto("bicol-arts-festival-1.jpg", "", "", "", "", "Bicol Arts Festival in Legazpi City, Albay."),
                new ResearchPhoto("bicol-arts-festival-2.jpg", "", "", "", "", "Another scene from the Bicol Arts Festival in Legazpi City, Albay."),
            }),
        new FestivalResearch(
            Name: "Philippine International Arts Festival",
            Overview: "The Philippine Arts Festival (PAF) is the National Commission for Culture and the Arts program for National Arts Month, held every February. It brings together events from the NCCA's seven arts committees.",
            History: new[] { "National Arts Month has been observed every February since 1991.", "Philstar reports the NCCA consolidated its National Arts Month events into the Philippine Arts Festival in 2007.", "The PAF draws on the seven NCCA arts committees: literary arts, visual arts, architecture and allied arts, cinema, dance, music, and theater.", "The 2007 edition was titled Ani ng Sining: Yaman ng Lahi, and the 2013 edition had the theme Celebrating Icons." },
            Highlights: new[] { "Sayaw Pinoy, a touring dance concert", "Cinema Rehiyon, a showcase of regional films", "Taboan, a literary festival in Dumaguete City", "Tanghal, a theater festival", "Ani ng Dangal awards for artists honored abroad" },
            Why: "It celebrates Philippine arts during National Arts Month and supports arts events in regions and provinces.",
            Practical: new[] { "Held throughout February, with events in venues around the country.", "Led by the National Commission for Culture and the Arts (NCCA)." },
            DidYouKnow: new[] { "The 2007 edition gave grants to 28 provinces to start local arts activities.", "The 2013 edition included a visual arts festival in Camiguin and an Asian community theater exchange in Bohol." },
            Sources: new[]
            {
                new ResearchSource("Philippine Arts Festival 2007: Rich Harvest", "Philstar", "https://philstar.com/starweek-magazine/2007/02/04/383432/philippine-arts-festival-2007-rich-harvest"),
                new ResearchSource("NCCA sets Philippine Arts Festival 2013", "Philstar", "https://www.philstar.com/other-sections/the-good-news/2012/12/31/891766/ncca-sets-philippine-arts-festival-2013"),
            },
            Confidence: "medium",
            StatusNote: "",
            SourceNote: "The sources call this event the Philippine Arts Festival (PAF).",
            Photos: new[]
            {
                new ResearchPhoto("philippine-arts-festival-1.jpg", "", "", "", "", "Philippine International Arts Festival in the Philippines."),
            }),
        new FestivalResearch(
            Name: "International Bamboo Organ Festival",
            Overview: "The International Bamboo Organ Festival is an annual music festival in Las Piñas City, centered on the historic Bamboo Organ of St. Joseph Parish Church. It is held in February.",
            History: new[] { "Spanish priest Fr. Diego Cera, parish priest of Las Piñas from 1795 to 1830, built the organ, starting in 1816. It was playable by 1821 and finished in 1824.", "Of its 1,031 pipes, 902 are bamboo.", "Earthquakes in 1880 and a typhoon and flood in 1882 damaged it.", "In 1972 it was sent to Germany for restoration by Johannes Klais Orgelbau and returned in March 1975.", "The festival began to celebrate the restored instrument." },
            Highlights: new[] { "Concerts built around the Bamboo Organ", "Held at St. Joseph Parish Church, the organ's home", "Annual February programme of international music performances" },
            Why: "The festival celebrates and sustains the Bamboo Organ, a surviving 19th-century instrument.",
            Practical: new[] { "Held in February in Las Piñas City, at the church where the organ stands.", "Dates vary by year." },
            DidYouKnow: new[] { "The National Museum declared the organ a National Cultural Treasure on November 24, 2003.", "Wikipedia calls it the longest-running annual international music festival in the country." },
            Sources: new[]
            {
                new ResearchSource("Bamboo Organ", "Wikipedia", "https://en.wikipedia.org/wiki/Bamboo_Organ"),
            },
            Confidence: "medium",
            StatusNote: "",
            SourceNote: "",
            Photos: new[]
            {
                new ResearchPhoto("bamboo-organ-festival-1.jpg", "", "", "", "", "International Bamboo Organ Festival in Las Piñas City."),
                new ResearchPhoto("bamboo-organ-festival-2.jpg", "", "", "", "", "Another scene from the International Bamboo Organ Festival in Las Piñas City."),
            }),
        new FestivalResearch(
            Name: "Halaran",
            Overview: "Halaran is a festival of Roxas City, Capiz, tied to the arrival of Bornean datus on Panay. It is a thanksgiving festival that later merged with the city's Sinadya festival.",
            History: new[] { "An oral tradition says Halaran began when six Bornean datus led by Sumakwel settled on Panay, with the first Halaran at Punta Cogon, Roxas City.", "Halaran means offering and was the province of Capiz's festival; Sinadya means celebration and was the city's.", "The two were merged as Sinadya sa Halaran, with the province and city sharing costs.", "Halaran was traditionally held in the last week of October, before All Saints' and All Souls' Days (Wikipedia).", "A UPV study says original pagan elements were replaced by Christian practices such as masses and mass weddings." },
            Highlights: new[] { "Mass weddings, confirmations, and baptisms", "Mutya sa Sinadya sang Halaran beauty pageant", "Thanksgiving through giving to others" },
            Why: "It is a time of thanksgiving in which people show gratitude to the Creator by giving to others.",
            Practical: new[] { "Held in Roxas City, Capiz.", "The merged Sinadya sa Halaran is celebrated in the first week of December (Wikipedia).", "It was held virtually in 2020 and 2021 and returned in person in 2022." },
            DidYouKnow: new[] { "The UPV study calls Halaran a way of life for the people of Capiz and a reflection of bayanihan and hospitality." },
            Sources: new[]
            {
                new ResearchSource("The Halaran Festival in Capiz (abstract)", "UP Visayas Digital Repository", "https://repository.upv.edu.ph/items/f3124808-d09f-4a56-a19e-a1084b504029/full"),
                new ResearchSource("Roxas City", "Wikipedia", "https://en.wikipedia.org/wiki/Roxas_City"),
            },
            Confidence: "low",
            StatusNote: "Sources disagree on the date and on whether the festival is still held.",
            SourceNote: "Sources differ on the date: Wikipedia places the merged Sinadya sa Halaran in the first week of December.",
            Photos: new[]
            {
                new ResearchPhoto("halaran-1.jpg", "Phantomsea2005", "Public domain", "https://creativecommons.org/publicdomain/mark/1.0/", "https://commons.wikimedia.org/wiki/File:Roxas_sinadya_sa_halaran_beauty_pageant.jpg", "Sinadya sa Halaran beauty pageant in Roxas City, December 5, 2010."),
            }),
        new FestivalResearch(
            Name: "Sandugo",
            Overview: "Sandugo is Bohol's month-long July festival commemorating the 1565 blood compact between Datu Sikatuna and Miguel Lopez de Legazpi. Sandugo means one blood.",
            History: new[] { "The festival commemorates a treaty of friendship between Datu Sikatuna and Legazpi, sealed by a blood compact in 1565.", "Wikipedia dates the compact to March 25, 1565, at Hinawanan Bay, Loay, aboard the ship San Pedro; search results from other sources use March 16.", "The Bohol Sandugo Foundation was organized in 1991 to revive the celebration after public interest declined.", "July 1, Tagbilaran City Charter Day, opens the month with a mass, motorcade, and program." },
            Highlights: new[] { "Sandugo Street Dancing Competition, usually on the 3rd or 4th Sunday of July", "Re-enactment of the blood compact at the sports complex", "Miss Bohol Sandugo beauty pageant", "Trade and food fairs, concerts, and medical missions" },
            Why: "It marks what Bohol describes as the first treaty of friendship between Filipinos and Spaniards, and celebrates Bohol's heritage and hospitality.",
            Practical: new[] { "Held every July in Tagbilaran City, Bohol, for about a month.", "Street dancing starts at the City Pier and ends at the Pres. Carlos P. Garcia Sports Complex." },
            DidYouKnow: new[] { "The 2014 theme was friendship among equals and international diplomacy, with international cuisine nights." },
            Sources: new[]
            {
                new ResearchSource("Sandugo Festival", "Wikipedia", "https://en.wikipedia.org/wiki/Sandugo_Festival"),
                new ResearchSource("Sandugo sa Bohol 2026", "Bohol Tourism", "https://tourism.bohol.gov.ph/sandugo-sa-bohol-2026/"),
                new ResearchSource("Bohol kicks off month-long Sandugo Festival", "GMA News", "https://www.gmanetwork.com/news/lifestyle/travel/369574/bohol-kicks-off-month-long-sandugo-festival/story"),
            },
            Confidence: "high",
            StatusNote: "",
            SourceNote: "Sources give March 16 or March 25 for the date of the blood compact.",
            Photos: new[]
            {
                new ResearchPhoto("sandugo-2.jpg", "Mhlayson", "CC BY-SA 4.0", "https://creativecommons.org/licenses/by-sa/4.0/", "https://commons.wikimedia.org/wiki/File:Sandugo_sa_Bohol_Festival_2.jpg", "Sandugo sa Bohol Festival street celebration."),
            }),
        new FestivalResearch(
            Name: "Hinugyaw",
            Overview: "Hinugyaw is the annual festival of Koronadal City, South Cotabato, held around the city's foundation day on January 10. It features street dancing and tributes to the city's pioneer settlers, and it draws on B'laan, Maguindanaon and Christian cultures.",
            History: new[] { "Koronadal was created on January 10, 1940, as the Marbel Settlement District under Commonwealth Act No. 141.", "It became a municipality of South Cotabato on August 18, 1947, by an executive order of President Manuel Roxas.", "Republic Act No. 8803, signed on August 16, 2000, made it a component city, ratified by plebiscite on October 8, 2000.", "Sen. Loren Legarda described Hinugyaw as beginning as a thanksgiving for a growing settlement that brought together settlers and indigenous communities." },
            Highlights: new[] { "Hinugyaw sa Dalan: afternoon street dancing in colorful costumes, mostly by students.", "Civic-military foot parade of schools, bands, barangays and civic groups.", "Tributes to the city's pioneer settlers.", "Cultural show and a closing fireworks display in the 2020 edition.", "Themes highlight B'laan, Maguindanaon and Christian cultures." },
            Why: "The festival marks Koronadal's foundation day and honors its beginnings and pioneer settlers. It starts the year's festivities for Koronadaleños.",
            Practical: new[] { "Held around January 10, the city's foundation day; the 2020 celebration lasted a week.", "Venues include the city streets and the South Cotabato Sports Complex.", "The city government posts each year's schedule on koronadal.gov.ph." },
            DidYouKnow: new[] { "The 80th foundation day in 2020 used the theme \"One People. One Big Dream. One Koronadal.\"", "Street dancing is held in the afternoon, before dusk, to spare participants from the heat." },
            Sources: new[]
            {
                new ResearchSource("Handurawan highlights Koronadal's 80th Foundation Day", "City Government of Koronadal", "https://koronadal.gov.ph/?p=1424"),
                new ResearchSource("Hinugyaw Festival", "City Government of Koronadal", "https://koronadal.gov.ph/?p=3304"),
                new ResearchSource("Message of Senator Loren Legarda, Hinugyaw Festival", "Office of Sen. Loren Legarda", "https://lorenlegarda.com.ph/message-of-senator-loren-legarda-hinugyaw-festivalcity-of-koronadal-south-cotabato-january-10-2025/"),
            },
            Confidence: "medium",
            StatusNote: "",
            SourceNote: "Koronadal’s foundation day is January 10, so the festival falls in January (Koronadal LGU).",
            Photos: new[]
            {
                new ResearchPhoto("hinugyaw-1.jpg", "Ceeeejay2727", "CC BY-SA 4.0", "https://creativecommons.org/licenses/by-sa/4.0/", "https://commons.wikimedia.org/wiki/File:Rhythm_of_Living_Tradition.jpg", "Performers at the Hinugyaw Festival in Koronadal City (per the file description)"),
            }),
        new FestivalResearch(
            Name: "MassKara",
            Overview: "MassKara is a festival held every October in Bacolod City, Negros Occidental, known for dancers in smiling masks and colorful costumes. Bacolod is nicknamed the City of Smiles.",
            History: new[] { "The festival began in 1980, when sugar prices had fallen to an all-time low and Negros Occidental's economy suffered.", "In the same year the passenger ferry MV Don Juan sank, killing hundreds, including Bacolod residents.", "The Art Association of Bacolod conceived a street dance parade to replace a civic-military parade and lift public spirits.", "The name combines 'mass' (crowd) and 'kara' (face), meaning many faces or masks." },
            Highlights: new[] { "Street dancing in smiling masks and elaborate costumes.", "Dancing to Latin-style music.", "Participants wear masks meant to hide sorrow with smiles.", "Held in October, around Bacolod's Charter Day." },
            Why: "It was created to bring cheer to a city facing economic hardship and tragedy. The smiling masks stand for resilience.",
            Practical: new[] { "Held every October in Bacolod City, Negros Occidental.", "The first festival was reportedly on October 19, 1980, with Charter Day (search summary, unverified).", "Exact October dates change yearly." },
            DidYouKnow: new[] { "Reports of the MV Don Juan death toll differ, from about 176 to about 700 or more.", "The festival gave Bacolod its 'City of Smiles' nickname." },
            Sources: new[]
            {
                new ResearchSource("A history of Bacolod's festival of smiles", "Philippine Star", "https://www.philstar.com/lifestyle/travel-and-tourism/2014/10/07/1377476/history-bacolods-festival-smiles"),
            },
            Confidence: "medium",
            StatusNote: "",
            SourceNote: "Sources differ on which Sunday of October the main parade falls.",
            Photos: new[]
            {
                new ResearchPhoto("masskara-1.jpg", "Adicolmenares01", "CC BY-SA 4.0", "https://creativecommons.org/licenses/by-sa/4.0/", "https://commons.wikimedia.org/wiki/File:Bacolod_City_Masskara_Festival_2022.jpg", "MassKara Festival in Bacolod City, October 2022"),
                new ResearchPhoto("masskara-2.jpg", "Mhlayson", "CC BY-SA 4.0", "https://creativecommons.org/licenses/by-sa/4.0/", "https://commons.wikimedia.org/wiki/File:Masskara_Festival_in_Bacolod_(1).jpg", "MassKara Festival, the Festival of Smiles, in Bacolod City"),
            }),
        new FestivalResearch(
            Name: "Paraw Regatta",
            Overview: "The Paraw Regatta is a sailing race between Iloilo City and Guimaras on the Iloilo Strait. Racers use the paraw, a traditional double-outrigger sailboat. It is described as the largest traditional boat sailing event in the Philippines and the oldest in Asia.",
            History: new[] { "The regatta began in 1973 as a half-day race.", "The Department of Tourism Region 6 first organized it alone, and a foundation was later created to manage it.", "The Iloilo Festival Foundation Inc. now runs it with the city and provincial governments and JCI Iloilo.", "It paused for three years because of the pandemic and returned for its 50th edition in 2023." },
            Highlights: new[] { "Main Race of hand-painted paraws from Arevalo to Guimaras and back, about 30 km.", "Paraws race in three size categories (44 boats in 2025).", "Iloilo Paraw Slalom, plus a Juniors Slalom for ages 12 to 16 added in 2025.", "Sinamba sa Regatta cultural segment.", "Pinta Layag, Pinta Tawo and an aquathlon." },
            Why: "It keeps the paraw tradition alive and highlights Iloilo's seafaring heritage.",
            Practical: new[] { "Main races: March 19, 2023 (50th), March 3, 2024, March 2, 2025 (52nd).", "Crowds gather at Villa Beach, Arevalo, Iloilo City.", "Now a month-long celebration, not a one-day race." },
            DidYouKnow: new[] { "In 2025 the regatta represented Iloilo City at Aliwan Fiesta, replacing Dinagyang.", "Course length is reported as about 30 km in the Daily Guardian." },
            Sources: new[]
            {
                new ResearchSource("Sailing through time: 52nd Paraw Regatta honors maritime heritage, sustainability", "Daily Guardian", "https://www.dailyguardian.com.ph/blog/sailing-through-time-52nd-paraw-regatta-honors-maritime-heritage-sustainability"),
                new ResearchSource("Paraw Regatta Festival in Iloilo City turns 50", "Manila Bulletin", "https://mb.com.ph/2023/3/19/paraw-regatta-festival-in-iloilo-city-turns-50"),
            },
            Confidence: "medium",
            StatusNote: "",
            SourceNote: "Recent editions were held in March (Manila Bulletin and Daily Guardian, 2023 to 2025).",
            Photos: new[]
            {
                new ResearchPhoto("paraw-regatta-1.jpg", "Mhlayson", "CC BY-SA 4.0", "https://creativecommons.org/licenses/by-sa/4.0/", "https://commons.wikimedia.org/wiki/File:Sinamba_sa_Regatta_of_Paraw.jpg", "Sinamba sa Regatta, the cultural segment of the Iloilo-Guimaras Paraw Regatta Festival"),
                new ResearchPhoto("paraw-regatta-2.jpg", "Renz0903", "CC BY-SA 4.0", "https://creativecommons.org/licenses/by-sa/4.0/", "https://commons.wikimedia.org/wiki/File:ParawRegatta_entryNo.3.jpg", "A paraw entry in the Paraw Regatta, Iloilo Strait"),
            }),
        new FestivalResearch(
            Name: "Taytay Hamaka",
            Overview: "The Hamaka Festival is an annual thanksgiving celebration in Taytay, Rizal, held in February. Its name refers to the town's main industries, woodworking and garments.",
            History: new[] { "The festival was established in the late 1990s as a thanksgiving celebration by the townspeople (Manila Bulletin).", "The name combines hamba (door jamb), makina (sewing machine) and kabuhayan (livelihood), reflecting woodworking and garments.", "Taytay is known for its garment industry and for woodcraft." },
            Highlights: new[] { "Thanksgiving parade from the Municipal Building to Kalayaan Park (noon, February 18, 2023).", "Cultural events organized by the municipal government.", "Celebrity guests joined the 2023 parade.", "Related activities such as a free medical mission on February 7, 2026 (headline only)." },
            Why: "It is a thanksgiving by the townspeople, centered on the livelihoods of woodworking and garment making.",
            Practical: new[] { "Held in February; the parade date changes yearly (Feb 18 in 2023).", "The main day has been declared a special non-working day in Taytay (Feb 20, 2023).", "Check the Taytay LGU for the yearly schedule." },
            DidYouKnow: new[] { "The 2023 parade was a noontime event that prompted a traffic advisory for the town proper." },
            Sources: new[]
            {
                new ResearchSource("Taytay, Rizal holds Hamaka Festival 2023", "Manila Bulletin", "https://mb.com.ph/2023/02/18/taytay-rizal-holds-hamaka-festival-2023"),
            },
            Confidence: "low",
            StatusNote: "Only one news source could be read in full.",
            SourceNote: "Sources differ on the exact dates of the festival.",
            Photos: new[]
            {
                new ResearchPhoto("taytay-hamaka-1.jpg", "Patrickroque01", "CC BY-SA 4.0", "https://creativecommons.org/licenses/by-sa/4.0/", "https://commons.wikimedia.org/wiki/File:Taytay_Rizal_Avenue,_Hamaka_Festival_Parade_(Taytay,_Rizal;_02-18-2023).jpg", "Rizal Avenue, Taytay, during the Hamaka Festival parade, February 18, 2023"),
            }),
        new FestivalResearch(
            Name: "Higantes Festival",
            Overview: "The Higantes Festival is held in Angono, Rizal, on the Sunday before the November 23 feast of the patron saint San Clemente (Saint Clement). Papier-mache giants are paraded through the streets.",
            History: new[] { "The town government describes it as a secular celebration started to thank the patron, Saint Clement.", "Local folklore says the higante symbolized agrarian protest in the late Spanish colonial period, when Angono was a hacienda.", "A study by FEU professor James Owen Saguinsin proposed instead a tall hacienda caretaker, Karias Tangkad, and the idea of revenge (higanti).", "He also theorized the papier-mache giants began after World War II, when artist Carlos 'Botong' Francisco asked maker Artemio Tajan to add festivity.", "Origin accounts differ, so no single story is settled." },
            Highlights: new[] { "Parade of papier-mache giants through Angono's streets.", "Giants depicting local and national officials, and local myths and legends.", "Giants of vegetables from the folk song 'Bahay Kubo'.", "Small giants called higantitos." },
            Why: "It is held in thanksgiving to the town's patron, Saint Clement. The giant represents residents' aspiration to excel and the town's pride.",
            Practical: new[] { "Parade on the Sunday before November 23, the feast of San Clemente.", "Held in Angono, Rizal." },
            DidYouKnow: new[] { "Angono is home to National Artists Carlos 'Botong' Francisco (Painting) and Lucio San Pedro (Music).", "The protest origin story is challenged by a university study." },
            Sources: new[]
            {
                new ResearchSource("Higantes Festival, Angono, Rizal", "Municipality of Angono", "https://angono.gov.ph/home-higantes-festival-angono-rizal/"),
            },
            Confidence: "medium",
            StatusNote: "",
            SourceNote: "The Angono LGU page gives two competing theories of origin.",
            Photos: new[]
            {
                new ResearchPhoto("higantes-festival-1.jpg", "Ralff Nestor Nacor", "CC BY-SA 4.0", "https://creativecommons.org/licenses/by-sa/4.0/", "https://commons.wikimedia.org/wiki/File:Higantes_of_Angono,_Rizal.jpg", "Higantes of Angono, Rizal"),
                new ResearchPhoto("higantes-festival-2.jpg", "Emman Asuncion Foronda", "CC BY-SA 4.0", "https://creativecommons.org/licenses/by-sa/4.0/", "https://commons.wikimedia.org/wiki/File:The_Colorful_Spirit_of_Higantes_Festival.jpg", "Crowds gather under decorations as papier-mache giants parade in Angono"),
            }),
        new FestivalResearch(
            Name: "Parada ng Lechon",
            Overview: "The Parada ng Lechon is a parade of roasted pigs held every June 24 in Balayan, Batangas, on the feast of Saint John the Baptist (San Juan Bautista). The lechons are dressed in costumes, and people douse them and each other with water.",
            History: new[] { "It began as a thanksgiving custom: families blessed during the year paraded a roast pig to thank the patron saint, dating to the Spanish and American periods.", "Manila Bulletin places the custom among residents of the Kanluran district of Balayan.", "In 1959 local elders formed the Hermandad San Juan Bautista (Brotherhood of St. John the Baptist) to oversee the celebration.", "Water dousing ties to an older custom common where St. John the Baptist is patron." },
            Highlights: new[] { "Lechons dressed in themed costumes such as raincoats, sunglasses and wigs.", "At least 50 lechons usually take part.", "Mass at the Immaculate Conception Church, where the lechons are blessed.", "Water thrown on lechons and their bearers.", "Anniversary Ball and crowning of the Queen of the Festival the night before." },
            Why: "It honors St. John the Baptist and grew from families giving thanks for their blessings.",
            Practical: new[] { "Held every June 24 in Balayan, Batangas.", "The parade is in the morning after Mass; a street party follows.", "Lechons are taken home for a feast or shared with the crowd." },
            DidYouKnow: new[] { "Lechons are roasted over charcoal for at least five hours, seasoned with lemongrass and peppercorn.", "Some owners guard their lechons with barbed wire against pranksters (Philippine Star, 2014)." },
            Sources: new[]
            {
                new ResearchSource("Lechons line the streets of Balayan: Parada ng Lechon", "Philippine Star", "https://philstar.com/travel-and-tourism/2014/06/23/1338132/lechons-line-streets-balayan-parada-ng-lechon"),
                new ResearchSource("Parada ng Lechon: the ultimate fiesta experience", "Manila Bulletin", "https://mb.com.ph/2018/6/23/parada-ng-lechon-the-ultimate-fiesta-experience"),
            },
            Confidence: "high",
            StatusNote: "",
            SourceNote: "",
            Photos: new[]
            {
                new ResearchPhoto("parada-ng-lechon-festival-1.jpg", "", "", "", "", "Parada ng Lechon in Balayan, Batangas."),
                new ResearchPhoto("parada-ng-lechon-festival-2.jpg", "", "", "", "", "Another scene from the Parada ng Lechon in Balayan, Batangas."),
            }),
        new FestivalResearch(
            Name: "Tuna Festival",
            Overview: "The Tuna Festival is a week-long annual celebration in General Santos City, the Tuna Capital of the Philippines, held in the first week of September. It coincides with the city's charter anniversary.",
            History: new[] { "The festival has run since 1998 to honor the sea and the tuna industry.", "It is held alongside the city's cityhood anniversary (the 56th in 2024).", "General Santos is a major fishing port, and tuna is central to its economy." },
            Highlights: new[] { "Parade of floats decorated with tuna and marine themes.", "Sugbahan sa Dalan, street grilling of tuna and seafood on Pioneer Avenue.", "Tuna Culinary and Skills Olympics.", "Grand Fish Fest sa Fishport.", "Linis Tuna and Buhat Tuna contests." },
            Why: "It celebrates the city's tuna industry and its title as Tuna Capital of the Philippines.",
            Practical: new[] { "First week of September each year.", "Held in General Santos City, South Cotabato.", "The 25th National Tuna Congress was held in the city on September 3, 2025." },
            DidYouKnow: new[] { "The 2023 opening included a ceremonial tuna slicing (PIA feature, seen in search results).", "A 2024 Rappler report said fishing industry workers get a small share of the catch's high sashimi prices (as cited by Wikipedia)." },
            Sources: new[]
            {
                new ResearchSource("Tuna Festival (Philippines)", "Wikipedia", "https://en.wikipedia.org/wiki/Tuna_Festival_(Philippines)"),
                new ResearchSource("Tuna Festival: a spectacle of GenSan's excellence", "Philippine Information Agency", "https://mirror.pia.gov.ph/features/2023/09/07/tuna-festival-a-spectacle-of-gensans-excellence-as-tuna-capital-of-the-ph"),
                new ResearchSource("25th National Tuna Congress in General Santos City, September 3, 2025", "Department of Agriculture", "https://www.da.gov.ph/gallery/25th-national-tuna-congress-in-general-santos-city-september-3-2025/"),
            },
            Confidence: "medium",
            StatusNote: "",
            SourceNote: "",
            Photos: new[]
            {
                new ResearchPhoto("tuna-festival-1.jpg", "", "", "", "", "Tuna Festival in General Santos City."),
                new ResearchPhoto("tuna-festival-2.jpg", "", "", "", "", "Another scene from the Tuna Festival in General Santos City."),
            }),
        new FestivalResearch(
            Name: "Giant Lantern Festival",
            Overview: "The Giant Lantern Festival (Ligligan Parul) is a mid-December competition of giant lanterns in San Fernando, Pampanga. The city is nicknamed the Christmas Capital of the Philippines.",
            History: new[] { "Its roots lie in Bacolor, where a religious activity called lubenas used lanterns about two feet across during the pre-Christmas novena.", "Lanterns grew larger, and each barangay eventually built one large lantern cooperatively.", "Electricity was added in 1931, considered the start of the first festival; the origin year is disputed (1904 or 1908 in other accounts).", "The festival was canceled in 1978 and 1979 during Martial Law.", "Steel-barrel rotors replaced hand-operated switches to control the lights." },
            Highlights: new[] { "Barangays compete with lanterns about 20 feet tall.", "Lanterns use roughly 3,500 to 5,000 bulbs in rotor-controlled patterns.", "Since 2024, at least 30% LED materials are required.", "Held at Robinsons Starmills since 2008.", "Brgy. Bulaon won the 2025 championship." },
            Why: "It continues a Christmas lantern tradition and showcases local craftsmanship.",
            Practical: new[] { "Held in mid-December in San Fernando City, Pampanga.", "Venue since 2008: Robinsons Starmills.", "Recent champions include Dolores, Telabastagan, Santa Lucia, San Nicolas and Bulaon." },
            DidYouKnow: new[] { "Brgy. Dolores won in 2014, 2015, 2016 and 2017.", "The 2020 competition was held as an exhibition only because of COVID-19." },
            Sources: new[]
            {
                new ResearchSource("Giant Lantern Festival", "Wikipedia", "https://en.wikipedia.org/wiki/Giant_Lantern_Festival"),
                new ResearchSource("Christmas lanterns rich in meaning shine at Ligligan Parul in Pampanga", "GMA News", "https://www.gmanetwork.com/news/lifestyle/artandculture/970570/istmas-lanterns-rich-in-meaning-shine-at-ligligan-parul-in-pampanga/story"),
            },
            Confidence: "medium",
            StatusNote: "",
            SourceNote: "The origin year is disputed between sources.",
            Photos: new[]
            {
                new ResearchPhoto("giant-lantern-festival-1.jpg", "Ramon FVelasquez", "CC BY-SA 3.0", "https://creativecommons.org/licenses/by-sa/3.0/", "https://commons.wikimedia.org/wiki/File:WV_banner_San_Fernando_Pampanga_giant_Christmas_lanterns.JPG", "Giant lanterns at the 2012 Ligligan Parul, San Fernando, Pampanga"),
                new ResearchPhoto("giant-lantern-festival-2.jpg", "Ramon FVelasquez", "CC BY-SA 3.0", "https://creativecommons.org/licenses/by-sa/3.0/", "https://commons.wikimedia.org/wiki/File:GLFjf1503_02.JPG", "Giant lantern at the 2012 Giant Lantern Festival"),
            }),
        new FestivalResearch(
            Name: "Belenismo sa Tarlac",
            Overview: "Belenismo sa Tarlac is an annual Christmas competition of nativity scenes (belen) displayed across Tarlac. Tarlac promotes itself as the Belen Capital of the Philippines.",
            History: new[] { "Dr. Isa Cojuangco Suntay and her mother, Isabel Cojuangco Suntay, began it with a dream to make Tarlac the Belen Capital of the Philippines (Philippine Star, 2018).", "The festival started in 2007 and has Department of Tourism accreditation (Daily Tribune).", "The 18th edition opened on November 4, 2025, with 52 participants." },
            Highlights: new[] { "Nativity scenes from large displays to small dioramas, shown across the province.", "Entries made of recycled and local materials such as bamboo, water hyacinth and native fans.", "Participants registered as early as June for the 2018 edition.", "Notable 2018 entries included an egg-shaped belen of native fans by 14-year-old Joseph Anton Cruz." },
            Why: "It promotes the Christmas tradition of belen-making and Tarlac's title as Belen Capital of the Philippines.",
            Practical: new[] { "Opens in early November (November 4 in 2025) and runs into the Christmas season.", "Belens are displayed across Tarlac province." },
            DidYouKnow: new[] { "The 2018 belen by the House of Cruz was made of native fans.", "San Clemente's 2018 entry was a Tower of London-inspired belen made of bamboo, recycled soda bottles, banig and bilaos." },
            Sources: new[]
            {
                new ResearchSource("18th Belenismo sa Tarlac", "Daily Tribune", "https://tribune.net.ph/amp/story/2025/11/05/18th-belenismo-sa-tarlac"),
                new ResearchSource("The Belenismo tradition", "Philippine Star", "https://www.philstar.com/allure/2018/12/23/1879143/belenismo-tradition"),
            },
            Confidence: "medium",
            StatusNote: "",
            SourceNote: "The 2025 edition opened on November 4 (Tribune), so the season starts in early November.",
            Photos: new[]
            {
                new ResearchPhoto("belenismo-sa-tarlac-1.jpg", "", "", "", "", "Belenismo sa Tarlac in Tarlac."),
                new ResearchPhoto("belenismo-sa-tarlac-2.jpg", "", "", "", "", "Another scene from Belenismo sa Tarlac in Tarlac."),
            }),
        new FestivalResearch(
            Name: "Simbang Gabi",
            Overview: "Simbang Gabi is a series of nine early-morning or night Masses celebrated by Filipino Catholics from December 16 to 24 before Christmas. The last Mass is called Misa de Gallo (Rooster's Mass).",
            History: new[] { "Philippine Star dates the practice to 1669, in the early Spanish colonial period.", "Priests scheduled Masses early in the morning so farmers could attend before working in the midday heat.", "This replaced the evening Christmas novenas, when farmers were often too tired to attend.", "Other accounts give 1668 and a Mexican missionary origin, so accounts differ." },
            Highlights: new[] { "Nine consecutive Masses from December 16 to 24.", "Churchyard stalls sell bibingka and puto bumbong with tsokolate or salabat.", "Mass times vary by parish, from 11 p.m. or midnight to 4 or 5 a.m.", "Many believe that completing all nine Masses brings a petition true." },
            Why: "It is a Catholic Advent devotion in preparation for the birth of Jesus Christ at Christmas.",
            Practical: new[] { "December 16 to 24 each year, nationwide.", "Times differ by parish." },
            DidYouKnow: new[] { "Many people now buy the foods to take home rather than eating them at the church.", "The final Mass on December 24 is called Misa de Gallo." },
            Sources: new[]
            {
                new ResearchSource("Christmas in the Philippines: why Simbang Gabi is an important Filipino tradition", "Philippine Star", "https://www.philstar.com/lifestyle/2023/12/15/2318642/christmas-philippines-why-simbang-gabi-important-filipino-tradition"),
            },
            Confidence: "medium",
            StatusNote: "",
            SourceNote: "Sources give 1668 or 1669 as the origin year.",
            Photos: new[]
            {
                new ResearchPhoto("simbang-gabi-1.jpg", "Avito C. Dalan for the Philippine News Agency", "Public domain (PD-PhilippinesGov)", "https://commons.wikimedia.org/wiki/Template:PD-PhilippinesGov/en", "https://commons.wikimedia.org/wiki/File:Simbang_Gabi_Baclaran_Church_Dec_16_2018.jpg", "Faithful heading to Baclaran Church, Parañaque, at dawn on December 16, 2018 for Simbang Gabi"),
                new ResearchPhoto("simbang-gabi-2.jpg", "LMP 2001", "CC BY-SA 4.0", "https://creativecommons.org/licenses/by-sa/4.0/", "https://commons.wikimedia.org/wiki/File:Manila_Cathedral_Simbang_Gabi_2024-12-20.jpg", "Simbang Gabi at the Manila Cathedral, December 20, 2024"),
            }),
        new FestivalResearch(
            Name: "UP Lantern Parade",
            Overview: "The UP Lantern Parade is an annual December event at the University of the Philippines Diliman, Quezon City, with lantern floats, performances and a lantern competition. Other UP units hold their own versions.",
            History: new[] { "It began in 1922, recalling the Spanish-era practice of carrying lanterns to early morning Christmas Masses (misa de gallo).", "UP President Jorge Bocobo institutionalized it in 1934 so students could have a lively activity before the year ended.", "Early parades started at the University Quadrangle on the old Manila campus.", "After the move to Diliman in 1949, it continued on the new campus; a 1969 activist motif made it a protest venue, and it was suspended from 1970 to 1976 and revived in 1977.", "In 1998 it moved to Luneta Park for the Philippine Centennial." },
            Highlights: new[] { "Lantern competition among colleges and student groups.", "Floats, costumes, music and dance.", "2023 lantern winners: College of Architecture, College of Science, and College of Social Work and Community Development.", "Lanterns limited to 10 by 10 feet and recycled-material prizes from 2005 to 2011." },
            Why: "It is a university Christmas tradition rooted in the Filipino lantern custom, and it has also been a venue for social commentary.",
            Practical: new[] { "Held in December at UP Diliman, Quezon City.", "The exact date is announced each year by the university." },
            DidYouKnow: new[] { "The 2023 UP-wide theme was 'Cultural Kaleidoscope: Celebrating Cultural Diversity in Lanterns'.", "The 2023 UP Diliman parade was titled Paligsahan at Parada ng mga Parol, with the theme 'Panibagong Lakas'." },
            Sources: new[]
            {
                new ResearchSource("The Christmas tradition at UP Diliman", "University of the Philippines Diliman", "https://upd.edu.ph/the-christmas-tradition-at-up-diliman/"),
                new ResearchSource("Cultural Kaleidoscope: UP community celebrates holidays with lantern parades", "University of the Philippines", "https://up.edu.ph/cultural-kaleidoscope-up-community-celebrates-holidays-with-lantern-parades/"),
            },
            Confidence: "high",
            StatusNote: "",
            SourceNote: "",
            Photos: new[]
            {
                new ResearchPhoto("up-lantern-parade-1.jpg", "Kej Andrés (Ryomaandres)", "CC BY-SA 4.0", "https://creativecommons.org/licenses/by-sa/4.0/", "https://commons.wikimedia.org/wiki/File:UP_Lantern_Parade_1.jpg", "UP Lantern Parade, December 17, 2025"),
                new ResearchPhoto("up-lantern-parade-2.jpg", "Kej Andrés (Ryomaandres)", "CC BY-SA 4.0", "https://creativecommons.org/licenses/by-sa/4.0/", "https://commons.wikimedia.org/wiki/File:UP_Lantern_Parade_5.jpg", "Lantern at the UP Lantern Parade, December 17, 2025"),
            }),
        new FestivalResearch(
            Name: "Eid'l Fitr",
            Overview: "Eid'l Fitr marks the end of Ramadan, the month of fasting, on the first day of Shawwal in the Islamic calendar. In the Philippines it is a regular national holiday, and Filipino Muslims observe it with congregational prayer, charity and family and community feasts.",
            History: new[] { "Republic Act No. 9177 (2002) declared Eidul Fitr a national holiday and listed it among the movable regular holidays in the Administrative Code.", "The law allows the date to follow the Islamic (Hijra) lunar calendar or astronomical calculation, whichever is more practical.", "Each year the President proclaims the specific date, on the recommendation of the National Commission on Muslim Filipinos (NCMF).", "For 2026, Proclamation No. 1189 (March 12, 2026) declared Friday, March 20, a regular holiday; the NCMF had proposed March 20 or 21.", "The Bangsamoro Darul-Ifta' later said the crescent moon had not been sighted, so the celebration moved to March 21." },
            Highlights: new[] { "Congregational prayer at mosques and open grounds, such as near the Salam Grand Green Mosque in Culiat, Quezon City, in 2026.", "Giving to charity and showing compassion are stressed after the fasting month.", "Family and community feasts with traditional dishes; Arab News names linigil, a coconut stew, among Maguindanaon and other Mindanao dishes.", "Tausug, Sama and Yakan communities add their own dishes." },
            Why: "It celebrates the end of Ramadan, a month of worship, fasting, reflection and giving.",
            Practical: new[] { "The date moves yearly with the lunar calendar: March 20, 2026 was the national holiday; the Bangsamoro observed March 21.", "Declared by presidential proclamation each year on NCMF recommendation.", "Nationwide regular holiday, with prayers held in Mindanao and Metro Manila." },
            DidYouKnow: new[] { "The holiday date can differ by region when the crescent moon is not sighted.", "The 2027 date has not been proclaimed yet." },
            Sources: new[]
            {
                new ResearchSource("Republic Act No. 9177", "Lawphil", "https://lawphil.net/statutes/repacts/ra2002/ra_9177_2002.html"),
                new ResearchSource("Proclamation No. 1189, s. 2026", "Malacañang via Lawphil", "https://lawphil.net/executive/proc/proc2026/proc_1189_2026.html"),
                new ResearchSource("Marcos urges Filipinos: practice humility, charity beyond Eid'l Fitr", "Philippine Star", "https://www.philstar.com/headlines/2026/03/21/2515870/marcos-urges-filipinos-practice-humility-charity-beyond-eidl-fitr"),
                new ResearchSource("Filipino Muslims mark Eid with prayer, tradition and community feasts", "Arab News", "https://www.arabnews.com/node/2645109/amp"),
            },
            Confidence: "high",
            StatusNote: "",
            SourceNote: "",
            Photos: new[]
            {
                new ResearchPhoto("eid-l-fitr-1.jpg", "FroyR", "CC BY-SA 4.0", "https://creativecommons.org/licenses/by-sa/4.0/", "https://commons.wikimedia.org/wiki/File:Eid_Al_Fitr.jpg", "Eid al-Fitr celebration in the Philippines (per the file description; photo dated April 2023)"),
            }),
        new FestivalResearch(
            Name: "Eid'l Adha",
            Overview: "Eid'l Adha, the Feast of Sacrifice, is observed on the tenth day of Zhul Hijja, the twelfth Islamic month. In the Philippines it is a regular national holiday, observed by Filipino Muslims with prayer, sacrifice of animals and shared meals.",
            History: new[] { "Republic Act No. 9177 (2002) first made Eidul Adha a regional holiday in the Autonomous Region in Muslim Mindanao.", "Republic Act No. 9849 declared the tenth of Zhul Hijja a national holiday and added it to the list of regular holidays; the date is movable.", "The President issues the specific date each year; for 2026, Proclamation No. 1264 declared Wednesday, May 27, a regular holiday nationwide.", "The Bangsamoro government declared May 26 (Day of Arafah) and May 28 (first day of Tashriq) special non-working days, and May 27 a regular non-working day." },
            Highlights: new[] { "Families wake before sunrise for morning prayers.", "After prayers, families offer goats or cows and share the meat with the community.", "Open-house feasts with relatives, neighbors and guests, with contributions in the spirit of bayanihan.", "Dishes among Maguindanaon, Maranao, Tausug, Yakan, Iranun and Sama-Bajau include linigil, sinina, riyandang, kulma and tiyula itum.", "Dudol, a rice flour and coconut milk sweet, is stirred for six to eight hours." },
            Why: "The Arab News feature says the holiday emphasizes sacrifice, gratitude, charity and compassion.",
            Practical: new[] { "The date moves yearly; May 27, 2026 was the national holiday.", "Set each year by proclamation, based on the Islamic calendar and NCMF recommendation.", "BARMM issues its own holiday declaration." },
            DidYouKnow: new[] { "Kulma and tiyula itum were historically reserved for datus and other leaders (Arab News).", "Dudol is traditionally made in quiet, according to the same feature." },
            Sources: new[]
            {
                new ResearchSource("Republic Act No. 9849", "Lawphil", "https://lawphil.net/statutes/repacts/ra2009/ra_9849_2010.html"),
                new ResearchSource("Republic Act No. 9177", "Lawphil", "https://lawphil.net/statutes/repacts/ra2002/ra_9177_2002.html"),
                new ResearchSource("BARMM to observe 3 Islamic holidays", "SunStar", "https://www.sunstar.com.ph/davao/barmm-to-observe-3-islamic-holidays"),
                new ResearchSource("Filipino Muslims mark Eid with prayer, tradition and community feasts", "Arab News", "https://www.arabnews.com/node/2645109/amp"),
            },
            Confidence: "high",
            StatusNote: "",
            SourceNote: "",
            Photos: new[]
            {
                new ResearchPhoto("eid-l-adha-1.jpg", "LadyPinayForever", "CC0 1.0", "https://creativecommons.org/publicdomain/zero/1.0/", "https://commons.wikimedia.org/wiki/File:Eid_al-Adha_in_Cebu_Province_04.jpg", "Muslims at prayer during Eid al-Adha, Cebu Province, May 27, 2026"),
                new ResearchPhoto("eid-l-adha-2.jpg", "LadyPinayForever", "CC0 1.0", "https://creativecommons.org/publicdomain/zero/1.0/", "https://commons.wikimedia.org/wiki/File:Eid_al-Adha_in_Cebu_Province_05.jpg", "Women celebrating Eid al-Adha, Cebu Province, May 27, 2026"),
            }),
        new FestivalResearch(
            Name: "Mawlid (Maulid un-Nabi)",
            Overview: "Mawlid, or Maulid un-Nabi, marks the birth of the Prophet Muhammad on the 12th of Rabi' al-Awwal. In the Philippines it is a Muslim legal holiday observed in areas with large Muslim populations, not a nationwide regular holiday.",
            History: new[] { "Presidential Decree No. 291 (1973) recognized Muslim holidays, including Maulod-en-Nabi (12th of Rabi' al-Awwal), for official observance in listed provinces and cities.", "The Code of Muslim Personal Laws (Presidential Decree No. 1083) also recognizes Maulidin Nabi as a legal Muslim holiday.", "A USM page lists observing provinces such as Maguindanao, Lanao del Sur, Sulu, Tawi-Tawi and Basilan, and cities such as Marawi, Zamboanga, Iligan and Pagadian (2018 list).", "The President may extend the holiday to other areas by proclamation, and Muslim government employees elsewhere may be excused from work.", "In 2025 the NCMF memorandum of August 25 set Friday, September 5 as the holiday." },
            Highlights: new[] { "Prayers at mosques.", "Time with family and relatives.", "Government offices suspended in covered areas; Muslim employees excused elsewhere." },
            Why: "Muslims commemorate the birth of the Prophet Muhammad.",
            Practical: new[] { "The date follows the Islamic lunar calendar (12 Rabi' al-Awwal) and is announced yearly by the NCMF.", "Past dates: November 20, 2018 and September 5, 2025.", "Legal holiday in listed Muslim areas, not a nationwide regular holiday." },
            DidYouKnow: new[] { "PD 291 lists the date twice, as Eid-e-Milad-un Nabi and Maulod-en-Nabi.", "Manila Bulletin cites the Code of Muslim Personal Laws as 'PD 1063'; the code is PD 1083." },
            Sources: new[]
            {
                new ResearchSource("Recognizing Muslim holidays (Presidential Decree No. 291)", "Digest.ph", "https://www.digest.ph/laws/recognizing-muslim-holidays-and-providing-for-the-implementation"),
                new ResearchSource("Muslim Holiday: Maulidun Nabi", "University of Southern Mindanao", "https://www.usm.edu.ph/?p=56"),
                new ResearchSource("Muslims in Zamboanga Peninsula celebrate Mauluddin Nabi", "Manila Bulletin", "https://mb.com.ph/2025/09/05/muslims-in-zamboanga-peninsula-celebrate-mauluddin-nabi"),
            },
            Confidence: "medium",
            StatusNote: "",
            SourceNote: "Sources show Maulid is a legal holiday in specified provinces and cities rather than nationwide.",
            Photos: new[]
            {
                new ResearchPhoto("maulid-un-nabi-1.jpg", "", "", "", "", "Mawlid (Maulid un-Nabi) in the Philippines."),
            }),
    };
}
