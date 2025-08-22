// using NUnit.Framework;
// using OpenQA.Selenium;
// using OpenQA.Selenium.Chrome;
// using OpenQA.Selenium.Support.UI;
// using SeleniumExtras.WaitHelpers;
// using System;

// namespace SeleniumNUnitTests
// {
//     [TestFixture]
//     public class AdminAddProductTests
//     {
//         private IWebDriver driver;
//         private const string BaseUrl = "https://localhost:44333/Home/Index";
//         private const string LoginUrl = "https://localhost:44333/NguoiDung/DangNhap";
//         private const string ProductListUrl = "https://localhost:44333/Admin/SanPhams/ListSanPham";
//         private const string AddProductUrl = "https://localhost:44333/Admin/SanPhams/Create";

//         [SetUp]
//         public void Setup()
//         {
//             driver = new ChromeDriver();
//             driver.Manage().Window.Maximize();
//             driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
//         }

//         // Hàm chung để thêm sản phẩm và kiểm tra kết quả
//         private void AddProduct(string userName, string password, string tenSP, string maLoai, string giaVon, string giaSP, string soLuongTon, string maNcc, string moTa, string imagePath, bool expectValidationError)
//         {
//             WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

//             // Bước 1: Truy cập trang web
//             Console.WriteLine($"Step 1: Navigating to {BaseUrl}");
//             driver.Navigate().GoToUrl(BaseUrl);

//             // Bước 2: Xác minh trang chủ
//             Console.WriteLine("Step 2: Verifying home page");
//             Assert.That(driver.Url, Is.EqualTo(BaseUrl));
//             wait.Until(ExpectedConditions.ElementExists(By.TagName("body")));

//             // Bước 3: Chọn nút đăng nhập
//             Console.WriteLine("Step 3: Clicking Login link");
//             var loginLink = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("/html/body/div[1]/div[1]/div/div/ul/li[1]/a")));
//             loginLink.Click();

//             // Bước 4: Xác minh trang đăng nhập
//             Console.WriteLine("Step 4: Verifying login page");
//             wait.Until(d => d.Url.Contains("/NguoiDung/DangNhap"));
//             Assert.That(driver.Url, Is.EqualTo(LoginUrl));

//             // Bước 5: Nhập thông tin đăng nhập
//             Console.WriteLine("Step 5: Entering admin credentials");
//             wait.Until(ExpectedConditions.ElementIsVisible(By.Id("UserName")));
//             driver.FindElement(By.Id("UserName")).SendKeys(userName);
//             driver.FindElement(By.Id("Password")).SendKeys(password);
//             driver.FindElement(By.CssSelector(".login-button")).Click();

//             // Bước 6: Xác minh trang "Quản lý sản phẩm"
//             Console.WriteLine("Step 6: Verifying product management page");
//             wait.Until(d => d.Url.Contains("/Admin/SanPhams/ListSanPham"));
//             Assert.That(driver.Url, Is.EqualTo(ProductListUrl));

//             // Bước 7: Chọn nút thêm sản phẩm mới
//             Console.WriteLine("Step 7: Clicking add new product button");
//             var addButton = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("/html/body/div/div[2]/div/div/div[1]/a")));
//             addButton.Click();

//             // Bước 8: Nhập thông tin sản phẩm
//             Console.WriteLine("Step 8: Entering product information");
//             wait.Until(d => d.Url.Contains("/Admin/SanPhams/Create"));
//             Assert.That(driver.Url, Is.EqualTo(AddProductUrl));

//             if (!string.IsNullOrEmpty(tenSP)) driver.FindElement(By.Id("TenSP")).SendKeys(tenSP);
//             if (!string.IsNullOrEmpty(maLoai)) new SelectElement(driver.FindElement(By.Id("MaLoai"))).SelectByText(maLoai);
//             if (!string.IsNullOrEmpty(giaVon)) driver.FindElement(By.Id("GiaVon")).SendKeys(giaVon);
//             if (!string.IsNullOrEmpty(giaSP)) driver.FindElement(By.Id("GiaSP")).SendKeys(giaSP);
//             if (!string.IsNullOrEmpty(soLuongTon)) driver.FindElement(By.Id("SoLuongTon")).SendKeys(soLuongTon);
//             if (!string.IsNullOrEmpty(maNcc)) new SelectElement(driver.FindElement(By.Id("MaNcc"))).SelectByText(maNcc);
//             if (!string.IsNullOrEmpty(moTa)) driver.FindElement(By.Id("MoTa")).SendKeys(moTa);
//             if (!string.IsNullOrEmpty(imagePath)) driver.FindElement(By.Id("imageInput")).SendKeys(imagePath);

