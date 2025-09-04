using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace Tmdb.Tests.Pages
{
    public abstract class BasePage
    {
        protected readonly IWebDriver Driver;
        protected readonly WebDriverWait Wait;

        protected BasePage(IWebDriver driver)
        {
            Driver = driver;
            Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
        }

        protected IWebElement El(By by) => Wait.Until(d =>
        {
            try
            {
                var e = d.FindElement(by);
                return e.Displayed ? e : null;
            }
            catch (NoSuchElementException) { return null; }
            catch (StaleElementReferenceException) { return null; }
        });

        protected void Click(By by) => El(by).Click();
        protected void Type(By by, string text, bool clear = true)
        {
            var e = El(by);
            if (clear) e.Clear();
            e.SendKeys(text);
        }
    }
}
