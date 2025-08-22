// using NUnit.Framework;
// using OpenQA.Selenium;
// using OpenQA.Selenium.Chrome;
// using OpenQA.Selenium.Support.UI;
// using OfficeOpenXml;
// using SeleniumExtras.WaitHelpers;
// using System;
// using System.Collections.Generic;
// using System.IO;

// namespace SeleniumNUnitExcel
// {
//     [TestFixture]
//     public class IntegratedRegistrationLoginTests
//     {
//         private IWebDriver driver;
//         private List<string[]> reportData;
//         private const string BaseUrl = "https://localhost:44333/Home/Index";
//         private const string LoginUrl = "https://localhost:44333/NguoiDung/DangNhap";
//         private const string RegisterUrl = "https://localhost:44333/NguoiDung/DangKy";

//         [OneTimeSetUp]
//         public void OneTimeSetUp()
//         {
//             reportData = new List<string[]>
//             {
//                 new[] { "Test Case", "UserName", "FullName", "Password", "Email", "Phone", "Address", "Test Result", "Error Message", "Timestamp" }
//             };
//             driver = new ChromeDriver();
//             driver.Manage().Window.Maximize();
//             driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
//             ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
//         }

//         [SetUp]
//         public void Setup()
//         {
//             driver.Navigate().GoToUrl(BaseUrl);
//         }

//         private static IEnumerable<object[]> GetTestData()
//         {
//             string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestData", "IntegratedRegistrationLoginTests.xlsx");
//             Console.WriteLine($"Looking for Excel file at: {filePath}");

//             if (!File.Exists(filePath))
//             {
//                 throw new FileNotFoundException($"Excel file not found at: {filePath}");
//             }

//             using (var package = new ExcelPackage(new FileInfo(filePath)))
//             {
//                 var worksheet = package.Workbook.Worksheets["TestData"];
//                 if (worksheet == null)
//                 {
//                     throw new InvalidOperationException("Sheet 'TestData' not found in the Excel file.");
//                 }

//                 int rowCount = worksheet.Dimension?.Rows ?? 0;
//                 Console.WriteLine($"Row count in 'TestData' sheet: {rowCount}");
//                 if (rowCount < 2)
//                 {
//                     throw new InvalidOperationException("Excel file 'TestData' sheet has no data rows (minimum 2 rows required).");
//                 }

//                 for (int row = 2; row <= rowCount; row++)
//                 {
//                     yield return new object[]
//                     {
//                         worksheet.Cells[row, 1].Value?.ToString() ?? "",
//                         worksheet.Cells[row, 2].Value?.ToString() ?? "",
//                         worksheet.Cells[row, 3].Value?.ToString() ?? "",
//                         worksheet.Cells[row, 4].Value?.ToString() ?? "",
//                         worksheet.Cells[row, 5].Value?.ToString() ?? "",
//                         worksheet.Cells[row, 6].Value?.ToString() ?? ""
//                     };
//                 }
//             }
//         }

//         [Test, TestCaseSource(nameof(GetTestData))]
//         public void TestRegistrationAndLogin(string userName, string fullName, string password, string email, string phone, string address)
//         {
//             string testResult = "FAILED";
//             string errorMessage = "";
//             WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

//             try
//             {
//                 // Bước 1: Truy cập trang web
//                 driver.Navigate().GoToUrl(BaseUrl);

//                 // Bước 2: Xác minh trang chủ đang hiển thị
//                 Assert.That(driver.Url, Is.EqualTo(BaseUrl), "Home page not displayed.");
//                 wait.Until(ExpectedConditions.ElementExists(By.TagName("body")));

//                 // Bước 3: Chọn nút "Login" trên trang chủ
//                 var loginLink = wait.Until(ExpectedConditions.ElementToBeClickable(By.LinkText("Login")));
//                 loginLink.Click();

//                 // Bước 4: Xác nhận trang "Đăng nhập"
//                 wait.Until(d => d.Url.Contains("/NguoiDung/DangNhap"));
//                 Assert.That(driver.Url, Is.EqualTo(LoginUrl), "Login page not displayed.");
//                 wait.Until(ExpectedConditions.ElementIsVisible(By.Id("UserName")));

