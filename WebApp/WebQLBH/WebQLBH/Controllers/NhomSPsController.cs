
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WebQLBH.Models;
using WebQLBH.Data;

[SessionAuthorize(2, 6)]
public class NhomSPsController : Controller
{
    private readonly AppDbContext _context;

    public NhomSPsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: NHOMSPS
    public async Task<IActionResult> Index()    
    {
        return View(_context.NhomSP_DS());
    }

    // GET: NHOMSPS/Details/5
    public async Task<IActionResult> Details(NhomSP nsp)
    {
        return View(_context.NhomSP_CT(nsp.MaNSP));
    }

    // GET: NHOMSPS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: NHOMSPS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("MaNSP,TenNSP")] NhomSP nhomsp)
    {
        _context.NhomSP_Them(nhomsp);
        return RedirectToAction(nameof(Index));
    }

    // GET: NHOMSPS/Edit/5
    public async Task<IActionResult> Edit(NhomSP nsp)
    {
        return View(_context.NhomSP_CT(nsp.MaNSP));
    }

    // POST: NHOMSPS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(byte? mansp, [Bind("MaNSP,TenNSP")] NhomSP nhomsp)
    {
        _context.NhomSP_Sua(nhomsp);
        return RedirectToAction(nameof(Index));
    }

    // GET: NHOMSPS/Delete/5
    public async Task<IActionResult> Delete(NhomSP nsp)
    {
        return View(_context.NhomSP_CT(nsp.MaNSP));
    }

    // POST: NHOMSPS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(NhomSP nsp)
    {
        try
        {
            _context.NhomSP_Xoa(nsp.MaNSP);
            TempData["ThanhCong"] = "Xóa nhóm sản phẩm thành công.";
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            TempData["ThatBai"] =
                "Không thể xóa nhóm sản phẩm này vì còn loại sản phẩm thuộc nhóm này.";
        }

        return RedirectToAction(nameof(Index));
    }

    private bool NhomSPExists(byte? mansp)
    {
        return _context.NhomSPs.Any(e => e.MaNSP == mansp);
    }
}
