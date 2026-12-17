$(document).ready(function () {
    $("#ChangePasswordForm").submit(function (e) {
        e.preventDefault();

        var pass = $("#NewPassword").val();
        var confirmPass = $("#ConfirmNewPassword").val();

        if (pass !== confirmPass) {
            Swal.fire({
                title: 'Error',
                text: 'Passwords do not match.',
                icon: 'error',
                confirmButtonColor: '#d33'
            });
            return;
        }

        var btn = $(this).find("button[type = 'submit']");
        var originalText = btn.text();
        btn.prop("disabled", true).text("Updating...");

        $.ajax({
            url: "/User/ChangePassword",
            type: "POST",
            data: $(this).serialize(),
            success: function (response) {
                if (response.success) {
                    Swal.fire({
                        title: 'Success',
                        text: response.message,
                        icon: 'success',
                        confirmButtonColor: '#3085d6'
                    }).then(() => {
                        window.location.href = response.redirectUrl;
                    });
                }
                else {
                    Swal.fire({
                        title: 'Update Failed',
                        text: response.message,
                        icon: 'error',
                        confirmButtonColor: '#d33'
                    });

                    if (response.redirectUrl && !response.success) {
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
                    text: 'Server error. Please try again.',
                    icon: 'error'
                });
                btn.prop("disabled", false).text(originalText);
            }
        });
    });
});