using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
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
        ViewBag.Quyens = new SelectList(
            _context.Quyen_DS(), "MaQuyen", "TenQuyen");

        ViewBag.NhanViens = new SelectList(
            _context.NhanVien_DS().Select(nv => new
            {
                nv.MaNV,
                HoTen = nv.HoNV + " " + nv.TenNV
            }), "MaNV", "HoTen");

        return View();
    }

    // POST: PHANQUYENS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("MaQuyen,MaNV")] PhanQuyen phanquyen)
    {
        _context.PhanQuyen_Them(phanquyen);
        return RedirectToAction(nameof(Index));
    }

    // GET: PHANQUYENS/Edit
    public async Task<IActionResult> Edit(PhanQuyen pq)
    {
        ViewBag.Quyens = new SelectList(
            _context.Quyen_DS(), "MaQuyen", "TenQuyen");

        ViewBag.NhanViens = new SelectList(
            _context.NhanVien_DS().Select(nv => new
            {
                nv.MaNV,
                HoTen = nv.HoNV + " " + nv.TenNV
            }), "MaNV", "HoTen");

        return View(_context.PhanQuyen_CT(pq.MaQuyen, pq.MaNV));
    }

    // POST: PHANQUYENS/Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(byte MaQuyenCu, byte MaNVCu,
        [Bind("MaQuyen,MaNV")] PhanQuyen phanquyen)
    {
        _context.PhanQuyen_Sua(MaQuyenCu, MaNVCu, phanquyen);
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
        return RedirectToAction(nameof(Index));
    }

    private bool PhanQuyenExists(byte MaQuyen, byte MaNV)
    {
        return _context.PhanQuyens.Any(
            e => e.MaQuyen == MaQuyen && e.MaNV == MaNV);
    }
}