//             // Bước 9: Nhấn nút "Thêm mới"
//             Console.WriteLine("Step 9: Clicking add new button");
//             var submitButton = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("/html/body/div/div[2]/div/div/div[2]/form/div[2]/button/i")));
//             submitButton.Click();

//             // Bước 10: Kiểm tra kết quả
//             Console.WriteLine("Step 10: Verifying result");
//             try
//             {
//                 // Nếu kỳ vọng lỗi validation
//                 if (expectValidationError)
//                 {
//                     // Chờ ở lại trang Create và kiểm tra lỗi validation
//                     wait.Until(d => d.Url.Contains("/Admin/SanPhams/Create"));
//                     var errorMessages = driver.FindElements(By.CssSelector(".text-danger.field-validation-error:not(:empty)"));
//                     Assert.That(errorMessages.Count > 0, "Expected validation errors, but none found.");
//                     Console.WriteLine($"Step 10: Validation errors found: {errorMessages[0].Text}");
//                 }
//                 else
//                 {
//                     // Nếu kỳ vọng thành công, chờ chuyển về ListSanPham
//                     wait.Until(d => d.Url.Contains("/Admin/SanPhams/ListSanPham"));
//                     var addedProduct = wait.Until(ExpectedConditions.ElementIsVisible(By.XPath($"//*[contains(text(), '{tenSP}')]")));
//                     Assert.That(addedProduct.Displayed, $"Product '{tenSP}' not found in list.");
//                     Console.WriteLine($"Step 10: Product '{tenSP}' added successfully.");
//                 }
//             }
//             catch (WebDriverTimeoutException)
//             {
//                 // Xử lý trường hợp không như kỳ vọng
//                 Console.WriteLine("Step 10: Unexpected behavior, current URL: " + driver.Url);
//                 if (expectValidationError && !driver.Url.Contains("/Admin/SanPhams/Create"))
//                 {
//                     Assert.Fail("Expected to stay on Create page with validation errors, but redirected.");
//                 }
//                 else if (!expectValidationError && driver.Url.Contains("/Admin/SanPhams/Create"))
//                 {
//                     var errorMessages = driver.FindElements(By.CssSelector(".text-danger.field-validation-error:not(:empty)"));
//                     Assert.Fail($"Unexpected validation errors found: {(errorMessages.Count > 0 ? errorMessages[0].Text : "Unknown error")}");
//                 }
//                 else if (driver.Url.Contains("/Admin"))
//                 {
//                     // Xử lý lỗi 404 từ trước
//                     driver.Navigate().GoToUrl(ProductListUrl);
//                     if (!expectValidationError)
//                     {
//                         var addedProduct = wait.Until(ExpectedConditions.ElementIsVisible(By.XPath($"//*[contains(text(), '{tenSP}')]")));
//                         Assert.That(addedProduct.Displayed);
//                     }
//                 }
//             }
//         }

//         // Test case: Thêm sản phẩm mới với thông tin valid (không mong đợi lỗi validation)
//         [Test]
//         [TestCase("admin", "123456", "Ao 1", "Áo Dài", "120000", "2200000", "12", "Công ty May Việt Tiến", "Ao Dep", "C:\\Users\\doanm\\Pictures\\images.png", false)]
//         public void AddProduct_ValidInfo(string userName, string password, string tenSP, string maLoai, string giaVon, string giaSP, string soLuongTon, string maNcc, string moTa, string imagePath, bool expectValidationError)
//         {
//             AddProduct(userName, password, tenSP, maLoai, giaVon, giaSP, soLuongTon, maNcc, moTa, imagePath, expectValidationError);
//         }

//         // Test case: Thêm sản phẩm mới với thông tin null (mong đợi lỗi validation)
//         [Test]
//         [TestCase("admin", "123456", "", "", "", "", "", "", "", "", true)]
//         public void AddProduct_NullInfo(string userName, string password, string tenSP, string maLoai, string giaVon, string giaSP, string soLuongTon, string maNcc, string moTa, string imagePath, bool expectValidationError)
//         {
//             AddProduct(userName, password, tenSP, maLoai, giaVon, giaSP, soLuongTon, maNcc, moTa, imagePath, expectValidationError);
//         }

