$(document).ready(function () {
    $("#otpRegisterForm").submit(function (e) {
        e.preventDefault(); // 阻止页面刷新

        // 按钮状态控制
        var btn = $(this).find("button[type='submit']");
        var originalText = btn.text();
        btn.prop("disabled", true).text("Verifying...");

        $.ajax({
            
            // 如果你的方法叫 VerifyRegisterOTP，就写这个：
            url: "/User/VerifyRegisterOTP",
            type: "POST",
            data: $(this).serialize(),
            success: function (response) {
                if (response.success) {
                    // 注册成功！
                    Swal.fire({
                        title: 'Registration Complete!',
                        text: response.message,
                        icon: 'success',
                        confirmButtonColor: '#3085d6'
                    }).then(() => {
                        // 跳转去登录页面
                        window.location.href = response.redirectUrl;
                    });
                } else {
                    // 验证失败
                    Swal.fire({
                        title: 'Failed',
                        text: response.message,
                        icon: 'error',
                        confirmButtonColor: '#d33'
                    });

                    // 如果 Session 过期需要重新注册
                    if (response.redirectUrl) {
                        setTimeout(function () {
                            window.location.href = response.redirectUrl;
                        }, 2000);
                    }

                    btn.prop("disabled", false).text(originalText);
                }
            },
            error: function () {
                Swal.fire({
                    title: 'Error',
                    text: 'System error. Please try again later.',
                    icon: 'error'
                });
                btn.prop("disabled", false).text(originalText);
            }
        });
    });
});