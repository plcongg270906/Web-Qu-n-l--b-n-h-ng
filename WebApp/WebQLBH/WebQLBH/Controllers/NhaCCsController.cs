using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebQLBH.Models;
using WebQLBH.Data;

[SessionAuthorize(4)]
public class NhaCCsController : Controller
{
    private readonly AppDbContext _context;

    public NhaCCsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: NHACCS
    public IActionResult Index()
    {
        return View(_context.NhaCC_DS());
    }

    // GET: NHACCS/Details/5
    public async Task<IActionResult> Details(NhaCC ncc)
    {
        return View(_context.NhaCC_CT(ncc.MaNCC));
    }

    // GET: NHACCS/Create
    public IActionResult Create()
    {
        ViewBag.XaPhuongs = new SelectList(
            _context.XaPhuong_DS(), "MaXP", "TenXP");

        return View();
    }

    // POST: NHACCS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("MaNCC,TenNCC,DienThoai,Email,DiaChi,MaXP")] NhaCC nhacc)
    {
        _context.NhaCC_Them(nhacc);
        return RedirectToAction(nameof(Index));
    }

    // GET: NHACCS/Edit/5
    public async Task<IActionResult> Edit(short MaNCC)
    {
        ViewBag.XaPhuongs = new SelectList(
            _context.XaPhuong_DS(), "MaXP", "TenXP");

        return View(_context.NhaCC_CT(MaNCC));
    }

    // POST: NHACCS/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(short? mancc, [Bind("MaNCC,TenNCC,DienThoai,Email,DiaChi,MaXP")] NhaCC nhacc)
    {
        _context.NhaCC_Sua(nhacc);
        return RedirectToAction(nameof(Index));
    }

    // GET: NHACCS/Delete/5
    public async Task<IActionResult> Delete(NhaCC ncc)
    {
        return View(_context.NhaCC_CT(ncc.MaNCC));
    }

    // POST: NHACCS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(NhaCC ncc)
    {
        try
        {
            _context.NhaCC_Xoa(ncc.MaNCC);
            TempData["ThanhCong"] = "Xóa nhà cung cấp thành công.";
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            TempData["ThatBai"] =
                "Không thể xóa nhà cung cấp này vì đã có đơn mua hàng của nhà cung cấp này.";
        }

        return RedirectToAction(nameof(Index));
    }

    private bool NhaCCExists(short? mancc)
    {
        return _context.NhaCCs.Any(e => e.MaNCC == mancc);
    }
}