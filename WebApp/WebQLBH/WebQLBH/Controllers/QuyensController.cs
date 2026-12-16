using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WebQLBH.Models;
using WebQLBH.Data;

[SessionAuthorize(1)]
public class QuyensController : Controller
{
    private readonly AppDbContext _context;

    public QuyensController(AppDbContext context)
    {
        _context = context;
    }

    // GET: QUYENS
    public IActionResult Index()
    {
        return View(_context.Quyen_DS());
    }

    // GET: QUYENS/Details/5
    public async Task<IActionResult> Details(Quyen q)
    {
        return View(_context.Quyen_CT(q.MaQuyen));
    }

    // GET: QUYENS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: QUYENS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("MaQuyen,TenQuyen,MoTa")] Quyen quyen)
    {
        _context.Quyen_Them(quyen);
        return RedirectToAction(nameof(Index));
    }

    // GET: QUYENS/Edit/5
    public async Task<IActionResult> Edit(Quyen q)
    {
        return View(_context.Quyen_CT(q.MaQuyen));
    }

    // POST: QUYENS/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(byte? id, [Bind("MaQuyen,TenQuyen,MoTa")] Quyen quyen)
    {
        _context.Quyen_Sua(quyen);
        return RedirectToAction(nameof(Index));
    }

    // GET: QUYENS/Delete/5
    public async Task<IActionResult> Delete(Quyen q)
    {
        return View(_context.Quyen_CT(q.MaQuyen));
    }

    // POST: QUYENS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(Quyen q)
    {
        try
        {
            _context.Quyen_Xoa(q.MaQuyen);
            TempData["ThanhCong"] = "Xóa quyền thành công.";
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            TempData["ThatBai"] =
                "Không thể xóa quyền này vì còn nhân viên đang được phân quyền này.";
        }

        return RedirectToAction(nameof(Index));
    }

    private bool QuyenExists(byte? maquyen)
    {
        return _context.Quyens.Any(e => e.MaQuyen == maquyen);
    }
}