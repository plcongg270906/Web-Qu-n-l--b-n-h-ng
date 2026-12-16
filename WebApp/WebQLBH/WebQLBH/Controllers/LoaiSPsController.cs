
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebQLBH.Data;
using WebQLBH.Models;

[SessionAuthorize(2, 6)]
public class LoaiSPsController : Controller
{
    private readonly AppDbContext _context;

    public LoaiSPsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: LOAISPS
    public async Task<IActionResult> Index()    
    {
        return View(_context.LoaiSP_DS());
    }

    // GET: LOAISPS/Details/5
    public async Task<IActionResult> Details(LoaiSP lsp)
    {
        return View(_context.LoaiSP_CT(lsp.MaLSP));
    }

    // GET: LOAISPS/Create
    public IActionResult Create()
    {
        ViewBag.NhomSPs = new SelectList(_context.NhomSP_DS(), "MaNSP", "TenNSP"); 
        //Lay danh sach nhom san pham, luu vao NhomSPs trong ViewBag
        //để khi thêm moi 1 loại sản phẩm, hiển thị danh sach xổ xuống tên nhóm
        //sản phẩm trong trang LoaiSPs / Create.cshtml, khi người dung chon tên 1
        //nhom sản phẩm, se tra về Ma nhom san pham la khoa ngoai cua bang LoaiSP
        //cần thêm mới
        return View();
    }

    // POST: LOAISPS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("MaLSP,TenLSP,MaNSP")] LoaiSP loaisp)
    {
        _context.LoaiSP_Them(loaisp); //Thuc hien lenh them
        return RedirectToAction(nameof(Index));//Tro ve trang danh sach
    }

    // GET: LOAISPS/Edit/5
    public async Task<IActionResult> Edit(short MaLSP)
    {
        ViewBag.NhomSPs = new SelectList(_context.NhomSP_DS(), "MaNSP", "TenNSP"); 
        //Lay danh sach nhom san pham, luu vao NhomSPs trong ViewBag
        //để khi sửa 1 loại sản phẩm, hiển thị danh sách xổ xuống tên nhóm sản
        //phẩm trong trang LoaiSPs / Create.cshtml de nguoi dung chon sửa nhom sản
        //phẩm khi cần thiết, va trả về Ma nhom san phẩm la khoa ngoai của LoaiSP cần sửa
        return View(_context.LoaiSP_CT(MaLSP));
    }

    // POST: LOAISPS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(short? malsp, [Bind("MaLSP,TenLSP,MaNSP")] LoaiSP loaiSP)
    {
        _context.LoaiSP_Sua(loaiSP);
        return RedirectToAction(nameof(Index));
    }

    // GET: LOAISPS/Delete/5
    public async Task<IActionResult> Delete(LoaiSP lsp)
    {
        return View(_context.LoaiSP_CT(lsp.MaLSP));
    }

    // POST: LOAISPS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(LoaiSP lsp)
    {
        try
        {
            _context.LoaiSP_Xoa(lsp.MaLSP);
            TempData["ThanhCong"] = "Xóa loại sản phẩm thành công.";
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            TempData["ThatBai"] =
                "Không thể xóa loại sản phẩm này vì còn sản phẩm thuộc loại này.";
        }

        return RedirectToAction(nameof(Index));
    }

    private bool LoaiSPExists(short? malsp)
    {
        return _context.LoaiSPs.Any(e => e.MaLSP == malsp);
    }
}
