$(document).ready(function () {
    $("#UserRegisterForm").submit(function (e) {
        e.preventDefault();

        // 简单验证两次密码是否一致
        var pass = $("#password").val();
        var confirmPass = $("#confirmPassword").val();
        if (pass !== confirmPass) {
            Swal.fire('Error', 'Passwords do not match.', 'error');
            return;
        }

        // 按钮防抖
        var btn = $(this).find("button[type='submit']");
        var originalText = btn.text();
        btn.prop("disabled", true).text("Processing...");

        $.ajax({
            url: "/User/Register",
            type: "POST",
            data: $(this).serialize(),
            success: function (response) {
                if (response.success) {
                    Swal.fire({
                        title: 'OTP Sent!',
                        text: response.message,
                        icon: 'success'
                    }).then(() => {
                        window.location.href = response.redirectUrl; // 跳转去 OTP 页面
                    });
                } else {
                    Swal.fire('Error', response.message, 'error');
                    btn.prop("disabled", false).text(originalText);
                }
            },
            error: function () {
                Swal.fire('Error', 'System error. Please try again.', 'error');
                btn.prop("disabled", false).text(originalText);
            }
        });
    });
});