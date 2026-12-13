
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

    const existingImage = previewImage.getAttribute("src") || "";
    const existingFileName = fileName.textContent.trim();

    let previewUrl = null;

    // Khôi phục ảnh hiện tại nếu không chọn ảnh mới.
    function restoreCurrentImage() {

        if (previewUrl) {
            URL.revokeObjectURL(previewUrl);
            previewUrl = null;
        }

        if (existingImage) {
            previewImage.src = existingImage;
            fileName.textContent = existingFileName;
            previewContainer.style.display = "block";
        } else {
            previewContainer.style.display = "none";
        }
    }

    // Chọn ảnh mới.
    imageInput.addEventListener("change", function () {

        const file = imageInput.files?.[0];

        errorMessage.textContent = "";

        if (previewUrl) {
            URL.revokeObjectURL(previewUrl);
            previewUrl = null;
        }

        if (!file) {
            restoreCurrentImage();
            return;
        }

        const extension = file.name
            .substring(file.name.lastIndexOf("."))
            .toLowerCase();

        // Kiểm tra định dạng ảnh.
        if (!allowedExtensions.includes(extension)) {

            errorMessage.textContent =
                "Định dạng ảnh không được hỗ trợ.";

            imageInput.value = "";
            restoreCurrentImage();

            return;
        }

        // Kiểm tra dung lượng ảnh.
        if (file.size > 5 * 1024 * 1024) {

            errorMessage.textContent =
                "Ảnh không được vượt quá 5 MB.";

            imageInput.value = "";
            restoreCurrentImage();

            return;
        }

        // Hiển thị ảnh mới xem trước.
        previewUrl = URL.createObjectURL(file);

        previewImage.src = previewUrl;
        fileName.textContent = file.name;

        previewContainer.style.display = "block";

    });

});
