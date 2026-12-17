// /js/UserJs/UserLogin.js

$(document).ready(function () {
    $('#UserLoginForm').submit(function (e) {
        // 🔴 关键步骤：阻止浏览器默认的提交刷新行为
        e.preventDefault();

        var form = $(this);

        $.ajax({
            url: '/User/UserLogin', // 后端 Action 地址
            type: 'POST',
            data: form.serialize(),
            success: function (response) {
                if (response.success) {
                    // 登录成功
                    Swal.fire({
                        title: 'Login Successful!',
                        text: response.message,
                        icon: 'success',
                        confirmButtonText: 'Ok'
                    }).then((result) => {
                        if (result.isConfirmed) {
                            window.location.href = '/Shop/Index'; // 跳转到首页
                        }
                    });
                } else {
                    // 登录失败
                    Swal.fire({
                        title: 'Error!',
                        text: response.message, // 后端返回的错误信息
                        icon: 'error',
                        confirmButtonText: 'Try Again'
                    });
                }
            },
            error: function () {
                Swal.fire({
                    title: 'Error!',
                    text: 'System Error, please try again later.',
                    icon: 'error'
                });
            }
        });
    });
});