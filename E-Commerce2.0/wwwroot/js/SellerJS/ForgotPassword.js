
$(document).ready(function () {
    $("#forgotForm").on("submit", function (e) {
        e.preventDefault();
        var $btn = $("#btnSend");
        var $input = $("input[name='email']");

        //按钮变loading状态
        $btn.prop("disabled", true).text("Sending...");

        $.ajax({
            url: "/Seller/ForgotPassword",
            type: "POST",
            data: $(this).serialize(),
            success: function (res) {
                $btn.prop("disabled", false).text("Send OTP"); // 恢复按钮
                if (res.success) {
                    Swal.fire("Sent!", res.message, "success").then(() => {
                        window.location.href = "/Seller/ResetPasswordOTP";
                    });
                }
                else {
                    $input.addClass("Shake-animation");
                    setTimeout(() => $input.removeClass("Shake-animation"), 500);
                    Swal.fire("Error", res.message, "error");
                }
            },
            error: function () {
                $btn.prop("disabled", false).text("Send OTP");
                Swal.fire("Error", "System Error", "error");
            }
        });
    });
});
