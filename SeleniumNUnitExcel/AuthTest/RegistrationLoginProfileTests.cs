// using NUnit.Framework;
// using OpenQA.Selenium;
// using OpenQA.Selenium.Chrome;
// using OpenQA.Selenium.Support.UI;
// using SeleniumExtras.WaitHelpers;
// using System;

// namespace SeleniumNUnitTests
// {
//     [TestFixture]
//     public class RegistrationLoginProfileTests
//     {
//         private IWebDriver driver;
//         private const string BaseUrl = "https://localhost:44333/Home/Index";
//         private const string LoginUrl = "https://localhost:44333/NguoiDung/DangNhap";
//         private const string RegisterUrl = "https://localhost:44333/NguoiDung/DangKy";
//         private const string ProfileUrl = "https://localhost:44333/NguoiDung/ThongTinCaNhan";
//         private int passCount = 0;
//         private int failCount = 0;

//         [SetUp]
//         public void Setup()
//         {
//             driver = new ChromeDriver();
//             driver.Manage().Window.Maximize();
//             driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
//         }

//         [Test]
//         [TestCase("user4212_test", "Nguyễn Văn A", "Password123", "user4@example.com", "0909123456", "123 Đường ABC")] // Pass: Hợp lệ
//         [TestCase("user512_test", "Trần Thị B", "Password456", "user5@example.com", "0918234567", "456 Đường DEF")] // Pass: Hợp lệ
//         [TestCase("user6122_test", "Lê Văn C", "Password789", "user6@example.com", "0987345216", "789 Đường GHI")] // Pass: Hợp lệ
//         [TestCase("admin122", "Nguyễn Admin", "Admin123", "admin@gmail.com", "0901234567", "123 Nguyễn Huệ")] // Pass: Trùng userName → Lỗi
//         [TestCase("user7122_test", "Phạm Thị D", "pass", "user7@example.com", "0936452781", "101 Đường JKL")] // Pass: Mật khẩu ngắn → Lỗi
//         [TestCase("user2128_test", "", "Password321", "user8@example.com", "0978563412", "202 Đường MNO")] // Pass: Thiếu họ tên → Lỗi
//         [TestCase("user9122_test", "Hồ Văn E", "Password654", "invalid-email", "0912345678", "303 Đường PQR")] // Pass: Email sai → Lỗi
//         [TestCase("user1012_test", "Đỗ Thị F", "Password987", "user10@example.com", "abc123", "404 Đường STU")] // Pass: Số ĐT sai → Lỗi
//         [TestCase("user1112_test", "Nguyễn Văn G", "Password111", "user11@example.com", "0909876543", "")] // Pass: Thiếu địa chỉ → Lỗi
//         [TestCase("user1212_test", "Trần Văn H", "Password222", "", "0912345678", "555 Đường XYZ")] // Pass: Thiếu email → Lỗi
//         [TestCase("user1132_test", "Lê Thị I", "Password333", "user13@example.com", "0987654321", "666 Đường UVW")] // Pass: Hợp lệ
//         [TestCase("user1412_test", "Phạm Văn J", "Pw123", "user14@example.com", "0932145678", "777 Đường RST")] // Pass: Mật khẩu ngắn → Lỗi
//         [TestCase("", "Nguyễn Văn K", "Password555", "user15@example.com", "0908765432", "888 Đường OPQ")] // Pass: Thiếu userName → Lỗi
//         [TestCase("user1162_test", "Trần Thị L", "Password666", "user16@example.com", "0919876543", "999 Đường MNO")] // Pass: Hợp lệ
//         [TestCase("user1172_test", "Lê Văn M", "Password777", "user17@gmail", "0981234567", "111 Đường ABC")] // Pass: Email không đầy đủ → Lỗi
//         [TestCase("user1182_test", "Hồ Thị N", "Password888", "user18@example.com", "09abc12345", "222 Đường DEF")] // Pass: Số ĐT sai → Lỗi
//         [TestCase("user1192_test", "Đỗ Văn O", "Password999", "user19@example.com", "0905678901", "333 Đường GHI")] // Pass: Hợp lệ
//         [TestCase("user2102_test", "Nguyễn Thị P", "Pw", "user20@example.com", "0916789012", "444 Đường JKL")] // Pass: Mật khẩu ngắn → Lỗi
//         [TestCase("user2112_test", "Trần Văn Q", "Password000", "user21@example.com", "0988901234", "555 Đường MNO")] // Pass: Hợp lệ
//         [TestCase("user2122_test", "Lê Thị R", "Password111", "invalid@.com", "0901238901", "666 Đường PQR")] // Pass: Email sai → Lỗi
//         public void TestRegistrationLoginAndProfile(string userName, string fullName, string password, string email, string phone, string address)
//         {
//             try
//             {
//                 WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

