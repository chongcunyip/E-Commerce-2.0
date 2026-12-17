$(document).ready(function () {
    function loadSellerProfile() {
        $.ajax({
            url: "/Seller/GetSellerName",
            type: "GET",
            dataType: "json",
            success: function (response) {
                console.log("SellerMessage:", response);

                if (response.success) {
                    $("#layoutSellerName").text(response.SellerName);
                }
                else {
                    alert("Your session has expired. Please log in again.")

                    window.location.href = "/Seller/SellerLogin";
                }
            },


            error: function (xhr, status, error) {
                console.log("Errorcode:", xhr.status);
                console.log("ErrorMessage", error);
                console.log("Server details:", xhr.responseText);

                if (xhr.status != 0 && xhr.status != 200) {
                    alert("System Error:" + xhr.status);
                }
            }
        });
    }

    loadSellerProfile();
});


