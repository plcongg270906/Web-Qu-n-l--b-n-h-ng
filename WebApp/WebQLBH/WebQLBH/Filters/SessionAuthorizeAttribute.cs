using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Http;
using WebQLBH.Data;
using System.Linq;

public class SessionAuthorizeAttribute : ActionFilterAttribute
{
    private readonly int[] _maQuyens;

    public SessionAuthorizeAttribute(params int[] maQuyens)
    {
        _maQuyens = maQuyens;
    }

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var http = context.HttpContext;

        var user = http.Session.GetString("Username");
        var maNV = http.Session.GetInt32("MaNV");

        //Kiem tra dang nhap
        if (string.IsNullOrEmpty(user) ||
            maNV == null ||
            maNV.Value < 1 ||
            maNV.Value > 255)
        {
            http.Session.Remove("DanhSachQuyen");

            var request = http.Request;
            var returnUrl = request.Path + request.QueryString;

            context.Result = new RedirectToActionResult(
                "Login",
                "Account",
                new { returnUrl = returnUrl });

            return;
        }

        //Lay danh sach quyen tu database
        var db = http.RequestServices
            .GetRequiredService<AppDbContext>();

        var dsQuyen = db.NhanVien_LayQuyen((byte)maNV.Value);

        //Luu danh sach quyen vao Session de hien thi menu
        http.Session.SetString(
            "DanhSachQuyen",
            string.Join(",", dsQuyen));

        //Neu khong yeu cau quyen cu the thi chi can dang nhap
        if (_maQuyens.Length > 0)
        {
            //Quan tri he thong co tat ca quyen
            bool laQuanTri = dsQuyen.Contains((byte)1);

            //Kiem tra quyen duoc cap
            bool coQuyen = dsQuyen.Any(
                q => _maQuyens.Contains((int)q));

            if (!laQuanTri && !coQuyen)
            {
                context.Result = new RedirectToActionResult(
                    "AccessDenied",
                    "Account",
                    null);

                return;
            }
        }

        base.OnActionExecuting(context);
    }
}