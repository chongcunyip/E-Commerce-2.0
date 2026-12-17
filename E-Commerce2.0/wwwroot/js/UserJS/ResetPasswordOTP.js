$(document).ready(function () {
    $("#otpForm").submit(function (e){
        e.preventDefault();

        var btn = $(this).find("button[type = 'submit']");
        var originalText = btn.text();
        btn.prop("disabled", true).text("Verifying...");
        $.ajax({
            url: "/User/ResetPasswordOTP",
            type: "POST",
            data: $(this).serialize(),
            success: function (response) {
                if (response.success) {
                    Swal.fire({
                        title: 'Verified',
                        text: response.message,
                        icon: 'success',
                        timer: 1500,
                        showConfirmButton: false
                    }).then(() => {
                        window.location.href = response.redirectUrl;
                    });
                }
                else {
                    Swal.fire({
                        title: 'Verification Failed',
                        text: response.message,
                        icon: 'error',
                        confirmButtonColor: '#d33'
                    });
                    btn.prop("disabled", false).text(originalText);
                }
            },
            error: function () {
                Swal.fire({
                    title: 'Error',
                    text: 'Server connection failed.Please try again.',
                    icon: 'error'
                });
                btn.prop("disabled", false).text(originalText);
            }
        });
    });
});