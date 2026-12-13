
document.addEventListener("DOMContentLoaded", function () {

    const imageInput = document.getElementById("AnhFile");
    const previewContainer = document.getElementById("spImagePreviewContainer");
    const previewImage = document.getElementById("spImagePreview");
    const fileName = document.getElementById("spImageFileName");
    const errorMessage = document.getElementById("spImageError");

    if (
        !(imageInput instanceof HTMLInputElement) ||
        !(previewContainer instanceof HTMLElement) ||
        !(previewImage instanceof HTMLImageElement) ||
        !(fileName instanceof HTMLElement) ||
        !(errorMessage instanceof HTMLElement)
    ) {
        return;
    }

    const allowedExtensions = [
        ".jpg", ".jpeg", ".png", ".webp", ".gif"
    ];

    let previewUrl = null;

    imageInput.addEventListener("change", function () {

        const file = imageInput.files?.[0];

        errorMessage.textContent = "";
        previewContainer.style.display = "none";

        if (previewUrl) {
            URL.revokeObjectURL(previewUrl);
            previewUrl = null;
        }

        if (!file) return;

        const extension = file.name
            .substring(file.name.lastIndexOf("."))
            .toLowerCase();

        // Kiểm tra định dạng.
        if (!allowedExtensions.includes(extension)) {
            errorMessage.textContent =
                "Định dạng ảnh không được hỗ trợ.";

            imageInput.value = "";
            return;
        }

        // Kiểm tra dung lượng.
        if (file.size > 5 * 1024 * 1024) {
            errorMessage.textContent =
                "Ảnh không được vượt quá 5 MB.";

            imageInput.value = "";
            return;
        }

        // Hiển thị ảnh xem trước.
        previewUrl = URL.createObjectURL(file);

        previewImage.src = previewUrl;

        fileName.textContent = file.name;

        previewContainer.style.display = "block";

    });

});
