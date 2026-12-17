using Microsoft.AspNetCore.Mvc;
using WebQLBH.Data;
using WebQLBH.Models;
using Microsoft.EntityFrameworkCore;

namespace WebQLBH.Controllers
{
    //Đơn hàng của KHÁCH HÀNG đang đăng nhập (tách riêng DonBHsController
    //của nhân viên). Khách chỉ xem, không sửa hay xóa.
    public class DonHangController : Controller
    {
        private readonly AppDbContext _context;

        public DonHangController(AppDbContext context)
        {
            _context = context;
        }

        //Lấy mã khách đang đăng nhập, chưa đăng nhập thì trả về null
        private short? MaKhachDangNhap()
        {
            var maKH = HttpContext.Session.GetInt32("MaKH");

            if (maKH == null || maKH.Value <= 0)
            {
                return null;
            }

            return (short)maKH.Value;
        }

        private IActionResult YeuCauDangNhap()
        {
            return RedirectToAction("Login", "Account",
                new { returnUrl = Request.Path + Request.QueryString });
        }

        // GET: DonHang
        public IActionResult Index()
        {
            var maKH = MaKhachDangNhap();

            if (maKH == null)
            {
                return YeuCauDangNhap();
            }

            //Chỉ lấy đơn của chính khách này
            var dsDon = _context.DonBHs
                .FromSqlRaw("EXEC DonBH_DS")
                .ToList()
                .Where(d => d.MaKH == maKH.Value)
                .OrderByDescending(d => d.NgayDat)
                .ThenByDescending(d => d.MaDBH)
                .ToList();

            var tongTien = new Dictionary<string, decimal>();
            var soMon = new Dictionary<string, int>();

            foreach (var don in dsDon)
            {
                var ct = _context.CTBH_DS_TheoDon(don.MaDBH);

                tongTien[don.MaDBH.Trim()] = ct.Sum(x => x.SLB * x.DGB);
                soMon[don.MaDBH.Trim()] = ct.Count;
            }

            ViewBag.TongTien = tongTien;
            ViewBag.SoMon = soMon;

            return View(dsDon);
        }

        // GET: DonHang/ChiTiet/5
        public IActionResult ChiTiet(string? id)
        {
            var maKH = MaKhachDangNhap();

            if (maKH == null)
            {
                return YeuCauDangNhap();
            }

            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            DonBH? don;

            try
            {
                don = _context.DonBH_CT(id.Trim());
            }
            catch
            {
                return NotFound();
            }

            //Không cho xem đơn của người khác
            if (don == null || don.MaKH != maKH.Value)
            {
                return NotFound();
            }

            ViewBag.ChiTiet = _context.CTBH_DS_TheoDon(don.MaDBH);

            return View(don);
        }
    }
}
