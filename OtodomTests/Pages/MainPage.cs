using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using Aquality.Selenium.Browsers;
using OpenQA.Selenium;

namespace OtodomTests.Pages
{
    public class MainPage : Form
    {
        private readonly String mainPageUrl = "https://www.otodom.pl/";

        private readonly IButton searchButton = ElementFactory.GetButton(By.XPath("//*[@id='search-form-submit']"), "Search Button");
        private readonly IButton myAccountButton = ElementFactory.GetButton(By.XPath("//div[@data-sentry-element='NexusNavUserMenuWrapper']//button[@data-cy='navbar-my-account-button']"), "My Account");

        private readonly IButton myAccDropdown = ElementFactory.GetButton(By.XPath("//div[@data-sentry-element='Container' and @data-sentry-component='UserMenuItem']//a[@data-cy='desktop-nav-user-menu.username']"), "My Account Dropdown");

        private readonly ITextBox myProfile = ElementFactory.GetTextBox(By.XPath("//ul[@role='menu']//span"), "My Profile");

        private readonly IButton apartmentsDropdown = ElementFactory.GetButton(By.XPath("//input[@role='combobox' and @name='estate']/following::button[1]"), "Apartments Dropdown");
        private readonly IButton apartmentsChoose = ElementFactory.GetButton(By.XPath("//div[@role='listbox']//div[@role='option' and @aria-checked='true']"), "Choose Apartments");

        private readonly IButton transactionsDropdown = ElementFactory.GetButton(By.XPath("//input[@id='transaction-dropdown']/following::button[1]"), "Transactions Dropdown");
        private readonly IButton transactionsChoose = ElementFactory.GetButton(By.XPath("//div[@id='transaction-dropdown-controls']//div[@aria-checked='false']"), "Choose Transactions");

        private readonly ITextBox cityField = ElementFactory.GetTextBox(By.XPath("//div[@aria-haspopup='true']//input[@data-cy='search.form.location.button']"), "City Field");
        private readonly IButton localizationDropdown = ElementFactory.GetButton(By.XPath("//div[@role='treeitem' and @id='choose-from-list']//div[@tabindex='-1']"), "Localization Dropdown");
        private readonly IButton mazowieckieWojewodstwo = ElementFactory.GetButton(By.XPath("//div[@id='mazowieckie']//div[@tabindex='0']"), "Choose Mazowieckie Wojewodstwo");
        private readonly IButton warszawPickingUp = ElementFactory.GetButton(By.XPath("//p[text()='Warszawa']"), "Picking Up Warszawa");
        private readonly IButton confirmChosenCity = ElementFactory.GetButton(By.XPath("//div[@role='treeitem']//p[@data-cy='location.listview.parent.item']"), "Confirm Chosen City");

        private readonly ITextBox priceMinField = ElementFactory.GetTextBox(By.XPath("//input[@id='priceMin']"), "Price Min Field");
        private readonly ITextBox priceMaxField = ElementFactory.GetTextBox(By.XPath("//input[@id='priceMax']"), "Price Max Field");

        private readonly IButton modalClose = ElementFactory.GetButton(By.XPath("//button[@aria-label='Close']"), "Modal Close Button");
       
        private readonly ITextBox surfaceMinField = ElementFactory.GetTextBox(By.XPath("//input[@id='areaMin']"), "Surface Min Field");
        private readonly ITextBox surfaceMaxField = ElementFactory.GetTextBox(By.XPath("//input[@id='areaMax']"), "Surface Max Field");

        private readonly IButton offerPickingUp = ElementFactory.GetButton(By.XPath("(//div[@data-sentry-element='ContentContainer'])[1]"), "Picking Up Offer");

        private readonly IButton roomsCount = ElementFactory.GetButton(By.XPath("//label[@for='list-item-TWO']"), "Rooms Count");

        private readonly IButton distanceDropdown = ElementFactory.GetButton(By.XPath("//input[@id='null-distanceradius-dropdown']/following-sibling::div//button[@class='n-referenceinput-button']"), "Distance Dropdown");

