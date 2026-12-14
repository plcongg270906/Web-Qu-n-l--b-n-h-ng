using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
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
        return View(_context.CTBH_DS()
            .OrderBy(x => int.TryParse(x.MaDBH, out int so) ? so : int.MaxValue)
            .ThenBy(x => x.MaSP)
            .ToList());
    }


    // GET: CTBHS/Details
    public async Task<IActionResult> Details(CTBH ct)
    {
        if (ct == null ||
            string.IsNullOrWhiteSpace(ct.MaDBH) ||
            string.IsNullOrWhiteSpace(ct.MaSP))
        {
            return NotFound();
        }

        var ctbh = _context.CTBH_CT(ct.MaDBH, ct.MaSP);

        if (ctbh == null)
        {
            return NotFound();
        }

        return View(ctbh);
    }


    // GET: CTBHS/Create
    public IActionResult Create(string? MaDBH)
    {
        NapDanhSach(MaDBH);

        ViewBag.MaDBH = MaDBH;

        return View();
    }


    // POST: CTBHS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(
        [Bind("MaDBH,MaSP,SLB,DGB")] CTBH ctbh)
    {
        // DonBH và SanPham là thuộc tính tham chiếu, form không gửi lên
        ModelState.Remove("DonBH");
        ModelState.Remove("SanPham");

        if (!ModelState.IsValid)
        {
            NapDanhSach(ctbh.MaDBH);
            ViewBag.MaDBH = ctbh.MaDBH;
            return View(ctbh);
        }

        var donbh = _context.DonBH_CT(ctbh.MaDBH);

        if (donbh == null)
        {
            return NotFound();
        }

        if (donbh.NgayGiao.HasValue)
        {
            TempData["ThatBai"] =
                "Đơn bán hàng đã giao, không thể thêm sản phẩm.";

            return RedirectToAction("Details", "DonBHs",
                new { MaDBH = ctbh.MaDBH });
        }

        var dsCTBH = _context.CTBH_DS_TheoDon(ctbh.MaDBH);

        if (dsCTBH.Any(ct => ct.MaSP.Trim() == ctbh.MaSP.Trim()))
        {
            TempData["ThatBai"] =
                "Sản phẩm đã có trong đơn bán hàng.";

            return RedirectToAction("Details", "DonBHs",
                new { MaDBH = ctbh.MaDBH });
        }

        // Số lượng bán không được vượt tồn kho
        int tonKho = _context.SanPham_TonKho(ctbh.MaSP);

        if (ctbh.SLB > tonKho)
        {
            ModelState.AddModelError("SLB",
                "Số lượng bán vượt tồn kho (hiện còn " + tonKho + ").");

            NapDanhSach(ctbh.MaDBH);
            ViewBag.MaDBH = ctbh.MaDBH;
            return View(ctbh);
        }

        _context.CTBH_Them(ctbh);

        TempData["ThanhCong"] =
            "Thêm sản phẩm vào đơn bán hàng thành công.";

        return RedirectToAction("Details", "DonBHs",
            new { MaDBH = ctbh.MaDBH });
    }


    // GET: CTBHS/Edit
    public async Task<IActionResult> Edit(string MaDBH, string MaSP)
    {
        var ctbh = _context.CTBH_CT(MaDBH, MaSP);

        if (ctbh == null)
        {
            return NotFound();
        }

        if (ctbh.DonBH == null)
        {
            return NotFound();
        }

        if (ctbh.DonBH.NgayGiao.HasValue)
        {
            TempData["ThatBai"] =
                "Đơn bán hàng đã giao, không thể sửa sản phẩm.";

            return RedirectToAction("Details", "DonBHs",
                new { MaDBH = MaDBH });
        }

        // Tồn kho hiện tại đã trừ số lượng của dòng này,
        // nên cộng lại để ra số lượng tối đa có thể bán
        ViewBag.ConBan = _context.SanPham_TonKho(ctbh.MaSP) + ctbh.SLB;

        return View(ctbh);
    }


    // POST: CTBHS/Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(
        [Bind("MaDBH,MaSP,SLB,DGB")] CTBH ctbh)
    {
        ModelState.Remove("DonBH");
        ModelState.Remove("SanPham");

        var ctCu = _context.CTBH_CT(
            ctbh.MaDBH, ctbh.MaSP);

        if (ctCu == null)
        {
            return NotFound();
        }

        if (ctCu.DonBH == null)
        {
            return NotFound();
        }

        if (ctCu.DonBH.NgayGiao.HasValue)
        {
            TempData["ThatBai"] =
                "Đơn bán hàng đã giao, không thể sửa sản phẩm.";

            return RedirectToAction("Details", "DonBHs",
                new { MaDBH = ctbh.MaDBH });
        }

        int conBan = _context.SanPham_TonKho(ctbh.MaSP) + ctCu.SLB;

        if (ctbh.SLB > conBan)
        {
            ModelState.AddModelError("SLB",
                "Số lượng bán vượt tồn kho (tối đa " + conBan + ").");
        }

        if (!ModelState.IsValid)
        {
            // View Edit cần DonBH và SanPham để hiện thông tin đơn
            ctbh.DonBH = ctCu.DonBH;
            ctbh.SanPham = ctCu.SanPham;
            ViewBag.ConBan = conBan;
            return View(ctbh);
        }

        _context.CTBH_Sua(ctbh);

        TempData["ThanhCong"] =
            "Cập nhật sản phẩm thành công.";

        return RedirectToAction("Details", "DonBHs",
            new { MaDBH = ctbh.MaDBH });
    }


    // GET: CTBHS/Delete
    public async Task<IActionResult> Delete(CTBH ct)
    {
        if (ct == null ||
            string.IsNullOrWhiteSpace(ct.MaDBH) ||
            string.IsNullOrWhiteSpace(ct.MaSP))
        {
            return NotFound();
        }

        var ctbh = _context.CTBH_CT(ct.MaDBH, ct.MaSP);

        if (ctbh == null)
        {
            return NotFound();
        }

        if (ctbh.DonBH == null)
        {
            return NotFound();
        }

        if (ctbh.DonBH.NgayGiao.HasValue)
        {
            TempData["ThatBai"] =
                "Đơn bán hàng đã giao, không thể xóa sản phẩm.";

            return RedirectToAction("Details", "DonBHs",
                new { MaDBH = ct.MaDBH });
        }

        return View(ctbh);
    }


    // POST: CTBHS/Delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(CTBH ct)
    {
        var ctbh = _context.CTBH_CT(ct.MaDBH, ct.MaSP);

        if (ctbh == null)
        {
            return NotFound();
        }

        if (ctbh.DonBH == null)
        {
            return NotFound();
        }

        if (ctbh.DonBH.NgayGiao.HasValue)
        {
            TempData["ThatBai"] =
                "Đơn bán hàng đã giao, không thể xóa sản phẩm.";

            return RedirectToAction("Details", "DonBHs",
                new { MaDBH = ct.MaDBH });
        }

        _context.CTBH_Xoa(ct.MaDBH, ct.MaSP);

        TempData["ThanhCong"] =
            "Xóa sản phẩm khỏi đơn bán hàng thành công.";

        return RedirectToAction("Details", "DonBHs",
            new { MaDBH = ct.MaDBH });
    }


    // Nạp danh sách đơn bán hàng (chỉ đơn chưa giao), sản phẩm
    // và bảng giá cho form Thêm sản phẩm
    private void NapDanhSach(string? maDBH)
    {
        var dsDonBH = _context.DonBH_DS()
            .Where(d => !d.NgayGiao.HasValue)
            .Select(d => new
            {
                d.MaDBH,
                TenHienThi = "#" + d.MaDBH.Trim() + " - "
                    + d.KhachHang.HoKH + " " + d.KhachHang.TenKH
            })
            .ToList();

        ViewBag.DonBHs = new SelectList(
            dsDonBH, "MaDBH", "TenHienThi", maDBH);

        var dsSanPham = _context.SanPham_DS();

        ViewBag.SanPhams = new SelectList(
            dsSanPham, "MaSP", "TenSP");

        // Đơn giá của từng sản phẩm (dạng chuỗi JSON),
        // file ctbh-create.js dùng để tự điền giá bán khi chọn sản phẩm
        ViewBag.GiaSP = System.Text.Json.JsonSerializer.Serialize(
            dsSanPham.ToDictionary(sp => sp.MaSP.Trim(), sp => sp.DonGia));
    }
}
