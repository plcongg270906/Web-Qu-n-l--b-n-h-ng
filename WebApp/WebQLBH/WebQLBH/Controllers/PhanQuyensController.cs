using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WebQLBH.Models;
using WebQLBH.Data;

[SessionAuthorize(1)]
public class PhanQuyensController : Controller
{
    private readonly AppDbContext _context;

    public PhanQuyensController(AppDbContext context)
    {
        _context = context;
    }

    // GET: PHANQUYENS
    public IActionResult Index()
    {
        return View(_context.PhanQuyen_DS());
    }

    // GET: PHANQUYENS/Details
    public async Task<IActionResult> Details(PhanQuyen pq)
    {
        return View(_context.PhanQuyen_CT(pq.MaQuyen, pq.MaNV));
    }

    // GET: PHANQUYENS/Create
    public IActionResult Create()
    {
        NapDanhSach();

        return View();
    }

    // POST: PHANQUYENS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("MaQuyen,MaNV")] PhanQuyen phanquyen)
    {
        try
        {
            _context.PhanQuyen_Them(phanquyen);
        }
        catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
        {
            ModelState.AddModelError("",
                "Nhân viên này đã có quyền này rồi.");

            NapDanhSach();

            return View(phanquyen);
        }

        TempData["ThanhCong"] = "Thêm phân quyền thành công.";

        return RedirectToAction(nameof(Index));
    }

    // GET: PHANQUYENS/Edit
    public async Task<IActionResult> Edit(PhanQuyen pq)
    {
        NapDanhSach();

        return View(_context.PhanQuyen_CT(pq.MaQuyen, pq.MaNV));
    }

    // POST: PHANQUYENS/Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(byte MaQuyenCu, byte MaNVCu,
        [Bind("MaQuyen,MaNV")] PhanQuyen phanquyen)
    {
        try
        {
            _context.PhanQuyen_Sua(MaQuyenCu, MaNVCu, phanquyen);
        }
        catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
        {
            ModelState.AddModelError("",
                "Nhân viên này đã có quyền này rồi.");

            NapDanhSach();

            // Giữ lại khóa cũ để lần lưu sau vẫn sửa đúng dòng
            ViewBag.MaQuyenCu = MaQuyenCu;
            ViewBag.MaNVCu = MaNVCu;

            return View(phanquyen);
        }

        TempData["ThanhCong"] = "Cập nhật phân quyền thành công.";

        return RedirectToAction(nameof(Index));
    }

    // GET: PHANQUYENS/Delete
    public async Task<IActionResult> Delete(PhanQuyen pq)
    {
        return View(_context.PhanQuyen_CT(pq.MaQuyen, pq.MaNV));
    }

    // POST: PHANQUYENS/Delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(PhanQuyen pq)
    {
        _context.PhanQuyen_Xoa(pq.MaQuyen, pq.MaNV);

        TempData["ThanhCong"] = "Xóa phân quyền thành công.";

        return RedirectToAction(nameof(Index));
    }

    // Nạp danh sách quyền và nhân viên cho các ô chọn
    private void NapDanhSach()
    {
        ViewBag.Quyens = new SelectList(
            _context.Quyen_DS(), "MaQuyen", "TenQuyen");

        ViewBag.NhanViens = new SelectList(
            _context.NhanVien_DS().Select(nv => new
            {
                nv.MaNV,
                HoTen = nv.HoNV + " " + nv.TenNV
            }), "MaNV", "HoTen");
    }

    private bool PhanQuyenExists(byte MaQuyen, byte MaNV)
    {
        return _context.PhanQuyens.Any(
            e => e.MaQuyen == MaQuyen && e.MaNV == MaNV);
    }
}