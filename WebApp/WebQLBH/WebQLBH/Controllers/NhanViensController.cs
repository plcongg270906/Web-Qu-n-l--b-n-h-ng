using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebQLBH.Models;
using WebQLBH.Data;

[SessionAuthorize(3)]
public class NhanViensController : Controller
{
    private readonly AppDbContext _context;

    public NhanViensController(AppDbContext context)
    {
        _context = context;
    }

    // GET: NHANVIENS
    public IActionResult Index()
    {
        var dsQuyen = HttpContext.Session.GetString("DanhSachQuyen") ?? "";

        ViewBag.CoQuyenQuanTri = dsQuyen
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Contains("1");

        ViewBag.CoQuyenReset = ViewBag.CoQuyenQuanTri;

        return View(_context.NhanVien_DS());
    }

    // GET: NHANVIENS/Details/5
    public async Task<IActionResult> Details(NhanVien nv)
    {
        return View(_context.NhanVien_CT(nv.MaNV));
    }

    [SessionAuthorize(1)]
    // GET: NHANVIENS/Create
    public IActionResult Create()
    {
        ViewBag.PhongBans = new SelectList(
            _context.PhongBan_DS(), "MaPB", "TenPB");

        return View();
    }

    // POST: NHANVIENS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [SessionAuthorize(1)]
    public async Task<IActionResult> Create(
        [Bind("MaNV,HoNV,TenNV,DienThoai,Email,TenDN,AnhNV,MaPB")] NhanVien nhanvien)
    {
        _context.NhanVien_Them(nhanvien);
        return RedirectToAction(nameof(Index));
    }

    [SessionAuthorize(1)]
    // GET: NHANVIENS/Edit/5
    public async Task<IActionResult> Edit(byte MaNV)
    {
        ViewBag.PhongBans = new SelectList(
            _context.PhongBan_DS(), "MaPB", "TenPB");

        return View(_context.NhanVien_CT(MaNV));
    }

    // POST: NHANVIENS/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [SessionAuthorize(1)]
    public async Task<IActionResult> Edit(byte? manv,
        [Bind("MaNV,HoNV,TenNV,DienThoai,Email,TenDN,AnhNV,MaPB")] NhanVien nhanvien)
    {
        _context.NhanVien_Sua(nhanvien);
        return RedirectToAction(nameof(Index));
    }

    [SessionAuthorize(1)]
    // GET: NHANVIENS/Delete/5
    public async Task<IActionResult> Delete(NhanVien nv)
    {
        return View(_context.NhanVien_CT(nv.MaNV));
    }

    // POST: NHANVIENS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [SessionAuthorize(1)]
    public IActionResult DeleteConfirmed(NhanVien nv)
    {
        try
        {
            _context.NhanVien_Xoa(nv.MaNV);
            TempData["ThanhCong"] = "Xóa nhân viên thành công.";
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            TempData["ThatBai"] =
                "Không thể xóa nhân viên này vì đã có đơn hàng do nhân viên này lập hoặc nhân viên đang được phân quyền.";
        }

        return RedirectToAction(nameof(Index));
    }

    private bool NhanVienExists(byte? manv)
    {
        return _context.NhanViens.Any(e => e.MaNV == manv);
    }
    private bool KiemTraQuyenQuanTri()
    {
        var MaNV = HttpContext.Session.GetInt32("MaNV");

        if (MaNV == null)
        {
            return false;
        }

        return _context.PhanQuyen_DS().Any(
            pq => pq.MaNV == MaNV.Value && pq.MaQuyen == 1);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    [SessionAuthorize(1)]
    public IActionResult ResetMatKhau(byte MaNV)
    {
        if (!KiemTraQuyenQuanTri())
        {
            return RedirectToAction("AccessDenied", "Account");
        }

        var nv = _context.NhanVien_DS().FirstOrDefault(
            e => e.MaNV == MaNV);

        if (nv == null)
        {
            return NotFound();
        }

        var kq = _context.NhanVien_ResetMatKhau(nv.TenDN);

        if (kq > 0)
        {
            TempData["ThanhCong"] =
                "Reset mật khẩu thành công cho nhân viên "
                + nv.HoNV + " " + nv.TenNV;
        }
        else
        {
            TempData["ThatBai"] = "Reset mật khẩu thất bại.";
        }

        return RedirectToAction(nameof(Index));
    }
}