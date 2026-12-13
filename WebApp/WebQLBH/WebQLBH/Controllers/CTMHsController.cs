using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebQLBH.Models;
using WebQLBH.Data;

[SessionAuthorize(4)]
public class CTMHsController : Controller
{
    private readonly AppDbContext _context;

    public CTMHsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: CTMHS
    public IActionResult Index()
    {
        return View(_context.CTMH_DS().OrderBy(x => int.Parse(x.MaDMH)).ToList());
    }


    // GET: CTMHS/Details
    public async Task<IActionResult> Details(CTMH ct)
    {
        if (ct == null ||
            string.IsNullOrWhiteSpace(ct.MaDMH) ||
            string.IsNullOrWhiteSpace(ct.MaSP))
        {
            return NotFound();
        }

        var ctmh = _context.CTMH_CT(ct.MaDMH, ct.MaSP);

        if (ctmh == null)
        {
            return NotFound();
        }

        return View(ctmh);
    }


    // GET: CTMHS/Create
    public IActionResult Create(string? MaDMH)
    {
        var dsDonMH = _context.DonMH_DS()
            .Where(d => !d.NgayGiao.HasValue)
            .ToList();

        ViewBag.DonMHs = new SelectList(
            dsDonMH,
            "MaDMH", "MaDMH", MaDMH);

        ViewBag.SanPhams = new SelectList(
            _context.SanPham_DS(),
            "MaSP", "TenSP");

        ViewBag.MaDMH = MaDMH;

        return View();
    }


    // POST: CTMHS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(
        [Bind("MaDMH,MaSP,SLM,DGM")] CTMH ctmh)
    {
        var donmh = _context.DonMH_CT(ctmh.MaDMH);

        if (donmh == null)
        {
            return NotFound();
        }

        if (donmh.NgayGiao.HasValue)
        {
            TempData["ThatBai"] =
                "Đơn mua hàng đã nhận, không thể thêm sản phẩm.";

            return RedirectToAction("Details", "DonMHs",
                new { MaDMH = ctmh.MaDMH });
        }

        if (ctmh.SLM <= 0 || ctmh.DGM < 0)
        {
            TempData["ThatBai"] =
                "Số lượng phải lớn hơn 0 và đơn giá không được âm.";

            return RedirectToAction("Details", "DonMHs",
                new { MaDMH = ctmh.MaDMH });
        }

        var dsCTMH = _context.CTMH_DS_TheoDon(ctmh.MaDMH);

        if (dsCTMH.Any(ct => ct.MaSP == ctmh.MaSP))
        {
            TempData["ThatBai"] =
                "Sản phẩm đã có trong đơn mua hàng.";

            return RedirectToAction("Details", "DonMHs",
                new { MaDMH = ctmh.MaDMH });
        }

        _context.CTMH_Them(ctmh);

        TempData["ThanhCong"] =
            "Thêm sản phẩm vào đơn mua hàng thành công.";

        return RedirectToAction("Details", "DonMHs",
            new { MaDMH = ctmh.MaDMH });
    }


    // GET: CTMHS/Edit
    public async Task<IActionResult> Edit(string MaDMH, string MaSP)
    {
        var ctmh = _context.CTMH_CT(MaDMH, MaSP);

        if (ctmh == null)
        {
            return NotFound();
        }

        if (ctmh.DonMH == null)
        {
            return NotFound();
        }

        if (ctmh.DonMH.NgayGiao.HasValue)
        {
            TempData["ThatBai"] =
                "Đơn mua hàng đã nhận, không thể sửa sản phẩm.";

            return RedirectToAction("Details", "DonMHs",
                new { MaDMH = MaDMH });
        }

        return View(ctmh);
    }


    // POST: CTMHS/Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(
        [Bind("MaDMH,MaSP,SLM,DGM")] CTMH ctmh)
    {
        var ctCu = _context.CTMH_CT(
            ctmh.MaDMH, ctmh.MaSP);

        if (ctCu == null)
        {
            return NotFound();
        }

        if (ctCu.DonMH == null)
        {
            return NotFound();
        }

        if (ctCu.DonMH.NgayGiao.HasValue)
        {
            TempData["ThatBai"] =
                "Đơn mua hàng đã nhận, không thể sửa sản phẩm.";

            return RedirectToAction("Details", "DonMHs",
                new { MaDMH = ctmh.MaDMH });
        }

        if (ctmh.SLM <= 0 || ctmh.DGM < 0)
        {
            TempData["ThatBai"] =
                "Số lượng phải lớn hơn 0 và đơn giá không được âm.";

            return RedirectToAction("Details", "DonMHs",
                new { MaDMH = ctmh.MaDMH });
        }

        _context.CTMH_Sua(ctmh);

        TempData["ThanhCong"] =
            "Cập nhật sản phẩm thành công.";

        return RedirectToAction("Details", "DonMHs",
            new { MaDMH = ctmh.MaDMH });
    }


    // GET: CTMHS/Delete
    public async Task<IActionResult> Delete(CTMH ct)
    {
        if (ct == null ||
            string.IsNullOrWhiteSpace(ct.MaDMH) ||
            string.IsNullOrWhiteSpace(ct.MaSP))
        {
            return NotFound();
        }

        var ctmh = _context.CTMH_CT(ct.MaDMH, ct.MaSP);

        if (ctmh == null)
        {
            return NotFound();
        }

        if (ctmh.DonMH == null)
        {
            return NotFound();
        }

        if (ctmh.DonMH.NgayGiao.HasValue)
        {
            TempData["ThatBai"] =
                "Đơn mua hàng đã nhận, không thể xóa sản phẩm.";

            return RedirectToAction("Details", "DonMHs",
                new { MaDMH = ct.MaDMH });
        }

        return View(ctmh);
    }


    // POST: CTMHS/Delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(CTMH ct)
    {
        var ctmh = _context.CTMH_CT(ct.MaDMH, ct.MaSP);

        if (ctmh == null)
        {
            return NotFound();
        }

        if (ctmh.DonMH == null)
        {
            return NotFound();
        }

        if (ctmh.DonMH.NgayGiao.HasValue)
        {
            TempData["ThatBai"] =
                "Đơn mua hàng đã nhận, không thể xóa sản phẩm.";

            return RedirectToAction("Details", "DonMHs",
                new { MaDMH = ct.MaDMH });
        }

        _context.CTMH_Xoa(ct.MaDMH, ct.MaSP);

        TempData["ThanhCong"] =
            "Xóa sản phẩm khỏi đơn mua hàng thành công.";

        return RedirectToAction("Details", "DonMHs",
            new { MaDMH = ct.MaDMH });
    }
}