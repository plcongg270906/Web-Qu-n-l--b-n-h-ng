using Microsoft.AspNetCore.Mvc;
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

        if (MaNV == 0)
        {
            ModelState.AddModelError(string.Empty,
                "Sai tên đăng nhập hoặc mật khẩu.");

            return View();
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
        HttpContext.Session.Clear();

        return RedirectToAction("Login");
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