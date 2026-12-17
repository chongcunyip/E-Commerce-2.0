using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using E_Commerce2._0.Common.Common.Enum;
using E_Commerce2._0.Models;
using E_Commerce2._0.Data;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Authorization;

namespace E_Commerce2._0.Controllers
{
    public class AdminController : Controller
    {

        private readonly AppDbContext db;
        
        public AdminController(AppDbContext _db)
        {
            db = _db;
        }

        [HttpGet]//身份检查
        public IActionResult AdminLogin()
        {
            //检查Session 是否有AdminLogin
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString("AdminLogin")))
            {
                //如果Session 不为空，说明用户已经登入过
                return RedirectToAction(nameof(AdminHomePage));
            }
            //如果Session为空，说明是用户已经登入过,展示登入页面
            return View();
        }


        [HttpPost]//登入处理提交数据 [POST请求]
        public IActionResult AdminLogin(string AdminName ,string AdminPassword)
        {
            //检查看有没有空缺
            if(string.IsNullOrEmpty(AdminName) || string.IsNullOrEmpty(AdminPassword))
            {
                //返回Json是Ajax异步提交
                return Json(new { success = false, message = "Please enter your username and password." });
            }

            //从数据库寻找Admin
            var admin = db.Admins.FirstOrDefault(a => a.AdminName == AdminName);

            //如果数据库找不到这个人
            if(admin == null)
            {
                return Json(new { success = false, message = "Admin not found!" });
            }

            //密码比对
            if(admin.Password != AdminPassword)
            {
                return Json(new { success = false, message = "Wrong Password!" });
            }

            //“核心原理”登入成功,发放“通行证”(写入Session)

            //原理：在服务器内存创建一个KEY为“AdminLogin”的记录
            // 只要 Session 不过期，服务器就知道 "AdminLogin" 对应的是谁。
            HttpContext.Session.SetString("AdminLogin",admin.AdminId.ToString());

            return Json(new { success = true, message = "LoginSuccess!!!" });
        }

        [HttpGet]//获取当前登入用户的信息 (用于前端显示)
        public IActionResult GetAdminName()
        {
            //查票：尝试从Session中读取刚才登入时存入的ID
            var adminIdstr = HttpContext.Session.GetString("AdminLogin");

            //如果为空，说明用户没登入，或者Session过期
            if (string.IsNullOrEmpty(adminIdstr))
            {
                return Json(new { error = "Not Logged In" });
            }

            //转换ID类型，因为Session存的是String，这里返回int
            if(int.TryParse(adminIdstr, out int adminId))
            {
                //二次查询：用ID去数据库拿最新的详细信息(名字头像).
                var admin = db.Admins.FirstOrDefault(b => b.AdminId == adminId);

                if( admin != null)
                {   
                    //返回数据,把名字和角色打包发给前端
                    return Json(new
                    {
                        success = true,                                                           
                        adminName = admin.AdminName, // 前端用 response.adminName拿到这个值
                        role = "SuperAdmin"
                    });
                }
            }
            //如果ID解析失败或数据库找不到人，返回失败
            return Json(new { success = false });
        }
        //显示Seller列表
        public IActionResult SellerList()
        {
            return View();
        }

        [HttpGet]
        public IActionResult GetSellerData()
        {
            //查询所有Seller
            var Sellers = db.Sellers.Select(s => new
            {
                id = s.SellerId,
                name = s.SellerName,
                shop = s.ShopName,
                email = s.Email,
                createAccount = s.CreateAccount,
                phone = s.PhoneNumber,
                Status = s.SellerStatus.ToString(),
             })
             .ToList();

           return Json(new {data  = Sellers});
        }
        //显示个人资料(卖家)
        public IActionResult DisplaySellerProfile(int? id)//需要知道看谁的资料
        {
            //检查看有没有 ID 或者 ID 等于0
            if(id == null || id == 0)
            {
                return NotFound();  
            }

            //寻找匹配的数据库
            var Seller = db.Sellers.Find(id);

            //再一次检查
            if (Seller == null)
            {
                return NotFound();
            }
            
            return View(Seller);
        }
        [HttpPost]
        public IActionResult UpdateSellerStatus(int sellerID,int SellerStatus)
        {
            var seller = db.Sellers.Find(sellerID);//寻找Seller
            
            if(seller != null)
            {
                //更新状态
                seller.SellerStatus = (Status)SellerStatus;
                db.SaveChanges();

                //返回Json 告诉前端
                //调
                return Json(new { success = true, message = "Status updated successfully!" });
            }
                
            return Json(new { success = false, message = "Seller not found." });
        }
        //-----------------------------------------------------------------------
        //卖家显示个人资料(用户)
        public IActionResult UserList()
        {
            return View();
        }
        [HttpGet]
        public IActionResult GetUserData()
        {
            var UserList = db.Users.Select(u => new
            {
                id = u.UserId,
                name = u.UserName,
                email = u.Email,
                address = u.Address,
                createAccount = u.CreateAccount,
                phone = u.PhoneNumber,
                Status = u.UserStatus.ToString(),
            })
            .ToList();

            return Json(new { data = UserList });
        }
        public IActionResult DisplayUserProfile(int? id)
        {
            if(id == null ||id == 0)
            {
                return NotFound();
            }

            var user = db.Users.Find(id);

            if(user == null)
            {
                return NotFound();
            }
            return View(user);
        }

        [HttpPost]
        public IActionResult UpdateUserStatus(int UserID ,int UserStatus)
        {
            var user = db.Users.Find(UserID); //寻找user

            if(user != null)
            {
                user.UserStatus = (Status)UserStatus;
                db.SaveChanges();

                return Json(new {success  = true,message = "Status updated successfully!"});
            }

            return Json(new { success = false, message = "User not found!" });
        }

        public IActionResult AdminLogout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction(nameof(AdminLogin));
        }


        public IActionResult AdminHomePage()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminLogin")))
            {
                return RedirectToAction("AdminLogin");
            }

            ViewBag.TotalOrder = db.Orders.Count();
            ViewBag.TotalProduct = db.Products.Count();
            ViewBag.TotalUser = db.Users.Count();
            ViewBag.TotalSeller = db.Sellers.Count();


            var today = DateTime.Today;

            ViewBag.TodayOrder = db.Orders.Where(o => o.OrderDate >= today).Count();
            ViewBag.TodayProduct = db.Products.Where(p => p.CreateProduct >= today).Count();
            ViewBag.TodayUser = db.Users.Where(u => u.CreateAccount >= today).Count();
            ViewBag.TodaySeller = db.Sellers.Where(s => s.CreateAccount >= today).Count();

            return View();
        }

        public async Task<IActionResult> ProductList()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminLogin")))
            {
                return RedirectToAction("AdminLogin");
            }

            var allproduct = await db.Products.Include(p => p.Images).Include(p => p.Seller).OrderByDescending(p => p.CreateProduct).ToListAsync();

            return View(allproduct);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            // 身份验证
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminLogin")))
            {
                return Json(new { success = false, message = "Session expired. Please login again." });
            }

            var product = await db.Products.FindAsync(id);

            if (product == null)
            {
                return Json(new { success = false, message = "Product not found." });
            }

            //核心删除逻辑 

            // 如果当前状态 *不是* Deleted -> 执行“软删除” (移入回收站)
            if (product.ProductStatus != ProductStatus.Deleted)
            {
                product.ProductStatus = ProductStatus.Deleted; // 只是改状态
                await db.SaveChangesAsync(); // 保存修改

                return Json(new
                {
                    success = true,
                    message = "Product moved to Trash (Soft Deleted)."
                });
            }
            // 如果当前状态 *已经是* Deleted -> 执行“硬删除” (永久删除)
            else
            {
              
                if (product.Images != null)
                {
                   
                    db.productImages.RemoveRange(product.Images);
                }

                db.Products.Remove(product); // 真的从数据库删掉
                await db.SaveChangesAsync(); // 保存

                return Json(new
                {
                    success = true,
                    message = "Product permanently deleted from database."
                });
            }
        }

        // 3. 查看商品详情 (Admin 视图)
        public async Task<IActionResult> ProductDetails(int id)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminLogin")))
            {
                return RedirectToAction("AdminLogin");
            }

            if (id == 0) return NotFound();

            var product = await db.Products
                .Include(p => p.Images)
                .Include(p => p.Seller)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null) return NotFound();

            return View(product);
        }

        public async Task<IActionResult> PendingProducts()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminLogin")))
            {
                return RedirectToAction("AdminLogin");
            }

            // 只查询 Status == Pending 的商品
            var pendingProducts = await db.Products
                                      .Include(p => p.Images)
                                      .Include(p => p.Seller)
                                      .Where(p => p.ProductStatus == ProductStatus.Pending) // 🟢 关键过滤
                                      .OrderByDescending(p => p.CreateProduct)
                                      .ToListAsync();

            return View(pendingProducts);
        }

        // 2. 批准商品 (Approve) -> 变成 Active
        [HttpPost]
        public async Task<IActionResult> ApproveProduct(int id)
        {
            var product = await db.Products.FindAsync(id);
            if (product != null)
            {
                product.ProductStatus = ProductStatus.Active; //变更为 Active
                await db.SaveChangesAsync();
                return Json(new { success = true, message = "Product Approved successfully!" });
            }
            return Json(new { success = false, message = "Product not found." });
        }

        // 3. 拒绝商品 (Reject) -> 变成 Rejected
        [HttpPost]
        public async Task<IActionResult> RejectProduct(int id)
        {
            var product = await db.Products.FindAsync(id);
            if (product != null)
            {
                product.ProductStatus = ProductStatus.Rejected; // 
                await db.SaveChangesAsync();
                return Json(new { success = true, message = "Product Rejected." });
            }
            return Json(new { success = false, message = "Product not found." });
        }


        public IActionResult Index()
        {
            return View();
        }
    }
}
