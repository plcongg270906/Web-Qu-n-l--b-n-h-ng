using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebQLBH.Models;
using WebQLBH.Data;

[SessionAuthorize(4)]
public class DonMHsController : Controller
{
    private readonly AppDbContext _context;

    public DonMHsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: DONMHS
    public IActionResult Index()
    {
        return View(_context.DonMH_DS().OrderBy(x => int.Parse(x.MaDMH)).ToList());
    }


    // GET: DONMHS/Details
    public async Task<IActionResult> Details(DonMH dmh)
    {
        if (dmh == null || string.IsNullOrWhiteSpace(dmh.MaDMH))
        {
            return NotFound();
        }

        var donmh = _context.DonMH_CT(dmh.MaDMH);

        if (donmh == null)
        {
            return NotFound();
        }

        var model = new DonMHChiTietViewModel
        {
            DonMH = donmh,
            ChiTietDonMH = _context.CTMH_DS_TheoDon(dmh.MaDMH)
        };

        return View(model);
    }


    // GET: DONMHS/Create
    public IActionResult Create()
    {
        ViewBag.NhanViens = new SelectList(
            _context.NhanVien_DS().Select(nv => new
            {
                nv.MaNV,
                HoTen = nv.HoNV + " " + nv.TenNV
            }),
            "MaNV", "HoTen");

        ViewBag.NhaCCs = new SelectList(
            _context.NhaCC_DS(),
            "MaNCC", "TenNCC");

        return View(new DonMH
        {
            NgayDat = DateTime.Now
        });
    }


    // POST: DONMHS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(
        [Bind("MaDMH,NgayDat,MaNV,MaNCC")] DonMH donmh)
    {
        _context.DonMH_Them(donmh);

        TempData["ThanhCong"] =
            "Tạo đơn mua hàng thành công.";

        return RedirectToAction(nameof(Index));
    }


    // GET: DONMHS/Edit
    public async Task<IActionResult> Edit(string MaDMH)
    {
        var donmh = _context.DonMH_CT(MaDMH);

        if (donmh == null)
        {
            return NotFound();
        }

        if (donmh.NgayGiao.HasValue)
        {
            TempData["ThatBai"] =
                "Đơn mua hàng đã nhận, không thể sửa.";

            return RedirectToAction(nameof(Details),
                new { MaDMH = MaDMH });
        }

        ViewBag.NhanViens = new SelectList(
            _context.NhanVien_DS().Select(nv => new
            {
                nv.MaNV,
                HoTen = nv.HoNV + " " + nv.TenNV
            }),
            "MaNV", "HoTen", donmh.MaNV);

        ViewBag.NhaCCs = new SelectList(
            _context.NhaCC_DS(),
            "MaNCC", "TenNCC", donmh.MaNCC);

        return View(donmh);
    }


    // POST: DONMHS/Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(
        [Bind("MaDMH,NgayDat,MaNV,MaNCC")] DonMH donmh)
    {
        var donMH_Cu = _context.DonMH_CT(donmh.MaDMH);

        if (donMH_Cu == null)
        {
            return NotFound();
        }

        if (donMH_Cu.NgayGiao.HasValue)
        {
            TempData["ThatBai"] =
                "Đơn mua hàng đã nhận, không thể sửa.";

            return RedirectToAction(nameof(Details),
                new { MaDMH = donmh.MaDMH });
        }

        _context.DonMH_Sua(donmh);

        TempData["ThanhCong"] =
            "Cập nhật đơn mua hàng thành công.";

        return RedirectToAction(nameof(Index));
    }


    // GET: DONMHS/Delete
    public async Task<IActionResult> Delete(DonMH dmh)
    {
        if (dmh == null || string.IsNullOrWhiteSpace(dmh.MaDMH))
        {
            return NotFound();
        }

        var donmh = _context.DonMH_CT(dmh.MaDMH);

        if (donmh == null)
        {
            return NotFound();
        }

        var dsCTMH = _context.CTMH_DS_TheoDon(dmh.MaDMH);

        if (donmh.NgayGiao.HasValue || dsCTMH.Count > 0)
        {
            TempData["ThatBai"] =
                "Không thể xóa đơn đã nhận hoặc đơn đã có sản phẩm.";

            return RedirectToAction(nameof(Details),
                new { MaDMH = dmh.MaDMH });
        }

        return View(donmh);
    }


    // POST: DONMHS/Delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(DonMH dmh)
    {
        var donmhCu = _context.DonMH_CT(dmh.MaDMH);

        if (donmhCu == null)
        {
            return NotFound();
        }

        var dsCTMH = _context.CTMH_DS_TheoDon(dmh.MaDMH);

        if (donmhCu.NgayGiao.HasValue || dsCTMH.Count > 0)
        {
            TempData["ThatBai"] =
                "Không thể xóa đơn mua hàng này.";

            return RedirectToAction(nameof(Details),
                new { MaDMH = dmh.MaDMH });
        }

        _context.DonMH_Xoa(dmh.MaDMH);

        TempData["ThanhCong"] =
            "Xóa đơn mua hàng thành công.";

        return RedirectToAction(nameof(Index));
    }


    // POST: Xác nhận nhận hàng
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult XacNhanNhanHang(string MaDMH)
    {
        var donmh = _context.DonMH_CT(MaDMH);

        if (donmh == null)
        {
            return NotFound();
        }

        if (donmh.NgayGiao.HasValue)
        {
            TempData["ThatBai"] =
                "Đơn mua hàng này đã được xác nhận nhận hàng.";
        }
        else if (donmh.NgayDat > DateTime.Now)
        {
            TempData["ThatBai"] =
                "Ngày đặt nằm trong tương lai. Vui lòng sửa lại ngày đặt.";
        }
        else if (_context.CTMH_DS_TheoDon(MaDMH).Count == 0)
        {
            TempData["ThatBai"] =
                "Đơn mua hàng chưa có sản phẩm, không thể xác nhận.";
        }
        else
        {
            var kq = _context.DonMH_XacNhanNhanHang(MaDMH);

            if (kq > 0)
            {
                TempData["ThanhCong"] =
                    "Xác nhận nhận hàng thành công.";
            }
            else
            {
                TempData["ThatBai"] =
                    "Không thể xác nhận nhận hàng. Vui lòng kiểm tra lại.";
            }
        }

        return RedirectToAction(nameof(Details),
            new { MaDMH = MaDMH });
    }
}