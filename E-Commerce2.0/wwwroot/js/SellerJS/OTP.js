$(document).ready(function () {
    $("#otpRegisterForm").on("submit", function (e) {
        e.preventDefault();

        var $btn = $("#btnVerify");
        var $input = $("input[name='otp']");
        var formData = $(this).serialize();


        $btn.prop("disabled", true).text("Verifying...");

        $.ajax({
            url: "/Seller/OTP",
            type: "POST",
            data: formData,
            dataType: "json",
            success: function (response) {
                $btn.prop("disabled", false).text("Verify & Create Account ");

                if (response.success) {
                    Swal.fire({
                        icon: 'success',
                        title: 'Registration Successful!',
                        text: response.message,
                        timer: 2000,
                        showConfirmButton: false
                        ,
                    }).then(() => {
                        window.location.href = response.redirectUrl;
                    });
                }
                else {
                    $input.addClass("Shake-animation");
                    setTimeout(function () {
                        $input.removeClass("Shake-animation");
                    }, 500);

                    Swal.fire("Error", response.message, "error");
                    $input.val("")//清空输入框
                }
            },
            error: function (err) {
                $btn.prop("disabled", false).text("Verify & Create Account");
                console.log(err);
                Swal.fire("Error", "System Error", "error");
            }

        });
    });
});