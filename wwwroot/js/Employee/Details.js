$(document).ready(function () {

    const id = $("#employeeDetails").data("id");

    $.ajax({
        url: "/api/EmployeeApi/" + id,
        type: "GET",
        success: function (response) {

            if (!response.success || !response.data) {
                alert("Employee not found.");
                window.location.href = "/Employee/Index";
                return;
            }

            const employee = response.data;

            $("#employeeName").text(employee.employeeName || "-");
            $("#email").text(employee.email || "-");
            $("#mobileNumber").text(employee.mobileNumber || "-");
            $("#department").text(employee.department || "-");
            $("#designation").text(employee.designation || "-");
            $("#joiningDate").text(employee.joiningDate ? employee.joiningDate.substring(0, 10) : "-");
            $("#address").text(employee.address || "-");
            $("#gender").text(employee.gender || "-");
            $("#salary").text(employee.salary ?? "-");

            $("#editEmployeeLink").attr("href", "/Employee/Edit/" + employee.id);
        },
        error: function (xhr) {
            if (xhr.status === 401) {
                window.location.href = "/Auth/Login";
                return;
            }

            alert(xhr.responseJSON?.message || "Unable to load employee details.");
            window.location.href = "/Employee/Index";
        }
    });

});