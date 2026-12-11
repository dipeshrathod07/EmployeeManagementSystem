let currentPage = 1;
let currentSearchTerm = "";
let searchTimeout = null;

$(document).ready(function () {

    loadEmployees(1);

    $("#employeeSearch").on("input", function () {

        currentSearchTerm = $(this).val();
        currentPage = 1;

        clearTimeout(searchTimeout);

        searchTimeout = setTimeout(function () {
            loadEmployees(1);
        }, 350);

    });

    $("#clearEmployeeSearch").on("click", function () {

        $("#employeeSearch").val("");

        currentSearchTerm = "";
        currentPage = 1;

        clearTimeout(searchTimeout);

        loadEmployees(1);

    });

    $("#employeePagination").on("click", ".page-link", function () {

        const page = Number($(this).data("page"));

        if (Number.isInteger(page) && page >= 1 && page !== currentPage) {
            loadEmployees(page);
        }

    });

    $("#employeeTableBody").on("click", ".btn-delete", function () {

        const id = $(this).data("id");

        deleteEmployee(id);

    });

});


function loadEmployees(pageNumber = currentPage) {

    currentPage = pageNumber;

    $("#employeeTableBody").html(`
        <tr>
            <td colspan="9" class="text-center">
                Loading employees...
            </td>
        </tr>
    `);

    $("#employeePaginationInfo").text("");
    $("#employeePagination").empty();

    $.ajax({

        url: "/api/EmployeeApi",
        type: "GET",
        dataType: "json",

        data: {
            searchTerm: currentSearchTerm,
            pageNumber: currentPage
        },

        success: function (response) {

            if (response.success &&
                Array.isArray(response.data) &&
                response.pagination) {

                currentPage = response.pagination.currentPage;

                renderEmployees(response.data);
                renderPagination(response.pagination);

            }
            else {
                showTableMessage("No employees found.");
            }

        },

        error: function (xhr) {

            if (xhr.status === 401) {
                window.location.href = "/Auth/Login";
                return;
            }

            const message =
                xhr.responseJSON?.message || "Unable to load employees.";

            showTableMessage(message);

        }

    });

}


function renderEmployees(employees) {

    const tbody = $("#employeeTableBody");

    if (employees.length === 0) {
        showTableMessage("No employees found.");
        return;
    }

    let rows = "";

    employees.forEach(function (employee) {

        rows += `
            <tr>
                <td>${escapeHtml(employee.id)}</td>
                <td>${escapeHtml(employee.employeeName)}</td>
                <td>${escapeHtml(employee.email)}</td>
                <td>${escapeHtml(employee.mobileNumber)}</td>
                <td>${escapeHtml(employee.department)}</td>
                <td>${escapeHtml(employee.designation)}</td>
                <td>${formatDate(employee.joiningDate)}</td>

                <td>
                    <span class="badge bg-success">Active</span>
                </td>

                <td>
                    <a href="/Employee/Details/${employee.id}"
                       class="btn btn-sm btn-info">
                        View
                    </a>

                    <a href="/Employee/Edit/${employee.id}"
                       class="btn btn-sm btn-warning">
                        Edit
                    </a>

                    <button type="button"
                            class="btn btn-sm btn-danger btn-delete"
                            data-id="${employee.id}">
                        Delete
                    </button>
                </td>
            </tr>
        `;

    });

    tbody.html(rows);

}


function renderPagination(pagination) {

    const current = pagination.currentPage;
    const totalPages = pagination.totalPages;
    const totalRecords = pagination.totalRecords;
    const pageSize = pagination.pageSize;

    const startRecord = totalRecords === 0
        ? 0
        : ((current - 1) * pageSize) + 1;

    const endRecord = Math.min(current * pageSize, totalRecords);

    $("#employeePaginationInfo").text(
        totalRecords === 0
            ? "Showing 0 employees"
            : `Showing ${startRecord}-${endRecord} of ${totalRecords} employees`
    );

    if (totalPages <= 1) {
        $("#employeePagination").empty();
        return;
    }

    let html = "";

    html += `
        <li class="page-item ${current === 1 ? "disabled" : ""}">
            <button class="page-link"
                    type="button"
                    data-page="${current - 1}"
                    ${current === 1 ? "disabled" : ""}>
                Previous
            </button>
        </li>
    `;

    const startPage = Math.max(1, current - 2);
    const endPage = Math.min(totalPages, current + 2);

    if (startPage > 1) {

        html += `
            <li class="page-item">
                <button class="page-link" type="button" data-page="1">1</button>
            </li>
        `;

        if (startPage > 2) {
            html += `
                <li class="page-item disabled">
                    <span class="page-link">...</span>
                </li>
            `;
        }

    }

    for (let page = startPage; page <= endPage; page++) {

        html += `
            <li class="page-item ${page === current ? "active" : ""}">
                <button class="page-link"
                        type="button"
                        data-page="${page}">
                    ${page}
                </button>
            </li>
        `;

    }

    if (endPage < totalPages) {

        if (endPage < totalPages - 1) {
            html += `
                <li class="page-item disabled">
                    <span class="page-link">...</span>
                </li>
            `;
        }

        html += `
            <li class="page-item">
                <button class="page-link"
                        type="button"
                        data-page="${totalPages}">
                    ${totalPages}
                </button>
            </li>
        `;

    }

    html += `
        <li class="page-item ${current === totalPages ? "disabled" : ""}">
            <button class="page-link"
                    type="button"
                    data-page="${current + 1}"
                    ${current === totalPages ? "disabled" : ""}>
                Next
            </button>
        </li>
    `;

    $("#employeePagination").html(html);

}


function deleteEmployee(id) {

    Swal.fire({
        title: "Are you sure?",
        text: "You won't be able to revert this!",
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#3085d6",
        cancelButtonColor: "#d33",
        confirmButtonText: "Yes, delete it!",
        cancelButtonText: "Cancel"
    }).then(function (result) {

        if (result.isConfirmed) {

            $.ajax({
                url: "/api/EmployeeApi/" + id,
                type: "DELETE",

                success: function (response) {

                    if (response.success) {

                        loadEmployees(currentPage);

                        Swal.fire({
                            title: "Deleted!",
                            text: response.message || "Employee deleted successfully.",
                            icon: "success",
                            timer: 2000,
                            showConfirmButton: false
                        });

                    } else {

                        Swal.fire({
                            title: "Error!",
                            text: response.message || "Unable to delete employee.",
                            icon: "error"
                        });

                    }

                },

                error: function (xhr) {

                    if (xhr.status === 401) {
                        window.location.href = "/Auth/Login";
                        return;
                    }

                    Swal.fire({
                        title: "Error!",
                        text: xhr.responseJSON?.message || "Unable to delete employee.",
                        icon: "error"
                    });

                }
            });

        }

    });

}


function showTableMessage(message) {

    $("#employeeTableBody").html(`
        <tr>
            <td colspan="9" class="text-center text-muted">
                ${escapeHtml(message)}
            </td>
        </tr>
    `);

}


function formatDate(value) {

    if (!value) {
        return "-";
    }

    const date = new Date(value);

    if (isNaN(date.getTime())) {
        return escapeHtml(value);
    }

    return date.toLocaleDateString("en-GB");

}


function escapeHtml(value) {

    return String(value ?? "").replace(/[&<>"']/g, function (char) {

        const htmlEntities = {
            "&": "&amp;",
            "<": "&lt;",
            ">": "&gt;",
            '"': "&quot;",
            "'": "&#39;"
        };

        return htmlEntities[char];

    });

}