//         // Test case: Thêm sản phẩm mới với "Tên sản phẩm" sai định dạng (mong đợi lỗi validation)
//         [Test]
//         [TestCase("admin", "123456", "@Ao1", "Áo Dài", "120000", "2200000", "12", "Công ty May Việt Tiến", "Ao Dep", "C:\\Users\\doanm\\Pictures\\images.png", true)]
//         public void AddProduct_InvalidTenSP(string userName, string password, string tenSP, string maLoai, string giaVon, string giaSP, string soLuongTon, string maNcc, string moTa, string imagePath, bool expectValidationError)
//         {
//             AddProduct(userName, password, tenSP, maLoai, giaVon, giaSP, soLuongTon, maNcc, moTa, imagePath, expectValidationError);
//         }

//         // Test case: Thêm sản phẩm mới với "Loại sản phẩm" không chọn (mong đợi lỗi validation)
//         [Test]
//         [TestCase("admin", "123456", "Ao 1", "", "120000", "2200000", "12", "Công ty May Việt Tiến", "Ao Dep", "C:\\Users\\doanm\\Pictures\\images.png", true)]
//         public void AddProduct_NoMaLoai(string userName, string password, string tenSP, string maLoai, string giaVon, string giaSP, string soLuongTon, string maNcc, string moTa, string imagePath, bool expectValidationError)
//         {
//             AddProduct(userName, password, tenSP, maLoai, giaVon, giaSP, soLuongTon, maNcc, moTa, imagePath, expectValidationError);
//         }

//         // Test case: Thêm sản phẩm mới với "Giá vốn" sai định dạng (mong đợi lỗi validation)
//         [Test]
//         [TestCase("admin", "123456", "Ao 1", "Áo Dài", "abc", "2200000", "12", "Công ty May Việt Tiến", "Ao Dep", "C:\\Users\\doanm\\Pictures\\images.png", true)]
//         public void AddProduct_InvalidGiaVon(string userName, string password, string tenSP, string maLoai, string giaVon, string giaSP, string soLuongTon, string maNcc, string moTa, string imagePath, bool expectValidationError)
//         {
//             AddProduct(userName, password, tenSP, maLoai, giaVon, giaSP, soLuongTon, maNcc, moTa, imagePath, expectValidationError);
//         }

//         // Test case: Thêm sản phẩm mới với "Giá bán" sai định dạng (mong đợi lỗi validation)
//         [Test]
//         [TestCase("admin", "123456", "Ao 1", "Áo Dài", "120000", "xyz", "12", "Công ty May Việt Tiến", "Ao Dep", "C:\\Users\\doanm\\Pictures\\images.png", true)]
//         public void AddProduct_InvalidGiaSP(string userName, string password, string tenSP, string maLoai, string giaVon, string giaSP, string soLuongTon, string maNcc, string moTa, string imagePath, bool expectValidationError)
//         {
//             AddProduct(userName, password, tenSP, maLoai, giaVon, giaSP, soLuongTon, maNcc, moTa, imagePath, expectValidationError);
//         }

//         // Test case: Thêm sản phẩm mới với "Số lượng tồn" sai định dạng (mong đợi lỗi validation)
//         [Test]
//         [TestCase("admin", "123456", "Ao 1", "Áo Dài", "120000", "2200000", "abc", "Công ty May Việt Tiến", "Ao Dep", "C:\\Users\\doanm\\Pictures\\images.png", true)]
//         public void AddProduct_InvalidSoLuongTon(string userName, string password, string tenSP, string maLoai, string giaVon, string giaSP, string soLuongTon, string maNcc, string moTa, string imagePath, bool expectValidationError)
//         {
//             AddProduct(userName, password, tenSP, maLoai, giaVon, giaSP, soLuongTon, maNcc, moTa, imagePath, expectValidationError);
//         }

//         // // Test case: Thêm sản phẩm mới với "Nhà cung cấp" không chọn (mong đợi lỗi validation)
//         // [Test]
//         // [TestCase("admin", "123456", "Ao 1", "Áo Dài", "120000", "2200000", "12", "", "Ao Dep", "C:\\Users\\doanm\\Pictures\\images.png", true)]
//         // public void AddProduct_NoMaNcc(string userName, string password, string tenSP, string maLoai, string giaVon, string giaSP, string soLuongTon, string maNcc, string moTa, string imagePath, bool expectValidationError)
//         // {
//         //     AddProduct(userName, password, tenSP, maLoai, giaVon, giaSP, soLuongTon, maNcc, moTa, imagePath, expectValidationError);
//         // }

//         [TearDown]
//         public void TearDown()
//         {
//             driver?.Quit();
//             driver?.Dispose();
//         }
//     }
// }