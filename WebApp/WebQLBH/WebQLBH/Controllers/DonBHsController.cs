using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebQLBH.Models;
using WebQLBH.Data;

[SessionAuthorize(5)]
public class DonBHsController : Controller
{
    private readonly AppDbContext _context;

    public DonBHsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: DONBHS
    public IActionResult Index()
    {
        return View(_context.DonBH_DS());
    }

    // GET: DONBHS/Details/5
    public async Task<IActionResult> Details(DonBH dbh)
    {
        return View(_context.DonBH_CT(dbh.MaDBH));
    }

    // GET: DONBHS/Create
    public IActionResult Create()
    {
        ViewBag.XaPhuongs = new SelectList(
            _context.XaPhuong_DS(), "MaXP", "TenXP");

        ViewBag.NhanViens = new SelectList(
            _context.NhanVien_DS().Select(nv => new
            {
                nv.MaNV,
                HoTen = nv.HoNV + " " + nv.TenNV
            }), "MaNV", "HoTen");

        ViewBag.KhachHangs = new SelectList(
            _context.KhachHang_DS().Select(kh => new
            {
                kh.MaKH,
                HoTen = kh.HoKH + " " + kh.TenKH
            }), "MaKH", "HoTen");

        return View();
    }

    // POST: DONBHS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(
        [Bind("MaDBH,NgayDat,NgayGiao,DCGH,MaXP,MaNV,MaKH")] DonBH donbh)
    {
        _context.DonBH_Them(donbh);
        return RedirectToAction(nameof(Index));
    }

    // GET: DONBHS/Edit/5
    public async Task<IActionResult> Edit(string MaDBH)
    {
        ViewBag.XaPhuongs = new SelectList(
            _context.XaPhuong_DS(), "MaXP", "TenXP");

        ViewBag.NhanViens = new SelectList(
            _context.NhanVien_DS().Select(nv => new
            {
                nv.MaNV,
                HoTen = nv.HoNV + " " + nv.TenNV
            }), "MaNV", "HoTen");

        ViewBag.KhachHangs = new SelectList(
            _context.KhachHang_DS().Select(kh => new
            {
                kh.MaKH,
                HoTen = kh.HoKH + " " + kh.TenKH
            }), "MaKH", "HoTen");

        return View(_context.DonBH_CT(MaDBH));
    }

    // POST: DONBHS/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(string madbh,
        [Bind("MaDBH,NgayDat,NgayGiao,DCGH,MaXP,MaNV,MaKH")] DonBH donbh)
    {
        _context.DonBH_Sua(donbh);
        return RedirectToAction(nameof(Index));
    }

    // GET: DONBHS/Delete/5
    public async Task<IActionResult> Delete(DonBH dbh)
    {
        return View(_context.DonBH_CT(dbh.MaDBH));
    }

    // POST: DONBHS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(DonBH dbh)
    {
        _context.DonBH_Xoa(dbh.MaDBH);
        return RedirectToAction(nameof(Index));
    }

    private bool DonBHExists(string madbh)
    {
        return _context.DonBHs.Any(e => e.MaDBH == madbh);
    }
}