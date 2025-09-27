using MarsProjectUpgrade.Utilities;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarsProjectUpgrade.Pages
{
    public class LoginPage
    {
        private readonly IWebDriver driver;
        // private WaitHelpers waitHelpers;
        public LoginPage(IWebDriver driver)
        {
            this.driver = driver;
            //wait = new WaitHelpers(driver);
        }
        private IWebElement EmailAdd => driver.FindElement(By.XPath("//input[@placeholder='Email address']"));
        private IWebElement PassAdd => driver.FindElement(By.XPath("//input[@placeholder='Password']"));
        private IWebElement languageBtn => driver.FindElement(By.XPath("//a[text()='Languages']"));
        private IWebElement SignBtn => driver.FindElement(By.XPath("//button[text()='Login']"));
        private IWebElement AddBtn => driver.FindElement(By.XPath("//div[text()='Add New']"));

        private IWebElement Addlan => driver.FindElement(By.XPath("//input[@placeholder='Add Language']"));
        private IWebElement AddDrpLang => driver.FindElement(By.XPath("//select[@class='ui dropdown'])[4]"));
        private IWebElement AddButton => driver.FindElement(By.XPath("/input[@value='Add']"));
        private IWebElement ClickShare => driver.FindElement(By.XPath("//a[text()='Share Skill']"));
        private IWebElement ClickTitle => driver.FindElement(By.XPath("//input[@placeholder='Write a title to describe the service you provide.']"));
        private IWebElement AddDessc => driver.FindElement(By.XPath("//textarea[@placeholder='Please tell us about any hobbies, additional expertise, or anything else you’d like to add.']"));
        private IWebElement SelectDrop => driver.FindElement(By.Name("categoryId"));
        private IWebElement Tick => driver.FindElement(By.XPath("//input[@tabindex='0']"));
        private IWebElement TickOnlinemode => driver.FindElement(By.XPath("//label[text()='Online']"));
        private IWebElement SElectTrade => driver.FindElement(By.Name("skillTrades"));
        private IWebElement Addskill => driver.FindElement(By.XPath("//input[@placeholder='Add new tag']"));
        private IWebElement Addstatus => driver.FindElement(By.Name("isActive"));
        private IWebElement AddFile => driver.FindElement(By.Id("selectFile"));
        private IWebElement savebtn => driver.FindElement(By.XPath("//input[@value='Save']"));
        private IWebElement ClickProf => driver.FindElement(By.XPath("//a[text()='Profile']"));
        private IWebElement Verifyname => driver.FindElement(By.XPath("//div[@class='title' and text()='Ra Gula']"));
        private IWebElement Mousebtn => driver.FindElement(By.XPath("//div[text()='Manage Requests']"));
        private IWebElement SentBtn => driver.FindElement(By.XPath("//a[text()='Sent Requests']"));
        private IWebElement Verifymessage => driver.FindElement(By.XPath("//h3"));
        private IWebElement ClickEdu => driver.FindElement(By.XPath("//div[@class='ui top attached tabular menu']/a[@data-tab='third']"));
        private IWebElement Clickaddnew => driver.FindElement(By.XPath("//th[@class='right aligned']/div[@class='ui teal button']"));
        private IWebElement Adduniversity => driver.FindElement(By.XPath("//input[@placeholder='College/University Name']"));
        private IWebElement Addcountry => driver.FindElement(By.Name("country"));
        private IWebElement Addtitle => driver.FindElement(By.Name("title"));
        private IWebElement Addyear => driver.FindElement(By.Name("yearOfGraduation"));
        private IWebElement Addbtn => driver.FindElement(By.XPath("//input[@value='Add']"));
        private IWebElement Addskills => driver.FindElement(By.XPath("//div[@class='ui top attached tabular menu']/a[@data-tab='second']"));
        private IWebElement Addnewbtn => driver.FindElement(By.XPath("//th[tclass='right aligned']/div[@class='ui teal button']"));
        private IWebElement Addyourskill => driver.FindElement(By.XPath("//input[@placeholder='Add Skill']"));
        private IWebElement Adddropdownskill => driver.FindElement(By.XPath("//select[@class='ui fluid dropdown']"));
        private IWebElement Addfinalbtn => driver.FindElement(By.XPath("//input[@value='Add']"));
        private IWebElement Addcertificateaward => driver.FindElement(By.XPath("//input[@class='certification-award capitalize']"));

        private IWebElement Clickcertify => driver.FindElement(By.XPath("//div[@class='ui top attached tabular menu']/a[@data-tab='fourth']"));
        private IWebElement AddnewCerfy => driver.FindElement(By.XPath("//th[@class='right aligned']/div[@class='ui teal button']"));
        private IWebElement AddnewCerfyfrom => driver.FindElement(By.XPath("//input[@placeholder='Certified From (e.g. Adobe)']"));
        private IWebElement awardyear => driver.FindElement(By.Name("certificationYear"));
        private IWebElement addentrycertificate => driver.FindElement(By.XPath("//input[@value='Add']"));

        private IWebElement selectHira => driver.FindElement(By.XPath("//span[contains(@class,'ui dropdown link')]"));
        private IWebElement selecttrans => driver.FindElement(By.XPath("//a[text()='Transaction']"));
        private IWebElement currecncy => driver.FindElement(By.XPath("//div[text()='Current Balance']"));
        private IWebElement notification => driver.FindElement(By.XPath("//div[@class='ui top left pointing dropdown item']"));
        private IWebElement notificationmsg => driver.FindElement(By.XPath("//div[@class='menu transition visible']//div[@class='item' and text()='You have no notifications']"));
        private IWebElement chatbtn => driver.FindElement(By.XPath("//a[@class='item' and normalize-space(text())='Chat']"));
        private IWebElement Chatverifymsg => driver.FindElement(By.XPath("//div[@class='content']"));
        private IWebElement EducationTab => driver.FindElement(By.XPath("//div[@class='ui top attached tabular menu']/a[@data-tab='third' and contains(text(),'Education')]"));
        private IWebElement AddNewBtn => driver.FindElement(By.XPath("//th[@class='right aligned']/div[contains(@class,'ui teal button') and contains(text(),'Add New')]"));




        public void EnterUserPass(string Emailaddress, string Password)
        {
            EmailAdd.SendKeys(Emailaddress);
            PassAdd.SendKeys(Password);
        }
        public void SignClick()
        {
            SignBtn.Click();
        }

        public void Click1()
        {
            languageBtn.Click();
            AddBtn.Click();
            Addlan.SendKeys("English");
            AddDrpLang.Click();
            AddButton.Click();

        }
        public void ClickShareBtn()
        {
            ClickShare.Click();
           // ClickTitle.SendKeys("Industry Connect");
            //AddDessc.SendKeys("we are providing quality of practice");
        }
        public void SelectDropbtn()
        {

            SelectElement selectElement = new SelectElement(SelectDrop);
            selectElement.SelectByValue("3");
            SelectDrop.Click();
        }

        public void ChooseTYpe()
        {
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            js.ExecuteScript("arguments[0].scrollIntoView(true);", Tick);
            TickOnlinemode.Click();
            SElectTrade.Click();
            Addskill.SendKeys("test");

        }

        public void FileUpload()
        {
            //IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            //js.ExecuteScript("arguments[0].scrollIntoView(true);", AddFile);
            //AddFile.SendKeys("C:\\Users\\muthu\\OneDrive\\Pictures\\Screenshots\\Screenshot (1).png");
            //Addstatus.Click();
            savebtn.Click();
        }

        public void ClickP()
        {
            ClickProf.Click();
        }
        public string Successmsg()
        {
            return Verifyname.Text;

        }
        public void clickMouse()
        {
            Actions action = new Actions(driver);
            action.MoveToElement(Mousebtn).Perform();
            SentBtn.Click();

        }
        public string msg()
        {
            return Verifymessage.Text;
        }
        public void ClickEducate()
        {
            ClickEdu.Click();
            Clickaddnew.Click();
            Adduniversity.SendKeys("Anna university");
        }
        public void addcountry()
        {
            SelectElement selectElement = new SelectElement(Addcountry);
            selectElement.SelectByText("India");

            SelectElement select = new SelectElement(Addtitle);
            select.SelectByText("B.Tech");

            SelectElement s = new SelectElement(Addyear);
            s.SelectByValue("2014");
            Addbtn.Click();
        }

        public void skilltest()
        {
            Addskills.Click();
            Addnewbtn.Click();
            Addyourskill.SendKeys("Tester");

            SelectElement se = new SelectElement(Adddropdownskill);
            se.SelectByText("Beginner");
            Addfinalbtn.Click();
        }
        public void Clickcer()
        {
            Clickcertify.Click();
            AddnewCerfy.Click();
            Thread.Sleep(2000);
            Addcertificateaward.SendKeys("besttesteraward");
            AddnewCerfyfrom.SendKeys("Microsoft");

            SelectElement SE = new SelectElement(awardyear);
            SE.SelectByValue("2024");
            addentrycertificate.Click();
        }
        public void selecthira()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(ExpectedConditions.ElementToBeClickable(selectHira)).Click();

           IWebElement transactionOption = wait.Until(ExpectedConditions.ElementIsVisible(
               By.XPath("//div[contains(@class,'menu transition visible')]//a[text()='Transaction']")));

            transactionOption.Click();

        }
        public string verifymessg()
        {
            return currecncy.Text;
        }
        public string testnotify()
        {
            Actions action = new Actions(driver);
            action.MoveToElement(notification).Click().Perform();
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            var messageElement = wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions
                .ElementIsVisible(By.XPath("//div[@class='menu transition visible']//div[@class='item']")));


            return notificationmsg.Text;
        }
        public string chatbuttob()
        {
            chatbtn.Click();
            return Verifymessage.Text;
        }
        public void tabedu()
        {
            EducationTab.Click();
            AddNewBtn.Click();
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
           IWebElement addBtn = wait.Until(ExpectedConditions.ElementToBeClickable(
              By.XPath("//div[@class='sixteen wide field']/input[@type='button' and @value='Add']")));
             addBtn.Click();

           
        }
    }
    }

