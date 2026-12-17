$("#otpForm").on("submit", function (e) {
    e.preventDefault();
    var $input = $("input[name='otp']");
    $.ajax({
        url: "/Seller/ResetPasswordOTP",
        type: "POST",
        data: $(this).serialize(),
        success: function (res) {
            if (res.success) {
                Swal.fire("Verified!", "Redirecting...", "success").then(() => {
                    window.location.href = "/Seller/ChangePassword";
                });

            }
            else {
                $input.addClass("Shake-animation");
                setTimeout(() => $input.removeClass("Shake-animation"), 500);
                Swal.fire("Error", res.message, "error");
            }
        }
    });
});