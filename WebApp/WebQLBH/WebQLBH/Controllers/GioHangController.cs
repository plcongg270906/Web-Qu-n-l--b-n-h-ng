using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using System.Text.Json;
using WebQLBH.Data;
using WebQLBH.Models;

namespace WebQLBH.Controllers
{
    //Giỏ hàng và đặt hàng của KHÁCH HÀNG
    //Giỏ hàng lưu trong Session dưới dạng JSON: mã sản phẩm -> số lượng
    //(chỉ lưu mã và số lượng, đơn giá luôn đọc lại từ database)
    public class GioHangController : Controller
    {
        private readonly AppDbContext _context;

        private const string KhoaGioHang = "GioHang";

        //Cột SLB trong database là tinyint nên tối đa 255
        private const int SoLuongToiDa = 255;

        public GioHangController(AppDbContext context)
        {
            _context = context;
        }

        // ================= HÀM DÙNG CHUNG =================

        private Dictionary<string, int> DocGioHang()
        {
            var json = HttpContext.Session.GetString(KhoaGioHang);

            if (string.IsNullOrEmpty(json))
            {
                return new Dictionary<string, int>();
            }

            return JsonSerializer.Deserialize<Dictionary<string, int>>(json)
                   ?? new Dictionary<string, int>();
        }

        private void LuuGioHang(Dictionary<string, int> gio)
        {
            if (gio.Count == 0)
            {
                HttpContext.Session.Remove(KhoaGioHang);
                return;
            }

            HttpContext.Session.SetString(KhoaGioHang,
                JsonSerializer.Serialize(gio));
        }

        //Nhân viên không mua hàng, chỉ khách hàng mới dùng giỏ hàng
        private bool LaNhanVien()
        {
            return !string.IsNullOrEmpty(
                HttpContext.Session.GetString("Username"));
        }

        private short? MaKhachDangNhap()
        {
            var maKH = HttpContext.Session.GetInt32("MaKH");

            if (maKH == null || maKH.Value <= 0)
            {
                return null;
            }

            return (short)maKH.Value;
        }

        //Đọc giỏ hàng thành danh sách dòng kèm sản phẩm và tồn kho.
        //Sản phẩm đã bị xóa khỏi database thì bỏ khỏi giỏ.
        private List<GioHangDong> DocDanhSachGio()
        {
            var gio = DocGioHang();
            var ds = new List<GioHangDong>();
            bool coThayDoi = false;

            foreach (var item in gio.ToList())
            {
                var sp = _context.SanPham_CT(item.Key);

                if (sp == null)
                {
                    gio.Remove(item.Key);
                    coThayDoi = true;
                    continue;
                }

                sp.TonKho = _context.SanPham_TonKho(sp.MaSP);

                ds.Add(new GioHangDong
                {
                    SanPham = sp,
                    SoLuong = item.Value
                });
            }

            if (coThayDoi)
            {
                LuuGioHang(gio);
            }

            return ds.OrderBy(x => x.SanPham.TenSP).ToList();
        }

        private IActionResult QuayLai(string? returnUrl)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction(nameof(Index));
        }

        // ================= GIỎ HÀNG =================

        // GET: GioHang
        public IActionResult Index()
        {
            if (LaNhanVien())
            {
                return RedirectToAction("CuaHang", "Home");
            }

            return View(DocDanhSachGio());
        }

        // POST: GioHang/Them
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Them(string maSP, int soLuong = 1,
            string? returnUrl = null)
        {
            if (LaNhanVien())
            {
                return QuayLai(returnUrl);
            }

            var sp = string.IsNullOrWhiteSpace(maSP)
                ? null
                : _context.SanPham_CT(maSP.Trim());

            if (sp == null)
            {
                TempData["ThatBai"] = "Sản phẩm không tồn tại.";
                return QuayLai(returnUrl);
            }

            int tonKho = _context.SanPham_TonKho(sp.MaSP);

            if (tonKho <= 0)
            {
                TempData["ThatBai"] =
                    "Sản phẩm \"" + sp.TenSP + "\" hiện đã hết hàng.";
                return QuayLai(returnUrl);
            }

            if (soLuong < 1)
            {
                soLuong = 1;
            }

            var gio = DocGioHang();
            var khoa = sp.MaSP.Trim();

            int daCo = gio.ContainsKey(khoa) ? gio[khoa] : 0;
            int toiDa = Math.Min(tonKho, SoLuongToiDa);
            int moi = daCo + soLuong;

            if (moi > toiDa)
            {
                moi = toiDa;

                TempData["ThatBai"] = "Sản phẩm \"" + sp.TenSP +
                    "\" chỉ còn " + tonKho + " trong kho, giỏ hàng đã được điều chỉnh.";
            }
            else
            {
                TempData["ThanhCong"] =
                    "Đã thêm \"" + sp.TenSP + "\" vào giỏ hàng.";
            }

            gio[khoa] = moi;
            LuuGioHang(gio);

            return QuayLai(returnUrl);
        }

        // POST: GioHang/CapNhat
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CapNhat(string maSP, int soLuong)
        {
            var gio = DocGioHang();
            var khoa = (maSP ?? "").Trim();

            if (!gio.ContainsKey(khoa))
            {
                return RedirectToAction(nameof(Index));
            }

            if (soLuong < 1)
            {
                gio.Remove(khoa);
            }
            else
            {
                int tonKho = _context.SanPham_TonKho(khoa);
                int toiDa = Math.Min(tonKho, SoLuongToiDa);

                if (soLuong > toiDa)
                {
                    soLuong = toiDa;
                    TempData["ThatBai"] =
                        "Số lượng vượt quá tồn kho (còn " + tonKho + ").";
                }

                if (soLuong < 1)
                {
                    gio.Remove(khoa);
                }
                else
                {
                    gio[khoa] = soLuong;
                }
            }

            LuuGioHang(gio);

            return RedirectToAction(nameof(Index));
        }

