using E_Commerce2._0.Common.Common.Enum;
using E_Commerce2._0.Data;
using E_Commerce2._0.Migrations;
using E_Commerce2._0.Models;
using E_Commerce2._0.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MimeKit;
using Stripe.Climate;
using System.Text;
using MailKit.Net.Smtp;
using Order = E_Commerce2._0.Models.Order;

namespace E_Commerce2._0.Controllers
{
    public class ShopController : Controller
    {
        private readonly AppDbContext db;

        public ShopController(AppDbContext _db)
        {
            db = _db;
        }
        //商品列表页面
        public async Task<IActionResult> Index()
        {
            // 获取商品列表
            var products = await db.Products
                .Include(p => p.Images)
                .Include(p => p.Seller) 
                .Where(p => p.ProductStatus == ProductStatus.Active) 
                .Where(p => p.Seller.SellerStatus == Status.Active)  
                .OrderByDescending(p => p.CreateProduct)
                .ToListAsync();

            return View(products);
        }

        public async Task<IActionResult> Details(int id)
        {
            var product = await db.Products
                .Include(p => p.Images)
                .Include(p => p.Seller)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null) return NotFound();

            //如果商品下架 或者 卖家被封禁，都不允许访问
            if (product.ProductStatus != ProductStatus.Active || product.Seller.SellerStatus != Status.Active)
            {
                return RedirectToAction("Index"); // 
            }

            return View(product);
        }

