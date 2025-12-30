using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using Aquality.Selenium.Browsers;
using OpenQA.Selenium;
using OtodomTests.Hooks;
using OtodomTests.Interfaces;

namespace OtodomTests.Pages
{
    public class ResultsPage : Form, IResultsPage
    {
        private readonly string resultsPageUrl = TestData.ResultsPageUrl;

        private readonly ITextBox priceResult = ElementFactory.GetTextBox(By.XPath("(//article//span[@data-sentry-element='MainPrice'])[1]"), "Price Result");
        private readonly ITextBox searchingResult = ElementFactory.GetTextBox(By.XPath("//h1[@data-cy='search-listing.heading']"), "Searching Result Header");
        private readonly ITextBox apartSize = ElementFactory.GetTextBox(By.XPath("(//dd[.//span[contains(normalize-space(), 'm²')]]/span)[1]"), "Apartment Size");

        public ResultsPage() : base(By.TagName("body"), "Results Page") { }
        public void Open()
        { AqualityServices.Browser.GoTo(resultsPageUrl); }

        public void ClosePage()
        { AqualityServices.Browser.Quit(); }
        public ITextBox GetSearchingResult()
        {
            return searchingResult;
        }

        public ITextBox GetPriceResult()
        {
            return priceResult;
        }

        public ITextBox GetApartSizes()
        {
            return apartSize;
        }
    }
}
