using EcommerceMVC.Data;
using EcommerceMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using EcommerceMVC.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;

namespace EcommerceMVC.Controllers
{
    public class CartController : Controller
    {
        private readonly Hshop2023Context db;
        public CartController(Hshop2023Context context)
        {
            db = context;
        }

        public List<CartItem> Cart => HttpContext.Session.Get<List<CartItem>>(MySetting.CART_KEY) ?? new List<CartItem>();
        public IActionResult Index()
        {
            return View(Cart);
        }
        public IActionResult AddToCart(int id, int quantity = 1)
        {
            var gioHang = Cart;
            var item = gioHang.SingleOrDefault(p => p.MaHh == id);
            if (item == null)
            {
                var hangHoa = db.HangHoas.SingleOrDefault(p => p.MaHh == id);
                if(hangHoa == null)
                {
                    TempData["Message"] = $"Khong tim thay hang hoa co ma {id}";
                    return Redirect("/404");
                }
                else
                {
                    item = new CartItem
                    {
                        MaHh = hangHoa.MaHh,
                        Hinh = hangHoa.Hinh ?? string.Empty,
                        TenHh = hangHoa.TenHh,
                        DonGia = hangHoa.DonGia ?? 0,
                        SoLuong = quantity
                    };
                    gioHang.Add(item);
                }
            }
            else
            {
                item.SoLuong += quantity;
            }

            HttpContext.Session.Set<List<CartItem>>(MySetting.CART_KEY, gioHang);
            return RedirectToAction("Index");
        }

        public IActionResult RemoveCart(int id)
        {
            var gioHang = Cart;
            var item = gioHang.SingleOrDefault(p => p.MaHh == id);
            if (item != null)
            {
                gioHang.Remove(item);
                HttpContext.Session.Set<List<CartItem>>(MySetting.CART_KEY, gioHang);
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult UpdateQuantity(int id, int quantity)
        {
            var gioHang = Cart;
            var item = gioHang.SingleOrDefault(p => p.MaHh == id);
            if (item != null)
            {
                item.SoLuong = quantity < 0 ? 0 : quantity;
                if (item.SoLuong == 0)
                {
                    gioHang.Remove(item);
                }
                HttpContext.Session.Set<List<CartItem>>(MySetting.CART_KEY, gioHang);
            }
            var subtotal = gioHang.Sum(p => p.ThanhTien);
            var shipping = 0.0; // shipping excluded from total as requested
            var total = subtotal; // total is exact sum of line totals
            var cartCount = gioHang.Sum(p => p.SoLuong);
            return Json(new
            {
                success = true,
                id,
                quantity = item?.SoLuong ?? 0,
                lineTotal = item?.ThanhTien ?? 0,
                subtotal,
                shipping,
                total,
                cartCount
            });
        }

        [Authorize]
        [HttpGet]
        public IActionResult Checkout() {
            if (Cart.Count == 0)
            {
                return Redirect("/");
            }
            return View(Cart);
        }

        [Authorize]
        [HttpPost]
        public IActionResult Checkout(CheckoutVM model)
        {
            if (ModelState.IsValid)  
            {
                var customerId = HttpContext.User.Claims.SingleOrDefault(p => p.Type == MySetting.CLAIM_CUSTOMERID).Value;
                var khachHang = new KhachHang();
                if (model.GiongKhachHang)
                {
                    khachHang = db.KhachHangs.SingleOrDefault(kh => kh.MaKh == customerId);
                }
                // Copy cart items before clearing session so we can render on Success page
                var cartItems = Cart.ToList();
                var hoadon = new HoaDon
                {
                    MaKh = customerId,
                    HoTen = model.HoTen ?? khachHang.HoTen,
                    DiaChi = model.DiaChi ?? khachHang.DiaChi,
                    DienThoai = model.DienThoai ?? khachHang.DienThoai,
                    NgayDat = DateTime.Now,
                    CachThanhToan = "COD",
                    CachVanChuyen = "Grab",
                    MaTrangThai = 0,
                    GhiChu = model.GhiChu
                };

                db.Database.BeginTransaction();
                try
                {
                    db.Database.CommitTransaction();
                    db.Add(hoadon);
                    db.SaveChanges();

                    var cthds = new List<ChiTietHd>();
                    foreach (var item in Cart)
                    {
                        cthds.Add(new ChiTietHd { 
                            MaHd = hoadon.MaHd,
                            SoLuong = item.SoLuong,
                            DonGia = item.DonGia,
                            MaHh = item.MaHh,
                            GiamGia = 0
                        });
                    }
                    db.AddRange(cthds);
                    db.SaveChanges();
                    var subtotal = cartItems.Sum(p => p.ThanhTien);
                    var shipping = 0.0;
                    var total = subtotal + shipping;

                    // Clear cart
                    HttpContext.Session.Set<List<CartItem>>(MySetting.CART_KEY, new List<CartItem>());

                    var vm = new OrderSuccessVM
                    {
                        OrderId = hoadon.MaHd,
                        OrderDate = hoadon.NgayDat,
                        CustomerName = hoadon.HoTen,
                        Phone = hoadon.DienThoai,
                        Address = hoadon.DiaChi,
                        PaymentMethod = hoadon.CachThanhToan,
                        ShippingMethod = hoadon.CachVanChuyen,
                        Subtotal = subtotal,
                        ShippingFee = shipping,
                        Total = total,
                        Items = cartItems
                    };

                    return View("Success", vm);
                }
                catch
                {
                    db.Database.RollbackTransaction();
                }
            }
            return View(Cart);
        }
    }
}
