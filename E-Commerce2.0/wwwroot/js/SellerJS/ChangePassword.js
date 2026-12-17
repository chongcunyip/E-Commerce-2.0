$(document).ready(function () {
    $("#resetForm").on("submit", function (e) {
        e.preventDefault();

        var $inputs = $("#resetForm input");

        $.ajax({
            url: "/Seller/ChangePassword",
            type: "POST",
            data: $(this).serialize(),
            success: function (res) {
                if (res.success) {
                    Swal.fire("Success", res.message, "success").then(() => {
                        window.location.href = "/Seller/SellerLogin";
                    });
                }
                else {
                    $inputs.addClass("Shake-animation");

                    setTimeout(function () {
                        $inputs.removeClass("Shake-animation");
                    }, 500);

                    Swal.fire("Error", res.message, "error");
                }
            },
            error: function (err) {
                console.log(err);
                Swal.fire("Error", "System Error", "error");
            }
        });
    });
});