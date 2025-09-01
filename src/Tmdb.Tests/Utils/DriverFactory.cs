using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace Tmdb.Tests.Utils
{
    public static class DriverFactory
    {
        public static IWebDriver Create()
        {
            var options = new ChromeOptions();
            if (Config.Headless) options.AddArgument("--headless=new");
            options.AddArgument("--window-size=1600,1200");
            options.AddArgument("--disable-gpu");
            options.AddArgument("--no-sandbox");
            return new ChromeDriver(options);
        }
    }
}
