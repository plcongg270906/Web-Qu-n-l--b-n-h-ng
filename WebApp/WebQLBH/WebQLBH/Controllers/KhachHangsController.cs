using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebQLBH.Models;
using WebQLBH.Data;

[SessionAuthorize(5)]
public class KhachHangsController : Controller
{
    private readonly AppDbContext _context;

    public KhachHangsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: KHACHHANGS
    public IActionResult Index()
    {
        return View(_context.KhachHang_DS());
    }

    // GET: KHACHHANGS/Details/5
    public async Task<IActionResult> Details(KhachHang kh)
    {
        return View(_context.KhachHang_CT(kh.MaKH));
    }

    // GET: KHACHHANGS/Create
    public IActionResult Create()
    {
        ViewBag.XaPhuongs = new SelectList(
            _context.XaPhuong_DS(), "MaXP", "TenXP");

        return View();
    }

    // POST: KHACHHANGS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("MaKH,HoKH,TenKH,DienThoai,Email,DiaChi,MaXP,TenDN")] KhachHang khachhang)
    {
        _context.KhachHang_Them(khachhang);
        return RedirectToAction(nameof(Index));
    }

    // GET: KHACHHANGS/Edit/5
    public async Task<IActionResult> Edit(short MaKH)
    {
        ViewBag.XaPhuongs = new SelectList(
            _context.XaPhuong_DS(), "MaXP", "TenXP");

        return View(_context.KhachHang_CT(MaKH));
    }

    // POST: KHACHHANGS/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(short? makh, [Bind("MaKH,HoKH,TenKH,DienThoai,Email,DiaChi,MaXP,TenDN")] KhachHang khachhang)
    {
        _context.KhachHang_Sua(khachhang);
        return RedirectToAction(nameof(Index));
    }

    // GET: KHACHHANGS/Delete/5
    public async Task<IActionResult> Delete(KhachHang kh)
    {
        return View(_context.KhachHang_CT(kh.MaKH));
    }

    // POST: KHACHHANGS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(KhachHang kh)
    {
        try
        {
            _context.KhachHang_Xoa(kh.MaKH);
            TempData["ThanhCong"] = "Xóa khách hàng thành công.";
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            TempData["ThatBai"] =
                "Không thể xóa khách hàng này vì đã có đơn bán hàng của khách hàng này.";
        }

        return RedirectToAction(nameof(Index));
    }

    private bool KhachHangExists(short? makh)
    {
        return _context.KhachHangs.Any(e => e.MaKH == makh);
    }
}