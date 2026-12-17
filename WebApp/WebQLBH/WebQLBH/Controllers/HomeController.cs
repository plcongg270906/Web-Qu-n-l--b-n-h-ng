using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebQLBH.Data;
using WebQLBH.Models;

namespace WebQLBH.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Home
        public IActionResult Index()
        {
            //Nhân viên đã đăng nhập: trang lối tắt theo quyền
            if (!string.IsNullOrEmpty(
                HttpContext.Session.GetString("Username")))
            {
                return View();
            }

            //Khách hàng và người chưa đăng nhập: trang cửa hàng
            return CuaHang();
        }

        // GET: Home/CuaHang
        //Trang chủ dành cho khách hàng: banner và 8 sản phẩm nổi bật
        //(mỗi loại sản phẩm lấy 1 sản phẩm, ưu tiên sản phẩm còn hàng)
        public IActionResult CuaHang()
        {
            var dsSanPham = _context.SanPham_DS();
            var noiBat = new List<SanPham>();

            foreach (var nhom in dsSanPham
                .GroupBy(sp => sp.MaLSP)
                .OrderBy(g => g.Key))
            {
                if (noiBat.Count == 8)
                {
                    break;
                }

                SanPham? chon = null;

                foreach (var sp in nhom)
                {
                    sp.TonKho = _context.SanPham_TonKho(sp.MaSP);

                    if (sp.TonKho > 0)
                    {
                        chon = sp;
                        break;
                    }
                }

                //Loại nào hết hàng toàn bộ thì lấy sản phẩm đầu tiên
                noiBat.Add(chon ?? nhom.First());
            }

            return View("CuaHang", noiBat);
        }

        // GET: Home/SanPham
        //Tất cả sản phẩm, có tìm kiếm và lọc theo loại
        public IActionResult SanPham(string? tuKhoa, short? maLSP)
        {
            var dsSanPham = _context.SanPham_DS();

            //Chỉ hiện các loại sản phẩm đang có để lọc
            var dsLoai = _context.LoaiSP_DS()
                .Where(l => dsSanPham.Any(sp => sp.MaLSP == l.MaLSP))
                .OrderBy(l => l.TenLSP)
                .ToList();

            if (maLSP != null)
            {
                dsSanPham = dsSanPham
                    .Where(sp => sp.MaLSP == maLSP.Value)
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                var tk = tuKhoa.Trim();

                dsSanPham = dsSanPham
                    .Where(sp => sp.TenSP.Contains(tk,
                        StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            foreach (var sp in dsSanPham)
            {
                sp.TonKho = _context.SanPham_TonKho(sp.MaSP);
            }

            ViewBag.LoaiSPs = dsLoai;
            ViewBag.TuKhoa = tuKhoa;
            ViewBag.MaLSP = maLSP;

            return View("SanPham", dsSanPham.OrderBy(sp => sp.TenSP).ToList());
        }

        // GET: Home/ChiTiet/5
        public IActionResult ChiTiet(string? id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            var sanPham = _context.SanPham_CT(id.Trim());

            if (sanPham == null)
            {
                return NotFound();
            }

            sanPham.TonKho = _context.SanPham_TonKho(sanPham.MaSP);

            //Sản phẩm cùng loại để gợi ý
            var lienQuan = _context.SanPham_DS()
                .Where(sp => sp.MaLSP == sanPham.MaLSP &&
                             sp.MaSP.Trim() != sanPham.MaSP.Trim())
                .Take(4)
                .ToList();

            foreach (var sp in lienQuan)
            {
                sp.TonKho = _context.SanPham_TonKho(sp.MaSP);
            }

            ViewBag.LienQuan = lienQuan;

            return View(sanPham);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
