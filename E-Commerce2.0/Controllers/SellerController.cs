using E_Commerce2._0.Data;
using Microsoft.AspNetCore.Mvc;
using E_Commerce2._0.Common.Common.Enum;
using MimeKit;
using MailKit.Net.Smtp;
using System.Text.Json;
using E_Commerce2._0.Models;
using Microsoft.EntityFrameworkCore;
using E_Commerce2._0.Migrations;
using E_Commerce2._0.Models.ViewModels;

namespace E_Commerce2._0.Controllers
{
    public class SellerController : Controller
    {
        private readonly AppDbContext db;

        public SellerController(AppDbContext _db)
        {
            db = _db;
        }

        [HttpGet]
        public IActionResult SellerLogin()
        {
            var GetSellerID = HttpContext.Session.GetString("SellerLogin");
            if (!string.IsNullOrEmpty(GetSellerID))
            {

                return RedirectToAction("Dashboard", "Seller");
            }
            return View();
        }

        [HttpPost]
        public IActionResult SellerLogin(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                return Json(new
                {
                    success = false,
                    message = "Please enter your email and password."
                });
            }

            var Seller = db.Sellers.FirstOrDefault(s => s.Email == email);

            if (Seller == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Account does not exist."
                });
            }


            if (Seller.Password != password)
            {
                return Json(new
                {
                    success = false,
                    message = "Incorrect password."
                });
            }

            // 检查状态 (只允许 Active 登录)
            if (Seller.SellerStatus != Status.Active)
            {
                return Json(new
                {
                    success = false,
                    message = $"Login failed: Your account status is... {Seller.SellerStatus}."
                });
            }

            // 设置 Session (关键步骤)
            HttpContext.Session.SetString("SellerName", Seller.SellerName);
            HttpContext.Session.SetString("SellerLogin", Seller.SellerId.ToString());

            //存入 Status，因为 Layout 需要用到它来显示不同颜色的 Badge
            HttpContext.Session.SetString("SellerStatus", Seller.SellerStatus.ToString());

            if (!string.IsNullOrEmpty(Seller.ProfilePath))
            {
                HttpContext.Session.SetString("SellerProfileImg", Seller.ProfilePath);
            }

            return Json(new
            {
                success = true,
                message = "Login successful! Redirecting..."
            });
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ForgotPassword(string email)
        {
            try
            {
                var seller = db.Sellers.FirstOrDefault(s => s.Email == email);
                if (seller == null)
                {
                    return Json(new { success = false, message = "Email address not found." });
                }

                // 生成 OTP
                string otp = GenerateOTP();
                string body = $"<h3>Reset Password</h3><p>Your OTP is:</p><h1 style='color:red'>{otp}</h1>";

                // 发送邮件 (可能会报错，所以放在 try 里面)
                SendByGmail(email, body);

                // 存 Session
                HttpContext.Session.SetString("ResetEmail", email);
                HttpContext.Session.SetString("ResetOTP", otp);

                // JSON 给前端 AJAX
                return Json(new { success = true, message = "OTP sent to your email!", redirectUrl = "/Seller/ResetPassword" });
            }
            catch (Exception ex)
            {
                //捕获错误，防止 System Error
                return Json(new { success = false, message = "Failed to send email: " + ex.Message });
            }
        }
        public IActionResult ResetPasswordOTP()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ResetPasswordOTP(string otp)
        {
            // 1. 获取 Session 中的 OTP
            string sessionOTP = HttpContext.Session.GetString("ResetOTP");

            // 2. 检查 Session 是否过期
            if (string.IsNullOrEmpty(sessionOTP))
            {
                return Json(new { success = false, message = "Session expired. Please try requesting OTP again." });
            }

            // 3. 验证 OTP 是否匹配
            if (otp == sessionOTP)
            {
                // ✅ 验证成功
                // 可选：标记验证通过状态，防止用户直接跳过这一步去改密码
                HttpContext.Session.SetString("IsOTPVerified", "true");

                return Json(new { success = true, message = "OTP Verified!" });
            }
            else
            {
                // ❌ 验证失败
                return Json(new { success = false, message = "Invalid Verification Code." });
            }
        }

        // 1. 显示修改密码页面 (GET)
        [HttpGet]
        public IActionResult ChangePassword()
        {
            //安全检查：必须先通过 OTP 验证才能进这个页面
            // 如果 Session 里没有 "IsOTPVerified" 标记，说明用户想跳过验证直接改密码，把他踢回第一步
            var isVerified = HttpContext.Session.GetString("IsOTPVerified");
            if (string.IsNullOrEmpty(isVerified) || isVerified != "true")
            {
                return RedirectToAction("ForgotPassword");
            }

            return View(); // 你的 View 文件名应该是 ChangePassword.cshtml
        }

        // 2. 处理修改密码逻辑 (POST)
        [HttpPost]
        public async Task<IActionResult> ChangePassword(string NewPassword, string ConfirmNewPassword)
        {
            // 1. 再次检查安全标记 (防止有人直接用 Postman 发请求)
            if (HttpContext.Session.GetString("IsOTPVerified") != "true")
            {
                return Json(new { success = false, message = "Unauthorized request. Please verify OTP first." });
            }

            // 2. 获取 Session 中的邮箱 (要在给哪个账号改密码)
            string sessionEmail = HttpContext.Session.GetString("ResetEmail");
            if (string.IsNullOrEmpty(sessionEmail))
            {
                return Json(new { success = false, message = "Session expired. Please start over." });
            }

            // 3. 检查密码是否一致
            if (NewPassword != ConfirmNewPassword)
            {
                return Json(new { success = false, message = "Passwords do not match." });
            }

            try
            {
                // 4. 从数据库查找该卖家
                var seller = await db.Sellers.FirstOrDefaultAsync(s => s.Email == sessionEmail);

                if (seller != null)
                {
                    // 5. 更新密码
                    seller.Password = NewPassword; // 实际项目中建议加密存储
                    db.Update(seller);
                    await db.SaveChangesAsync();

                    // 6 修改成功，清理所有 Session，防止用户回退浏览器重复操作
                    HttpContext.Session.Remove("ResetOTP");
                    HttpContext.Session.Remove("ResetEmail");
                    HttpContext.Session.Remove("IsOTPVerified");

                    return Json(new { success = true, message = "Password changed successfully! Please login." });
                }
                else
                {
                    return Json(new { success = false, message = "User not found." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Database error: " + ex.Message });
            }
        }


        public IActionResult Logout()
        {
            HttpContext.Session.Clear(); // 清空 Session
            return RedirectToAction("SellerLogin");
        }



        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public IActionResult Register(string name, string email, string phone, string address, string password, string ConfirmNewPassword)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                return Json(new
                {
                    success = false,
                    message = "Please fill in all required fields (Name, Email, Phone, Password)."
                });
            }

            //检查密码
            if (password != ConfirmNewPassword)
            {
                return Json(new
                {
                    success = false,
                    message = "The two passwords did not match."
                });
            }

            //邮箱重复
            if (db.Sellers.Any(s => s.Email == email))
            {
                return Json(new
                {
                    success = false,
                    message = "This email address has already been registered."
                });
            }


            string otp = GenerateOTP();

            Seller tempSeller = new Seller
            {
                SellerName = name,
                Email = email,
                Password = password,
                PhoneNumber = phone,
                Address = address,
                SellerStatus = Status.Pending, // 默认 Pending
                CreateAccount = DateTime.Now,
                OTP = otp,
                OTPExpiroy = DateTime.Now.AddMinutes(5),
                ShopName = "",
                ProfilePath = ""

            };

            try
            {
                string body = $"<h3>Welcome to the seller system!</h3><p>Your verification code is:</p><h1 style='color:#007bff'>{otp}</h1>";
                SendByGmail(email, body);

                string SellerJson = JsonSerializer.Serialize(tempSeller);
                HttpContext.Session.SetString("RegisterSeller", SellerJson);
                HttpContext.Session.SetString("OTP", otp);

                return Json(new
                {
                    success = true,
                    message = "Verification code has been sent! Please check your email.",
                    redirectUrl = "/Seller/OTP"
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "System error: " + ex.Message });
            }
        }

        [HttpGet]
        public IActionResult OTP()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("OTP")))
            {
                return RedirectToAction("Register");
            }
            return View();
        }

        [HttpPost]
        public IActionResult OTP(string otp)
        {
            string sessionOTP = HttpContext.Session.GetString("OTP");
            string cachedSellerJson = HttpContext.Session.GetString("RegisterSeller");

            if (string.IsNullOrEmpty(sessionOTP) || string.IsNullOrEmpty(cachedSellerJson))
            {
                return Json(new { success = false, message = "Your session has expired. Please register again.", redirectUrl = "/Seller/Register" });
            }


            if (otp != sessionOTP) return Json(new
            {
                success = false,
                message = "Verification code error."
            });



            try
            {
                var seller = JsonSerializer.Deserialize<Seller>(cachedSellerJson);
                if (seller == null)
                {
                    return Json(new { success = false, message = "Data error。" });
                }


                seller.SellerStatus = Status.Active;
                seller.OTP = null;
                seller.CreateAccount = DateTime.Now;

                if (string.IsNullOrEmpty(seller.PhoneNumber)) seller.PhoneNumber = "";
                if (string.IsNullOrEmpty(seller.Address)) seller.Address = "";
                if (string.IsNullOrEmpty(seller.ShopName)) seller.ShopName = "";
                if (string.IsNullOrEmpty(seller.ProfilePath)) seller.ProfilePath = "";

                db.Sellers.Add(seller);
                db.SaveChanges();

                HttpContext.Session.Remove("OTP");
                HttpContext.Session.Remove("RegisterSeller");

                return Json(new { success = true, message = "Registration successful! Please log in.", redirectUrl = "/Seller/SellerLogin" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "System error: " + ex.Message });
            }
        }


        private void SendByGmail(string email, string body)
        {
            var message = new MimeMessage();
            // 发件人
            message.From.Add(MailboxAddress.Parse("chongcunyip@gmail.com"));
            // 收件人
            message.To.Add(MailboxAddress.Parse(email));
            // 邮件标题
            message.Subject = "OTP";
            // 邮件内容 
            message.Body = new TextPart(MimeKit.Text.TextFormat.Html)
            {
                Text = body
            };

            using var smtp = new SmtpClient();

            smtp.Connect("smtp.gmail.com", 587);
            // 身份验证 (邮箱, 应用专用密码)
            smtp.Authenticate("chongcunyip@gmail.com", "dcvusqsmijypgzgw");

            try
            {
                smtp.Send(message); // 发送
                smtp.Disconnect(true); // 断开连接
                Console.WriteLine("Send Successful!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error sending email: " + ex.Message);
            }
        }

        public string GenerateOTP()
        {
            Random random = new Random();
            return random.Next(100000, 999999).ToString();
        }




        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            string sellerIdStr = HttpContext.Session.GetString("SellerLogin");
            if (string.IsNullOrEmpty(sellerIdStr)) return RedirectToAction("SellerLogin");

            int sellerId = int.Parse(sellerIdStr);
            var seller = await db.Sellers.FindAsync(sellerId);
            if (seller == null) return RedirectToAction("SellerLogin");

           
            ViewBag.TotalProducts = await db.Products
                .Where(p => p.SellerId == sellerId && p.ProductStatus != ProductStatus.Deleted)
                .CountAsync();

            var sellerOrderItems = db.OrderItems
                .Include(oi => oi.Order)
                .Where(oi => db.Products.Any(p => p.ProductId == oi.ProductId && p.SellerId == sellerId));

            ViewBag.NewOrders = await sellerOrderItems.Select(oi => oi.OrderId).Distinct().CountAsync();
            ViewBag.TotalRevenue = await sellerOrderItems.SumAsync(oi => oi.UnitPrice * oi.Quantity);
            ViewBag.UniqueVisitors = await sellerOrderItems.Select(oi => oi.Order.UserId).Distinct().CountAsync();

            // 图表数据：过去 6 个月的销售额
            

            var chartLabels = new List<string>();
            var chartData = new List<decimal>();

            // 获取当前日期
            var today = DateTime.Today;

            // 循环过去 6 个月 (从 5 个月前到这个月)
            for (int i = 5; i >= 0; i--)
            {
                var date = today.AddMonths(-i);
                var year = date.Year;
                var month = date.Month;

                // 1. 生成月份标签 (例如: "Jan", "Feb")
                chartLabels.Add(date.ToString("MMM"));

                // 2. 查询该月的总收入
                // 这里需要过滤年份和月份，并且只算该卖家的商品
                var monthlyRevenue = await sellerOrderItems
                    .Where(oi => oi.Order.OrderDate.Year == year && oi.Order.OrderDate.Month == month)
                    .SumAsync(oi => oi.UnitPrice * oi.Quantity);

                chartData.Add(monthlyRevenue);
            }

            // 将数据转为 JSON 字符串传给前端 JS 使用
            ViewBag.ChartLabels = JsonSerializer.Serialize(chartLabels);
            ViewBag.ChartData = JsonSerializer.Serialize(chartData);

            return View(seller);
        }

        [HttpGet]
        public IActionResult Profile()
        {
            string SellerIdStr = HttpContext.Session.GetString("SellerLogin");
            if (string.IsNullOrEmpty(SellerIdStr))
            {
                return RedirectToAction("SellerLogin");
            }


            var seller = db.Sellers.Find(int.Parse(SellerIdStr));
            if (seller == null)
            {
                return RedirectToAction("SellerLogin");
            }

            return View(seller);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProfile(string SellerName, string ShopName, string PhoneNumber, string Address, IFormFile? profilePicture)
        {
            string SellerIdStr = HttpContext.Session.GetString("SellerLogin");
            if (string.IsNullOrEmpty(SellerIdStr))
            {
                return Json(new { success = false, message = "The session has expired.", redirectUrl = "/Seller/SellerLogin" });
            }

            var Seller = await db.Sellers.FindAsync(int.Parse(SellerIdStr));
            if (Seller != null)
            {
                try
                {
                    Seller.SellerName = SellerName;
                    Seller.ShopName = ShopName;
                    Seller.PhoneNumber = PhoneNumber;
                    Seller.Address = Address;

                    if (profilePicture != null && profilePicture.Length > 0)
                    {
                        string fileName = Guid.NewGuid().ToString() + Path.GetExtension(profilePicture.FileName);
                        string uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "lib", "AdminLTE", "assets", "img");

                        if (!Directory.Exists(Path.GetDirectoryName(uploadPath))) Directory.CreateDirectory(Path.GetDirectoryName(uploadPath)!);

                        // 删除旧头像
                        if (!string.IsNullOrEmpty(Seller.ProfilePath))
                        {
                            string oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "lib", "AdminLTE", "assets", "img");
                            if (System.IO.File.Exists(oldPath)) System.IO.File.Delete(oldPath);
                        }

                        using (var stream = new FileStream(uploadPath, FileMode.Create))
                        {
                            await profilePicture.CopyToAsync(stream);
                        }

                        Seller.ProfilePath = fileName;
                        HttpContext.Session.SetString("SellerProfileImg", fileName);
                    }

                    db.Update(Seller);
                    await db.SaveChangesAsync();
                    HttpContext.Session.SetString("SellerName", Seller.SellerName);
                    TempData["ProfileComplete"] = "true";

                    return Json(new { success = true, message = "Personal profile updated successfully！" });
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = "Wrong: " + ex.Message });
                }
            }
            return Json(new { success = false, message = "User not found." });
        }


        public async Task<IActionResult> MyProduct()
        {
            var sellerIdStr = HttpContext.Session.GetString("SellerLogin");
            if (string.IsNullOrEmpty(sellerIdStr)) return RedirectToAction("SellerLogin");

            int sellerId = int.Parse(sellerIdStr);

            // 只查询“当前卖家”的产品
            var myProducts = await db.Products
                                     .Include(p => p.Images)
                                     .Where(p => p.SellerId == sellerId)
                                     .Where(p => p.ProductStatus != ProductStatus.Deleted)
                                     .OrderByDescending(p => p.CreateProduct) // 假设你的字段叫 CreateProduct
                                     .ToListAsync();

            return View(myProducts);
        }

        [HttpGet]
        public IActionResult CreateProduct()
        {
            var SellerId = HttpContext.Session.GetString("SellerLogin");
            if (string.IsNullOrEmpty(SellerId))
            {
                return RedirectToAction("SellerLogin");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProduct(Product product, List<IFormFile> imageFiles)
        {
            // 1. 验证登录
            string sellerIdStr = HttpContext.Session.GetString("SellerLogin");
            if (string.IsNullOrEmpty(sellerIdStr))
            {
                return RedirectToAction("SellerLogin");
            }
            int sellerId = int.Parse(sellerIdStr);

            if (product.Price < 0 || product.StockQuantity < 0)
            {
                // 设置错误信息
                ViewBag.Error = "Price and Quantity cannot be negative (must be 0 or greater).";

                // 返回 View 并把用户刚才填写的 product 数据传回去，避免用户重新填一遍
                return View(product);
            }

            try
            {
                // 1. 先保存 Product 基础信息，为了拿到 ProductId
                product.SellerId = sellerId;
                product.CreateProduct = DateTime.Now;
                product.ProductStatus = ProductStatus.Pending;

                db.Products.Add(product);
                await db.SaveChangesAsync(); // 保存后，product.ProductId 就有值了

                // 2. 循环处理多张图片
                if (imageFiles != null && imageFiles.Count > 0)
                {
                    string webRootPath = Directory.GetCurrentDirectory();
                    string folderPath = Path.Combine(webRootPath, "wwwroot", "lib", "AdminLTE", "assets", "Product");

                    if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

                    foreach (var file in imageFiles)
                    {
                        if (file.Length > 0)
                        {
                            // 保存文件到硬盘
                            string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                            string filePath = Path.Combine(folderPath, fileName);

                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }

                            // 保存记录到 ProductImages 表
                            var newImg = new ProductImage
                            {
                                ImageName = fileName,
                                ProductId = product.ProductId // 关联刚才创建的商品
                            };
                            db.productImages.Add(newImg); // 假设你的 DbSet 叫 ProductImages
                        }
                    }
                    await db.SaveChangesAsync(); // 再次保存图片记录
                }

                TempData["SuccessMessage"] = "Product created successfully!";
                return RedirectToAction("MyProduct");
            }
            catch (Exception ex)
            {
                ViewBag.Error = "System wrong: " + ex.Message;
                return View(product);
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditProduct(int id)
        {
            var sellerIdStr = HttpContext.Session.GetString("SellerLogin");
            if (string.IsNullOrEmpty(sellerIdStr))
            {
                return RedirectToAction("SellerLogin");
            }
            int sellerId = int.Parse(sellerIdStr);

            var product = await db.Products
                                  .Include(p => p.Images)
                                  .FirstOrDefaultAsync(p => p.ProductId == id && p.SellerId == sellerId);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }


        [HttpPost]
        public async Task<IActionResult> EditProduct(int id, Product product, List<IFormFile> newImages, List<int> deleteImageIds)
        {
            // 1. 验证登录
            var sellerIdStr = HttpContext.Session.GetString("SellerLogin");
            if (string.IsNullOrEmpty(sellerIdStr))
            {
                return RedirectToAction("SellerLogin");
            }

            int sellerId = int.Parse(sellerIdStr);

            // 2. 确认 ID 是否匹配
            if (id != product.ProductId)
            {
                return NotFound();
            }


            // 3. 从数据库查出“旧数据”
            var existingProduct = await db.Products
                                  .Include(p => p.Images)
                                  .FirstOrDefaultAsync(p => p.ProductId == id);

            // 安全检查：确保产品属于当前卖家
            if (existingProduct == null || existingProduct.SellerId != sellerId)
            {
                return Unauthorized();
            }

            try
            {
                // 4. 更新字段 
                existingProduct.ProductName = product.ProductName;
                existingProduct.Price = product.Price;
                existingProduct.StockQuantity = product.StockQuantity;
                existingProduct.Description = product.Description;
                existingProduct.ProductStatus = product.ProductStatus;


                // 5. 处理图片更新
                string webRootPath = Directory.GetCurrentDirectory();
                string folderPath = Path.Combine(webRootPath, "wwwroot", "lib", "AdminLTE", "assets", "Product");

                // 确保文件夹存在
                if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

                // 5. 处理删除旧图片
                if (deleteImageIds != null && deleteImageIds.Count > 0)
                {
                    foreach (var imgId in deleteImageIds)
                    {
                        // 在现有图片列表中找到要删除的那张
                        var imgToDelete = existingProduct.Images.FirstOrDefault(i => i.Id == imgId);

                        if (imgToDelete != null)
                        {
                            // A. 删除硬盘上的物理文件
                            string fullPath = Path.Combine(folderPath, imgToDelete.ImageName);
                            if (System.IO.File.Exists(fullPath))
                            {
                                System.IO.File.Delete(fullPath);
                            }

                            // B. 从数据库标记删除 
                            db.productImages.Remove(imgToDelete);
                        }
                    }
                }

                // 6. 处理新增图片
                if (newImages != null && newImages.Count > 0)
                {
                    foreach (var file in newImages)
                    {
                        if (file.Length > 0)
                        {
                            // A. 生成文件名
                            string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                            string filePath = Path.Combine(folderPath, fileName);

                            // B. 保存文件
                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }

                            // C. 添加到数据库集合
                            // 不需要手动 db.Add，直接加到 existingProduct.Images 集合里即可，EF Core 会自动处理
                            existingProduct.Images.Add(new ProductImage
                            {
                                ImageName = fileName,
                                ProductId = id
                            });
                        }
                    }
                }

                // 图片处理逻辑结束 

                // 7. 保存所有更改 (包括商品信息的更新、图片的删除、图片的添加)
                await db.SaveChangesAsync();

                TempData["SuccessMessage"] = "Product update successful!";
                return RedirectToAction("MyProduct");
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Update failed: " + ex.Message;
                return View(product);
            }
        }

        [HttpGet]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            //验证登入
            var SellerIdstr = HttpContext.Session.GetString("SellerLogin");
            if (string.IsNullOrEmpty(SellerIdstr))
            {
                return RedirectToAction("SellerLogin");
            }
            int SellerId = int.Parse(SellerIdstr);

            //查找产品

            var product = await db.Products.FirstOrDefaultAsync(p => p.ProductId == id && p.SellerId == SellerId);

            if (product == null)
            {
                return NotFound();
            }

            try
            {
                product.ProductStatus = ProductStatus.Deleted;

                db.Update(product);
                await db.SaveChangesAsync();

                TempData["SuccessMessage"] = "The product has been moved to the recycle bin (deleted)!";
            }

            catch (Exception ex)
            {
                TempData["Error"] = "Operation failed: " + ex.Message;
            }

            return RedirectToAction("MyProduct");
        }
        [HttpGet]
        public async Task<IActionResult> SoldProductList()
        {
            // 1. 验证登录
            string sellerIdStr = HttpContext.Session.GetString("SellerLogin");
            if (string.IsNullOrEmpty(sellerIdStr)) return RedirectToAction("SellerLogin");
            int sellerId = int.Parse(sellerIdStr);

            // 2. 查询销售记录
            
            var sales = await db.OrderItems
                .Include(oi => oi.Product)               // 关联商品信息
                    .ThenInclude(p => p.Images)          // 关联商品图片
                .Include(oi => oi.Order)                 // 关联订单主表
                    .ThenInclude(o => o.User)            // 关联买家信息 (User)
                .Where(oi => oi.Product.SellerId == sellerId)
                .OrderByDescending(oi => oi.Order.OrderDate)  // 按时间倒序
                .ToListAsync();

            return View(sales);
        }

    }
}