using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using Aquality.Selenium.Browsers;
using OpenQA.Selenium;

namespace OtodomTests.Pages
{
    public class LoginPage : Form
    {

        private readonly String loginPageUrl = "https://login.otodom.pl/";

        private readonly ITextBox username = ElementFactory.GetTextBox(By.XPath("//input[@id='username' and @name='username']"), "Username");
        private readonly ITextBox password = ElementFactory.GetTextBox(By.XPath("//input[@id='password' and @name='password']"), "Password");
        private readonly IButton loginButton = ElementFactory.GetButton(By.XPath("//button[@id='Login' and @data-testid='login-submit-button']"), "Login button");

        public LoginPage() : base(By.TagName("body"), "Login Page") { }

        public void setUsername(String usernameValue)
        {
            username.ClearAndType(usernameValue);
        }

        public void setPassword(String passwordValue)
        {
            password.ClearAndType(passwordValue);
        }

        public void clickLoginButton()
        {
            loginButton.Click();
        }

    }
}
