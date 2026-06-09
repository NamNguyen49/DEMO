using Microsoft.AspNetCore.Http;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace MRDUIUX.Models
{
    public class ConnectionModel
    {
        public static async Task<JObject> fnReadDataBase(string filePath)
        {
            var result = new JObject();

            if (string.IsNullOrWhiteSpace(filePath))
            {
                result["error"] = "File path is null or empty.";
            }

            else if (!File.Exists(filePath))
            {
                result["error"] = $"File not found: {filePath}";
            }
            else
            {
                try
                {
                    using (var reader = new StreamReader(filePath))
                    {
                        var content = await reader.ReadToEndAsync();
                        result = JObject.Parse(content);
                    }
                }
                catch (Exception ex)
                {
                    result["error"] = $"Failed to read/parse file: {ex.Message}";
                }
            }
            return result;
        }

        public static async Task<JObject> fnWriteDataBase(string filePath, JObject data)
        {
            var result = new JObject();
            try
            {
                await File.WriteAllTextAsync(filePath, data.ToString());
                result["ErrCode"] = "1";
            }
            catch (Exception ex)
            {
                result["ErrCode"] = "0";
                result["ErrMsg"] = ex.Message;
            }
            return result;
        }

        public static async Task<object> fnGetHomePageData(JObject model)
        {
            var page = model["PAGE"]?.ToString() ?? "home";
            var dbPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/database/HomePageDB.txt");
            var dbPath_Navbar = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/database/NavBarDB.txt");
            var dbPath_Widget = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/database/WidgetDB.txt");
            var result = new JObject();
            try
            {
                JObject homePageData = await fnReadDataBase(dbPath);
                JObject navbarData = await fnReadDataBase(dbPath_Navbar);
                JObject widgetData = await fnReadDataBase(dbPath_Widget);

                if (homePageData.ContainsKey("error"))
                {
                    result["ErrCode"] = "0";
                    result["ErrMsg"] = (homePageData["error"] ?? "").ToString();
                }
                else if (navbarData.ContainsKey("error"))
                {
                    result["ErrCode"] = "0";
                    result["ErrMsg"] = (navbarData["error"] ?? "").ToString();
                }
                else if (widgetData.ContainsKey("error"))
                {
                    result["ErrCode"] = "0";
                    result["ErrMsg"] = (widgetData["error"] ?? "").ToString();
                }
                else
                {
                    var widgetArr = widgetData["WidGet"] as JArray;
                    var widgetPageData = (widgetArr == null) ? new JArray() : new JArray(
                        widgetArr.Where(x =>
                            (x["page"]?.ToString().Trim().ToLower() == page.ToLower()) ||
                            (x["page"]?.ToString().Trim().ToLower() == "all")
                        )
                    );

                    var dataList = new JObject
                    {
                        ["heroSlidesData"] = homePageData["HeroSection"]?["heroSlidesData"],
                        ["infoPanelData"] = homePageData["HeroSection"]?["infoPanelData"],
                        ["recruitmentData"] = homePageData["HeroSection"]?["recruitmentData"],
                        ["weSectionData"] = homePageData["WeSection"],
                        ["serviceSectionData"] = homePageData["ServiceSection"],
                        ["productSectionData"] = homePageData["ProductSection"],
                        ["whyChooseSectionData"] = homePageData["WhyChooseSection"],
                        ["strategicSectionData"] = homePageData["StrategicSection"],
                        ["certificateSectionData"] = homePageData["CertificateSection"],
                        ["newsSectionData"] = homePageData["NewsSection"],
                        ["footerData"] = navbarData["Footer"],
                        ["WidgetsData"] = widgetPageData
                    };
                    result["ErrCode"] = "1";
                    result["DataList"] = dataList;
                }
            }
            catch (Exception ex)
            {
                result["ErrCode"] = "0";
                result["ErrMsg"] = ex.Message;
            }
            return result;
        }

        public static async Task<object> fnGetHeaderData(JsonObject model)
        {
            var dbPath_Navbar = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/database/NavBarDB.txt");
            var result = new JObject();
            try
            {
                JObject navbarData = await fnReadDataBase(dbPath_Navbar);
                if (navbarData.ContainsKey("error"))
                {
                    result["ErrCode"] = "0";
                    result["ErrMsg"] = (navbarData["error"] ?? "").ToString();
                }
                else
                {
                    var dataList = new JObject
                    {
                        ["headerData"] = navbarData["Header"]
                    };
                    result["ErrCode"] = "1";
                    result["DataList"] = dataList;
                }
            }
            catch (Exception ex)
            {
                result["ErrCode"] = "0";
                result["ErrMsg"] = ex.Message;
            }
            return result;
        }

        public static async Task<object> fnEditHomePageHeroSection(JObject model)
        {
            var heroSlidesData = model["heroSlidesData"] as JArray ?? new JArray();
            var infoPanelData = model["infoPanelData"] as JObject ?? new JObject();
            var recruitmentData = model["recruitmentData"] as JObject ?? new JObject();
            var dbPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/database/HomePageDB.txt");
            var result = new JObject();
            try
            {
                JObject heroSection = await fnReadDataBase(dbPath);
                if (heroSection.ContainsKey("error"))
                {
                    result["ErrCode"] = "0";
                    result["ErrMsg"] = (heroSection["error"] ?? "").ToString();
                }
                else
                {
                    var heroSectionObj = heroSection["HeroSection"] ??= new JObject();
                    var heroSlides = heroSectionObj["heroSlidesData"] as JArray;
                    if (heroSlides == null)
                    {
                        heroSlides = new JArray();
                        heroSectionObj["heroSlidesData"] = heroSlides;
                    }
                    heroSlides.RemoveAll();

                    heroSlides = new JArray(
                        heroSlidesData.Select(sliceItem => new JObject
                        {
                            ["title"] = sliceItem["title"]?.ToString() ?? "",
                            ["description"] = sliceItem["description"]?.ToString() ?? "",
                            ["image"] = sliceItem["image"]?.ToString() ?? "",
                            ["learnMoreLink"] = sliceItem["learnMoreLink"]?.ToString() ?? ""
                        })
                    );

                    heroSectionObj["heroSlidesData"] = heroSlides;
                    heroSectionObj["infoPanelData"] = infoPanelData;
                    heroSectionObj["recruitmentData"] = recruitmentData;

                    // Ghi lại file
                    JObject writeResult = await fnWriteDataBase(dbPath, heroSection);
                    if (writeResult["ErrCode"]?.ToString() == "0")
                    {
                        result["ErrCode"] = "0";
                        result["ErrMsg"] = (writeResult["ErrMsg"] ?? "").ToString();
                    }
                    else
                    {
                        result["ErrCode"] = "1";
                        result["ErrMsg"] = "success";
                    }
                }
            }
            catch (Exception ex)
            {
                result["ErrCode"] = "0";
                result["ErrMsg"] = ex.Message;
            }
            return result;
        }

        public static async Task<object> fnEditHomePageWeSection(JObject model)
        {
            var weSectionData = model as JObject ?? new JObject();
            var weSectionStatsData = model["stats"] as JArray ?? new JArray();
            var dbPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/database/HomePageDB.txt");
            var result = new JObject();
            try
            {
                JObject weSection = await fnReadDataBase(dbPath);
                if (weSection.ContainsKey("error"))
                {
                    result["ErrCode"] = "0";
                    result["ErrMsg"] = (weSection["error"] ?? "").ToString();
                }
                else
                {
                    var weSectionObj = weSection["WeSection"] ??= new JObject();
                    var weSectionStats = weSectionObj["stats"] as JArray;
                    if (weSectionStats == null)
                    {
                        weSectionStats = new JArray();
                        weSectionObj["stats"] = weSectionStats;
                    }
                    weSectionStats.RemoveAll();

                    weSectionStats = new JArray(
                        weSectionStatsData.Select(statsItem => new JObject
                        {
                            ["iconClass"] = statsItem["iconClass"]?.ToString() ?? "",
                            ["value"] = statsItem["value"]?.ToString() ?? "",
                            ["title"] = statsItem["title"]?.ToString() ?? "",
                            ["description"] = statsItem["description"]?.ToString() ?? ""
                        })
                    );

                    weSectionObj["title"] = weSectionData["title"];
                    weSectionObj["subtitle"] = weSectionData["subtitle"];
                    weSectionObj["mainContent"] = weSectionData["mainContent"];
                    weSectionObj["linkText"] = weSectionData["linkText"];
                    weSectionObj["linkUrl"] = weSectionData["linkUrl"];
                    weSectionObj["stats"] = weSectionStats;

                    // Ghi lại file
                    JObject writeResult = await fnWriteDataBase(dbPath, weSection);
                    if (writeResult["ErrCode"]?.ToString() == "0")
                    {
                        result["ErrCode"] = "0";
                        result["ErrMsg"] = (writeResult["ErrMsg"] ?? "").ToString();
                    }
                    else
                    {
                        result["ErrCode"] = "1";
                        result["ErrMsg"] = "success";
                    }
                }
            }
            catch (Exception ex)
            {
                result["ErrCode"] = "0";
                result["ErrMsg"] = ex.Message;
            }
            return result;
        }

        public static async Task<object> fnEditHomePageServiceSection(JObject model)
        {
            var serviceSectionData = model as JObject ?? new JObject();
            var serviceSectionServicesData = model["services"] as JArray ?? new JArray();
            var dbPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/database/HomePageDB.txt");
            var result = new JObject();
            try
            {
                JObject serviceSection = await fnReadDataBase(dbPath);
                if (serviceSection.ContainsKey("error"))
                {
                    result["ErrCode"] = "0";
                    result["ErrMsg"] = (serviceSection["error"] ?? "").ToString();
                }
                else
                {
                    var serviceSectionObj = serviceSection["ServiceSection"] ??= new JObject();
                    var serviceSectionServices = serviceSectionObj["services"] as JArray;
                    if (serviceSectionServices == null)
                    {
                        serviceSectionServices = new JArray();
                        serviceSectionObj["services"] = serviceSectionServices;
                    }
                    serviceSectionServices.RemoveAll();

                    serviceSectionServices = new JArray(
                        serviceSectionServicesData.Select(servicesItem => new JObject
                        {
                            ["image"] = servicesItem["image"]?.ToString() ?? "",
                            ["title"] = servicesItem["title"]?.ToString() ?? "",
                            ["sub_title"] = servicesItem["sub_title"]?.ToString() ?? "",
                            ["icon"] = servicesItem["icon"]?.ToString() ?? "",
                            ["readMoreLink"] = servicesItem["readMoreLink"]?.ToString() ?? ""
                        })
                    );

                    serviceSectionObj["sectionTitle"] = serviceSectionData["sectionTitle"];
                    serviceSectionObj["sectionSubtitle"] = serviceSectionData["sectionSubtitle"];
                    serviceSectionObj["buttonText"] = serviceSectionData["buttonText"];
                    serviceSectionObj["buttonLink"] = serviceSectionData["buttonLink"];
                    serviceSectionObj["services"] = serviceSectionServices;

                    // Ghi lại file
                    JObject writeResult = await fnWriteDataBase(dbPath, serviceSection);
                    if (writeResult["ErrCode"]?.ToString() == "0")
                    {
                        result["ErrCode"] = "0";
                        result["ErrMsg"] = (writeResult["ErrMsg"] ?? "").ToString();
                    }
                    else
                    {
                        result["ErrCode"] = "1";
                        result["ErrMsg"] = "success";
                    }
                }
            }
            catch (Exception ex)
            {
                result["ErrCode"] = "0";
                result["ErrMsg"] = ex.Message;
            }
            return result;
        }

        public static async Task<object> fnEditHomePageProductSection(JObject model)
        {
            var productSectionData = model as JObject ?? new JObject();
            var productSectionProductsData = model["products"] as JArray ?? new JArray();
            var dbPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/database/HomePageDB.txt");
            var result = new JObject();
            try
            {
                JObject productSection = await fnReadDataBase(dbPath);
                if (productSection.ContainsKey("error"))
                {
                    result["ErrCode"] = "0";
                    result["ErrMsg"] = (productSection["error"] ?? "").ToString();
                }
                else
                {
                    var productSectionObj = productSection["ProductSection"] ??= new JObject();
                    var productSectionProducts = productSectionObj["products"] as JArray;
                    if (productSectionProducts == null)
                    {
                        productSectionProducts = new JArray();
                        productSectionObj["products"] = productSectionProducts;
                    }
                    productSectionProducts.RemoveAll();

                    productSectionProducts = new JArray(
                        productSectionProductsData.Select(productsItem => new JObject
                        {
                            ["image"] = productsItem["image"]?.ToString() ?? "",
                            ["name"] = productsItem["name"]?.ToString() ?? "",
                            ["specs"] = productsItem["specs"]?.ToString() ?? ""
                        })
                    );

                    productSectionObj["sectionTitle"] = productSectionData["sectionTitle"];
                    productSectionObj["sectionSubtitle"] = productSectionData["sectionSubtitle"];
                    productSectionObj["buttonText"] = productSectionData["buttonText"];
                    productSectionObj["buttonLink"] = productSectionData["buttonLink"];
                    productSectionObj["products"] = productSectionProducts;

                    // Ghi lại file
                    JObject writeResult = await fnWriteDataBase(dbPath, productSection);
                    if (writeResult["ErrCode"]?.ToString() == "0")
                    {
                        result["ErrCode"] = "0";
                        result["ErrMsg"] = (writeResult["ErrMsg"] ?? "").ToString();
                    }
                    else
                    {
                        result["ErrCode"] = "1";
                        result["ErrMsg"] = "success";
                    }
                }
            }
            catch (Exception ex)
            {
                result["ErrCode"] = "0";
                result["ErrMsg"] = ex.Message;
            }
            return result;
        }

        public static async Task<object> fnEditHomePageWhyChooseSection(JObject model)
        {
            var whyChooseSectionData = model as JObject ?? new JObject();
            var whyChooseSectionHeaderData = model["header"] as JObject ?? new JObject();
            var whyChooseSectionImagesData = model["images"] as JObject ?? new JObject();
            var whyChooseSectionStatsData = model["stats"] as JArray ?? new JArray();
            var whyChooseSectionTabsData = model["tabs"] as JArray ?? new JArray();
            var dbPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/database/HomePageDB.txt");
            var result = new JObject();
            try
            {
                JObject whyChooseSection = await fnReadDataBase(dbPath);
                if (whyChooseSection.ContainsKey("error"))
                {
                    result["ErrCode"] = "0";
                    result["ErrMsg"] = (whyChooseSection["error"] ?? "").ToString();
                }
                else
                {
                    var whyChooseSectionObj = whyChooseSection["WhyChooseSection"] ??= new JObject();

                    var whyChooseSectionStats = whyChooseSectionObj["stats"] as JArray;
                    if (whyChooseSectionStats == null)
                    {
                        whyChooseSectionStats = new JArray();
                        whyChooseSectionObj["stats"] = whyChooseSectionStats;
                    }
                    whyChooseSectionStats.RemoveAll();

                    whyChooseSectionStats = new JArray(
                        whyChooseSectionStatsData.Select(statsItem => new JObject
                        {
                            ["number"] = statsItem["number"]?.ToString() ?? "",
                            ["text"] = statsItem["text"]?.ToString() ?? ""
                        })
                    );

                    var whyChooseSectionTabs = whyChooseSectionObj["tabs"] as JArray;
                    if (whyChooseSectionTabs == null)
                    {
                        whyChooseSectionTabs = new JArray();
                        whyChooseSectionObj["tabs"] = whyChooseSectionTabs;
                    }
                    whyChooseSectionTabs.RemoveAll();

                    whyChooseSectionTabs = new JArray(
                        whyChooseSectionTabsData.Select(tabsItem => new JObject
                        {
                            ["id"] = tabsItem["id"]?.ToString() ?? "",
                            ["title"] = tabsItem["title"]?.ToString() ?? "",
                            ["mobileId"] = tabsItem["mobileId"]?.ToString() ?? "",
                            ["description"] = tabsItem["description"]?.ToString() ?? "",
                            ["button_text"] = tabsItem["button_text"]?.ToString() ?? "",
                            ["link"] = tabsItem["link"]?.ToString() ?? ""
                        })
                    );

                    whyChooseSectionObj["header"] = whyChooseSectionHeaderData;
                    whyChooseSectionObj["images"] = whyChooseSectionImagesData;
                    whyChooseSectionObj["stats"] = whyChooseSectionStats;
                    whyChooseSectionObj["tabs"] = whyChooseSectionTabs;

                    // Ghi lại file
                    JObject writeResult = await fnWriteDataBase(dbPath, whyChooseSection);
                    if (writeResult["ErrCode"]?.ToString() == "0")
                    {
                        result["ErrCode"] = "0";
                        result["ErrMsg"] = (writeResult["ErrMsg"] ?? "").ToString();
                    }
                    else
                    {
                        result["ErrCode"] = "1";
                        result["ErrMsg"] = "success";
                    }
                }
            }
            catch (Exception ex)
            {
                result["ErrCode"] = "0";
                result["ErrMsg"] = ex.Message;
            }
            return result;
        }

        public static async Task<object> fnEditHomePageStrategicSection(JObject model)
        {
            var strategicSectionData = model as JObject ?? new JObject();
            var strategicSectionHeaderData = model["header"] as JObject ?? new JObject();
            var strategicSectionImagesData = model["images"] as JObject ?? new JObject();
            var strategicSectionButtonsData = model["buttons"] as JArray ?? new JArray();
            var dbPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/database/HomePageDB.txt");
            var result = new JObject();
            try
            {
                JObject strategicSection = await fnReadDataBase(dbPath);
                if (strategicSection.ContainsKey("error"))
                {
                    result["ErrCode"] = "0";
                    result["ErrMsg"] = (strategicSection["error"] ?? "").ToString();
                }
                else
                {
                    var strategicSectionObj = strategicSection["StrategicSection"] ??= new JObject();

                    var strategicSectionButtons = strategicSectionObj["buttons"] as JArray;
                    if (strategicSectionButtons == null)
                    {
                        strategicSectionButtons = new JArray();
                        strategicSectionObj["buttons"] = strategicSectionButtons;
                    }
                    strategicSectionButtons.RemoveAll();

                    strategicSectionButtons = new JArray(
                        strategicSectionButtonsData.Select(statsItem => new JObject
                        {
                            ["text"] = statsItem["text"]?.ToString() ?? "",
                            ["link"] = statsItem["link"]?.ToString() ?? ""
                        })
                    );

                    strategicSectionObj["header"] = strategicSectionHeaderData;
                    strategicSectionObj["images"] = strategicSectionImagesData;
                    strategicSectionObj["stats"] = strategicSectionButtons;

                    // Ghi lại file
                    JObject writeResult = await fnWriteDataBase(dbPath, strategicSection);
                    if (writeResult["ErrCode"]?.ToString() == "0")
                    {
                        result["ErrCode"] = "0";
                        result["ErrMsg"] = (writeResult["ErrMsg"] ?? "").ToString();
                    }
                    else
                    {
                        result["ErrCode"] = "1";
                        result["ErrMsg"] = "success";
                    }
                }
            }
            catch (Exception ex)
            {
                result["ErrCode"] = "0";
                result["ErrMsg"] = ex.Message;
            }
            return result;
        }

        public static async Task<object> fnEditHomePageCertificateSection(JObject model)
        {
            var certificateSectionData = model as JObject ?? new JObject();
            var certificateSectionHeaderData = model["header"] as JObject ?? new JObject();
            var certificateSectionCertificatesData = model["certificates"] as JArray ?? new JArray();
            var dbPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/database/HomePageDB.txt");
            var result = new JObject();
            try
            {
                JObject certificateSection = await fnReadDataBase(dbPath);
                if (certificateSection.ContainsKey("error"))
                {
                    result["ErrCode"] = "0";
                    result["ErrMsg"] = (certificateSection["error"] ?? "").ToString();
                }
                else
                {
                    var certificateSectionObj = certificateSection["CertificateSection"] ??= new JObject();
                    var certificateSectionCertificates = certificateSectionObj["certificates"] as JArray;
                    if (certificateSectionCertificates == null)
                    {
                        certificateSectionCertificates = new JArray();
                        certificateSectionObj["certificates"] = certificateSectionCertificates;
                    }
                    certificateSectionCertificates.RemoveAll();

                    certificateSectionCertificates = new JArray(
                        certificateSectionCertificatesData.Select(certificatesItem => new JObject
                        {
                            ["id"] = certificatesItem["id"]?.ToString() ?? "",
                            ["imgUrl"] = certificatesItem["imgUrl"]?.ToString() ?? ""
                        })
                    );

                    certificateSectionObj["header"] = certificateSectionHeaderData;
                    certificateSectionObj["certificates"] = certificateSectionCertificates;

                    // Ghi lại file
                    JObject writeResult = await fnWriteDataBase(dbPath, certificateSection);
                    if (writeResult["ErrCode"]?.ToString() == "0")
                    {
                        result["ErrCode"] = "0";
                        result["ErrMsg"] = (writeResult["ErrMsg"] ?? "").ToString();
                    }
                    else
                    {
                        result["ErrCode"] = "1";
                        result["ErrMsg"] = "success";
                    }
                }
            }
            catch (Exception ex)
            {
                result["ErrCode"] = "0";
                result["ErrMsg"] = ex.Message;
            }
            return result;
        }

        public static async Task<object> fnEditHomePageNewsSection(JObject model)
        {
            var newsSectionData = model as JObject ?? new JObject();
            var newsSectionHeaderData = model["header"] as JObject ?? new JObject();
            var newsSectionArticlesData = model["articles"] as JArray ?? new JArray();
            var dbPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/database/HomePageDB.txt");
            var result = new JObject();
            try
            {
                JObject newsSection = await fnReadDataBase(dbPath);
                if (newsSection.ContainsKey("error"))
                {
                    result["ErrCode"] = "0";
                    result["ErrMsg"] = (newsSection["error"] ?? "").ToString();
                }
                else
                {
                    var newsSectionObj = newsSection["NewsSection"] ??= new JObject();
                    var newsSectionArticles = newsSectionObj["articles"] as JArray;
                    if (newsSectionArticles == null)
                    {
                        newsSectionArticles = new JArray();
                        newsSectionObj["articles"] = newsSectionArticles;
                    }
                    newsSectionArticles.RemoveAll();

                    newsSectionArticles = new JArray(
                        newsSectionArticlesData.Select(articlesItem => new JObject
                        {
                            ["id"] = articlesItem["id"]?.ToString() ?? "",
                            ["image"] = articlesItem["image"]?.ToString() ?? "",
                            ["day"] = articlesItem["day"]?.ToString() ?? "",
                            ["month"] = articlesItem["month"]?.ToString() ?? "",
                            ["category"] = articlesItem["category"]?.ToString() ?? "",
                            ["title"] = articlesItem["title"]?.ToString() ?? "",
                            ["excerpt"] = articlesItem["excerpt"]?.ToString() ?? "",
                            ["link"] = articlesItem["link"]?.ToString() ?? ""
                        })
                    );

                    newsSectionObj["header"] = newsSectionHeaderData;
                    newsSectionObj["articles"] = newsSectionArticles;

                    // Ghi lại file
                    JObject writeResult = await fnWriteDataBase(dbPath, newsSection);
                    if (writeResult["ErrCode"]?.ToString() == "0")
                    {
                        result["ErrCode"] = "0";
                        result["ErrMsg"] = (writeResult["ErrMsg"] ?? "").ToString();
                    }
                    else
                    {
                        result["ErrCode"] = "1";
                        result["ErrMsg"] = "success";
                    }
                }
            }
            catch (Exception ex)
            {
                result["ErrCode"] = "0";
                result["ErrMsg"] = ex.Message;
            }
            return result;
        }

        public static async Task<object> fnEditFooter(JObject model)
        {
            var footerAboutData = model["about"] as JObject ?? new JObject();
            var footerContactInfoData = model["contactInfo"] as JArray ?? new JArray();
            var footerQuickLinkData = model["quickLinks"] as JArray ?? new JArray();
            var footerQuestionData = model["question"] as JObject ?? new JObject();
            var footerBottomData = model["bottom"] as JObject ?? new JObject();
            var dbPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/database/NavBarDB.txt");
            var result = new JObject();
            try
            {
                JObject footer = await fnReadDataBase(dbPath);
                if (footer.ContainsKey("error"))
                {
                    result["ErrCode"] = "0";
                    result["ErrMsg"] = (footer["error"] ?? "").ToString();
                }
                else
                {
                    var footerObj = footer["Footer"] ??= new JObject();

                    footerObj["about"] = footerAboutData;
                    footerObj["contactInfo"] = footerContactInfoData;
                    footerObj["quickLinks"] = footerQuickLinkData;
                    footerObj["question"] = footerQuestionData;
                    footerObj["bottom"] = footerBottomData;

                    // Ghi lại file
                    JObject writeResult = await fnWriteDataBase(dbPath, footer);
                    if (writeResult["ErrCode"]?.ToString() == "0")
                    {
                        result["ErrCode"] = "0";
                        result["ErrMsg"] = (writeResult["ErrMsg"] ?? "").ToString();
                    }
                    else
                    {
                        result["ErrCode"] = "1";
                        result["ErrMsg"] = "success";
                    }
                }
            }
            catch (Exception ex)
            {
                result["ErrCode"] = "0";
                result["ErrMsg"] = ex.Message;
            }
            return result;
        }

        public static async Task<object> fnEditHeader(JObject model)
        {
            var HeaderContactsData = model["contacts"] as JArray ?? new JArray();
            var dbPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/database/NavBarDB.txt");
            var result = new JObject();
            try
            {
                JObject header = await fnReadDataBase(dbPath);
                if (header.ContainsKey("error"))
                {
                    result["ErrCode"] = "0";
                    result["ErrMsg"] = (header["error"] ?? "").ToString();
                }
                else
                {
                    var headerObj = header["Header"] ??= new JObject();

                    headerObj["contacts"] = HeaderContactsData;

                    // Ghi lại file
                    JObject writeResult = await fnWriteDataBase(dbPath, header);
                    if (writeResult["ErrCode"]?.ToString() == "0")
                    {
                        result["ErrCode"] = "0";
                        result["ErrMsg"] = (writeResult["ErrMsg"] ?? "").ToString();
                    }
                    else
                    {
                        result["ErrCode"] = "1";
                        result["ErrMsg"] = "success";
                    }
                }
            }
            catch (Exception ex)
            {
                result["ErrCode"] = "0";
                result["ErrMsg"] = ex.Message;
            }
            return result;
        }

        public static async Task<object> fnEditWidget(JObject model)
        {
            var widgetName = (model["name"] ?? "").ToString();
            var widgetDesc = (model["desc"] ?? "").ToString();
            var widgetPage = (model["page"] ?? "").ToString();
            var widgetAction = (model["action"] ?? "").ToString();

            var dbPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/database/WidgetDB.txt");
            var result = new JObject();

            try
            {
                JObject widget = await fnReadDataBase(dbPath) ?? new JObject();
                if (widget.ContainsKey("error"))
                {
                    result["ErrCode"] = "0";
                    result["ErrMsg"] = (widget["error"] ?? "").ToString();
                    return result;
                }

                var widgetArr = widget["WidGet"] as JArray ?? new JArray();
                widget["WidGet"] = widgetArr;

                if (widgetAction == "add")
                {
                    bool exists = widgetArr.Any(x => x["name"]?.ToString().Trim().ToLower() == widgetName.Trim().ToLower());
                    if (exists)
                    {
                        result["ErrCode"] = "0";
                        result["ErrMsg"] = "Widget name already exists!";
                        return result;
                    }

                    JObject newWidget = new JObject
                    {
                        ["name"] = widgetName,
                        ["desc"] = widgetDesc,
                        ["page"] = widgetPage
                    };
                    widgetArr.Add(newWidget);
                    widget["WidGet"] = widgetArr;
                }
                else if (widgetAction == "delete")
                {
                    var item = widgetArr.FirstOrDefault(x => x["name"]?.ToString().Trim().ToLower() == widgetName.Trim().ToLower());
                    if (item == null)
                    {
                        result["ErrCode"] = "0";
                        result["ErrMsg"] = "Widget not found!";
                        return result;
                    }
                    widgetArr.Remove(item);
                    widget["WidGet"] = widgetArr;
                }
                else
                {
                    result["ErrCode"] = "0";
                    result["ErrMsg"] = $"Unknown action '{widgetAction}'!";
                    return result;
                }

                // Ghi lại file
                JObject writeResult = await fnWriteDataBase(dbPath, widget);
                if (writeResult["ErrCode"]?.ToString() == "0")
                {
                    result["ErrCode"] = "0";
                    result["ErrMsg"] = (writeResult["ErrMsg"] ?? "").ToString();
                }
                else
                {
                    result["ErrCode"] = "1";
                    result["ErrMsg"] = "success";
                }
            }
            catch (Exception ex)
            {
                result["ErrCode"] = "0";
                result["ErrMsg"] = ex.Message;
            }

            return result;
        }

        public static async Task<object> fnGetWidgetData(JObject model)
        {
            var dbPath_Widget = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/database/WidgetDB.txt");
            var result = new JObject();
            try
            {
                JObject widgetData = await fnReadDataBase(dbPath_Widget);
                if (widgetData.ContainsKey("error"))
                {
                    result["ErrCode"] = "0";
                    result["ErrMsg"] = (widgetData["error"] ?? "").ToString();
                }
                else
                {
                    var widgetArr = widgetData["WidGet"] as JArray ?? new JArray();
                    // List danh sách các trang
                    var pageMapping = new JObject
                    {
                        ["all"] = "ALL PAGES",
                        ["home"] = "HOME PAGE",
                        ["edithome"] = "EDIT HOME PAGE",
                        ["service"] = "SERVICE PAGE",
                        ["product"] = "PRODUCT PAGE",
                        ["contact"] = "CONTACT PAGE"
                    };
                    // Lấy tất cả phần tử trong database
                    var dataList = new JObject
                    {
                        ["WidgetsData"] = widgetArr,
                        ["PageMapping"] = pageMapping
                    };
                    result["ErrCode"] = "1";
                    result["DataList"] = dataList;
                }
            }
            catch (Exception ex)
            {
                result["ErrCode"] = "0";
                result["ErrMsg"] = ex.Message;
            }
            return result;
        }

        public static async Task<object> fnLoadMeta(string page)
        {
            var dbPath_Meta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/database/MetaDB.txt");
            var result = new JObject();
            try
            {
                JObject metaData = await fnReadDataBase(dbPath_Meta);
                var widgetArr = metaData["Meta"] as JArray ?? new JArray();
                if (metaData.ContainsKey("error"))
                {
                    result["ErrCode"] = "0";
                    result["ErrMsg"] = (metaData["error"] ?? "").ToString();
                }
                else
                {
                    var pageMeta = widgetArr.FirstOrDefault(obj => (obj["Page"]?.ToString() ?? "") == page);
                    result["ErrCode"] = "1";
                    result["Title"] = (pageMeta != null) ? pageMeta["Title"]?.ToString() ?? "" : "";
                    result["Desc"] = (pageMeta != null) ? pageMeta["Desc"]?.ToString() ?? "" : "";
                    result["Image"] = (pageMeta != null) ? pageMeta["Image"]?.ToString() ?? "" : "";
                    result["CanonicalTag"] = (pageMeta != null) ? pageMeta["Canonical"]?.ToString() ?? "" : "";
                    result["Index"] = (pageMeta != null) ? pageMeta["Index"]?.ToString() ?? "" : "";
                    result["Redirect"] = (pageMeta != null) ? pageMeta["Redirect"]?.ToString() ?? "" : "";
                    result["RedirectUrl"] = (pageMeta != null) ? pageMeta["RedirectUrl"]?.ToString() ?? "" : "";
                }
            }
            catch (Exception ex)
            {
                result["ErrCode"] = "0";
                result["ErrMsg"] = ex.Message;
            }
            return result;
        }

        public static async Task<object> fnEditMeta(JObject model)
        {
            var metaPage = (model["page"] ?? "").ToString();
            var metaTitle = (model["title"] ?? "").ToString();
            var metaDesc = (model["desc"] ?? "").ToString();
            var metaImage = (model["image"] ?? "").ToString();
            var metaCanonical = (model["canonical"] ?? "").ToString();
            var metaIndex = (model["index"] ?? "").ToString();
            var metaRedirect = (model["redirect"] ?? "").ToString();
            var metaRedirectUrl = (model["redirectUrl"] ?? "").ToString();

            var dbPath_Meta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/database/MetaDB.txt");
            var result = new JObject();
            try
            {
                JObject meta = await fnReadDataBase(dbPath_Meta);
                if (meta.ContainsKey("error"))
                {
                    result["ErrCode"] = "0";
                    result["ErrMsg"] = (meta["error"] ?? "").ToString();
                }
                else
                {
                    var metaArr = meta["Meta"] as JArray;
                    if (metaArr == null)
                    {
                        metaArr = new JArray();
                        meta["Meta"] = metaArr;
                    }

                    var item = metaArr.FirstOrDefault(x => x["Page"]?.ToString().Trim().ToLower() == metaPage.Trim().ToLower());
                    if (item != null)
                    {
                        item["Title"] = metaTitle;
                        item["Desc"] = metaDesc;
                        item["Image"] = metaImage;
                        item["Canonical"] = metaCanonical;
                        item["Index"] = metaIndex;
                        item["Redirect"] = metaRedirect;
                        item["RedirectUrl"] = metaRedirectUrl;

                        // Ghi lại file
                        JObject writeResult = await fnWriteDataBase(dbPath_Meta, meta);
                        if (writeResult["ErrCode"]?.ToString() == "0")
                        {
                            result["ErrCode"] = "0";
                            result["ErrMsg"] = (writeResult["ErrMsg"] ?? "").ToString();
                        }
                        else
                        {
                            result["ErrCode"] = "1";
                            result["ErrMsg"] = "success";
                        }
                    }
                    else
                    {
                        result["ErrCode"] = "0";
                        result["ErrMsg"] = $"Meta page '{metaPage}' not found!";
                    }
                }
            }
            catch (Exception ex)
            {
                result["ErrCode"] = "0";
                result["ErrMsg"] = ex.Message;
            }
            return result;
        }

        public static async Task<object> fnGetMetaData(JObject model)
        {
            var dbPath_Meta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/database/MetaDB.txt");
            var result = new JObject();
            try
            {
                JObject metaData = await fnReadDataBase(dbPath_Meta);
                if (metaData.ContainsKey("error"))
                {
                    result["ErrCode"] = "0";
                    result["ErrMsg"] = (metaData["error"] ?? "").ToString();
                }
                else
                {
                    var metaArr = metaData["Meta"] as JArray ?? new JArray();
                    // Lấy tất cả phần tử trong database
                    var dataList = new JObject
                    {
                        ["MetaData"] = metaArr
                    };
                    result["ErrCode"] = "1";
                    result["DataList"] = dataList;
                }
            }
            catch (Exception ex)
            {
                result["ErrCode"] = "0";
                result["ErrMsg"] = ex.Message;
            }
            return result;
        }
    }
}