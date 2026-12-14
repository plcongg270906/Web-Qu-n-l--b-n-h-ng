using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebQLBH.Models;
using WebQLBH.Data;

[SessionAuthorize(5)]
public class DonBHsController : Controller
{
    private readonly AppDbContext _context;

    public DonBHsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: DONBHS
    public IActionResult Index()
    {
        return View(_context.DonBH_DS()
            .OrderBy(x => int.TryParse(x.MaDBH, out int so) ? so : int.MaxValue)
            .ToList());
    }


    // GET: DONBHS/Details
    public async Task<IActionResult> Details(DonBH dbh)
    {
        if (dbh == null || string.IsNullOrWhiteSpace(dbh.MaDBH))
        {
            return NotFound();
        }

        var donbh = _context.DonBH_CT(dbh.MaDBH);

        if (donbh == null)
        {
            return NotFound();
        }

        var model = new DonBHChiTietViewModel
        {
            DonBH = donbh,
            ChiTietDonBH = _context.CTBH_DS_TheoDon(dbh.MaDBH)
        };

        return View(model);
    }


    // GET: DONBHS/Create
    public IActionResult Create()
    {
        NapDanhSach();

        return View(new DonBH
        {
            NgayDat = DateTime.Now
        });
    }


    // POST: DONBHS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(
        [Bind("NgayDat,DCGH,MaXP,MaNV,MaKH")] DonBH donbh)
    {
        // Mã đơn do hệ thống tạo nên form không gửi lên
        ModelState.Remove("MaDBH");

        BoQuaThuocTinhThamChieu();

        if (!ModelState.IsValid)
        {
            NapDanhSach();
            return View(donbh);
        }

        // Đơn mới tạo luôn là chưa giao,
        // ngày giao được điền khi xác nhận giao hàng
        donbh.NgayGiao = null;

        _context.DonBH_Them(donbh);

        TempData["ThanhCong"] =
            "Tạo đơn bán hàng thành công.";

        return RedirectToAction(nameof(Index));
    }


    // GET: DONBHS/Edit
    public async Task<IActionResult> Edit(string MaDBH)
    {
        var donbh = _context.DonBH_CT(MaDBH);

        if (donbh == null)
        {
            return NotFound();
        }

        if (donbh.NgayGiao.HasValue)
        {
            TempData["ThatBai"] =
                "Đơn bán hàng đã giao, không thể sửa.";

            return RedirectToAction(nameof(Details),
                new { MaDBH = MaDBH });
        }

        NapDanhSach();

        return View(donbh);
    }


    // POST: DONBHS/Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(
        [Bind("MaDBH,NgayDat,DCGH,MaXP,MaNV,MaKH")] DonBH donbh)
    {
        BoQuaThuocTinhThamChieu();

        var donBH_Cu = _context.DonBH_CT(donbh.MaDBH);

        if (donBH_Cu == null)
        {
            return NotFound();
        }

        if (donBH_Cu.NgayGiao.HasValue)
        {
            TempData["ThatBai"] =
                "Đơn bán hàng đã giao, không thể sửa.";

            return RedirectToAction(nameof(Details),
                new { MaDBH = donbh.MaDBH });
        }

        if (!ModelState.IsValid)
        {
            NapDanhSach();
            return View(donbh);
        }

        // Đơn chưa giao thì ngày giao vẫn để trống
        donbh.NgayGiao = null;

        _context.DonBH_Sua(donbh);

        TempData["ThanhCong"] =
            "Cập nhật đơn bán hàng thành công.";

        return RedirectToAction(nameof(Index));
    }


    // GET: DONBHS/Delete
    public async Task<IActionResult> Delete(DonBH dbh)
    {
        if (dbh == null || string.IsNullOrWhiteSpace(dbh.MaDBH))
        {
            return NotFound();
        }

        var donbh = _context.DonBH_CT(dbh.MaDBH);

        if (donbh == null)
        {
            return NotFound();
        }

        var dsCTBH = _context.CTBH_DS_TheoDon(dbh.MaDBH);

        if (donbh.NgayGiao.HasValue || dsCTBH.Count > 0)
        {
            TempData["ThatBai"] =
                "Không thể xóa đơn đã giao hoặc đơn đã có sản phẩm.";

            return RedirectToAction(nameof(Details),
                new { MaDBH = dbh.MaDBH });
        }

        return View(donbh);
    }


    // POST: DONBHS/Delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(DonBH dbh)
    {
        var donbhCu = _context.DonBH_CT(dbh.MaDBH);

        if (donbhCu == null)
        {
            return NotFound();
        }

        var dsCTBH = _context.CTBH_DS_TheoDon(dbh.MaDBH);

        if (donbhCu.NgayGiao.HasValue || dsCTBH.Count > 0)
        {
            TempData["ThatBai"] =
                "Không thể xóa đơn bán hàng này.";

            return RedirectToAction(nameof(Details),
                new { MaDBH = dbh.MaDBH });
        }

        _context.DonBH_Xoa(dbh.MaDBH);

        TempData["ThanhCong"] =
            "Xóa đơn bán hàng thành công.";

        return RedirectToAction(nameof(Index));
    }


    // POST: Xác nhận giao hàng
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult XacNhanGiao(string MaDBH, bool veChiTiet = false)
    {
        var donbh = _context.DonBH_CT(MaDBH);

        if (donbh == null)
        {
            return NotFound();
        }

        if (donbh.NgayGiao.HasValue)
        {
            TempData["ThatBai"] =
                "Đơn bán hàng này đã được xác nhận giao hàng.";
        }
        else if (donbh.NgayDat > DateTime.Now)
        {
            TempData["ThatBai"] =
                "Ngày đặt nằm trong tương lai. Vui lòng sửa lại ngày đặt.";
        }
        else if (_context.CTBH_DS_TheoDon(MaDBH).Count == 0)
        {
            TempData["ThatBai"] =
                "Đơn bán hàng chưa có sản phẩm, không thể xác nhận giao.";
        }
        else
        {
            // Hàng của đơn đã được giữ trong tồn kho từ lúc thêm chi tiết,
            // nên xác nhận giao chỉ cần điền ngày giờ giao
            donbh.NgayGiao = DateTime.Now;

            _context.DonBH_Sua(donbh);

            TempData["ThanhCong"] =
                "Xác nhận giao hàng thành công.";
        }

        if (veChiTiet)
        {
            return RedirectToAction(nameof(Details),
                new { MaDBH = MaDBH });
        }

        return RedirectToAction(nameof(Index));
    }


    // Nạp danh sách cho các ô chọn ở form Tạo và Sửa
    private void NapDanhSach()
    {
        ViewBag.XaPhuongs = new SelectList(
            _context.XaPhuong_DS(), "MaXP", "TenXP");

        ViewBag.NhanViens = new SelectList(
            _context.NhanVien_DS().Select(nv => new
            {
                nv.MaNV,
                HoTen = nv.HoNV + " " + nv.TenNV
            }), "MaNV", "HoTen");

        ViewBag.KhachHangs = new SelectList(
            _context.KhachHang_DS().Select(kh => new
            {
                kh.MaKH,
                HoTen = kh.HoKH + " " + kh.TenKH
            }), "MaKH", "HoTen");
    }


    // Các thuộc tính tham chiếu không có trên form,
    // nếu không bỏ ra thì ModelState luôn báo "required"
    private void BoQuaThuocTinhThamChieu()
    {
        ModelState.Remove("XaPhuong");
        ModelState.Remove("NhanVien");
        ModelState.Remove("KhachHang");
    }
}
