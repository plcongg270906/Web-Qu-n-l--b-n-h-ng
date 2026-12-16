document.addEventListener("DOMContentLoaded", function () {

    // Nút con mắt: ẩn/hiện mật khẩu trong cùng khung nhập
    document.querySelectorAll("[data-toggle-password]").forEach(function (nut) {

        nut.addEventListener("click", function () {

            const khung = nut.closest(".auth-input-group");

            if (!khung) return;

            const o = khung.querySelector("input");
            const icon = nut.querySelector("i");

            if (!(o instanceof HTMLInputElement) || !icon) return;

            const dangAn = o.type === "password";

            o.type = dangAn ? "text" : "password";
            icon.className = dangAn ? "bi bi-eye-slash" : "bi bi-eye";

        });

    });

});
