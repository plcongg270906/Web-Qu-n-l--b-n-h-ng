
document.addEventListener("DOMContentLoaded", function () {

    const searchInput = document.getElementById("spSearch");
    const categorySelect = document.getElementById("spCategory");
    const filterButton = document.getElementById("spFilterBtn");
    const resetButton = document.getElementById("spResetBtn");
    const resultCount = document.getElementById("spResultCount");
    const noResult = document.getElementById("spNoResult");
    const table = document.getElementById("spTable");
    const pagination = document.getElementById("spPagination");
    const stockCards = document.querySelectorAll("[data-stock-filter]");

    if (
        !(searchInput instanceof HTMLInputElement) ||
        !(categorySelect instanceof HTMLSelectElement) ||
        !(filterButton instanceof HTMLButtonElement) ||
        !(resetButton instanceof HTMLButtonElement) ||
        !(resultCount instanceof HTMLElement) ||
        !(noResult instanceof HTMLElement) ||
        !(table instanceof HTMLTableElement) ||
        !(pagination instanceof HTMLUListElement)
    ) {
        return;
    }

    const pageSize = 5;
    let currentPage = 1;
    let selectedStock = "all";

    const rows = Array.from(
        table.querySelectorAll("tbody tr[data-name]")
    );

    let filteredRows = rows.slice();

    // Chuẩn hóa văn bản, bỏ dấu tiếng Việt.
    function normalizeText(value = "") {
        return String(value)
            .normalize("NFD")
            .replace(/[\u0300-\u036f]/g, "")
            .replace(/[đĐ]/g, "d")
            .toLowerCase()
            .trim();
    }

    // Cập nhật trạng thái thẻ thống kê đang chọn.
    function updateStockCards() {

        stockCards.forEach(function (card) {

            const isActive =
                card.getAttribute("data-stock-filter") === selectedStock;

            card.classList.toggle("is-active", isActive);

            card.setAttribute(
                "aria-pressed",
                String(isActive)
            );

        });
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
        button.disabled = disabled;

        if (active) {
            button.setAttribute("aria-current", "page");
        }

        button.addEventListener("click", function () {
            currentPage = page;
            renderProducts();
        });

        li.appendChild(button);
        pagination.appendChild(li);
    }

    // Hiển thị các nút phân trang.
    function renderPagination() {

        pagination.replaceChildren();

        const totalPages = Math.ceil(
            filteredRows.length / pageSize
        );

        if (totalPages <= 1) {
            pagination.style.display = "none";
            return;
        }

        pagination.style.display = "flex";

        createPageButton(
            "‹",
            currentPage - 1,
            currentPage === 1,
            false
        );

        for (let page = 1; page <= totalPages; page++) {

            createPageButton(
                String(page),
                page,
                false,
                page === currentPage
            );

        }

        createPageButton(
            "›",
            currentPage + 1,
            currentPage === totalPages,
            false
        );
    }

    // Hiển thị sản phẩm theo trang.
    function renderProducts() {

        const totalProducts = filteredRows.length;
        const totalPages = Math.ceil(totalProducts / pageSize);

        if (totalPages === 0) {
            currentPage = 1;
        } else if (currentPage > totalPages) {
            currentPage = totalPages;
        }

        rows.forEach(function (row) {
            row.style.display = "none";
        });

        const startIndex = (currentPage - 1) * pageSize;
        const endIndex = Math.min(
            startIndex + pageSize,
            totalProducts
        );

        filteredRows.slice(startIndex, endIndex).forEach(
            function (row) {
                row.style.display = "";
            }
        );

        noResult.style.display =
            totalProducts === 0 && rows.length > 0 ? "" : "none";

        if (totalProducts === 0) {
            resultCount.textContent =
                "Không tìm thấy sản phẩm phù hợp";
        } else {
            resultCount.textContent =
                "Hiển thị " + (startIndex + 1) +
                " - " + endIndex +
                " / " + totalProducts + " sản phẩm";
        }

        renderPagination();
        updateStockCards();
    }

    // Kết hợp tìm kiếm, loại sản phẩm và tồn kho.
    function filterProducts() {

        const keyword = normalizeText(searchInput.value);
        const selectedCategory = normalizeText(categorySelect.value);

        filteredRows = rows.filter(function (row) {

            const productName = normalizeText(
                row.getAttribute("data-name") || ""
            );

            const categoryName = normalizeText(
                row.getAttribute("data-category") || ""
            );

            const stockStatus =
                row.getAttribute("data-stock") || "";

            const matchName = productName.includes(keyword);

            const matchCategory =
                selectedCategory === "" ||
                categoryName === selectedCategory;

            const matchStock =
                selectedStock === "all" ||
                stockStatus === selectedStock;

            return matchName && matchCategory && matchStock;
        });

        currentPage = 1;
        renderProducts();
    }

    // Bấm vào 4 thẻ thống kê để lọc nhanh.
    stockCards.forEach(function (card) {

        card.addEventListener("click", function () {

            selectedStock =
                card.getAttribute("data-stock-filter") || "all";

            filterProducts();

        });

    });

    // Nút lọc.
    filterButton.addEventListener("click", filterProducts);

    // Tìm kiếm khi nhấn Enter.
    searchInput.addEventListener("keydown", function (event) {

        if (event.key === "Enter") {
            event.preventDefault();
            filterProducts();
        }

    });

    // Tự động lọc khi thay đổi loại sản phẩm.
    categorySelect.addEventListener("change", filterProducts);

    // Reset tất cả điều kiện lọc.
    resetButton.addEventListener("click", function () {

        searchInput.value = "";
        categorySelect.value = "";
        selectedStock = "all";

        filterProducts();

    });

    // Khởi tạo.
    renderProducts();

});