        private readonly IButton distanceChoose = ElementFactory.GetButton(By.XPath("//div[@role='option' and @aria-label='+ 5 km']/span[@role='presentation']"), "Choose Distance");

        private readonly IButton apartmentsSearchButton = ElementFactory.GetButton(By.XPath("//button[@id='search-form-submit']"), "Apartments Search Button");

        private readonly IButton cookiesAcceptButton = ElementFactory.GetButton(By.XPath("//button[@id='onetrust-accept-btn-handler']"), "Accept Cookies Button");

        public MainPage() : base(By.TagName("body"), "Main Page") { }

        public String getMainPageURL()
        {
            return mainPageUrl;
        }

        public void clickCookiesAccept()
        {
            cookiesAcceptButton.Click();
            AqualityServices.Browser.WaitForPageToLoad();
        }

        public IButton getSearchBtn()
        {
            return searchButton;
        }
        public void clickMyAccountBtn()
        {
            myAccountButton.Click();
            AqualityServices.Browser.WaitForPageToLoad();
        }

        public void clickMyAccDropdown()
        {
            myAccDropdown.Click();
        }

        public ITextBox getMyProfile()
        {
            return myProfile;
        }

        public void clickApartmentsDropdown()
        {
            apartmentsDropdown.Click();
        }

        public void clickChooseApartments()
        {
            apartmentsChoose.Click();
        }

        public void clickTransactionsDropdown()
        {
            transactionsDropdown.Click();
        }

        public void clickChooseTransactions()
        {
            transactionsChoose.Click();
        }

        public void clickCityField()
        {
            cityField.Click();
            AqualityServices.Browser.WaitForPageToLoad();
        }

        public void clickLocalizationDropdown()
        {
            localizationDropdown.Click();
        }

        public void clickMazowieckieWojewodstwo()
        {
            mazowieckieWojewodstwo.Click();
        }

        public void clickWarszawPickingUp()
        {
            warszawPickingUp.Click();
        }

        public void clickConfirmChosenCity()
        {
            confirmChosenCity.Click();
        }

        public void clickModalClose()
        {
            modalClose.Click();
        }

        public void clickDistanceDropdown()
        {
            distanceDropdown.Click();
        }

        public void clickChooseDistance()
        {
            distanceChoose.Click();
        }

        public void setPriceMinField(String priceMinFieldValue)
        {
            priceMinField.ClearAndType(priceMinFieldValue);
            AqualityServices.Browser.WaitForPageToLoad();
        }

        public void clearPriceMinField()
        {
            priceMinField.Clear();
            AqualityServices.Browser.WaitForPageToLoad();
        }

        public void clickPriceMinField()
        {
            priceMinField.Click();
            AqualityServices.Browser.WaitForPageToLoad();
        }

        public void setPriceMaxField(String priceMaxFieldValue)
        {
            priceMaxField.ClearAndType(priceMaxFieldValue);
            AqualityServices.Browser.WaitForPageToLoad();
        }

        public void clearPriceMaxField()
        {
            priceMaxField.Clear();
            AqualityServices.Browser.WaitForPageToLoad();
        }

        public void setSurfaceMaxField(String surfaceMaxFieldValue)
        {
            surfaceMaxField.ClearAndType(surfaceMaxFieldValue);
            AqualityServices.Browser.WaitForPageToLoad();
        }

        public void setSurfaceMinField(String surfaceMinFieldValue)
        {
            surfaceMinField.ClearAndType(surfaceMinFieldValue);
            AqualityServices.Browser.WaitForPageToLoad();
        }

        public void clickRoomsCount()
        {
            roomsCount.Click();
            AqualityServices.Browser.WaitForPageToLoad();
        }

        public void clickOfferPickingUp()
        {
            offerPickingUp.Click();
            AqualityServices.Browser.WaitForPageToLoad();
        }

        public void clickApartmentsSearchButton()
        {
            apartmentsSearchButton.Click();
            AqualityServices.Browser.WaitForPageToLoad();
        }
    }
}
