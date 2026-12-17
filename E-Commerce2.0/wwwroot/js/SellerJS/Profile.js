$(document).ready(function () {
    $("#imageUpload").change(function () {
        var file = this.files[0];
        if (file) {
            var reader = new FileReader();
            reader.onload = function (e) {
                $("#profilePreview").attr("src", e.target.result);
            }
            reader.readAsDataURL(file);
        }
    });

    $("#ProfileForm").on("submit", function (e) {
        e.preventDefault();

        var $btn = $("#btnSave");

        var formData = new FormData(this);


        $btn.prop("disabled", true).text("Saving...");


        $.ajax({
            url: "/Seller/UpdateProfile",
            type: "POST",
            data: formData,
            processData: false,
            contentType: false,

            success: function (res) {
                $btn.prop("disabled", false).text("Save Changes");

                if (res.success) {
                    Swal.fire({
                        icon: 'success',
                        title: 'Saved',
                        timer: 1500,
                        showConfirmButton: false
                    }).then(() => {
                        location.reload();
                    });
                }
                else {
                    if (res.redirectUrl) {
                        window.location.href = res.redirectUrl;
                    }
                    else {
                        Swal.fire("Error", res.message, "error");
                    }
                }
            },
            error: function (err) {
                $btn.prop("disabled", false).text("Save Changes");
                Swal.fire("Error", "System Error", "error");
            }
        });
    });
});
