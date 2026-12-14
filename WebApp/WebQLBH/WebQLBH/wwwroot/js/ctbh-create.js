// Trang thêm chi tiết bán hàng:
// chọn sản phẩm thì tự điền đơn giá, vẫn có thể sửa lại để giảm giá
document.addEventListener("DOMContentLoaded", function () {
    var form = document.querySelector("form[data-gia]");
    var chonSP = document.getElementById("MaSP");
    var oGia = document.getElementById("DGB");

    if (!form || !chonSP || !oGia) {
        return;
    }

    // Bảng giá: { "SP0000001": 30000000, ... } do controller truyền sang
    var gia = JSON.parse(form.dataset.gia);

    function dienGia() {
        var g = gia[chonSP.value.trim()];
        if (g !== undefined) {
            oGia.value = g;
        }
    }

    chonSP.addEventListener("change", dienGia);

    // Mở form lần đầu (giá còn 0) thì điền luôn giá của sản phẩm đang chọn
    var hienTai = parseFloat((oGia.value || "0").replace(",", "."));
    if (!hienTai) {
        dienGia();
    }
});
