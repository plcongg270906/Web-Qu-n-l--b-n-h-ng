document.addEventListener("DOMContentLoaded", function () {

    const searchInput = document.getElementById("dmSearch");
    const categorySelect = document.getElementById("dmCategory"); // Có thể không có.
    const filterButton = document.getElementById("dmFilterBtn");
    const resetButton = document.getElementById("dmResetBtn");
    const resultCount = document.getElementById("dmResultCount");
    const noResult = document.getElementById("dmNoResult");
    const table = document.getElementById("dmTable");
    const pagination = document.getElementById("dmPagination");

    if (
        !(searchInput instanceof HTMLInputElement) ||
        !(filterButton instanceof HTMLButtonElement) ||
        !(resetButton instanceof HTMLButtonElement) ||
        !(resultCount instanceof HTMLElement) ||
        !(noResult instanceof HTMLElement) ||
        !(table instanceof HTMLTableElement) ||
        !(pagination instanceof HTMLUListElement)
    ) {
        return;
    }

    const pageSize = Number(table.dataset.pageSize) || 5;
    const itemLabel = table.dataset.label || "dòng";

    let currentPage = 1;

    const rows = Array.from(
        table.querySelectorAll("tbody tr[data-search]")
    );

    let filteredRows = rows.slice();

    // Chuẩn hóa văn bản, bỏ dấu tiếng Việt.
    function normalizeText(value = "") {
        return String(value)
            .normalize("NFD")
            .replace(/[̀-ͯ]/g, "")
            .replace(/[đĐ]/g, "d")
            .toLowerCase()
            .trim();
    }

    // Tạo nút phân trang.
    function createPageButton(label, page, disabled, active) {

        const li = document.createElement("li");
        li.className = "page-item";

        if (disabled) {
            li.classList.add("disabled");
        }

        if (active) {
            li.classList.add("active");
        }

        const button = document.createElement("button");
        button.type = "button";
        button.className = "page-link";
        button.textContent = label;
        button.disabled = disabled || active;

        if (active) {
            button.setAttribute("aria-current", "page");
        }

        button.addEventListener("click", function () {
            currentPage = page;
            renderRows();
        });

        li.appendChild(button);
        pagination.appendChild(li);
    }

    // Tạo dấu ba chấm khi có nhiều trang.
    function createEllipsis() {

        const li = document.createElement("li");
        li.className = "page-item disabled";

        const span = document.createElement("span");
        span.className = "page-link";
        span.textContent = "…";

        li.appendChild(span);
        pagination.appendChild(li);
    }

    // Hiển thị các nút phân trang.
    function renderPagination(totalPages) {

        pagination.replaceChildren();

        if (totalPages <= 1) {
            pagination.style.display = "none";
            return;
        }

        pagination.style.display = "flex";

        createPageButton("‹", currentPage - 1, currentPage === 1, false);

        if (totalPages <= 7) {

            for (let page = 1; page <= totalPages; page++) {
                createPageButton(String(page), page, false, page === currentPage);
            }

        }
        else if (currentPage <= 4) {

            for (let page = 1; page <= 5; page++) {
                createPageButton(String(page), page, false, page === currentPage);
            }

            createEllipsis();
            createPageButton(String(totalPages), totalPages, false, false);

        }
        else if (currentPage >= totalPages - 3) {

            createPageButton("1", 1, false, false);
            createEllipsis();

            for (let page = totalPages - 4; page <= totalPages; page++) {
                createPageButton(String(page), page, false, page === currentPage);
            }

        }
        else {

            createPageButton("1", 1, false, false);
            createEllipsis();

            for (let page = currentPage - 1; page <= currentPage + 1; page++) {
                createPageButton(String(page), page, false, page === currentPage);
            }

            createEllipsis();
            createPageButton(String(totalPages), totalPages, false, false);

        }

        createPageButton("›", currentPage + 1, currentPage === totalPages, false);
    }

    // Hiển thị dữ liệu theo trang.
    function renderRows() {

        const totalRows = filteredRows.length;
        const totalPages = Math.ceil(totalRows / pageSize);

        if (totalPages === 0) {
            currentPage = 1;
        } else if (currentPage > totalPages) {
            currentPage = totalPages;
        }

        rows.forEach(function (row) {
            row.style.display = "none";
        });

        const startIndex = (currentPage - 1) * pageSize;
        const endIndex = Math.min(startIndex + pageSize, totalRows);

        filteredRows.slice(startIndex, endIndex).forEach(function (row) {
            row.style.display = "";
        });

        noResult.style.display =
            totalRows === 0 && rows.length > 0 ? "" : "none";

        if (totalRows === 0) {
            resultCount.textContent =
                rows.length > 0
                    ? "Không tìm thấy " + itemLabel + " phù hợp"
                    : "Hiển thị 0 / 0 " + itemLabel;
        } else {
            resultCount.textContent =
                "Hiển thị " + (startIndex + 1) +
                " - " + endIndex +
                " / " + totalRows + " " + itemLabel;
        }

        renderPagination(totalPages);
    }

    // Kết hợp tìm kiếm và bộ lọc phân loại (nếu trang có).
    function filterRows() {

        const keyword = normalizeText(searchInput.value);

        const selectedCategory =
            categorySelect instanceof HTMLSelectElement
                ? normalizeText(categorySelect.value)
                : "";

        filteredRows = rows.filter(function (row) {

            const searchText = normalizeText(
                row.getAttribute("data-search") || ""
            );

            const categoryName = normalizeText(
                row.getAttribute("data-category") || ""
            );

            const matchText = searchText.includes(keyword);

            const matchCategory =
                selectedCategory === "" ||
                categoryName === selectedCategory;

            return matchText && matchCategory;
        });

        currentPage = 1;
        renderRows();
    }

    // Nút lọc.
    filterButton.addEventListener("click", filterRows);

    // Tìm kiếm khi nhấn Enter.
    searchInput.addEventListener("keydown", function (event) {

        if (event.key === "Enter") {
            event.preventDefault();
            filterRows();
        }

    });

    // Tự động lọc khi thay đổi phân loại.
    if (categorySelect instanceof HTMLSelectElement) {
        categorySelect.addEventListener("change", filterRows);
    }

    // Đặt lại tất cả điều kiện lọc.
    resetButton.addEventListener("click", function () {

        searchInput.value = "";

        if (categorySelect instanceof HTMLSelectElement) {
            categorySelect.value = "";
        }

        filterRows();

    });

    // Khởi tạo.
    renderRows();

});
