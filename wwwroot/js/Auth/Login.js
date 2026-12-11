$(document).ready(function () {

    $("#email").on("blur", validateEmail);
    $("#password").on("blur", validatePassword);

    $("#email").on("input", function () {
        $("#emailError").text("");
    });

    $("#password").on("input", function () {
        $("#passwordError").text("");
    });

    $("#loginForm").submit(function (e) {

        e.preventDefault();

        const isEmailValid = validateEmail();
        const isPasswordValid = validatePassword();

        if (!isEmailValid || !isPasswordValid) {
            return;
        }

        const loginData = {
            email: $("#email").val().trim(),
            password: $("#password").val()
        };

        $("#loginButton").prop("disabled", true).text("Logging in...");

        $.ajax({
            url: "/api/AuthApi/login",
            type: "POST",
            contentType: "application/json",
            data: JSON.stringify(loginData),

            success: function (response) {

                Swal.fire({
                    title: "Login Successful!",
                    text: response.message || "Welcome back!",
                    icon: "success",
                    confirmButtonText: "OK"
                }).then(function (result) {

                    if (result.isConfirmed) {
                        window.location.href = "/Employee/Index";
                    }

                });

            },

            error: function (xhr) {

                const message = xhr.responseJSON?.message ||
                    "Invalid email or password.";

                Swal.fire({
                    title: "Login Failed!",
                    text: message,
                    icon: "error",
                    confirmButtonText: "Try Again"
                });

                $("#loginButton").prop("disabled", false).text("Login");
            }
        });

    });

});


function validateEmail() {

    const email = $("#email").val().trim();
    const emailPattern = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;

    if (!email) {
        $("#emailError").text("Please enter email.");
        return false;
    }

    if (!emailPattern.test(email)) {
        $("#emailError").text("Please enter a valid email address.");
        return false;
    }

    $("#emailError").text("");
    return true;
}


function validatePassword() {

    const password = $("#password").val();

    if (!password) {
        $("#passwordError").text("Please enter your password.");
        return false;
    }

    if (password.length < 8) {
        $("#passwordError").text("Password must contain minimum 8 characters.");
        return false;
    }

    if (!/[A-Z]/.test(password)) {
        $("#passwordError").text("At least one uppercase letter is required.");
        return false;
    }

    if (!/[a-z]/.test(password)) {
        $("#passwordError").text("At least one lowercase letter is required.");
        return false;
    }

    if (!/[0-9]/.test(password)) {
        $("#passwordError").text("At least one digit is required.");
        return false;
    }

    if (!/[#?!@$%^&*-]/.test(password)) {
        $("#passwordError").text("At least one special character is required.");
        return false;
    }

    $("#passwordError").text("");
    return true;
}