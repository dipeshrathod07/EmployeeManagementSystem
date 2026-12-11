$(document).ready(function () {

    let submitted = false;

    const touched = {
        employeeName: false,
        email: false,
        mobileNumber: false,
        department: false,
        designation: false,
        joiningDate: false,
        salary: false
    };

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

    const fields = "#employeeName, #email, #mobileNumber, #department, #designation, #joiningDate, #salary";

    $(fields).on("blur", function () {

        const field = this.id;

        touched[field] = true;
        validators[field]();

    });

    $("#employeeName, #email, #mobileNumber, #designation, #salary").on("input", function () {

        const field = this.id;

        if (touched[field] || submitted) {
            validators[field]();
        }

    });

    $("#department, #joiningDate").on("change", function () {

        const field = this.id;

        if (touched[field] || submitted) {
            validators[field]();
        }

    });

    $("#employeeForm").submit(function (e) {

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
            employeeName: $("#employeeName").val().trim(),
            email: $("#email").val().trim(),
            mobileNumber: $("#mobileNumber").val().trim(),
            department: $("#department").val(),
            designation: $("#designation").val().trim(),
            joiningDate: $("#joiningDate").val(),
            address: $("#address").val().trim() || null,
            gender: $("input[name='gender']:checked").val() || null,
            salary: $("#salary").val() === "" ? null : Number($("#salary").val())
        };

        const submitButton = $(this).find("button[type='submit']");

        submitButton.prop("disabled", true).text("Saving...");

        $.ajax({
            url: "/api/EmployeeApi",
            type: "POST",
            contentType: "application/json",
            data: JSON.stringify(employee),

            success: function (response) {

                Swal.fire({
                    title: "Employee Added!",
                    text: response.message || "Employee created successfully.",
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

                if (xhr.status === 409) {
                    $("#emailError").text(
                        xhr.responseJSON?.message || "Email already exists."
                    );
                    submitButton.prop("disabled", false).text("Save Employee");
                    return;
                }

                Swal.fire({
                    title: "Error!",
                    text: xhr.responseJSON?.message || "Unable to add employee.",
                    icon: "error"
                });

                submitButton.prop("disabled", false).text("Save Employee");
            }
        });

    });

});