//                 // Bước 1: Truy cập trang chủ
//                 Console.WriteLine($"Step 1: Navigating to {BaseUrl}");
//                 driver.Navigate().GoToUrl(BaseUrl);
//                 Assert.That(driver.Url, Is.EqualTo(BaseUrl), "Home page not displayed.");
//                 wait.Until(ExpectedConditions.ElementExists(By.TagName("body")));

//                 // Bước 2: Nhấn "Login"
//                 Console.WriteLine("Step 2: Clicking Login link");
//                 var loginLink = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("/html/body/div[1]/div[1]/div/div/ul/li[1]/a")));
//                 loginLink.Click();

//                 // Bước 3: Xác nhận trang đăng nhập và nhấn "Đăng ký ngay"
//                 Console.WriteLine("Step 3: Verifying login page and clicking Register");
//                 wait.Until(d => d.Url.Contains("/NguoiDung/DangNhap"));
//                 Assert.That(driver.Url, Is.EqualTo(LoginUrl), "Login page not displayed.");
//                 var registerLink = wait.Until(ExpectedConditions.ElementToBeClickable(By.LinkText("Đăng ký ngay")));
//                 registerLink.Click();

//                 // Bước 4: Điền form đăng ký và kiểm tra kết quả
//                 Console.WriteLine("Step 4: Filling registration form");
//                 wait.Until(d => d.Url.Contains("/NguoiDung/DangKy"));
//                 Assert.That(driver.Url, Is.EqualTo(RegisterUrl), "Register page not displayed.");
//                 wait.Until(ExpectedConditions.ElementIsVisible(By.Id("UserName")));

//                 driver.FindElement(By.Id("UserName")).SendKeys(userName);
//                 driver.FindElement(By.Id("TenKhachHang")).SendKeys(fullName);
//                 driver.FindElement(By.Id("Password")).SendKeys(password);
//                 driver.FindElement(By.Id("MatKhauXacNhan")).SendKeys(password);
//                 driver.FindElement(By.Id("Email")).SendKeys(email);
//                 driver.FindElement(By.Id("SDT")).SendKeys(phone);
//                 driver.FindElement(By.Id("DiaChi")).SendKeys(address);
//                 driver.FindElement(By.CssSelector(".register-button")).Click();

//                 // Kiểm tra kết quả đăng ký
//                 bool isValidData = userName.Length > 0 && fullName.Length > 0 && password.Length >= 6 && 
//                                    email.Contains("@") && email.Contains(".") && phone.Length >= 10 && address.Length > 0;

//                 try
//                 {
//                     // Chờ thông báo lỗi hoặc chuyển hướng
//                     wait.Until(d => d.FindElements(By.CssSelector(".alert")).Count > 0 || 
//                                    d.FindElements(By.CssSelector(".text-danger:not(:empty)")).Count > 0 || 
//                                    d.Url.Contains("/NguoiDung/DangNhap"));
//                 }
//                 catch (WebDriverTimeoutException)
//                 {
//                     // Không có lỗi hoặc chuyển hướng
//                     if (isValidData)
//                     {
//                         failCount++;
//                         Console.WriteLine($"Test case for {userName}: FAILED - Expected success but no redirect or error.");
//                         Assert.Fail($"Expected success but no redirect or error for {userName}.");
//                     }
//                     else
//                     {
//                         failCount++;
//                         Console.WriteLine($"Test case for {userName}: FAILED - Expected error but none displayed.");
//                         Assert.Fail($"Expected error but none displayed for {userName}.");
//                     }
//                     return;
//                 }

