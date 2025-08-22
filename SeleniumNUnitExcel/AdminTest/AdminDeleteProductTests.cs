// using NUnit.Framework;
// using OpenQA.Selenium;
// using OpenQA.Selenium.Chrome;
// using OpenQA.Selenium.Support.UI;
// using SeleniumExtras.WaitHelpers;
// using System;

// namespace SeleniumNUnitTests
// {
//     [TestFixture]
//     public class AdminDeleteProductTests
//     {
//         private IWebDriver driver;
//         private const string BaseUrl = "https://localhost:44333/Home/Index";
//         private const string LoginUrl = "https://localhost:44333/NguoiDung/DangNhap";
//         private const string ProductListUrl = "https://localhost:44333/Admin/SanPhams/ListSanPham";

//         [SetUp]
//         public void Setup()
//         {
//             driver = new ChromeDriver();
//             driver.Manage().Window.Maximize();
//             driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
//         }

//         [Test]
//         [TestCase("admin", "123456", "Ao 1")]
//         public void TestDeleteProduct(string userName, string password, string productName)
//         {
//             WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));

//             // Bước 1: Truy cập trang web
//             Console.WriteLine($"Step 1: Navigating to {BaseUrl}");
//             driver.Navigate().GoToUrl(BaseUrl);

//             // Bước 2: Xác minh trang chủ đang hiển thị
//             Console.WriteLine("Step 2: Verifying home page");
//             Assert.That(driver.Url, Is.EqualTo(BaseUrl), "Home page not displayed.");
//             wait.Until(ExpectedConditions.ElementExists(By.TagName("body")));

//             // Bước 3: Chọn nút đăng nhập
//             Console.WriteLine("Step 3: Clicking Login link");
//             var loginLink = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("/html/body/div[1]/div[1]/div/div/ul/li[1]/a")));
//             loginLink.Click();

//             // Bước 4: Xác minh hiển thị trang đăng nhập
//             Console.WriteLine("Step 4: Verifying login page");
//             wait.Until(d => d.Url.Contains("/NguoiDung/DangNhap"));
//             Assert.That(driver.Url, Is.EqualTo(LoginUrl), "Login page not displayed.");

//             // Bước 5: Nhập thông tin tài khoản Admin Valid
//             Console.WriteLine("Step 5: Entering admin credentials");
//             wait.Until(ExpectedConditions.ElementIsVisible(By.Id("UserName")));
//             driver.FindElement(By.Id("UserName")).SendKeys(userName);
//             driver.FindElement(By.Id("Password")).SendKeys(password);
//             driver.FindElement(By.CssSelector(".login-button")).Click();

//             // Bước 6: Xác nhận hiển thị trang "Quản lý sản phẩm"
//             Console.WriteLine("Step 6: Verifying product management page");
//             wait.Until(d => d.Url.Contains("/Admin/SanPhams/ListSanPham"));
//             Assert.That(driver.Url, Is.EqualTo(ProductListUrl), "Product management page not displayed.");

//             // Bước 7: Chọn icon "Xóa sản phẩm"
//             Console.WriteLine("Step 7: Clicking delete icon");
//             var deleteIcon = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("/html/body/div/div[2]/div/div/div[2]/table/tbody/tr[1]/td[8]/div/a[3]/i")));
//             deleteIcon.Click();

//             // Bước 8: Xác nhận màn hình xóa sản phẩm (kiểm tra form hoặc modal chứa nút xác nhận)
//             Console.WriteLine("Step 8: Verifying delete confirmation dialog");
//             var confirmForm = wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("/html/body/div/div[2]/div/div/div[2]/div[2]/div[2]/form")));
//             Assert.That(confirmForm.Displayed, "Delete confirmation form not displayed.");

//             // Bước 9: Ấn nút "Xác nhận xóa" trong form/modal
//             Console.WriteLine("Step 9: Clicking confirm delete button");
//             var confirmButton = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("/html/body/div/div[2]/div/div/div[2]/div[2]/div[2]/form/div/button")));
//             confirmButton.Click();

//             // Bước 10: Chờ trang chuyển về màn hình sản phẩm và kiểm tra sản phẩm đã bị xóa
//             Console.WriteLine("Step 10: Verifying return to product management page and product removal");
//             wait.Until(d => d.Url.Contains("/Admin/SanPhams/ListSanPham"));
//             Assert.That(driver.Url, Is.EqualTo(ProductListUrl), "Product management page not displayed after delete.");

//             // Kiểm tra sản phẩm không còn trong danh sách
//             var productElements = driver.FindElements(By.XPath($"//*[contains(text(), '{productName}')]"));
//             Assert.That(productElements.Count == 0, $"Product '{productName}' still exists in list after deletion.");

//             Console.WriteLine("Test case for deleting product: PASSED");
//         }

//         [TearDown]
//         public void TearDown()
//         {
//             driver?.Quit();
//             driver?.Dispose();
//         }
//     }
// }