//                 // Bước 5: Chọn "Đăng ký ngay" trên trang đăng nhập
//                 var registerLink = wait.Until(ExpectedConditions.ElementToBeClickable(By.LinkText("Đăng ký ngay")));
//                 registerLink.Click();

//                 // Bước 6: Xác nhận trang "Đăng ký"
//                 wait.Until(d => d.Url.Contains("/NguoiDung/DangKy"));
//                 Assert.That(driver.Url, Is.EqualTo(RegisterUrl), "Register page not displayed.");
//                 wait.Until(ExpectedConditions.ElementIsVisible(By.Id("UserName")));

//                 // Bước 7: Nhập thông tin đăng ký
//                 driver.FindElement(By.Id("UserName")).SendKeys(userName);
//                 driver.FindElement(By.Id("TenKhachHang")).SendKeys(fullName);
//                 driver.FindElement(By.Id("Password")).SendKeys(password);
//                 driver.FindElement(By.Id("MatKhauXacNhan")).SendKeys(password);
//                 driver.FindElement(By.Id("Email")).SendKeys(email);
//                 driver.FindElement(By.Id("SDT")).SendKeys(phone);
//                 driver.FindElement(By.Id("DiaChi")).SendKeys(address);

//                 // Bước 8: Ấn nút "Đăng ký"
//                 driver.FindElement(By.CssSelector(".register-button")).Click();

//                 // Bước 9: Xác nhận trang "Đăng nhập"
//                 wait.Until(d => d.Url.Contains("/NguoiDung/DangNhap"));
//                 Assert.That(driver.Url, Is.EqualTo(LoginUrl), "Login page not displayed after registration.");
//                 wait.Until(ExpectedConditions.ElementIsVisible(By.Id("UserName")));

//                 // Bước 10: Nhập thông tin đăng nhập
//                 driver.FindElement(By.Id("UserName")).SendKeys(userName);
//                 driver.FindElement(By.Id("Password")).SendKeys(password);

//                 // Bước 11: Ấn "Đăng nhập"
//                 driver.FindElement(By.CssSelector(".login-button")).Click();

//                 // Bước 12: Xác nhận trang chủ hiển thị "Tên đăng nhập"
//                 wait.Until(d => d.Url.Contains("/Home/Index"));
//                 Assert.That(driver.Url, Is.EqualTo(BaseUrl), "Home page not displayed after login.");
//                 var userNameElement = wait.Until(ExpectedConditions.ElementIsVisible(By.XPath($"//*[contains(text(), '{userName}')]")));
//                 Assert.That(userNameElement.Displayed, Is.True, "Username not displayed on home page.");

//                 testResult = "PASSED";
//             }
//             catch (Exception ex)
//             {
//                 testResult = "FAILED";
//                 errorMessage = ex.Message;
//                 Assert.Fail($"Test failed: {ex.Message}");
//             }
//             finally
//             {
//                 reportData.Add(new[]
//                 {
//                     "Integrated Register-Login Test", userName, fullName, password, email, phone, address,
//                     testResult, errorMessage, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
//                 });
//             }
//         }

//         [OneTimeTearDown]
//         public void OneTimeTearDown()
//         {
//             SaveReport();
//             driver?.Quit();
//             driver?.Dispose();
//         }

//         private void SaveReport()
//         {
//             string reportDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports");
//             Directory.CreateDirectory(reportDir);
//             string reportPath = Path.Combine(reportDir, $"TestReport_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");

//             using (var package = new ExcelPackage())
//             {
//                 var worksheet = package.Workbook.Worksheets.Add("Test Results");
//                 for (int row = 0; row < reportData.Count; row++)
//                 {
//                     for (int col = 0; col < reportData[row].Length; col++)
//                     {
//                         worksheet.Cells[row + 1, col + 1].Value = reportData[row][col];
//                     }
//                 }
//                 worksheet.Cells.AutoFitColumns();
//                 File.WriteAllBytes(reportPath, package.GetAsByteArray());
//                 Console.WriteLine($"Report saved at: {reportPath}");
//             }
//         }
//     }
// }