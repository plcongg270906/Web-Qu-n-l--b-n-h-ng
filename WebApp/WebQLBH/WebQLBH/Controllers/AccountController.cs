using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using WebQLBH.Data;
using WebQLBH.Models;

public class AccountController : Controller
{
    private readonly AppDbContext _context;

    public AccountController(AppDbContext context)
    {
        _context = context;
    }

    // GET: Account/Login
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    // POST: Account/Login
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Login(string TenDN, string MatKhau,
        string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (string.IsNullOrWhiteSpace(TenDN) ||
            string.IsNullOrWhiteSpace(MatKhau) ||
            TenDN.Length > 50 || MatKhau.Length > 50)
        {
            ModelState.AddModelError(string.Empty,
                "Tên đăng nhập hoặc mật khẩu không hợp lệ.");

            return View();
        }

        var MaNV = _context.NhanVien_DangNhap(TenDN, MatKhau);

        //Không phải nhân viên thì thử đăng nhập bằng tài khoản khách hàng
        if (MaNV == 0)
        {
            var MaKH = _context.KhachHang_DangNhap(TenDN, MatKhau);

            if (MaKH == 0)
            {
                ModelState.AddModelError(string.Empty,
                    "Sai tên đăng nhập hoặc mật khẩu.");

                return View();
            }

            DatPhienKhach(MaKH);

            //Chuyển về trang yêu cầu ban đầu (nếu có), mặc định về trang chủ
            if (!string.IsNullOrEmpty(returnUrl) &&
                Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        //Đọc thông tin chi tiết nhân viên
        var nv = _context.NhanVien_CT(MaNV);

        //Lưu thông tin đăng nhập vào Session
        HttpContext.Session.Clear();
        HttpContext.Session.SetInt32("MaNV", nv.MaNV);
        HttpContext.Session.SetString("Username", nv.TenDN);
        HttpContext.Session.SetString("DisplayName",
            nv.HoNV + " " + nv.TenNV);

        //Luu danh sach quyen vao Session
        var dsQuyen = _context.NhanVien_LayQuyen(nv.MaNV);

        HttpContext.Session.SetString(
            "DanhSachQuyen",
            string.Join(",", dsQuyen));

        //Chuyển về trang yêu cầu ban đầu
        if (!string.IsNullOrEmpty(returnUrl) &&
            Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction("Index", "Dashboard");
    }

    // POST: Account/Logout
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        //Khách hàng đăng xuất thì về trang chủ, nhân viên về trang đăng nhập
        bool laKhach = HttpContext.Session.GetInt32("MaKH") != null &&
            string.IsNullOrEmpty(HttpContext.Session.GetString("Username"));

        HttpContext.Session.Clear();

        if (laKhach)
        {
            return RedirectToAction("Index", "Home");
        }

        return RedirectToAction("Login");
    }

    //Lưu thông tin khách hàng vào Session (không dùng khóa Username/MaNV
    //của nhân viên nên khách không vào được trang quản trị)
    private void DatPhienKhach(short MaKH)
    {
        var kh = _context.KhachHang_CT(MaKH);

        //Giữ lại giỏ hàng khách đã chọn trước khi đăng nhập
        var gioHang = HttpContext.Session.GetString("GioHang");

        HttpContext.Session.Clear();

        if (gioHang != null)
        {
            HttpContext.Session.SetString("GioHang", gioHang);
        }

        HttpContext.Session.SetInt32("MaKH", kh.MaKH);
        HttpContext.Session.SetString("KhachTen",
            kh.HoKH + " " + kh.TenKH);
    }

    // ================= KHÁCH HÀNG ĐĂNG KÝ =================

    private void NapXaPhuong(string? MaXP = null)
    {
        var ds = _context.XaPhuong_DS()
            .Select(x => new
            {
                MaXP = x.MaXP.Trim(),
                Ten = x.TenXP + " - " + x.Tinh.TenTinh
            })
            .ToList();

        ViewBag.XaPhuongs = new SelectList(ds, "MaXP", "Ten", MaXP);
    }

    //Chuẩn hóa chuỗi nhập: bỏ khoảng trắng thừa, rỗng thì thành null
    private static string? Chuan(string? s)
    {
        return string.IsNullOrWhiteSpace(s) ? null : s.Trim();
    }

    // GET: Account/DangKy
    [HttpGet]
    public IActionResult DangKy()
    {
        NapXaPhuong();
        return View(new KhachHang());
    }

    // POST: Account/DangKy
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult DangKy(string HoKH, string TenKH,
        string? DienThoai, string? Email, string DiaChi, string MaXP,
        string TenDN, string MatKhau, string XacNhanMatKhau)
    {
        var kh = new KhachHang
        {
            HoKH = Chuan(HoKH) ?? "",
            TenKH = Chuan(TenKH) ?? "",
            DienThoai = Chuan(DienThoai),
            Email = Chuan(Email),
            DiaChi = Chuan(DiaChi) ?? "",
            MaXP = Chuan(MaXP) ?? "",
            TenDN = Chuan(TenDN) ?? ""
        };

        NapXaPhuong(kh.MaXP);

        string? loi = null;

        if (kh.HoKH == "" || kh.TenKH == "" ||
            kh.DiaChi == "" || kh.MaXP == "")
            loi = "Vui lòng nhập đầy đủ họ, tên, địa chỉ và chọn xã phường.";
        else if (kh.HoKH.Length > 30 || kh.TenKH.Length > 20 ||
                 kh.DiaChi.Length > 50)
            loi = "Họ tối đa 30 ký tự, tên tối đa 20 ký tự, địa chỉ tối đa 50 ký tự.";
        else if (kh.DienThoai != null &&
                 !Regex.IsMatch(kh.DienThoai, @"^\d{9,11}$"))
            loi = "Số điện thoại chỉ gồm 9 đến 11 chữ số.";
        else if (kh.Email != null &&
                 (kh.Email.Length > 40 ||
                  !new EmailAddressAttribute().IsValid(kh.Email)))
            loi = "Email không hợp lệ (tối đa 40 ký tự).";
        else if (!_context.XaPhuong_DS().Any(x => x.MaXP.Trim() == kh.MaXP))
            loi = "Xã phường không hợp lệ.";
        else if (!Regex.IsMatch(kh.TenDN, @"^[A-Za-z0-9._]{4,50}$"))
            loi = "Tên đăng nhập từ 4 đến 50 ký tự, chỉ gồm chữ không dấu, số, dấu chấm và gạch dưới.";
        else if (string.IsNullOrEmpty(MatKhau) ||
                 MatKhau.Length < 8 || MatKhau.Length > 50)
            loi = "Mật khẩu phải từ 8 đến 50 ký tự.";
        else if (MatKhau != XacNhanMatKhau)
            loi = "Xác nhận mật khẩu không trùng khớp.";
        else if (MatKhau == kh.TenDN)
            loi = "Mật khẩu không được trùng tên đăng nhập.";

        if (loi != null)
        {
            ModelState.AddModelError(string.Empty, loi);
            return View(kh);
        }

        try
        {
            var MaKH = _context.KhachHang_DangKy(kh, MatKhau);

            //Đăng ký xong tự đăng nhập luôn
            DatPhienKhach(MaKH);

            TempData["ThanhCong"] = "Đăng ký tài khoản thành công!";
            return RedirectToAction("Index", "Home");
        }
        catch (SqlException ex) when (ex.Number == 50002)
        {
            ModelState.AddModelError(string.Empty,
                "Tên đăng nhập này đã có người dùng, vui lòng chọn tên khác.");
            return View(kh);
        }
    }

    public IActionResult AccessDenied()
    {
        return View();
    }
    // GET: Account/DoiMatKhau
    [HttpGet]
    [SessionAuthorize]
    public IActionResult DoiMatKhau()
    {
        return View();
    }

    // POST: Account/DoiMatKhau
    [HttpPost]
    [SessionAuthorize]
    [ValidateAntiForgeryToken]
    public IActionResult DoiMatKhau(string MatKhauCu,
        string MatKhauMoi, string XacNhanMatKhau)
    {
        var TenDN = HttpContext.Session.GetString("Username");

        if (string.IsNullOrWhiteSpace(MatKhauCu) ||
            string.IsNullOrWhiteSpace(MatKhauMoi) ||
            string.IsNullOrWhiteSpace(XacNhanMatKhau))
        {
            ViewBag.ThongBao = "Vui lòng nhập đầy đủ thông tin.";
            return View();
        }

        if (MatKhauCu.Length > 50 || MatKhauMoi.Length > 50)
        {
            ViewBag.ThongBao = "Mật khẩu không được vượt quá 50 ký tự.";
            return View();
        }

        if (MatKhauMoi.Length < 8)
        {
            ViewBag.ThongBao = "Mật khẩu mới phải có ít nhất 8 ký tự.";
            return View();
        }

        if (MatKhauMoi != XacNhanMatKhau)
        {
            ViewBag.ThongBao = "Xác nhận mật khẩu không trùng khớp.";
            return View();
        }

        if (MatKhauCu == MatKhauMoi)
        {
            ViewBag.ThongBao = "Mật khẩu mới phải khác mật khẩu cũ.";
            return View();
        }

        var kq = _context.NhanVien_DoiMatKhau(
            TenDN, MatKhauCu, MatKhauMoi);

        if (kq > 0)
        {
            TempData["ThanhCong"] = "Đổi mật khẩu thành công!";
            return RedirectToAction(nameof(DoiMatKhau));
        }

        ViewBag.ThongBao = "Mật khẩu cũ không chính xác.";
        return View();
    }
}