        // POST: GioHang/Xoa
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Xoa(string maSP)
        {
            var gio = DocGioHang();

            gio.Remove((maSP ?? "").Trim());
            LuuGioHang(gio);

            return RedirectToAction(nameof(Index));
        }

        // ================= ĐẶT HÀNG =================

        private void NapXaPhuong(string? maXP)
        {
            var ds = _context.XaPhuong_DS()
                .Select(x => new
                {
                    x.MaXP,
                    Ten = x.TenXP + " - " + x.Tinh.TenTinh
                })
                .ToList();

            ViewBag.XaPhuongs = new SelectList(ds, "MaXP", "Ten", maXP);
        }

        // GET: GioHang/DatHang
        [HttpGet]
        public IActionResult DatHang()
        {
            if (LaNhanVien())
            {
                return RedirectToAction("CuaHang", "Home");
            }

            //Chưa đăng nhập thì đăng nhập rồi quay lại trang đặt hàng
            var maKH = MaKhachDangNhap();

            if (maKH == null)
            {
                TempData["ThatBai"] = "Vui lòng đăng nhập để đặt hàng.";

                return RedirectToAction("Login", "Account",
                    new { returnUrl = Url.Action("DatHang", "GioHang") });
            }

            var ds = DocDanhSachGio();

            if (ds.Count == 0)
            {
                return RedirectToAction(nameof(Index));
            }

            KhachHang kh;

            try
            {
                kh = _context.KhachHang_CT(maKH.Value);
            }
            catch
            {
                //Tài khoản khách đã bị quản trị viên xóa
                HttpContext.Session.Remove("MaKH");
                HttpContext.Session.Remove("KhachTen");

                return RedirectToAction("Login", "Account");
            }

            NapXaPhuong(kh.MaXP);

            ViewBag.KhachHang = kh;
            ViewBag.DiaChi = kh.DiaChi;

            return View(ds);
        }

        // POST: GioHang/DatHang
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DatHang(string DCGH, string MaXP,
            string PhuongThuc)
        {
            var maKH = MaKhachDangNhap();

            if (LaNhanVien() || maKH == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var ds = DocDanhSachGio();

            if (ds.Count == 0)
            {
                return RedirectToAction(nameof(Index));
            }

            //Kiểm tra thông tin giao hàng
            string? loi = null;
            DCGH = (DCGH ?? "").Trim();

            if (DCGH == "" || string.IsNullOrWhiteSpace(MaXP))
                loi = "Vui lòng nhập địa chỉ giao hàng và chọn xã phường.";
            else if (DCGH.Length > 50)
                loi = "Địa chỉ giao hàng tối đa 50 ký tự.";
            else if (!_context.XaPhuong_DS().Any(x => x.MaXP == MaXP))
                loi = "Xã phường không hợp lệ.";
            else if (PhuongThuc != "COD")
                loi = "Phương thức thanh toán này chưa được hỗ trợ.";
            else if (ds.Any(x => x.SoLuong > x.SanPham.TonKho))
            {
                var hong = ds.First(x => x.SoLuong > x.SanPham.TonKho);
                TempData["ThatBai"] = "Sản phẩm \"" + hong.SanPham.TenSP +
                    "\" chỉ còn " + Math.Max(hong.SanPham.TonKho, 0) +
                    " trong kho, vui lòng điều chỉnh giỏ hàng.";

                return RedirectToAction(nameof(Index));
            }

            //Người phụ trách đơn đặt hàng online: nhân viên đầu tiên
            //trong hệ thống (cột MaNV của DonBH bắt buộc phải có giá trị)
            var nhanVien = _context.NhanVien_DS()
                .OrderBy(x => x.MaNV)
                .FirstOrDefault();

            if (loi == null && nhanVien == null)
            {
                loi = "Hệ thống chưa có nhân viên tiếp nhận đơn hàng.";
            }

            if (loi != null)
            {
                ModelState.AddModelError(string.Empty, loi);
                NapXaPhuong(MaXP);
                ViewBag.KhachHang = _context.KhachHang_CT(maKH.Value);
                ViewBag.DiaChi = DCGH;

                return View(ds);
            }

            try
            {
                var dsMua = ds
                    .Select(x => new KeyValuePair<string, int>(
                        x.SanPham.MaSP.Trim(), x.SoLuong))
                    .ToList();

                var maDBH = _context.DonBH_DatHang(maKH.Value,
                    nhanVien!.MaNV, DCGH, MaXP, dsMua);

                //Đặt hàng xong thì xóa giỏ hàng
                HttpContext.Session.Remove(KhoaGioHang);

                TempData["MaDBH"] = maDBH;

                return RedirectToAction(nameof(ThanhCong));
            }
            catch (SqlException ex) when (ex.Number >= 50010 &&
                                          ex.Number <= 50013)
            {
                //Lỗi nghiệp vụ do proc báo (hết hàng, giỏ trống...)
                TempData["ThatBai"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
            catch (SqlException)
            {
                ModelState.AddModelError(string.Empty,
                    "Không đặt hàng được, vui lòng thử lại sau.");
                NapXaPhuong(MaXP);
                ViewBag.KhachHang = _context.KhachHang_CT(maKH.Value);
                ViewBag.DiaChi = DCGH;

                return View(ds);
            }
        }

        // GET: GioHang/ThanhCong
        public IActionResult ThanhCong()
        {
            var maDBH = TempData["MaDBH"] as string;

            if (string.IsNullOrEmpty(maDBH))
            {
                return RedirectToAction("Index", "DonHang");
            }

            ViewBag.MaDBH = maDBH;

            return View();
        }
    }
}
