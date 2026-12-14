// Trang sửa chi tiết bán hàng:
// gõ số lượng hoặc đơn giá thì thành tiền tạm tính cập nhật theo
document.addEventListener("DOMContentLoaded", function () {
    var soLuong = document.getElementById("SLB");
    var donGia = document.getElementById("DGB");
    var thanhTien = document.getElementById("thanhTienTamTinh");

    if (!soLuong || !donGia || !thanhTien) {
        return;
    }

    function capNhatThanhTien() {
        var sl = Number(soLuong.value) || 0;
        var dg = Number(donGia.value) || 0;

        thanhTien.textContent =
            new Intl.NumberFormat("vi-VN").format(sl * dg) + " đ";
    }

    soLuong.addEventListener("input", capNhatThanhTien);
    donGia.addEventListener("input", capNhatThanhTien);

    capNhatThanhTien();
});
