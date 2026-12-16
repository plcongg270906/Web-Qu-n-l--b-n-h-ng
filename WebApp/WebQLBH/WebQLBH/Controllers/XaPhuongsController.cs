using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebQLBH.Data;
using WebQLBH.Models;

[SessionAuthorize(6)]
public class XaPhuongsController : Controller
{
    private readonly AppDbContext _context;

    public XaPhuongsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: XAPHUONGS
    public async Task<IActionResult> Index()
    {
        return View(_context.XaPhuong_DS());
    }

    // GET: XAPHUONGS/Details/5
    public async Task<IActionResult> Details(XaPhuong xp)
    {
        return View(_context.XaPhuong_CT(xp.MaXP));
    }

    // GET: XAPHUONGS/Create
    public IActionResult Create()
    {
        ViewBag.Tinhs = new SelectList(
            _context.Tinh_DS(), "MaTinh", "TenTinh");

        return View();
    }

    // POST: XAPHUONGS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("MaXP,TenXP,MaTinh")] XaPhuong xaPhuong)
    {
        _context.XaPhuong_Them(xaPhuong);
        return RedirectToAction(nameof(Index));
    }

    // GET: XAPHUONGS/Edit/5
    public async Task<IActionResult> Edit(string MaXP)
    {
        ViewBag.Tinhs = new SelectList(
            _context.Tinh_DS(), "MaTinh", "TenTinh");

        return View(_context.XaPhuong_CT(MaXP));
    }

    // POST: XAPHUONGS/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string maxp,
    [Bind("MaXP,TenXP,MaTinh")] XaPhuong xaPhuong)
    {
        _context.XaPhuong_Sua(xaPhuong);
        return RedirectToAction(nameof(Index));
    }

    // GET: XAPHUONGS/Delete/5
    public async Task<IActionResult> Delete(XaPhuong xp)
    {
        return View(_context.XaPhuong_CT(xp.MaXP));
    }

    // POST: XAPHUONGS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(XaPhuong xp)
    {
        try
        {
            _context.XaPhuong_Xoa(xp.MaXP);
            TempData["ThanhCong"] = "Xóa xã phường thành công.";
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            TempData["ThatBai"] =
                "Không thể xóa xã phường này vì còn khách hàng, nhà cung cấp hoặc đơn bán hàng dùng xã phường này.";
        }

        return RedirectToAction(nameof(Index));
    }

    private bool XaPhuongExists(string maxp)
    {
        return _context.XaPhuongs.Any(e => e.MaXP == maxp);
    }
}