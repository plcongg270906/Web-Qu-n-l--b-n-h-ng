using Microsoft.AspNetCore.Mvc;
using WebQLBH.Data;
using WebQLBH.Models;

[SessionAuthorize]
public class DashboardController : Controller
{
    private readonly AppDbContext _context;

    public DashboardController(AppDbContext context)
    {
        _context = context;
    }

    // GET: Dashboard
    public IActionResult Index()
    {
        var dashboard = _context.Dashboard_ThongKe();

        return View(dashboard);
    }
}