using Aquality.Selenium.Browsers;
using Aquality.Selenium.Elements.Interfaces;
using NUnit.Framework;
using OtodomTests.Pages;
using Reqnroll;
using System.Globalization;
using System.Text.RegularExpressions;


namespace OtodomTests.Steps
{
    [Binding]
    public class OtodomAutoTests
    {

        private MainPage mainPage;
        private LoginPage loginPage;
        private ResultsPage resultsPage;
        private OfferPage offerPage;

        int priceMin = 1;
        int priceMax = 10000;
        int surfaceMin = 40;
        int surfaceMax = 80;
        int roomsCount = 2;

        String cityName = "Warszawa";
        String username = "ilya.suhaka@kaseya.com";
        String password = "Warhammer41k./";

        [Given(@"I open the Otodom MP")]
        public void GivenIOpenTheOtodomMP()
        {
            mainPage = new MainPage();
        }

        [When(@"I opened the Otodom MP")]
        public void WhenIOpenedTheOtodomMP()
        {
            AqualityServices.Browser.GoTo(mainPage.getMainPageURL());
            mainPage.clickCookiesAccept();
        }

        [Then(@"I see that the Otodom main page is opened")]
        public void ThenISeeThatTheOtodomMainPageIsOpened()
        {
            IButton searsearchButton = mainPage.getSearchBtn();
            Assert.That(searsearchButton.State.IsDisplayed, Is.True);
        }

        [When(@"I click My Account button")]
        public void WhenIclickMyAccountButton()
        {
            mainPage.clickMyAccountBtn();

        }

        [When(@"I login")]
        public void WhenIlogin()
        {
            loginPage = new LoginPage();
            loginPage.setUsername(username);
            loginPage.setPassword(password);
            loginPage.clickLoginButton();
        }

        [Then(@"I see that I am logged in")]
        public void ThenISeeThatIAmLoggedIn()
        {
            mainPage.clickMyAccDropdown();
            ITextBox myProfile = mainPage.getMyProfile();
            Assert.That(myProfile.State.IsDisplayed, Is.True);
            IButton searsearchButton = mainPage.getSearchBtn();
            Assert.That(searsearchButton.State.IsDisplayed, Is.True);
        }

        [When(@"I filled in a search panel and clicked a search button")]
        public void WhenIFilledInASearchPanelAndClickedASearchButton()
        {
            mainPage.clickApartmentsDropdown();
            mainPage.clickChooseApartments();
            mainPage.clickTransactionsDropdown();
            mainPage.clickChooseTransactions();
            mainPage.clickCityField();
            mainPage.clickLocalizationDropdown();
            mainPage.clickMazowieckieWojewodstwo();
            mainPage.clickWarszawPickingUp();
            mainPage.clickConfirmChosenCity();
            mainPage.clickPriceMinField();
            mainPage.setPriceMinField(priceMin.ToString());
            mainPage.setPriceMaxField(priceMax.ToString());
            mainPage.clickDistanceDropdown();
            mainPage.clickChooseDistance();
            mainPage.clickApartmentsSearchButton();
            mainPage.clickModalClose();
        }

        [Then(@"I see that a price result is in the selected range")]
        public void ThenISeeThatAPriceResultIsInTheSelectedRange()
        {
            resultsPage = new ResultsPage();
            var tempoPrice = resultsPage.getPriceResult();
            String price = tempoPrice.Text;
            var varPrice = Regex.Replace(price, @"[^\d]", "");
            int cleanPrice = int.Parse(varPrice, CultureInfo.InvariantCulture);
            Assert.That(cleanPrice, Is.InRange(priceMin, priceMax));

            Assert.That(resultsPage.getSearchingResult().State.IsDisplayed, Is.True);
        }

        [When(@"I set a surface areas")]
        public void WhenISetASurfaceAreas()
        {
            mainPage.clickPriceMinField();
            mainPage.clearPriceMinField();
            mainPage.clearPriceMaxField();
            mainPage.setSurfaceMinField(surfaceMin.ToString());
            mainPage.setSurfaceMaxField(surfaceMax.ToString());
            mainPage.clickApartmentsSearchButton();

        }
        [Then(@"I see that surface areas are in the selected range")]
        public void ThenISeeThatSurfaceAreasAreInTheSelectedRange()
        {
            var tempoSize = resultsPage.getApartSizes();
            string size = tempoSize.Text;
            var varSize = size.Replace("m²", "").Trim();
            double cleanSize = double.Parse(varSize, CultureInfo.InvariantCulture);
            Assert.That(cleanSize, Is.InRange(Convert.ToDouble(surfaceMin), Convert.ToDouble(surfaceMax)));
        }

        [When(@"I open the offer")]
        public void WhenIOpenTheOffer()
        {
            mainPage.clickRoomsCount();
            mainPage.clickApartmentsSearchButton();
            mainPage.clickOfferPickingUp();
        }

        [Then(@"I see that price and rooms and surface are valid")]
        public void ThenISeeThatPriceAndRoomsAndSurfaceAreValid()
        {
            offerPage = new OfferPage();
            var tempoPrice = offerPage.getPriceOutput();
            String price = tempoPrice.Text;
            var varPrice = Regex.Replace(price, @"[^\d]", "");
            int cleanPrice = int.Parse(varPrice, CultureInfo.InvariantCulture);
            Assert.That(cleanPrice, Is.InRange(priceMin, priceMax));

            var tempoRooms = offerPage.getRoomsOutput();
            String rooms = tempoRooms.Text;
            int cleanRooms = int.Parse(rooms, CultureInfo.InvariantCulture);
            Assert.That(cleanRooms, Is.EqualTo(roomsCount));

            var tempoSize = offerPage.getSurfaceOutput();
            string size = tempoSize.Text;
            var varSize = size.Replace("m²", "").Trim();
            double cleanSize = double.Parse(varSize, CultureInfo.InvariantCulture);
            Assert.That(cleanSize, Is.InRange(Convert.ToDouble(surfaceMin), Convert.ToDouble(surfaceMax)));
        }
    }
}