//                 // Nếu có lỗi
//                 if (driver.FindElements(By.CssSelector(".alert")).Count > 0 || 
//                     driver.FindElements(By.CssSelector(".text-danger:not(:empty)")).Count > 0)
//                 {
//                     if (!isValidData)
//                     {
//                         passCount++;
//                         Console.WriteLine($"Test case for {userName}: PASSED - Error displayed as expected.");
//                     }
//                     else
//                     {
//                         failCount++;
//                         Console.WriteLine($"Test case for {userName}: FAILED - Unexpected error for valid data.");
//                         Assert.Fail($"Unexpected error for valid data: {userName}.");
//                     }
//                     return;
//                 }

//                 // Nếu không có lỗi → Tiếp tục đăng nhập
//                 Console.WriteLine("Step 5: Logging in");
//                 wait.Until(d => d.Url.Contains("/NguoiDung/DangNhap"));
//                 Assert.That(driver.Url, Is.EqualTo(LoginUrl), "Login page not displayed after registration.");
//                 wait.Until(ExpectedConditions.ElementIsVisible(By.Id("UserName")));

//                 driver.FindElement(By.Id("UserName")).SendKeys(userName);
//                 driver.FindElement(By.Id("Password")).SendKeys(password);
//                 driver.FindElement(By.CssSelector(".login-button")).Click();

//                 // Bước 6: Click avatar và chọn "Thông tin cá nhân"
//                 Console.WriteLine("Step 6: Clicking avatar and navigating to profile page");
//                 wait.Until(d => d.Url.Contains("/Home/Index"));
//                 Assert.That(driver.Url, Is.EqualTo(BaseUrl), "Home page not displayed after login.");

//                 // Click vào avatar (dropdown toggle)
//                 var avatarLink = wait.Until(ExpectedConditions.ElementToBeClickable(By.CssSelector(".nav-link.dropdown-toggle")));
//                 avatarLink.Click();

//                 // Click vào "Thông tin cá nhân" trong dropdown
//                 var profileLink = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//a[contains(@href, '/NguoiDung/ThongTinCaNhan')]")));
//                 profileLink.Click();

//                 // Bước 7: Xác nhận thông tin cá nhân
//                 Console.WriteLine("Step 7: Verifying profile information");
//                 wait.Until(ExpectedConditions.ElementIsVisible(By.Id("profile-info")));

//                 var displayedUserName = driver.FindElement(By.Id("UserName")).GetAttribute("value");
//                 var displayedFullName = driver.FindElement(By.Id("TenKhachHang")).GetAttribute("value");
//                 var displayedEmail = driver.FindElement(By.Id("Email")).GetAttribute("value");
//                 var displayedPhone = driver.FindElement(By.Id("SDT")).GetAttribute("value");
//                 var displayedAddress = driver.FindElement(By.Id("DiaChi")).Text;

//                 Assert.Multiple(() =>
//                 {
//                     Assert.That(displayedUserName, Is.EqualTo(userName), "Username does not match.");
//                     Assert.That(displayedFullName, Is.EqualTo(fullName), "Full name does not match.");
//                     Assert.That(displayedEmail, Is.EqualTo(email), "Email does not match.");
//                     Assert.That(displayedPhone, Is.EqualTo(phone), "Phone does not match.");
//                     Assert.That(displayedAddress, Is.EqualTo(address), "Address does not match.");
//                 });

//                 passCount++;
//                 Console.WriteLine($"Test case for {userName}: PASSED - Registration and profile info match.");
//             }
//             catch (Exception ex)
//             {
//                 failCount++;
//                 Console.WriteLine($"Test case for {userName}: FAILED - Unexpected exception: {ex.Message}");
//                 Assert.Fail($"Unexpected exception for {userName}: {ex.Message}");
//             }
//         }

//         [TearDown]
//         public void TearDown()
//         {
//             driver?.Quit();
//             driver?.Dispose();
//         }

//         [OneTimeTearDown]
//         public void OneTimeTearDown()
//         {
//             Console.WriteLine($"Test Summary: {passCount} Passed, {failCount} Failed");
//         }
//     }
// }