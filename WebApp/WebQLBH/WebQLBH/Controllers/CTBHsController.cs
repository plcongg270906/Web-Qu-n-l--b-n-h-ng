using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebQLBH.Models;
using WebQLBH.Data;

[SessionAuthorize(5)]
public class CTBHsController : Controller
{
    private readonly AppDbContext _context;

    public CTBHsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: CTBHS
    public IActionResult Index()
    {
        return View(_context.CTBH_DS());
    }

    // GET: CTBHS/Details
    public async Task<IActionResult> Details(CTBH ct)
    {
        return View(_context.CTBH_CT(ct.MaDBH, ct.MaSP));
    }

    // GET: CTBHS/Create
    public IActionResult Create()
    {
        ViewBag.DonBHs = new SelectList(
            _context.DonBH_DS(), "MaDBH", "MaDBH");

        ViewBag.SanPhams = new SelectList(
            _context.SanPham_DS(), "MaSP", "TenSP");

        return View();
    }

    // POST: CTBHS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("MaDBH,MaSP,SLB,DGB")] CTBH ctbh)
    {
        _context.CTBH_Them(ctbh);
        return RedirectToAction(nameof(Index));
    }

    // GET: CTBHS/Edit
    public async Task<IActionResult> Edit(string MaDBH, string MaSP)
    {
        return View(_context.CTBH_CT(MaDBH, MaSP));
    }

    // POST: CTBHS/Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit([Bind("MaDBH,MaSP,SLB,DGB")] CTBH ctbh)
    {
        _context.CTBH_Sua(ctbh);
        return RedirectToAction(nameof(Index));
    }

    // GET: CTBHS/Delete
    public async Task<IActionResult> Delete(CTBH ct)
    {
        return View(_context.CTBH_CT(ct.MaDBH, ct.MaSP));
    }

    // POST: CTBHS/Delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(CTBH ct)
    {
        _context.CTBH_Xoa(ct.MaDBH, ct.MaSP);
        return RedirectToAction(nameof(Index));
    }

    private bool CTBHExists(string madbh, string masp)
    {
        return _context.CTBHs.Any(
            e => e.MaDBH == madbh && e.MaSP == masp);
    }
}