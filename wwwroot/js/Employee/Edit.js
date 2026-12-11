$(document).ready(function () {

    const form = $("#editEmployeeForm");
    const id = Number(form.attr("data-id"));

    let submitted = false;

    const touched = {};

    if (!form.length || !Number.isInteger(id) || id <= 0) {
        Swal.fire("Error!", "Invalid employee ID.", "error");
        return;
    }

    function setError(field, message) {
        $("#" + field + "Error").text(message);
    }

    function validateEmployeeName() {
        const value = $("#employeeName").val().trim();

        if (!value) {
            setError("employeeName", "Please enter employee name.");
            return false;
        }

        setError("employeeName", "");
        return true;
    }

    function validateEmail() {
        const value = $("#email").val().trim();
        const pattern = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;

        if (!value) {
            setError("email", "Please enter email.");
            return false;
        }

        if (!pattern.test(value)) {
            setError("email", "Please enter a valid email.");
            return false;
        }

        setError("email", "");
        return true;
    }

    function validateMobileNumber() {
        const value = $("#mobileNumber").val().trim();
        const pattern = /^\+?[1-9][0-9]{7,14}$/;

        if (!value) {
            setError("mobileNumber", "Please enter mobile number.");
            return false;
        }

        if (!pattern.test(value)) {
            setError("mobileNumber", "Please enter a valid mobile number.");
            return false;
        }

        setError("mobileNumber", "");
        return true;
    }

    function validateDepartment() {
        const value = $("#department").val();

        if (!value) {
            setError("department", "Please select department.");
            return false;
        }

        setError("department", "");
        return true;
    }

    function validateDesignation() {
        const value = $("#designation").val().trim();

        if (!value) {
            setError("designation", "Please enter designation.");
            return false;
        }

        setError("designation", "");
        return true;
    }

    function validateJoiningDate() {
        const value = $("#joiningDate").val();

        if (!value) {
            setError("joiningDate", "Please select joining date.");
            return false;
        }

        const selectedDate = new Date(value + "T00:00:00");
        const today = new Date();

        today.setHours(0, 0, 0, 0);

        if (isNaN(selectedDate.getTime()) || selectedDate > today) {
            setError("joiningDate", "Joining date cannot be in the future.");
            return false;
        }

        setError("joiningDate", "");
        return true;
    }

    function validateSalary() {
        const value = $("#salary").val();

        if (value === "") {
            setError("salary", "");
            return true;
        }

        const salary = Number(value);

        if (!Number.isFinite(salary) || salary <= 0) {
            setError("salary", "Salary must be greater than zero.");
            return false;
        }

        setError("salary", "");
        return true;
    }

    const validators = {
        employeeName: validateEmployeeName,
        email: validateEmail,
        mobileNumber: validateMobileNumber,
        department: validateDepartment,
        designation: validateDesignation,
        joiningDate: validateJoiningDate,
        salary: validateSalary
    };

    const textFields = [
        "employeeName",
        "email",
        "mobileNumber",
        "designation",
        "salary"
    ];

    textFields.forEach(function (field) {

        $("#" + field).on("blur", function () {
            touched[field] = true;
            validators[field]();
        });

        $("#" + field).on("input", function () {
            if (touched[field] || submitted) {
                validators[field]();
            }
        });

    });

    ["department", "joiningDate"].forEach(function (field) {

        $("#" + field).on("change", function () {
            touched[field] = true;
            validators[field]();
        });

    });

    loadEmployee(id);

    form.on("submit", function (e) {

        e.preventDefault();

        submitted = true;

        let isValid = true;

        Object.keys(validators).forEach(function (field) {

            touched[field] = true;

            if (!validators[field]()) {
                isValid = false;
            }

        });

        if (!isValid) {
            return;
        }

        const employee = {
            id: id,
            employeeName: $("#employeeName").val().trim(),
            email: $("#email").val().trim(),
            mobileNumber: $("#mobileNumber").val().trim(),
            department: $("#department").val(),
            designation: $("#designation").val().trim(),
            joiningDate: $("#joiningDate").val(),
            address: $("#address").val().trim() || null,
            gender: $("input[name='gender']:checked").val() || null,
            salary: $("#salary").val() === ""
                ? null
                : Number($("#salary").val())
        };

        const submitButton = form.find("button[type='submit']");

        submitButton.prop("disabled", true).text("Updating...");

        $.ajax({
            url: "/api/EmployeeApi/" + id,
            type: "PUT",
            contentType: "application/json",
            data: JSON.stringify(employee),

            success: function (response) {

                if (!response.success) {
                    Swal.fire("Error!", response.message || "Update failed.", "error");
                    return;
                }

                Swal.fire({
                    title: "Employee Updated!",
                    text: response.message || "Employee updated successfully.",
                    icon: "success",
                    confirmButtonText: "OK"
                }).then(function () {
                    window.location.href = "/Employee/Index";
                });

            },

            error: function (xhr) {

                if (xhr.status === 401) {
                    window.location.href = "/Auth/Login";
                    return;
                }

                Swal.fire({
                    title: "Error!",
                    text: xhr.responseJSON?.message || "Unable to update employee.",
                    icon: "error"
                });

            },

            complete: function () {
                submitButton.prop("disabled", false).text("Update Employee");
            }
        });

    });

});


function loadEmployee(id) {

    $.ajax({
        url: "/api/EmployeeApi/" + id,
        type: "GET",

        success: function (response) {

            if (!response.success || !response.data) {
                Swal.fire("Not Found!", "Employee record not found.", "error")
                    .then(function () {
                        window.location.href = "/Employee/Index";
                    });
                return;
            }

            const employee = response.data;

            $("#employeeName").val(employee.employeeName);
            $("#email").val(employee.email);
            $("#mobileNumber").val(employee.mobileNumber);
            $("#department").val(employee.department);
            $("#designation").val(employee.designation);
            $("#joiningDate").val(employee.joiningDate.substring(0, 10));
            $("#address").val(employee.address || "");
            $("#salary").val(employee.salary ?? "");

            $("input[name='gender']").prop("checked", false);

            if (employee.gender) {
                $("input[name='gender']").filter(function () {
                    return this.value === employee.gender;
                }).prop("checked", true);
            }

        },

        error: function (xhr) {

            if (xhr.status === 401) {
                window.location.href = "/Auth/Login";
                return;
            }

            Swal.fire("Error!", "Unable to load employee details.", "error")
                .then(function () {
                    window.location.href = "/Employee/Index";
                });

        }
    });

}