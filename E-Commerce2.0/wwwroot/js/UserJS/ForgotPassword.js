$(document).ready(function () {
    $("#ForgotPasswordForm").submit(function (e) {
        e.preventDefault(); // 阻止表单直接跳转

        // 按钮变状态，防止重复点击
        var btn = $(this).find("button[type='submit']");
        var originalText = btn.text();
        btn.prop("disabled", true).text("Sending...");

        $.ajax({
            url: "/User/ForgotPassword", // 对应后端的 Action
            type: "POST",
            data: $(this).serialize(), // 自动获取 email 字段
            success: function (response) {
                if (response.success) {
                    // 成功：弹窗提示并跳转
                    Swal.fire({
                        title: 'OTP Sent!',
                        text: response.message,
                        icon: 'success',
                        confirmButtonColor: '#3085d6'
                    }).then(() => {
                        // 跳转到输入验证码的页面
                        window.location.href = response.redirectUrl;
                    });
                } else {
                    // 失败：弹窗报错
                    Swal.fire({
                        title: 'Error',
                        text: response.message,
                        icon: 'error',
                        confirmButtonColor: '#d33'
                    });
                    // 恢复按钮
                    btn.prop("disabled", false).text(originalText);
                }
            },
            error: function () {
                // 系统错误
                Swal.fire({
                    title: 'System Error',
                    text: 'Unable to connect to server. Please try again.',
                    icon: 'error'
                });
                btn.prop("disabled", false).text(originalText);
            }
        });
    });
});