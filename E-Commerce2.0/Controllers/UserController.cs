using E_Commerce2._0.Data;
using Microsoft.AspNetCore.Mvc;
using E_Commerce2._0.Common.Common.Enum;
using MimeKit;
using MailKit.Net.Smtp;
using E_Commerce2._0.Models;
using System.Text.Json;

namespace E_Commerce2._0.Controllers
{
    public class UserController : Controller
    {
        private readonly AppDbContext db;

        public UserController(AppDbContext _db) 
        {
            db = _db;
        }

        [HttpGet]
        public IActionResult UserLogin()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString("UserLogin")))
            {
                return RedirectToAction("Index", "Shop");   
            }
            return View();
        }

        [HttpPost]
        public IActionResult UserLogin(string Email, string Password)
        {
            if(string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Password))
            {
                return Json(new
                {
                    success = false,
                    message = "Please fill in email and password."
                });
            }

            var user = db.Users.FirstOrDefault(u  => u.Email == Email);

            if(user == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Account not found."
                });
            }

            if(user.Password != Password)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid password"
                });
            }

            if(user.UserStatus != Status.Active)
            {
                return Json(new
                {
                    success = false,
                    message = $"Login failed:Your account status is {user.UserStatus}.Please contact support."
                });
            }

            HttpContext.Session.SetInt32("UserLogin", user.UserId);

            HttpContext.Session.SetString("UserName", user.UserName);

            return Json(new
            {
                success = true,
                message = "Login successful! Redirecting...",
                redirectUrl = "/Shop/Index"
            });
        }
        //发送OTP
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }
        [HttpPost]
        public IActionResult ForgotPassword(string email)
        {
            //检查看数据库有没有email
            var user = db.Users.FirstOrDefault(u => u.Email == email);

            if(user == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Email not found!"
                });
            }

            string otp = GenerateOTP();

            user.OTP = otp;
            user.OTPExpiroy = DateTime.Now.AddMinutes(5);
            db.SaveChanges();

            try
            {
                string body = $"<div style='font-family: Arial;'>" +
                      $"<h3>Reset Password OTP</h3>" +
                      $"<p>Your OTP is:</p>" +
                      $"<h1 style='color: #007bff;'>{otp}</h1>" +
                      $"<p>This code will expire in 5 minutes.</p></div>";

                SendByGmail(email, body);

                HttpContext.Session.SetString("UserResetEmail", email);

                HttpContext.Session.SetString("UserOTP", otp);

                return Json(new
                {
                    success = true,
                    message = "OTP has been sent to your email!",
                    redirectUrl = "/User/ResetPasswordOTP"
                });
            }

            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Mail Error" + ex.Message,
                });
            }
        }

        //验证OTP输入
        [HttpGet]
        public IActionResult ResetPasswordOTP()
        {
            if(string.IsNullOrEmpty(HttpContext.Session.GetString("UserResetEmail")))
            {
                return RedirectToAction(nameof(ForgotPassword));
            }
            return View();
        }

        [HttpPost]
        public IActionResult ResetPasswordOTP(string otp)
        {
            string email = HttpContext.Session.GetString("UserResetEmail");

            if(string.IsNullOrEmpty(email) || string.IsNullOrEmpty(otp))
            {
                return Json(new
                {
                    success = false,
                    message = "Session expired. Please start over."
                });
            } 

            var user = db.Users.FirstOrDefault(u => u.Email == email);

            if(user == null)
            {
                return Json(new
                {
                    success = false,
                    message = "User not found!"
                });
            }

            otp = otp.Replace(" ", "").Trim();

            //检查OTP是否匹配

            if (user.OTP != otp)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid OTP code." 
                });
            }

            if (user.OTPExpiroy < DateTime.Now)
            {
                return Json(new
                {
                    success = false,
                    message = "OTP has expired "
                });
            }

            HttpContext.Session.SetString("UserIsOtpVerified", "true");

            return Json(new
            {
                success = true,
                message = "OTP Verified Successfully!",
                redirectUrl = "/User/ChangePassword"
            });

        }

        //设置新密码
        [HttpGet]
        public IActionResult ChangePassword()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserIsOtpVerified")))
            {
                return RedirectToAction(nameof(ForgotPassword));
            }
            return View();
        }

        [HttpPost]
        public IActionResult ChangePassword(string NewPassword , string ConfirmNewPassword)
        {
            if (string.IsNullOrWhiteSpace(NewPassword))
            {
                return Json(new
                {
                    success = false,
                    message = "Password cannot be empty."
                });
            }

            if(NewPassword != ConfirmNewPassword)
            {
                return Json(new
                {
                    success = false,
                    message = "Password do not match"
                });
            }

            string email = HttpContext.Session.GetString("UserResetEmail");
            if(string.IsNullOrEmpty(email))
            {
                return Json(new
                {
                    success = false,
                    message = "Session expired.",
                    redirectUrl = "/User/ForgotPassword"
                });
            }

            var user = db.Users.FirstOrDefault(x => x.Email == email);

            if(user != null)
            {
                if(user.Password == NewPassword)
                {
                    return Json(new
                    {
                        success = false,
                        message = "New password cannot be as the old one."

                    });
                }
                user.Password = NewPassword;
                user.OTP = null;
                user.OTPExpiroy = null;
                db.SaveChanges();

                HttpContext.Session.Remove("UserResetEmail");
                HttpContext.Session.Remove("UserOTP");
                HttpContext.Session.Remove("UserIsOtpVerified");

                return Json(new
                {
                    success = true,
                    message = "Password changed successfully! Please login.",
                    redirectUrl = "/User/UserLogin"
                });
            }

            return Json(new
            {
                success = false,
                message = "User not found."
            });
        }
        private void SendByGmail(string email, string body)
        {
            var message = new MimeMessage();
            message.From.Add(MailboxAddress.Parse("chongcunyip@gmail.com"));
            message.To.Add(MailboxAddress.Parse(email));
            message.Subject = "Reset Password OTP"; // 邮件标题
            message.Body = new TextPart(MimeKit.Text.TextFormat.Html) { Text = body };

            using var smtp = new SmtpClient();
            smtp.Connect("smtp.gmail.com", 587);
            smtp.Authenticate("chongcunyip@gmail.com", "dcvusqsmijypgzgw"); // 你的应用密码

            try
            {
                smtp.Send(message);
                smtp.Disconnect(true);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Mail Error: " + ex.Message);
                throw; // 抛出异常让外层捕获
            }
        }

        public string GenerateOTP()
        {
            Random random = new Random();
            return random.Next(100000, 999999).ToString();
        }

        //注册资料
        [HttpGet]
        public IActionResult Register()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString("UserLogin")))
            {
                return RedirectToAction("Index", "Shop");
            }
            return View();
        }

        [HttpPost]
        public IActionResult Register(string name, string email,string password,string ConfirmPassword)
        {
            if(string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(ConfirmPassword)) 
            {
                return Json(new
                {
                    success = false,
                    message = "All fields are required."
                });
            }

            if(password != ConfirmPassword)
            {
                return Json(new
                {
                    success = false,
                    message = "Passwords do not match."
                });
            }
            
            if(db.Users.Any(u => u.Email == email))
            {
                return Json(new
                {
                    success = false,
                    message = "This email is already registered"
                });
            }

            string otp = GenerateOTP();

            User tempUser = new User
            {
                UserName = name,
                Email = email,
                Password = password,
                UserStatus = Status.Pending,
                CreateAccount = DateTime.Now,
                OTP = otp,
                OTPExpiroy = DateTime.Now.AddMinutes(5),

                Address = "",
                PhoneNumber = ""
            };

            try
            {
                string body = $"<h3>Welcome to Our Shop! </h3> <p> Your virification code is:</> <h1 style='color:#007bff'>{otp}</h1>";
                SendByGmail(email, body);

                
                string userJson = JsonSerializer.Serialize(tempUser);
                HttpContext.Session.SetString("RegisterUser", userJson);
                HttpContext.Session.SetString("UserOTP", otp);

                return Json(new
                {
                    success = true,
                    message = "OTP sent! Please verify your email.",
                    redirectUrl = "/User/OTP"
                }); 
            }
            catch  (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "System Error: " + ex.Message,
                });
            }
        }

        //验证注册User
        [HttpGet]
        public IActionResult OTP()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("RegisterUser")))
            {
                return RedirectToAction("Register");
            }

            return View();
        }
        [HttpPost]
        public IActionResult VerifyRegisterOTP(string otp)
        {
            string sessionOTP = HttpContext.Session.GetString("UserOTP");
            string cachedUserJson = HttpContext.Session.GetString("RegisterUser");

            if (string.IsNullOrEmpty(sessionOTP) || string.IsNullOrEmpty(cachedUserJson))
            {
                return Json(new
                {
                    success = false,
                    message = "Session expired.Please register again.",
                    redirectUrl = "/User/Register"
                });
            }

            if(otp != sessionOTP)
            {
                return Json(new
                {
                    success = false,
                    message = "Incorrect OTP code."
                });
            }

            try
            {
                var user = JsonSerializer.Deserialize<User>(cachedUserJson);
                if(user == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Data error."
                    });
                }
                user.UserStatus = Status.Active;
                user.OTP = null;
                user.CreateAccount = DateTime.Now;

                db.Users.Add(user);
                db.SaveChanges();

                HttpContext.Session.Remove("UserOTP");
                HttpContext.Session.Remove("RegisterUser");

                return Json(new
                {
                    success = true,
                    message = "Registration Successful! Please Login.",
                    redirectUrl = "/User/UserLogin"
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "DB Error:" + ex.Message
                });
            }
        }

        public IActionResult Profile()
        {
   
            
            var userId = HttpContext.Session.GetInt32("UserLogin");

            if (userId == null)
            {
                return RedirectToAction("UserLogin", "User");
            }

            
           
            var user = db.Users.FirstOrDefault(u => u.UserId == userId.Value);

            
            if (user == null)
            {
                return RedirectToAction("UserLogin");
            }

          
            var orders = db.Orders.Where(o => o.UserId == userId.Value)
                                  .OrderByDescending(o => o.OrderDate)
                                  .ToList();

                
            var model = new E_Commerce2._0.Models.ViewModels.UserDisplayProfile
            {
                User = user,   // 现在这个 user 变量是有数据的了
                Orders = orders
            };

            return View(model);
        }
        [HttpPost]
        public IActionResult UpdateProfile(E_Commerce2._0.Models.ViewModels.UserDisplayProfile model)
        {
            var userId = HttpContext.Session.GetInt32("UserLogin");
            if (userId == null) return RedirectToAction("UserLogin");

            var userInDb = db.Users.FirstOrDefault(u => u.UserId == userId.Value);

            if (userInDb != null)
            {
                // 更新允许修改的字段
                userInDb.UserName = model.User.UserName;
                userInDb.PhoneNumber = model.User.PhoneNumber;
                userInDb.Address = model.User.Address;
                // Email 通常不建议在这里直接改，因为涉及到唯一性和验证

                db.SaveChanges();
                TempData["SuccessMessage"] = "Profile updated successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "User not found.";
            }

            return RedirectToAction("Profile");
        }

        [HttpPost]
    
        public IActionResult ProfileChangePassword(E_Commerce2._0.Models.ViewModels.UserDisplayProfile model)
        {   
            var userId = HttpContext.Session.GetInt32("UserLogin");
            if (userId == null) return RedirectToAction("UserLogin");

            var userInDb = db.Users.FirstOrDefault(u => u.UserId == userId.Value);

            if (userInDb == null)
            {
                return RedirectToAction("UserLogin");
            } 

            // 1. 验证旧密码是否正确
            if (userInDb.Password != model.CurrentPassword)
            {
                TempData["ErrorPassword"] = "Current password is incorrect.";
                return RedirectToAction("Profile");
            }

            // 2. 验证新密码是否有效 (配合 ModelState 或手动检查)
            if (string.IsNullOrEmpty(model.NewPassword) || model.NewPassword != model.ConfirmPassword)
            {
                TempData["ErrorPassword"] = "New passwords do not match or are empty.";
                return RedirectToAction("Profile");
            }

            // 3. 更新密码
            userInDb.Password = model.NewPassword;
            db.SaveChanges();

            TempData["SuccessMessage"] = "Password changed successfully!";
            return RedirectToAction("Profile");
        }


        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Shop");
        }
        
            
        public IActionResult Index()
        {
            return View();
        }

        
    }
}
