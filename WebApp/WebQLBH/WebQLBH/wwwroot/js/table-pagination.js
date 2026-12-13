
document.addEventListener("DOMContentLoaded", function () {

    // Lấy tất cả các bảng có thiết lập phân trang.
    const tables = document.querySelectorAll(
        "table[data-pagination-table]"
    );

    tables.forEach(function (table) {

        if (!(table instanceof HTMLTableElement)) {
            return;
        }

        const tbody = table.tBodies[0];

        if (!tbody) return;

        // Lấy thông tin phân trang.
        const pageSize = Number(table.dataset.pageSize) || 5;

        const infoId = table.dataset.paginationInfo;
        const controlsId = table.dataset.paginationControls;
        const itemLabel = table.dataset.paginationLabel || "dòng";

        const resultCount = document.getElementById(infoId);
        const pagination = document.getElementById(controlsId);

        if (
            !(resultCount instanceof HTMLElement) ||
            !(pagination instanceof HTMLUListElement)
        ) {
            return;
        }

        const nav = pagination.closest("nav");

        // Lấy các dòng dữ liệu cần phân trang.
        const rows = Array.from(
            tbody.querySelectorAll("tr[data-page-item]")
        );

        let currentPage = 1;

        // Tạo nút trang.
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

                if (disabled || active) return;

                currentPage = page;
                renderTable();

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

        // Hiển thị danh sách số trang.
        function renderPagination(totalPages) {

            pagination.replaceChildren();

            if (totalPages <= 1) {

                if (nav) {
                    nav.style.display = "none";
                }

                return;
            }

            if (nav) {
                nav.style.display = "";
            }

            // Nút trang trước.
            createPageButton(
                "‹",
                currentPage - 1,
                currentPage === 1,
                false
            );

            // Nếu có tối đa 7 trang thì hiển thị toàn bộ.
            if (totalPages <= 7) {

                for (let page = 1; page <= totalPages; page++) {

                    createPageButton(
                        String(page),
                        page,
                        false,
                        page === currentPage
                    );

                }

            }
            else {

                // Trang gần đầu danh sách.
                if (currentPage <= 4) {

                    for (let page = 1; page <= 5; page++) {

                        createPageButton(
                            String(page),
                            page,
                            false,
                            page === currentPage
                        );

                    }

                    createEllipsis();

                    createPageButton(
                        String(totalPages),
                        totalPages,
                        false,
                        false
                    );

                }

                // Trang gần cuối danh sách.
                else if (currentPage >= totalPages - 3) {

                    createPageButton("1", 1, false, false);

                    createEllipsis();

                    for (
                        let page = totalPages - 4;
                        page <= totalPages;
                        page++
                    ) {

                        createPageButton(
                            String(page),
                            page,
                            false,
                            page === currentPage
                        );

                    }

                }

                // Trang ở giữa danh sách.
                else {

                    createPageButton("1", 1, false, false);

                    createEllipsis();

                    for (
                        let page = currentPage - 1;
                        page <= currentPage + 1;
                        page++
                    ) {

                        createPageButton(
                            String(page),
                            page,
                            false,
                            page === currentPage
                        );

                    }

                    createEllipsis();

                    createPageButton(
                        String(totalPages),
                        totalPages,
                        false,
                        false
                    );

                }

            }

            // Nút trang tiếp theo.
            createPageButton(
                "›",
                currentPage + 1,
                currentPage === totalPages,
                false
            );
        }

        // Hiển thị dữ liệu theo trang.
        function renderTable() {

            const totalRows = rows.length;

            const totalPages = Math.ceil(totalRows / pageSize);

            if (totalPages === 0) {
                currentPage = 1;
            }
            else if (currentPage > totalPages) {
                currentPage = totalPages;
            }

            // Ẩn tất cả các dòng dữ liệu.
            rows.forEach(function (row) {
                row.style.display = "none";
            });

            // Tính vị trí dòng đầu và cuối.
            const startIndex = (currentPage - 1) * pageSize;

            const endIndex = Math.min(
                startIndex + pageSize,
                totalRows
            );

            // Hiển thị các dòng thuộc trang hiện tại.
            rows.slice(startIndex, endIndex).forEach(
                function (row) {
                    row.style.display = "";
                }
            );

            // Cập nhật số lượng dữ liệu.
            if (totalRows === 0) {

                resultCount.textContent =
                    "Hiển thị 0 / 0 " + itemLabel;

            }
            else {

                resultCount.textContent =
                    "Hiển thị " + (startIndex + 1) +
                    " - " + endIndex +
                    " / " + totalRows + " " + itemLabel;

            }

            renderPagination(totalPages);
        }

        // Khởi tạo phân trang.
        renderTable();

    });

});
