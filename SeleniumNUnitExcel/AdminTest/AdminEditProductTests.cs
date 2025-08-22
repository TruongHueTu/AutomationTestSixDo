// using NUnit.Framework;
// using OpenQA.Selenium;
// using OpenQA.Selenium.Chrome;
// using OpenQA.Selenium.Support.UI;
// using SeleniumExtras.WaitHelpers;
// using System;

// namespace SeleniumNUnitTests
// {
//     [TestFixture]
//     public class AdminEditProductTests
//     {
//         private IWebDriver driver;
//         private const string BaseUrl = "https://localhost:44333/Home/Index";
//         private const string LoginUrl = "https://localhost:44333/NguoiDung/DangNhap";
//         private const string ProductListUrl = "https://localhost:44333/Admin/SanPhams/ListSanPham";
//         private const string EditProductUrl = "https://localhost:44333/Admin/SanPhams/Edit/25";

//         [SetUp]
//         public void Setup()
//         {
//             driver = new ChromeDriver();
//             driver.Manage().Window.Maximize();
//             driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
//         }

//         [Test]
//         [TestCase("admin", "123456", "Ao 1 Updated", "8", "2500000", "15", "Ao Dep Updated", false)] // Valid info
//         [TestCase("admin", "123456", "", "", "", "", "", true)] // Null info
//         [TestCase("admin", "123456", "@Ao1", "8", "2500000", "15", "Ao Dep Updated", true)] // Invalid TenSP
//         [TestCase("admin", "123456", "Ao 1 Updated", "", "2500000", "15", "Ao Dep Updated", true)] // No MaLoai
//         [TestCase("admin", "123456", "Ao 1 Updated", "8", "xyz", "15", "Ao Dep Updated", true)] // Invalid GiaSP
//         [TestCase("admin", "123456", "Ao 1 Updated", "8", "2500000", "abc", "Ao Dep Updated", true)] // Invalid SoLuongTon
//         public void TestEditProduct(string userName, string password, string tenSP, string maLoai, string giaSP, string soLuongTon, string moTa, bool expectValidationError)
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

//             // Bước 7: Chọn icon "Chỉnh sửa"
//             Console.WriteLine("Step 7: Clicking edit icon");
//             var editIcon = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("/html/body/div/div[2]/div/div/div[2]/table/tbody/tr[1]/td[8]/div/a[1]/i")));
//             editIcon.Click();

//             // Bước 8: Xác nhận màn hình chỉnh sửa sản phẩm hiển thị
//             Console.WriteLine("Step 8: Verifying edit product page");
//             wait.Until(d => d.Url.Contains("/Admin/SanPhams/Edit/"));
//             Assert.That(driver.Url, Is.EqualTo(EditProductUrl), "Edit product page not displayed.");

//             // Bước 9: Nhập thông tin cập nhật
//             Console.WriteLine("Step 9: Entering updated product information");
//             var tenSPField = wait.Until(ExpectedConditions.ElementIsVisible(By.Id("TenSP")));
//             tenSPField.Clear();
//             if (!string.IsNullOrEmpty(tenSP)) tenSPField.SendKeys(tenSP);
//             Console.WriteLine("Step 9: Updated TenSP");

//             var maLoaiField = driver.FindElement(By.Id("MaLoai"));
//             maLoaiField.Clear();
//             if (!string.IsNullOrEmpty(maLoai)) maLoaiField.SendKeys(maLoai);
//             Console.WriteLine("Step 9: Updated MaLoai");

//             var giaSPField = driver.FindElement(By.Id("GiaSP"));
//             giaSPField.Clear();
//             if (!string.IsNullOrEmpty(giaSP)) giaSPField.SendKeys(giaSP);
//             Console.WriteLine("Step 9: Updated GiaSP");

//             var soLuongTonField = driver.FindElement(By.Id("SoLuongTon"));
//             soLuongTonField.Clear();
//             if (!string.IsNullOrEmpty(soLuongTon)) soLuongTonField.SendKeys(soLuongTon);
//             Console.WriteLine("Step 9: Updated SoLuongTon");

//             var moTaField = driver.FindElement(By.Id("MoTa"));
//             moTaField.Clear();
//             if (!string.IsNullOrEmpty(moTa)) moTaField.SendKeys(moTa);
//             Console.WriteLine("Step 9: Updated MoTa");

//             // Bước 10: Nhấn nút "Cập nhật"
//             Console.WriteLine("Step 10: Clicking update button");
//             var updateButton = wait.Until(ExpectedConditions.ElementToBeClickable(By.CssSelector(".btn.btn-success")));
//             updateButton.Click();

//             // Bước 11: Chờ chuyển về trang "Quản lý sản phẩm" và kiểm tra kết quả
//             Console.WriteLine("Step 11: Verifying result");
//             try
//             {
//                 if (expectValidationError)
//                 {
//                     // Mong đợi lỗi validation: ở lại trang Edit và có thông báo lỗi
//                     wait.Until(d => d.Url.Contains("/Admin/SanPhams/Edit/"));
//                     var errorMessages = driver.FindElements(By.CssSelector(".text-danger.field-validation-error:not(:empty)"));
//                     Assert.That(errorMessages.Count > 0, "Expected validation errors, but none found.");
//                     Console.WriteLine($"Step 11: Validation errors found: {errorMessages[0].Text}");
//                 }
//                 else
//                 {
//                     // Mong đợi thành công: chuyển về ListSanPham và sản phẩm được cập nhật
//                     wait.Until(d => d.Url.Contains("/Admin/SanPhams/ListSanPham"));
//                     Assert.That(driver.Url, Is.EqualTo(ProductListUrl), "Product management page not displayed after update.");
//                     var updatedProduct = wait.Until(ExpectedConditions.ElementIsVisible(By.XPath($"//*[contains(text(), '{tenSP}')]")));
//                     Assert.That(updatedProduct.Displayed, $"Updated product '{tenSP}' not found in list.");
//                     Console.WriteLine($"Step 11: Product '{tenSP}' updated successfully.");
//                 }
//             }
//             catch (WebDriverTimeoutException)
//             {
//                 Console.WriteLine("Step 11: Unexpected behavior, current URL: " + driver.Url);
//                 if (expectValidationError && !driver.Url.Contains("/Admin/SanPhams/Edit/"))
//                 {
//                     Assert.Fail("Expected to stay on Edit page with validation errors, but redirected.");
//                 }
//                 else if (!expectValidationError && driver.Url.Contains("/Admin/SanPhams/Edit/"))
//                 {
//                     var errorMessages = driver.FindElements(By.CssSelector(".text-danger.field-validation-error:not(:empty)"));
//                     Assert.Fail($"Unexpected validation errors found: {(errorMessages.Count > 0 ? errorMessages[0].Text : "Unknown error")}");
//                 }
//                 else if (driver.Url.Contains("/Admin"))
//                 {
//                     driver.Navigate().GoToUrl(ProductListUrl);
//                     if (!expectValidationError)
//                     {
//                         var updatedProduct = wait.Until(ExpectedConditions.ElementIsVisible(By.XPath($"//*[contains(text(), '{tenSP}')]")));
//                         Assert.That(updatedProduct.Displayed, $"Updated product '{tenSP}' not found in list after manual navigation.");
//                     }
//                 }
//             }

//             Console.WriteLine("Test case completed: PASSED");
//         }

//         [TearDown]
//         public void TearDown()
//         {
//             driver?.Quit();
//             driver?.Dispose();
//         }
//     }
// }