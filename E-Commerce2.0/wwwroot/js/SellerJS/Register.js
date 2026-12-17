$(document).ready(function () {
    $("#RegisterForm").on("submit", function (e) {
        e.preventDefault();

        var $inputs = $("#RegisterForm input");
        var $btn = $("#btnRegister");
        var formData = $(this).serialize();

        $btn.prop("disabled", true).text("Processing...");

        $.ajax({
            url: "/Seller/Register",
            type: "POST",
            data: formData,
            dataType: "json",
            success: function (response) {
                $btn.prop("disabled", false).text("Register");

                if (response.success) {
                    Swal.fire({
                        icon: 'success',
                        title: 'OTP Sent',
                        text: response.message,
                        timer: 1500,
                        showConfirmButton: false
                    }).then(() => {
                        //跳转到OTP页面
                        window.location.href = response.redirectUrl;
                    });
                }
                else {


                    $inputs.addClass("Shake-animation");
                    setTimeout(function () {
                        $inputs.removeClass("Shake-animation");
                    }, 500);

                    Swal.fire("Error", response.message, "error");
                }
            },
            error: function (err) {
                $btn.prop("disabled", false).text("Register");
                console.log(err);
                Swal.fire("Error", "System Error", "error");
            }
        });
    });
});
