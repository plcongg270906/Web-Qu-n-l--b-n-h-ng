document.addEventListener("DOMContentLoaded", function () {

    const modal = document.getElementById("resetMatKhauModal");
    const maNV = document.getElementById("resetMaNV");
    const tenNV = document.getElementById("resetTenNV");

    if (
        !(modal instanceof HTMLElement) ||
        !(maNV instanceof HTMLInputElement) ||
        !(tenNV instanceof HTMLElement)
    ) {
        return;
    }

    // Khi mở hộp thoại: điền mã và tên của nhân viên vừa bấm Reset.
    modal.addEventListener("show.bs.modal", function (event) {

        const nut = event.relatedTarget;

        if (!(nut instanceof HTMLElement)) return;

        maNV.value = nut.getAttribute("data-ma") || "";
        tenNV.textContent = nut.getAttribute("data-ten") || "";

    });

});
