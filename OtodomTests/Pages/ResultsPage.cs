using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using Aquality.Selenium.Browsers;
using OpenQA.Selenium;

namespace OtodomTests.Pages
{
    public class ResultsPage : Form
    {
        private readonly String resultsPageUrl = "https://www.otodom.pl/pl/wyniki/";

        private readonly ITextBox priceResult = ElementFactory.GetTextBox(By.XPath("(//article//span[@data-sentry-element='MainPrice'])[1]"), "Price Result");
        private readonly ITextBox searchingResult = ElementFactory.GetTextBox(By.XPath("//h1[@data-cy='search-listing.heading']"), "Searching Result Header");
        private readonly ITextBox apartSize = ElementFactory.GetTextBox(By.XPath("(//dd[.//span[contains(normalize-space(), 'm²')]]/span)[1]"), "Apartment Size");

        public ResultsPage() : base(By.TagName("body"), "Results Page") { }

        public ITextBox getSearchingResult()
        {
            return searchingResult;
        }

        public ITextBox getPriceResult()
        {
            return priceResult;
        }

        public ITextBox getApartSizes()
        {
            return apartSize;
        }
    }
}
