using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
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
    private readonly IWebHostEnvironment _environment;

    public NhanViensController(
        AppDbContext context,
        IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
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
        [Bind("MaNV,HoNV,TenNV,DienThoai,Email,TenDN,AnhNV,MaPB")] NhanVien nhanvien,
        IFormFile? AnhFile)
    {
        // Kiểm tra tệp ảnh
        if (AnhFile != null && AnhFile.Length > 0)
        {
            string? loi = KiemTraAnh(AnhFile);

            // Nếu ảnh không hợp lệ thì quay lại form
            if (loi != null)
            {
                ModelState.AddModelError(string.Empty, loi);

                ViewBag.PhongBans = new SelectList(
                    _context.PhongBan_DS(), "MaPB", "TenPB", nhanvien.MaPB);

                return View(nhanvien);
            }

            // Lưu ảnh vào thư mục nhân viên, gán tên file vào AnhNV
            nhanvien.AnhNV = await LuuAnh(AnhFile);
        }
        else
        {
            nhanvien.AnhNV = "";
        }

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
        [Bind("MaNV,HoNV,TenNV,DienThoai,Email,TenDN,AnhNV,MaPB")] NhanVien nhanvien,
        IFormFile? AnhFile)
    {
        // Lấy thông tin nhân viên hiện tại để giữ ảnh cũ
        var nhanVienHienTai = _context.NhanVien_CT(nhanvien.MaNV);

        if (nhanVienHienTai == null)
        {
            return NotFound();
        }

        // Kiểm tra ảnh mới nếu người dùng chọn
        if (AnhFile != null && AnhFile.Length > 0)
        {
            string? loi = KiemTraAnh(AnhFile);

            // Nếu ảnh không hợp lệ thì quay lại trang Edit
            if (loi != null)
            {
                ModelState.AddModelError(string.Empty, loi);

                ViewBag.PhongBans = new SelectList(
                    _context.PhongBan_DS(), "MaPB", "TenPB", nhanvien.MaPB);

                nhanvien.AnhNV = nhanVienHienTai.AnhNV;

                return View(nhanvien);
            }

            // Lưu ảnh mới, cập nhật tên ảnh
            nhanvien.AnhNV = await LuuAnh(AnhFile);
        }
        else
        {
            // Không chọn ảnh mới thì giữ ảnh hiện tại
            nhanvien.AnhNV = nhanVienHienTai.AnhNV;
        }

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

    // Kiểm tra định dạng và dung lượng ảnh, trả về nội dung lỗi (null nếu hợp lệ)
    private string? KiemTraAnh(IFormFile anhFile)
    {
        string[] dinhDangAnh =
        {
            ".jpg", ".jpeg", ".png", ".webp", ".gif"
        };

        string extension = Path.GetExtension(
            Path.GetFileName(anhFile.FileName)
        ).ToLowerInvariant();

        if (!dinhDangAnh.Contains(extension))
        {
            return "Chỉ chấp nhận ảnh JPG, JPEG, PNG, WEBP hoặc GIF.";
        }

        if (anhFile.Length > 5 * 1024 * 1024)
        {
            return "Dung lượng ảnh không được vượt quá 5 MB.";
        }

        return null;
    }

    // Lưu ảnh vào wwwroot/images/employees, trả về tên file mới
    private async Task<string> LuuAnh(IFormFile anhFile)
    {
        string extension = Path.GetExtension(
            Path.GetFileName(anhFile.FileName)
        ).ToLowerInvariant();

        string folderPath = Path.Combine(
            _environment.WebRootPath,
            "images",
            "employees"
        );

        Directory.CreateDirectory(folderPath);

        // Tạo tên file mới để tránh trùng ảnh
        string fileName = Guid.NewGuid().ToString("N") + extension;

        string filePath = Path.Combine(folderPath, fileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await anhFile.CopyToAsync(stream);
        }

        return fileName;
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