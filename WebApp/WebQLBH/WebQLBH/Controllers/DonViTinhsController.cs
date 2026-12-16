using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WebQLBH.Models;
using WebQLBH.Data;

[SessionAuthorize(2, 6)]
public class DonViTinhsController : Controller
{
    private readonly AppDbContext _context;

    public DonViTinhsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: DONVITINHS
    public IActionResult Index()
    {
        return View(_context.DonViTinh_DS());
    }

    // GET: DONVITINHS/Details/5
    public async Task<IActionResult> Details(DonViTinh dvt)
    {
        return View(_context.DonViTinh_CT(dvt.MaDVT));
    }

    // GET: DONVITINHS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: DONVITINHS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("MaDVT,TenDVT")] DonViTinh donvitinh)
    {
        _context.DonViTinh_Them(donvitinh);
        return RedirectToAction(nameof(Index));
    }

    // GET: DONVITINHS/Edit/5
    public async Task<IActionResult> Edit(DonViTinh dvt)
    {
        return View(_context.DonViTinh_CT(dvt.MaDVT));
    }

    // POST: DONVITINHS/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(byte? id, [Bind("MaDVT,TenDVT")] DonViTinh donvitinh)
    {
        _context.DonViTinh_Sua(donvitinh);
        return RedirectToAction(nameof(Index));
    }

    // GET: DONVITINHS/Delete/5
    public async Task<IActionResult> Delete(DonViTinh dvt)
    {
        return View(_context.DonViTinh_CT(dvt.MaDVT));
    }

    // POST: DONVITINHS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(DonViTinh dvt)
    {
        try
        {
            _context.DonViTinh_Xoa(dvt.MaDVT);
            TempData["ThanhCong"] = "Xóa đơn vị tính thành công.";
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            TempData["ThatBai"] =
                "Không thể xóa đơn vị tính này vì còn sản phẩm đang dùng đơn vị tính này.";
        }

        return RedirectToAction(nameof(Index));
    }

    private bool DonViTinhExists(byte? madvt)
    {
        return _context.DonViTinhs.Any(e => e.MaDVT == madvt);
    }
}