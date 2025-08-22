using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace SeleniumNUnitTests
{
    [TestFixture]
    public class LoginCartOrderHistoryTests
    {
        private IWebDriver driver;
        private const string BaseUrl = "https://localhost:44333/Home/Index";
        private const string LoginUrl = "https://localhost:44333/NguoiDung/DangNhap";
        private const string CartUrl = "https://localhost:44333/GioHang/GioHang";
        private const string CheckoutUrl = "https://localhost:44333/GioHang/DatHang";
        private const string HistoryUrl = "https://localhost:44333/NguoiDung/LichSuDonHang";
        private int passCount = 0;
        private int failCount = 0;

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
        }

        [Test]
        [TestCase("user42_test", "Password123", 1)] // Pass: Tài khoản hợp lệ, sản phẩm ID 1
        public void TestLoginCartOrderHistory(string userName, string password, int productId)
        {
            try
            {
                WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));

                // Bước 1: Truy cập trang web
                Console.WriteLine($"Step 1: Navigating to {BaseUrl}");
                driver.Navigate().GoToUrl(BaseUrl);

                // Bước 2: Xác minh trang chủ
                Console.WriteLine("Step 2: Verifying home page");
                Assert.That(driver.Url, Is.EqualTo(BaseUrl), "Home page not displayed.");
                wait.Until(ExpectedConditions.ElementExists(By.TagName("body")));

                // Bước 3: Chọn "Đăng nhập"
                Console.WriteLine("Step 3: Clicking Login link");
                var loginLink = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("/html/body/div[1]/div[1]/div/div/ul/li[1]/a")));
                loginLink.Click();

                // Bước 4: Xác minh trang "Đăng nhập"
                Console.WriteLine("Step 4: Verifying login page");
                wait.Until(d => d.Url.Contains("/NguoiDung/DangNhap"));
                Assert.That(driver.Url, Is.EqualTo(LoginUrl), "Login page not displayed.");

                // Bước 5: Nhập thông tin đăng nhập
                Console.WriteLine("Step 5: Entering login credentials");
                wait.Until(ExpectedConditions.ElementIsVisible(By.Id("UserName")));
                driver.FindElement(By.Id("UserName")).SendKeys(userName);
                driver.FindElement(By.Id("Password")).SendKeys(password);

                // Bước 6: Ấn nút đăng nhập
                Console.WriteLine("Step 6: Clicking login button");
                driver.FindElement(By.CssSelector(".login-button")).Click();

                // Bước 7: Xác minh "Tên đăng nhập" trên trang chủ
                Console.WriteLine("Step 7: Verifying username on home page");
                wait.Until(d => d.Url.Contains("/Home/Index"));
                Assert.That(driver.Url, Is.EqualTo(BaseUrl), "Home page not displayed after login.");
                var avatarDropdown = wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector(".nav-link.dropdown-toggle")));
                Assert.That(avatarDropdown.Displayed, "Avatar dropdown not displayed after login.");

                // Bước 8: Chọn một sản phẩm
                Console.WriteLine("Step 8: Selecting a product");
                var product = wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector(".product-item:first-child")));
                var productName = product.FindElement(By.CssSelector(".product-name")).Text;

                // Bước 9: Bấm "Thêm vào giỏ hàng" và xử lý alert
                Console.WriteLine("Step 9: Adding to cart");
                ((IJavaScriptExecutor)driver).ExecuteScript($"addToCart({productId});");
                try
                {
                    var alert = wait.Until(ExpectedConditions.AlertIsPresent());
                    alert.Accept();
                    Console.WriteLine("Step 9: Alert 'Thêm vào giỏ hàng thành công' accepted.");
                }
                catch (WebDriverTimeoutException)
                {
                    Console.WriteLine("Step 9: No alert appeared, proceeding.");
                }

                // Bước 10: Bỏ qua kiểm tra thông báo

                // Bước 11: Chọn Icon giỏ hàng
                Console.WriteLine("Step 11: Clicking cart icon");
                var cartLink = wait.Until(ExpectedConditions.ElementToBeClickable(By.CssSelector("#GioHangPartial a")));
                cartLink.Click();

                // Bước 12: Xác nhận màn hình giỏ hàng
                Console.WriteLine("Step 12: Verifying cart page");
                wait.Until(d => d.Url.Contains("/GioHang/GioHang"));
                Assert.That(driver.Url, Is.EqualTo(CartUrl), "Cart page not displayed.");

                // Bước 13: Chọn "Tiến hành đặt hàng"
                Console.WriteLine("Step 13: Clicking checkout button");
                var checkoutButton = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("/html/body/div[2]/div/div/div[2]/div[3]/a[2]")));
                checkoutButton.Click();
                Console.WriteLine("Step 13: Checkout button clicked successfully.");

                // Bước 14: Xác minh màn hình "Xác nhận đơn hàng"
                Console.WriteLine("Step 14: Verifying checkout page");
                wait.Until(d => d.Url.Contains("/GioHang/DatHang"));
                Assert.That(driver.Url, Is.EqualTo(CheckoutUrl), "Checkout page not displayed.");
                Console.WriteLine("Step 14: Checkout page verified, current URL: " + driver.Url);

                // Bước 15: Chọn ngày giao hàng và phương thức thanh toán
                Console.WriteLine("Step 15: Selecting delivery date and payment method");
                var futureDate = DateTime.Now.AddDays(5).ToString("yyyy-MM-dd"); // Ngày hiện tại + 5 ngày
                var deliveryDate = wait.Until(ExpectedConditions.ElementIsVisible(By.Name("NgayGiao")));
                deliveryDate.Clear();
                deliveryDate.SendKeys(futureDate);
                Console.WriteLine($"Step 15: Delivery date set to {futureDate}");

                // Xử lý alert ngay sau khi nhập ngày giao
                try
                {
                    var alert = wait.Until(ExpectedConditions.AlertIsPresent());
                    var alertText = alert.Text;
                    alert.Accept();
                    Console.WriteLine($"Step 15: Alert '{alertText}' accepted, proceeding.");
                }
                catch (WebDriverTimeoutException)
                {
                    Console.WriteLine("Step 15: No alert after setting delivery date, proceeding.");
                }

                var paymentMethod = wait.Until(ExpectedConditions.ElementIsVisible(By.Name("TrangThai")));
                new SelectElement(paymentMethod).SelectByValue("1");
                Console.WriteLine("Step 15: Payment method set to 'Thanh toán khi nhận hàng'");

                // Bước 16: Chọn "Xác nhận đặt hàng"
                Console.WriteLine("Step 16: Clicking confirm order button");
                var confirmButton = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("/html/body/div[2]/div/div/form/div[4]/div/button/i")));
                confirmButton.Click();
                Console.WriteLine("Step 16: Confirm order button clicked successfully.");

                // // Bước 17: Chờ chuyển về trang chủ
                // Console.WriteLine("Step 17: Verifying return to home page");
                // wait.Until(d => d.Url.Contains("/Home/Index"));
                // Assert.That(driver.Url, Is.EqualTo(BaseUrl), "Home page not displayed after order confirmation.");

                // Bước 18: Ấn vào icon tài khoản
                Console.WriteLine("Step 18: Clicking account icon");
                var accountLink = wait.Until(ExpectedConditions.ElementToBeClickable(By.CssSelector(".nav-link.dropdown-toggle")));
                accountLink.Click();

                // // Bước 19: Chờ hộp lựa chọn mở ra
                // Console.WriteLine("Step 19: Waiting for dropdown menu");
                // wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector(".dropdown-menu")));

                // Bước 20: Chọn "Lịch sử đơn hàng"
                Console.WriteLine("Step 20: Clicking order history link");
                var historyLink = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//a[contains(@href, '/NguoiDung/LichSuDonHang')]")));
                historyLink.Click();

                // Bước 21: Xác minh màn hình "Lịch sử đơn hàng"
                Console.WriteLine("Step 21: Verifying order history page");
                wait.Until(d => d.Url.Contains("/NguoiDung/LichSuDonHang"));
                Assert.That(driver.Url, Is.EqualTo(HistoryUrl), "Order history page not displayed.");

                // Bước 22: Xác minh thông tin đơn hàng vừa đặt
                Console.WriteLine("Step 22: Verifying order details");
                var orderItem = wait.Until(ExpectedConditions.ElementIsVisible(By.XPath($"//*[contains(text(), '{productName}')]")));
                Assert.That(orderItem.Displayed, "Order item not found in history.");

                passCount++;
                Console.WriteLine($"Test case for {userName}: PASSED");
            }
            catch (Exception ex)
            {
                failCount++;
                Console.WriteLine($"Test case for {userName}: FAILED - {ex.Message}");
                Assert.Fail($"Test failed for {userName}: {ex.Message}");
            }
        }

        [TearDown]
        public void TearDown()
        {
            driver?.Quit();
            driver?.Dispose();
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            Console.WriteLine($"Test Summary: {passCount} Passed, {failCount} Failed");
        }
    }
}