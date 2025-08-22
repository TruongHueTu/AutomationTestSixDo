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
//     public class RegisterTests
//     {
//         private static IWebDriver driver;
//         private static List<string[]> reportData;
//         private const string BaseUrl = "https://localhost:44333/Home/Index";
//         private const string RegisterUrl = "https://localhost:44333/NguoiDung/DangKy";

//         [OneTimeSetUp]
//         public void OneTimeSetUp()
//         {
//             reportData = new List<string[]> 
//             { 
//                 new[] { "Test Case", "UserName", "TenKhachHang", "Password", "MatKhauXacNhan", "Email", "SDT", "DiaChi", "Expected Result", "Actual Result", "Test Result", "Error Message", "Timestamp" } 
//             };
//             driver = new ChromeDriver();
//             driver.Manage().Window.Maximize();
//             driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
//         }

//         [SetUp]
//         public void Setup()
//         {
//             driver.Navigate().GoToUrl(BaseUrl);
//         }

//         private static IEnumerable<object[]> GetRegisterData()
//         {
//             ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
//             string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestData", "RegisterData.xlsx");

//             if (!File.Exists(filePath))
//             {
//                 throw new FileNotFoundException($"Excel file not found at: {filePath}");
//             }

//             using (var package = new ExcelPackage(new FileInfo(filePath)))
//             {
//                 var worksheet = package.Workbook.Worksheets[0];
//                 int rowCount = worksheet.Dimension?.Rows ?? 0;

//                 if (rowCount < 2)
//                 {
//                     throw new InvalidOperationException("Excel file has no data rows (minimum 2 rows required).");
//                 }

//                 for (int row = 2; row <= rowCount; row++)
//                 {
//                     yield return new object[]
//                     {
//                         worksheet.Cells[row, 1].Value?.ToString() ?? "", // UserName
//                         worksheet.Cells[row, 2].Value?.ToString() ?? "", // TenKhachHang
//                         worksheet.Cells[row, 3].Value?.ToString() ?? "", // Password
//                         worksheet.Cells[row, 4].Value?.ToString() ?? "", // MatKhauXacNhan
//                         worksheet.Cells[row, 5].Value?.ToString() ?? "", // Email
//                         worksheet.Cells[row, 6].Value?.ToString() ?? "", // SDT
//                         worksheet.Cells[row, 7].Value?.ToString() ?? "", // DiaChi
//                         worksheet.Cells[row, 8].Value?.ToString() ?? ""  // ExpectedResult
//                     };
//                 }
//             }
//         }

//         [Test, TestCaseSource(nameof(GetRegisterData))]
//         public void TestRegister(string userName, string tenKhachHang, string password, string matKhauXacNhan, 
//             string email, string sdt, string diaChi, string expectedResult)
//         {
//             string testResult = "FAILED";
//             string actualResult = "Failed";
//             string errorMessage = "";

//             try
//             {
//                 if (string.IsNullOrEmpty(expectedResult))
//                 {
//                     throw new ArgumentException("ExpectedResult cannot be empty in test data.");
//                 }

//                 // Điều hướng trực tiếp đến trang đăng ký
//                 driver.Navigate().GoToUrl(RegisterUrl);

//                 // Chờ trang đăng ký tải xong
//                 WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
//                 wait.Until(ExpectedConditions.ElementIsVisible(By.Id("UserName")));

//                 // Điền dữ liệu vào form
//                 driver.FindElement(By.Id("UserName")).Clear();
//                 driver.FindElement(By.Id("UserName")).SendKeys(userName);
//                 driver.FindElement(By.Id("TenKhachHang")).Clear();
//                 driver.FindElement(By.Id("TenKhachHang")).SendKeys(tenKhachHang);
//                 driver.FindElement(By.Id("Password")).Clear();
//                 driver.FindElement(By.Id("Password")).SendKeys(password);
//                 driver.FindElement(By.Id("MatKhauXacNhan")).Clear();
//                 driver.FindElement(By.Id("MatKhauXacNhan")).SendKeys(matKhauXacNhan);
//                 driver.FindElement(By.Id("Email")).Clear();
//                 driver.FindElement(By.Id("Email")).SendKeys(email);
//                 driver.FindElement(By.Id("SDT")).Clear();
//                 driver.FindElement(By.Id("SDT")).SendKeys(sdt);
//                 driver.FindElement(By.Id("DiaChi")).Clear();
//                 driver.FindElement(By.Id("DiaChi")).SendKeys(diaChi);

//                 // Nhấn nút đăng ký
//                 driver.FindElement(By.CssSelector(".register-button")).Click();

//                 // Chờ kết quả
//                 try
//                 {
//                     // Kiểm tra thông báo lỗi
//                     var errorElement = wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector(".alert")));
//                     if (errorElement.Displayed)
//                     {
//                         actualResult = "Failed";
//                         errorMessage = errorElement.Text;
//                     }
//                 }
//                 catch (WebDriverTimeoutException)
//                 {
//                     // Không có lỗi, giả định thành công nếu rời khỏi trang đăng ký
//                     wait.Until(d => !d.Url.Contains("/NguoiDung/DangKy"));
//                     actualResult = driver.Url.Contains("/NguoiDung/DangNhap") || driver.Url.Contains("/Home/Index") 
//                         ? "Success" : "Failed";
//                     errorMessage = actualResult == "Failed" ? "Unexpected page redirection" : "";
//                 }

//                 // So sánh kết quả thực tế với kỳ vọng
//                 testResult = actualResult.Equals(expectedResult, StringComparison.OrdinalIgnoreCase) ? "PASSED" : "FAILED";
//                 Assert.That(actualResult, Is.EqualTo(expectedResult).IgnoreCase, $"Registration failed for {userName}. Expected: {expectedResult}, Actual: {actualResult}");
//             }
//             catch (Exception ex)
//             {
//                 testResult = "FAILED";
//                 errorMessage = ex.Message;
//                 Assert.Fail($"Test failed for {userName}: {ex.Message}");
//             }
//             finally
//             {
//                 reportData.Add(new[] 
//                 { 
//                     "Register Test", userName, tenKhachHang, password, matKhauXacNhan, email, sdt, diaChi, 
//                     expectedResult, actualResult, testResult, errorMessage, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") 
//                 });
//             }
//         }

//         [TearDown]
//         public void TearDown()
//         {
//             // Không cần làm gì ở đây
//         }

//         [OneTimeTearDown]
//         public void OneTimeTearDown()
//         {
//             SaveReport();
//             driver?.Quit();
//             driver?.Dispose();
//         }

//         private static void SaveReport()
//         {
//             ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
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