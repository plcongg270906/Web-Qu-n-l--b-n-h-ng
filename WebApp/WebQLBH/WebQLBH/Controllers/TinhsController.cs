using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WebQLBH.Models;
using WebQLBH.Data;

[SessionAuthorize(6)]
public class TinhsController : Controller
{
    private readonly AppDbContext _context;

    public TinhsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: TINHS
    public IActionResult Index()
    {
        return View(_context.Tinh_DS());
    }

    // GET: TINHS/Details/5
    public async Task<IActionResult> Details(Tinh t)
    {
        return View(_context.Tinh_CT(t.MaTinh));
    }

    // GET: TINHS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: TINHS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("MaTinh,TenTinh")] Tinh tinh)
    {
        _context.Tinh_Them(tinh);
        return RedirectToAction(nameof(Index));
    }

    // GET: TINHS/Edit/5
    public async Task<IActionResult> Edit(Tinh t)
    {
        return View(_context.Tinh_CT(t.MaTinh));
    }

    // POST: TINHS/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int? id, [Bind("MaTinh,TenTinh")] Tinh tinh)
    {
        _context.Tinh_Sua(tinh);
        return RedirectToAction(nameof(Index));
    }

    // GET: TINHS/Delete/5
    public async Task<IActionResult> Delete(Tinh t)
    {
        return View(_context.Tinh_CT(t.MaTinh));
    }

    // POST: TINHS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(Tinh t)
    {
        try
        {
            _context.Tinh_Xoa(t.MaTinh);
            TempData["ThanhCong"] = "Xóa tỉnh thành công.";
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            TempData["ThatBai"] =
                "Không thể xóa tỉnh này vì còn xã phường thuộc tỉnh này.";
        }

        return RedirectToAction(nameof(Index));
    }

    private bool TinhExists(string matinh)
    {
        return _context.Tinhs.Any(e => e.MaTinh == matinh);
    }
}