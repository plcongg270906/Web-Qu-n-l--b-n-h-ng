
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.IO;
using WebQLBH.Data;
using WebQLBH.Models;

[SessionAuthorize(2)]
public class SanPhamsController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public SanPhamsController(
        AppDbContext context,
        IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    // GET: SANPHAMS
    public async Task<IActionResult> Index()
    {
        var dsSanPham = _context.SanPham_DS();

        var tonKho = new Dictionary<string, int>();

        var connection = _context.Database.GetDbConnection();

        await _context.Database.OpenConnectionAsync();

        try
        {
            using var command = connection.CreateCommand();

            command.CommandText = @"
            SELECT x.MaSP,
                ISNULL(n.SoLuongNhap, 0)
                - ISNULL(b.SoLuongDaGiao, 0)
                - ISNULL(c.SoLuongChoGiao, 0) AS TonKho
            FROM
            (
                SELECT MaSP FROM CTMH
                UNION
                SELECT MaSP FROM CTBH
            ) x
            LEFT JOIN
            (
                SELECT ct.MaSP, SUM(ct.SLM) AS SoLuongNhap
                FROM CTMH ct
                INNER JOIN DonMH dm ON ct.MaDMH = dm.MaDMH
                WHERE dm.NgayGiao IS NOT NULL
                GROUP BY ct.MaSP
            ) n ON x.MaSP = n.MaSP
            LEFT JOIN
            (
                SELECT ct.MaSP, SUM(ct.SLB) AS SoLuongDaGiao
                FROM CTBH ct
                INNER JOIN DonBH db ON ct.MaDBH = db.MaDBH
                WHERE db.NgayGiao IS NOT NULL
                GROUP BY ct.MaSP
            ) b ON x.MaSP = b.MaSP
            LEFT JOIN
            (
                SELECT ct.MaSP, SUM(ct.SLB) AS SoLuongChoGiao
                FROM CTBH ct
                INNER JOIN DonBH db ON ct.MaDBH = db.MaDBH
                WHERE db.NgayGiao IS NULL
                GROUP BY ct.MaSP
            ) c ON x.MaSP = c.MaSP;
        ";

            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                string maSP = reader["MaSP"].ToString();
                int soLuong = Convert.ToInt32(reader["TonKho"]);

                tonKho[maSP] = soLuong;
            }
        }
        finally
        {
            await _context.Database.CloseConnectionAsync();
        }

        foreach (var sp in dsSanPham)
        {
            sp.TonKho = tonKho.ContainsKey(sp.MaSP)
                ? tonKho[sp.MaSP]
                : 0;
        }

        // Thống kê số lượng sản phẩm
        ViewBag.TongSanPham = dsSanPham.Count;
        ViewBag.ConHang = dsSanPham.Count(x => x.TonKho > 5);
        ViewBag.SapHet = dsSanPham.Count(x => x.TonKho > 0 && x.TonKho <= 5);
        ViewBag.HetHang = dsSanPham.Count(x => x.TonKho <= 0);

        // Lấy danh sách loại sản phẩm để phân loại
        ViewBag.LoaiSPs = _context.LoaiSP_DS();

        return View(dsSanPham);
    }

    // GET: SANPHAMS/Details/5
    public async Task<IActionResult> Details(SanPham sp)
    {
        var sanpham = _context.SanPham_CT(sp.MaSP);

        if (sanpham == null)
        {
            return NotFound();
        }

        var connection = _context.Database.GetDbConnection();

        await _context.Database.OpenConnectionAsync();

        try
        {
            using var command = connection.CreateCommand();

            command.CommandText = @"
            SELECT x.MaSP,
                ISNULL(n.SoLuongNhap, 0)
                - ISNULL(b.SoLuongDaGiao, 0)
                - ISNULL(c.SoLuongChoGiao, 0) AS TonKho
            FROM
            (
                SELECT MaSP FROM CTMH
                UNION
                SELECT MaSP FROM CTBH
            ) x
            LEFT JOIN
            (
                SELECT ct.MaSP, SUM(ct.SLM) AS SoLuongNhap
                FROM CTMH ct
                INNER JOIN DonMH dm ON ct.MaDMH = dm.MaDMH
                WHERE dm.NgayGiao IS NOT NULL
                GROUP BY ct.MaSP
            ) n ON x.MaSP = n.MaSP
            LEFT JOIN
            (
                SELECT ct.MaSP, SUM(ct.SLB) AS SoLuongDaGiao
                FROM CTBH ct
                INNER JOIN DonBH db ON ct.MaDBH = db.MaDBH
                WHERE db.NgayGiao IS NOT NULL
                GROUP BY ct.MaSP
            ) b ON x.MaSP = b.MaSP
            LEFT JOIN
            (
                SELECT ct.MaSP, SUM(ct.SLB) AS SoLuongChoGiao
                FROM CTBH ct
                INNER JOIN DonBH db ON ct.MaDBH = db.MaDBH
                WHERE db.NgayGiao IS NULL
                GROUP BY ct.MaSP
            ) c ON x.MaSP = c.MaSP
            WHERE x.MaSP = @MaSP;
        ";

            var parameter = command.CreateParameter();
            parameter.ParameterName = "@MaSP";
            parameter.Value = sanpham.MaSP;

            command.Parameters.Add(parameter);

            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                sanpham.TonKho = Convert.ToInt32(reader["TonKho"]);
            }
            else
            {
                sanpham.TonKho = 0;
            }
        }
        finally
        {
            await _context.Database.CloseConnectionAsync();
        }

        return View(sanpham);
    }

    // GET: SANPHAMS/Create
    public IActionResult Create()
    {
        ViewBag.LoaiSPs = new SelectList(_context.LoaiSP_DS(), "MaLSP", "TenLSP");
        ViewBag.DonViTinhs = new SelectList(_context.DonViTinh_DS(), "MaDVT", "TenDVT");
        return View();
    }

    // POST: SANPHAMS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("MaSP,TenSP,DonGia,AnhSP,MoTaCT,MaLSP,MaDVT,LoaiSP,DonViTinh")]
        SanPham sanpham,
        IFormFile? AnhFile)
    {
        string[] dinhDangAnh =
        {
            ".jpg", ".jpeg", ".png", ".webp", ".gif"
        };

        // Kiểm tra tệp ảnh
        if (AnhFile != null && AnhFile.Length > 0)
        {
            string extension = Path.GetExtension(
                Path.GetFileName(AnhFile.FileName)
            ).ToLowerInvariant();

            if (!dinhDangAnh.Contains(extension))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Chỉ chấp nhận ảnh JPG, JPEG, PNG, WEBP hoặc GIF."
                );
            }
            else if (AnhFile.Length > 5 * 1024 * 1024)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Dung lượng ảnh không được vượt quá 5 MB."
                );
            }

            // Nếu ảnh không hợp lệ thì quay lại form
            if (!ModelState.IsValid)
            {
                ViewBag.LoaiSPs = new SelectList(
                    _context.LoaiSP_DS(),
                    "MaLSP",
                    "TenLSP",
                    sanpham.MaLSP
                );

                ViewBag.DonViTinhs = new SelectList(
                    _context.DonViTinh_DS(),
                    "MaDVT",
                    "TenDVT",
                    sanpham.MaDVT
                );

                return View(sanpham);
            }

            // Lưu ảnh vào thư mục sản phẩm
            string folderPath = Path.Combine(
                _environment.WebRootPath,
                "images",
                "products"
            );

            Directory.CreateDirectory(folderPath);

            // Tạo tên file mới để tránh trùng ảnh
            string fileName = Guid.NewGuid().ToString("N")
                + extension;

            string filePath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await AnhFile.CopyToAsync(stream);
            }

            // Gán tên file ảnh vào thuộc tính AnhSP
            sanpham.AnhSP = fileName;
        }
        else
        {
            sanpham.AnhSP = "";
        }

        _context.SanPham_Them(sanpham); //Thuc hien lenh them

        return RedirectToAction(nameof(Index));//Tro ve trang danh sach
    }

    // GET: SANPHAMS/Edit/5
    public async Task<IActionResult> Edit(string? masp)
    {
        ViewBag.LoaiSPs = new SelectList(_context.LoaiSP_DS(), "MaLSP", "TenLSP");
        ViewBag.DonViTinhs = new SelectList(_context.DonViTinh_DS(), "MaDVT", "TenDVT");
        return View(_context.SanPham_CT(masp));
    }

    // POST: SANPHAMS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
    string? masp,
    [Bind("MaSP,TenSP,DonGia,AnhSP,MoTaCT,MaLSP,MaDVT,LoaiSP,DonViTinh")]
    SanPham sanpham,
    IFormFile? AnhFile)
    {
        // Lấy thông tin sản phẩm hiện tại để giữ ảnh cũ.
        string maSP = string.IsNullOrEmpty(masp)
            ? sanpham.MaSP
            : masp;

        var sanPhamHienTai = _context.SanPham_CT(maSP);

        if (sanPhamHienTai == null)
        {
            return NotFound();
        }

        string[] dinhDangAnh =
        {
        ".jpg", ".jpeg", ".png", ".webp", ".gif"
    };

        // Kiểm tra ảnh mới nếu người dùng chọn.
        if (AnhFile != null && AnhFile.Length > 0)
        {
            string extension = Path.GetExtension(
                Path.GetFileName(AnhFile.FileName)
            ).ToLowerInvariant();

            if (!dinhDangAnh.Contains(extension))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Chỉ chấp nhận ảnh JPG, JPEG, PNG, WEBP hoặc GIF."
                );
            }
            else if (AnhFile.Length > 5 * 1024 * 1024)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Dung lượng ảnh không được vượt quá 5 MB."
                );
            }

            // Nếu ảnh không hợp lệ thì quay lại trang Edit.
            if (!ModelState.IsValid)
            {
                ViewBag.LoaiSPs = new SelectList(
                    _context.LoaiSP_DS(),
                    "MaLSP",
                    "TenLSP",
                    sanpham.MaLSP
                );

                ViewBag.DonViTinhs = new SelectList(
                    _context.DonViTinh_DS(),
                    "MaDVT",
                    "TenDVT",
                    sanpham.MaDVT
                );

                sanpham.AnhSP = sanPhamHienTai.AnhSP;

                return View(sanpham);
            }

            // Lưu ảnh mới vào thư mục sản phẩm.
            string folderPath = Path.Combine(
                _environment.WebRootPath,
                "images",
                "products"
            );

            Directory.CreateDirectory(folderPath);

            // Tạo tên file mới để tránh trùng ảnh.
            string fileName = Guid.NewGuid().ToString("N")
                + extension;

            string filePath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await AnhFile.CopyToAsync(stream);
            }

            // Cập nhật tên ảnh mới.
            sanpham.AnhSP = fileName;
        }
        else
        {
            // Không chọn ảnh mới thì giữ ảnh hiện tại.
            sanpham.AnhSP = sanPhamHienTai.AnhSP;
        }

        _context.SanPham_Sua(sanpham);

        return RedirectToAction(nameof(Index));
    }

    // GET: SANPHAMS/Delete/5
    public async Task<IActionResult> Delete(SanPham sp)
    {
        return View(_context.SanPham_CT(sp.MaSP));
    }

    // POST: SANPHAMS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(SanPham sp)
    {
        try
        {
            _context.SanPham_Xoa(sp.MaSP);
            TempData["ThanhCong"] = "Xóa sản phẩm thành công.";
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            TempData["ThatBai"] =
                "Không thể xóa sản phẩm này vì sản phẩm đã phát sinh trong đơn mua hoặc đơn bán.";
        }

        return RedirectToAction(nameof(Index));
    }

    private bool SanPhamExists(string? masp)
    {
        return _context.SanPhams.Any(e => e.MaSP == masp);
    }
}
