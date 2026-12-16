using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WebQLBH.Models;
using WebQLBH.Data;

[SessionAuthorize(3)]
public class PhongBansController : Controller
{
    private readonly AppDbContext _context;

    public PhongBansController(AppDbContext context)
    {
        _context = context;
    }

    // GET: PHONGBANS
    public IActionResult Index()
    {
        return View(_context.PhongBan_DS());
    }

    // GET: PHONGBANS/Details/5
    public async Task<IActionResult> Details(PhongBan pb)
    {
        return View(_context.PhongBan_CT(pb.MaPB));
    }

    // GET: PHONGBANS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: PHONGBANS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("MaPB,TenPB")] PhongBan phongban)
    {
        _context.PhongBan_Them(phongban);
        return RedirectToAction(nameof(Index));
    }

    // GET: PHONGBANS/Edit/5
    public async Task<IActionResult> Edit(PhongBan pb)
    {
        return View(_context.PhongBan_CT(pb.MaPB));
    }

    // POST: PHONGBANS/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(byte? id, [Bind("MaPB,TenPB")] PhongBan phongban)
    {
        _context.PhongBan_Sua(phongban);
        return RedirectToAction(nameof(Index));
    }

    // GET: PHONGBANS/Delete/5
    public async Task<IActionResult> Delete(PhongBan pb)
    {
        return View(_context.PhongBan_CT(pb.MaPB));
    }

    // POST: PHONGBANS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(PhongBan pb)
    {
        try
        {
            _context.PhongBan_Xoa(pb.MaPB);
            TempData["ThanhCong"] = "Xóa phòng ban thành công.";
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            TempData["ThatBai"] =
                "Không thể xóa phòng ban này vì còn nhân viên thuộc phòng ban này.";
        }

        return RedirectToAction(nameof(Index));
    }

    private bool PhongBanExists(byte? mapb)
    {
        return _context.PhongBans.Any(e => e.MaPB == mapb);
    }
}