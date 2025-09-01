using System;
using System.IO;
using NUnit.Framework;
using OpenQA.Selenium;

namespace Tmdb.Tests.Utils
{
    public static class Screenshotter
    {
        public static void Save(IWebDriver driver, string name)
        {
            try
            {
                var ss = ((ITakesScreenshot)driver).GetScreenshot();
                var dir = Path.Combine(TestContext.CurrentContext.WorkDirectory, "Screenshots");
                Directory.CreateDirectory(dir);
                var fname = $"{DateTime.Now:yyyyMMdd_HHmmss}_{San(name)}.png";
                var path = Path.Combine(dir, fname);
                ss.SaveAsFile(path);
                TestContext.AddTestAttachment(path);
            }
            catch
            {
                // best effort; not critical for test results
            }
        }
        static string San(string s) => string.Join("_", s.Split(Path.GetInvalidFileNameChars()));
    }
}