        // 物品展示
        public async Task<IActionResult> Products()
        {
            var productList = await db.Products
                .Include(p => p.Images)
                .Where(p => p.ProductStatus == ProductStatus.Active)
                .OrderByDescending(p => p.ProductId)
                .ToListAsync();
            return View(productList);
        }


        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            try
            {
                // 1. Check Session (User Login)
                var userId = HttpContext.Session.GetInt32("UserLogin");
                if (userId == null)
                {
                    return Json(new { success = false, requireLogin = true, message = "Please login to add items to cart." });
                }

                // 2. Check Product Existence
                var product = await db.Products.FindAsync(productId);
                if (product == null)
                {
                    return Json(new { success = false, message = "Product not found." });
                }

                // 3. Check Stock
                if (product.StockQuantity < quantity)
                {
                    return Json(new { success = false, message = $"Sorry, not enough stock. Only {product.StockQuantity} left." });
                }

                // 4. Check Cart for Existing Item
                var cartItem = await db.Carts.FirstOrDefaultAsync(c => c.ProductId == productId && c.UserId == userId.Value);

                if (cartItem != null)
                {
                    // Update quantity
                    cartItem.Quantity += quantity;
                    db.Carts.Update(cartItem);
                }
                else
                {
                    // Create new cart item
                    // IMPORTANT: Ensure your Cart table allows nulls for other columns if you aren't setting them here.
                    var newCart = new Cart
                    {
                        ProductId = productId,
                        UserId = userId.Value,
                        Quantity = quantity
                    };
                    db.Carts.Add(newCart);
                }

                await db.SaveChangesAsync();
                return Json(new { success = true, message = "Added to cart successfully!" });
            }
            catch (Exception ex)
            {
                // Capture the real error (InnerException) so you can see it in the browser console
                var errorMsg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return Json(new { success = false, message = "Server Error: " + errorMsg });
            }
        }

        public async Task<IActionResult> Cart()
        {
            var userId = HttpContext.Session.GetInt32("UserLogin");
            if (userId == null)
                return View(new List<Cart>());

            var cartItems = await db.Carts
                .Include(c => c.Product)
                .ThenInclude(p => p.Images)
                .Where(c => c.UserId == userId.Value)
                .ToListAsync();

            return View(cartItems);
        }


        // 1. 增加数量 (+)
        [HttpPost]
        public async Task<IActionResult> CartItemIncrement(int id)
        {
            var cartItem = await db.Carts.FindAsync(id);
            if (cartItem != null)
            {
                cartItem.Quantity++;
                db.Carts.Update(cartItem);
                await db.SaveChangesAsync();
            }
            return RedirectToAction("Cart");
        }

        // 2. 减少数量 (-)
        [HttpPost]
        public async Task<IActionResult> CartItemDecrement(int id)
        {
            var cartItem = await db.Carts.FindAsync(id);
            if (cartItem != null)
            {
                if (cartItem.Quantity > 1)
                {
                    cartItem.Quantity--;
                    db.Carts.Update(cartItem);
                }
                else
                {
                    // 如果数量是 1 再减，就直接删除
                    db.Carts.Remove(cartItem);
                }
                await db.SaveChangesAsync();
            }
            return RedirectToAction("Cart");
        }

        // 3. 移除单个商品 (Trash Icon)
        [HttpPost]
        public async Task<IActionResult> RemoveCartItem(int id)
        {
            var cartItem = await db.Carts.FindAsync(id);
            if (cartItem != null)
            {
                db.Carts.Remove(cartItem);
                await db.SaveChangesAsync();
                TempData["Success"] = "Item removed from cart.";
            }
            return RedirectToAction("Cart");
        }

        // 4. 清空购物车 (Clear Cart)
        [HttpPost]
        public async Task<IActionResult> ClearCart()
        {
            // === 调整：使用 GetInt32 ===
            var userId = HttpContext.Session.GetInt32("UserLogin");

            if (userId != null)
            {
                var cartItems = db.Carts.Where(c => c.UserId == userId.Value);
                db.Carts.RemoveRange(cartItems);
                await db.SaveChangesAsync();
                TempData["Success"] = "Cart cleared successfully.";
            }
            return RedirectToAction("Cart");
        }


        //心愿单
        public async Task<IActionResult> Wishlist()
        {
            
            var userId = HttpContext.Session.GetInt32("UserLogin");
            if (userId == null) return RedirectToAction("UserLogin", "User");

            var list = await db.WishList
                .Include(w => w.Product)
                .ThenInclude(p => p.Images)
                .Where(w => w.UserId == userId.Value) // 直接用 int
                .ToListAsync();

            return View(list);
        }

        [HttpPost]
        public IActionResult AddToWishList(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserLogin");

            if (userId == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Please login to add items to wishlist",
                    requireLogin = true,
                });
            }

            var existingItem = db.WishList.FirstOrDefault(w => w.UserId == userId.Value && w.ProductId == id);

            if (existingItem == null)
            {
                var wishlistItem = new WishList
                {
                    UserId = userId.Value,
                    ProductId = id,
                    CreatedDate = DateTime.Now
                };

                db.WishList.Add(wishlistItem);
                db.SaveChanges();

                return Json(new { success = true, message = "Added to WishList！" });
            }
            else
            {
                return Json(new { success = false, message = "This item is already in your WishList." });
            }
        }

        public IActionResult RemoveWishList(int id)
        {
            var item = db.WishList.Find(id);
            if (item != null)
            {
                db.WishList.Remove(item);
                db.SaveChanges();
                TempData["Success"] = "Removed form WishList.";
            }

            return RedirectToAction("WishList");

        }

        // GET: Checkout
        public IActionResult Checkout()
        {

            var userId = HttpContext.Session.GetInt32("UserLogin");
            if (userId == null)
            {
                return RedirectToAction("UserLogin", "User");
            }

                // 直接用 int 查询用户
            var user = db.Users.FirstOrDefault(u => u.UserId == userId.Value);

            // 直接用 int 查询购物车
            var cartItems = db.Carts
                .Include(c => c.Product)
                .Where(c => c.UserId == userId.Value)
                .ToList();

            if (!cartItems.Any())
            {
                TempData["Error"] = "Your cart is empty.";
                return RedirectToAction("Index");
            }

            var model = new CheckoutViewModel
            {
                ReceiverName = user?.UserName,
                Email = user?.Email,
                PhoneNumber = user?.PhoneNumber,
                ShippingAddress = user?.Address,
                CartItems = cartItems,
                GrandTotal = cartItems.Sum(c => c.Quantity * c.Product.Price),
                PaymentMethod = "Direct Bank Transfer"
            };

            return View(model);
        }

        // POST: PlaceOrder
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult PlaceOrder(CheckoutViewModel model)
        {
           
            var userId = HttpContext.Session.GetInt32("UserLogin");
            if (userId == null) return RedirectToAction("UserLogin", "User");

            // 重新获取购物车 (安全起见)
            var cartItems = db.Carts
                .Include(c => c.Product)
                .ThenInclude(p => p.Images)
                .Where(c => c.UserId == userId.Value)
                .ToList();

            if (!cartItems.Any()) return RedirectToAction("Index");

            if (ModelState.IsValid)
            {
                // 1. 创建订单
                var order = new E_Commerce2._0.Models.Order
                {
                    UserId = userId.Value, // 存入 int
                    OrderDate = DateTime.Now,
                    TotalAmount = cartItems.Sum(c => c.Quantity * c.Product.Price),
                    OrderStatus = "Pending",
                    PaymentMethod = model.PaymentMethod,
                    ShippingAddress = model.ShippingAddress,
                    ReceiverName = model.ReceiverName,
                    PhoneNumber = model.PhoneNumber,
                    OrderNotes = model.OrderNotes
                };

                db.Orders.Add(order);
                db.SaveChanges();

                // 2. 创建订单详情 & 扣库存
                foreach (var item in cartItems)
                {
                    string imgName = item.Product.Images?.FirstOrDefault()?.ImageName ?? "no-image.png";

                    db.OrderItems.Add(new OrderItem
                    {
                        OrderId = order.OrderId,
                        ProductId = item.ProductId,
                        ProductName = item.Product.ProductName,
                        ProductImage = item.Product.Images?.FirstOrDefault()?.ImageName,
                        Quantity = item.Quantity,
                        UnitPrice = item.Product.Price
                    });

                    var product = db.Products.Find(item.ProductId);
                    if (product != null)
                    {
                        product.StockQuantity -= item.Quantity;
                    }
                }

                // 3. 清空购物车
                db.Carts.RemoveRange(cartItems);
                db.SaveChanges();

                string emailToSend = model.Email;
                SendOrderEmail(emailToSend, order, cartItems);

                return RedirectToAction("OrderSuccess", new { id = order.OrderId });
            }

            //验证失败 - 重新加载数据
            model.CartItems = cartItems; // 直接复用上面的变量，不用再查数据库
            model.GrandTotal = model.CartItems.Sum(c => c.Quantity * c.Product.Price);

            // 返回当前页面 (View)，让用户修改错误
            return View("Checkout", model);
        }
        public async Task<IActionResult> OrderSuccess(int id)
        {
            // 获取订单详情，包括订单里的商品列表 (OrderItems)
            var order = await db.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null)
            {
                return RedirectToAction("Index");
            }

            // 这一步是为了防止用户偷看别人的订单 (简单的安全检查)
            // 获取当前登录用户 ID
            var userId = HttpContext.Session.GetInt32("UserLogin");
            if (userId == null || order.UserId != userId.Value)
            {
                return RedirectToAction("Index"); // 只能看自己的账单
            }

            return View(order);
        }

        private void SendOrderEmail(string userEmail, Order order, List<Cart> cartItems)
        {
            try
            {
                // 1. 设置邮件基本信息
                var message = new MimeMessage();
                
                message.From.Add(MailboxAddress.Parse("chongcunyip@gmail.com"));
                message.To.Add(MailboxAddress.Parse(userEmail));
                message.Subject = $"Order Confirmation - #{order.OrderId}"; // 标题带上订单号

                // 2. 构建 HTML 邮件内容 (电子账单)
                var sb = new StringBuilder();

                // --- 邮件头部 ---
                sb.Append("<div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; border: 1px solid #ddd; padding: 20px;'>");
                sb.Append("<h2 style='color: #28a745; text-align: center;'>Order Placed Successfully!</h2>");
                sb.Append($"<p>Hi <strong>{order.ReceiverName}</strong>,</p>");
                sb.Append("<p>Thank you for shopping with us. Here is your order receipt:</p>");

                // --- 订单概况 ---
                sb.Append("<div style='background-color: #f8f9fa; padding: 15px; border-radius: 5px; margin-bottom: 20px;'>");
                sb.Append($"<p><strong>Order ID:</strong> #{order.OrderId}</p>");
                sb.Append($"<p><strong>Date:</strong> {order.OrderDate:yyyy-MM-dd HH:mm}</p>");
                sb.Append($"<p><strong>Address:</strong> {order.ShippingAddress}</p>");
                sb.Append($"<p><strong>Payment Method:</strong> {order.PaymentMethod}</p>");
                sb.Append("</div>");

                // --- 商品表格 (核心部分) ---
                sb.Append("<table style='width: 100%; border-collapse: collapse;'>");
                sb.Append("<tr style='background-color: #eee;'>");
                sb.Append("<th style='padding: 10px; text-align: left;'>Product</th>");
                sb.Append("<th style='padding: 10px; text-align: center;'>Qty</th>");
                sb.Append("<th style='padding: 10px; text-align: right;'>Price</th>");
                sb.Append("</tr>");

                foreach (var item in cartItems)
                {
                    decimal totalItemPrice = item.Quantity * item.Product.Price;
                    sb.Append("<tr>");
                    sb.Append($"<td style='padding: 10px; border-bottom: 1px solid #ddd;'>{item.Product.ProductName}</td>");
                    sb.Append($"<td style='padding: 10px; border-bottom: 1px solid #ddd; text-align: center;'>{item.Quantity}</td>");
                    sb.Append($"<td style='padding: 10px; border-bottom: 1px solid #ddd; text-align: right;'>RM {totalItemPrice:N2}</td>");
                    sb.Append("</tr>");
                }
                sb.Append("</table>");

                // --- 总金额 ---
                sb.Append("<div style='text-align: right; margin-top: 20px;'>");
                sb.Append($"<h3>Grand Total: <span style='color: #d9534f;'>RM {order.TotalAmount:N2}</span></h3>");
                sb.Append("</div>");

                sb.Append("<hr style='margin: 30px 0;'>");
                sb.Append("<p style='font-size: 12px; color: #888; text-align: center;'>This is an automated email, please do not reply.</p>");
                sb.Append("</div>");

                // 3. 设置邮件内容
                message.Body = new TextPart("html") { Text = sb.ToString() };

                // 4. 发送邮件 (参考你提供的代码)
                using var smtp = new SmtpClient();
                smtp.Connect("smtp.gmail.com", 587, false); // 注意：有些版本需要加 false
                                                            // 🟢 记得确认你的应用密码是否正确
                smtp.Authenticate("chongcunyip@gmail.com", "dcvusqsmijypgzgw");
                smtp.Send(message);
                smtp.Disconnect(true);
            }
            catch (Exception ex)
            {
                // 如果邮件发送失败，只记录日志，不要让程序崩溃，否则用户会觉得下单失败了
                Console.WriteLine("Email Sending Failed: " + ex.Message);
            }

        }

    }

}


