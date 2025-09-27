using MarsProjectUpgrade.Pages;
using MarsProjectUpgrade.Utilities;
using OpenQA.Selenium;
using OpenQA.Selenium.BiDi.Script;
using OpenQA.Selenium.DevTools.V137.Storage;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MarsProjectUpgrade.Tests
{
    public class TestPages : Driver
    {
        public LoginPage loginPage;

        [SetUp]
        public void setup()
        {
            driver.Navigate().GoToUrl("http://localhost:5003/Account/Profile");
            loginPage = new LoginPage(driver);
        }
        [Test]
        public void Testt()
        {
            loginPage.EnterUserPass("ragulasweet6@gmail.com", "Ragula123@");
            loginPage.SignClick();
        }
        public void test()
        {
            loginPage.Click1();
            
            driver.Navigate().Back();

        }
        [Test]
        public void Sharebtntest()
        {
            loginPage.EnterUserPass("ragulasweet6@gmail.com", "Ragula123@");
            loginPage.SignClick();
            loginPage.ClickShareBtn();
            loginPage.SelectDropbtn();
            loginPage.ChooseTYpe();
            loginPage.FileUpload();
            
        }
        [Test]
        public void namematch()
        {
            driver.Navigate().GoToUrl(Configue.BaseUrl);
            loginPage.EnterUserPass(Configue.Username, Configue.Password);
            loginPage.SignClick();
            loginPage.ClickP();
            string message = loginPage.Successmsg();
            TestContext.WriteLine("success message" + message);
            Assert.That(message, Is.EqualTo("Ra Gula"), "Registration name did not match");
                
            
        }
        [Test]
        public void TestHover()
        {
            driver.Navigate().GoToUrl(Configue.BaseUrl);
            loginPage.EnterUserPass(Configue.Username, Configue.Password);
            loginPage.SignClick();
            loginPage.clickMouse();
            string message1 = loginPage.msg();
            TestContext.WriteLine("message is" + message1);
            Assert.That(message1, Is.EqualTo("You do not have any sent requests!"), "no messages You do not have any sent requests!");
        }
        [Test]
        public void TestEdu()
        {
            driver.Navigate().GoToUrl(Configue.BaseUrl);
            loginPage.EnterUserPass(Configue.Username, Configue.Password);
            loginPage.SignClick();
            Thread.Sleep(2000);
            loginPage.ClickEducate();
            loginPage.addcountry();
        }
        [Test]
        public void Testskill()
        {
            driver.Navigate().GoToUrl(Configue.BaseUrl);
            loginPage.EnterUserPass(Configue.Username, Configue.Password);
            loginPage.SignClick();
            loginPage.skilltest();
        }
        [Test]
        public void Testcertificate()
        {
            driver.Navigate().GoToUrl(Configue.BaseUrl);
            loginPage.EnterUserPass(Configue.Username, Configue.Password);
            loginPage.SignClick();
            loginPage.Clickcer();
        }
        [Test]
        public void TestHiraoption()
        {
            driver.Navigate().GoToUrl(Configue.BaseUrl);
            loginPage.EnterUserPass(Configue.Username, Configue.Password);
            loginPage.SignClick();
            loginPage.selecthira();
            string currecncymsg1 =loginPage.verifymessg();
            TestContext.WriteLine("currecncymsg is AttributionReportingTriggerDataMatching" +currecncymsg1);
            Assert.That(currecncymsg1, Is.EqualTo("CURRENT BALANCE"), "not matching");
        }
        [Test]
        public void Testnotification()
        {
            driver.Navigate().GoToUrl(Configue.BaseUrl);
            loginPage.EnterUserPass(Configue.Username, Configue.Password);
            loginPage.SignClick();
            string notifymsg = loginPage.testnotify();
            TestContext.WriteLine("the message is:" + notifymsg);
            Assert.That(notifymsg, Is.EqualTo("You have no notifications"), "Message not matching!");
        }
        [Test]
        public void testChat()
        {
            driver.Navigate().GoToUrl(Configue.BaseUrl);
            loginPage.EnterUserPass(Configue.Username, Configue.Password);
            loginPage.SignClick();
            //loginPage.chatbuttob();
            string chatmsg = loginPage.chatbuttob();
            TestContext.WriteLine("the message is: " + chatmsg);
            Assert.That(chatmsg, Is.EqualTo("You don't have any open chats"), "no matching");
        }
        [Test]
        public void TestNegative()
        {
            driver.Navigate().GoToUrl(Configue.BaseUrl);
            loginPage.EnterUserPass(Configue.Username, Configue.Password);
            loginPage.SignClick();
            Thread.Sleep(2000);
        }
        [Test]
        public void Negative()
        {
            driver.Navigate().GoToUrl(Configue.BaseUrl);
            loginPage.EnterUserPass(Configue.Username, Configue.Password);
            loginPage.SignClick();
            loginPage.ClickShareBtn();
            loginPage.FileUpload();
            Thread.Sleep(3000);

            //ITakesScreenshot screenshotDriver = (ITakesScreenshot)driver;
            //Screenshot screenshot = screenshotDriver.GetScreenshot();
            //screenshot.SaveAsFile(@"C:\Users\muthu\OneDrive\Documents\Screenshot");




        }
        [Test]
        public void testneg()
        {
            driver.Navigate().GoToUrl(Configue.BaseUrl);
            loginPage.EnterUserPass(Configue.Username, Configue.Password);
            loginPage.SignClick();
            loginPage.tabedu();

        }
    }
}
