using NUnit.Framework;
using OtodomTests.Hooks;
using OtodomTests.Pages;
using Reqnroll;
using System.Globalization;
using System.Text.RegularExpressions;

namespace OtodomTests.Steps
{
    [Binding]
    public class OtodomSearchingAutoTests
    {
        private readonly MainPage mainPage;
        private readonly LoginPage loginPage;
        private readonly OfferPage offerPage;
        private readonly ResultsPage resultsPage;

        int priceMin = TestData.MinPrice;
        int priceMax = TestData.MaxPrice;
        int surfaceMin = TestData.MinArea;
        int surfaceMax = TestData.MaxArea;
        int roomsCount = TestData.RoomsCount;

        String username = TestData.Username;
        String password = TestData.Password;

        public OtodomSearchingAutoTests(

            MainPage mainPage,
            LoginPage loginPage,
            ResultsPage resultsPage,
            OfferPage offerPage)
        {
            this.mainPage = mainPage;
            this.loginPage = loginPage;
            this.resultsPage = resultsPage;
            this.offerPage = offerPage;
        }

        [Given(@"I am logged in the Otodom MP")]
        public void GivenIAmLoggedInTheOtodomMP()
        {
            mainPage.Open();
            mainPage.GetMainPageURL();
            mainPage.ClickCookiesAccept();
            mainPage.ClickMyAccountBtn();
            loginPage.SetUsername(username);
            loginPage.SetPassword(password);
            loginPage.ClickLoginButton();
        }

        [When(@"I filled in a search panel and clicked a search button")]
        public void WhenIFilledInASearchPanelAndClickedASearchButton()
        {
            mainPage.ClickApartmentsDropdown();
            mainPage.ClickChooseApartments();
            mainPage.ClickTransactionsDropdown();
            mainPage.ClickChooseTransactions();
            mainPage.ClickCityField();
            mainPage.ClickLocalizationDropdown();
            mainPage.ClickMazowieckieWojewodstwo();
            mainPage.ClickWarszawPickingUp();
            mainPage.ClickConfirmChosenCity();
            mainPage.ClickPriceMinField();
            mainPage.SetPriceMinField(priceMin.ToString());
            mainPage.SetPriceMaxField(priceMax.ToString());
            mainPage.ClickDistanceDropdown();
            mainPage.ClickChooseDistance();
            mainPage.ClickApartmentsSearchButton();
            mainPage.ClickModalClose();
        }

        [Then(@"I see that a price result is in the selected range")]
        public void ThenISeeThatAPriceResultIsInTheSelectedRange()
        {
            var tempoPrice = resultsPage.GetPriceResult();
            String price = tempoPrice.Text;
            var varPrice = Regex.Replace(price, @"[^\d]", "");
            int cleanPrice = int.Parse(varPrice, CultureInfo.InvariantCulture);
            Assert.That(cleanPrice, Is.InRange(priceMin, priceMax));

            Assert.That(resultsPage.GetSearchingResult().State.IsDisplayed, Is.True);
        }

        [When(@"I set a surface areas")]
        public void WhenISetASurfaceAreas()
        {
            mainPage.ClickPriceMinField();
            mainPage.ClearPriceMinField();
            mainPage.ClearPriceMaxField();
            mainPage.SetSurfaceMinField(surfaceMin.ToString());
            mainPage.SetSurfaceMaxField(surfaceMax.ToString());
            mainPage.ClickApartmentsSearchButton();

        }
        [Then(@"I see that surface areas are in the selected range")]
        public void ThenISeeThatSurfaceAreasAreInTheSelectedRange()
        {
            var tempoSize = resultsPage.GetApartSizes();
            string size = tempoSize.Text;
            var varSize = size.Replace("m²", "").Trim();
            double cleanSize = double.Parse(varSize, CultureInfo.InvariantCulture);
            Assert.That(cleanSize, Is.InRange(Convert.ToDouble(surfaceMin), Convert.ToDouble(surfaceMax)));
        }

        [When(@"I open the offer")]
        public void WhenIOpenTheOffer()
        {
            mainPage.ClickRoomsCount();
            mainPage.ClickApartmentsSearchButton();
            mainPage.ClickOfferPickingUp();
        }

        [Then(@"I see that price and rooms and surface are valid")]
        public void ThenISeeThatPriceAndRoomsAndSurfaceAreValid()
        {
            var tempoPrice = offerPage.GetPriceOutput();
            String price = tempoPrice.Text;
            var varPrice = Regex.Replace(price, @"[^\d]", "");
            int cleanPrice = int.Parse(varPrice, CultureInfo.InvariantCulture);
            Assert.That(cleanPrice, Is.InRange(priceMin, priceMax));

            var tempoRooms = offerPage.GetRoomsOutput();
            String rooms = tempoRooms.Text;
            int cleanRooms = int.Parse(rooms, CultureInfo.InvariantCulture);
            Assert.That(cleanRooms, Is.EqualTo(roomsCount));

            var tempoSize = offerPage.GetSurfaceOutput();
            string size = tempoSize.Text;
            var varSize = size.Replace("m²", "").Trim();
            double cleanSize = double.Parse(varSize, CultureInfo.InvariantCulture);
            Assert.That(cleanSize, Is.InRange(Convert.ToDouble(surfaceMin), Convert.ToDouble(surfaceMax)));
        }
    }
}
