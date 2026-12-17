$(document).ready(function () {
    $("#UpdateUserForm").on('submit', function (e) {

        e.preventDefault();

        var formData = $(this).serialize();

        $.ajax({
            url: "/Admin/UpdateUserStatus",
            type: "POST",
            data: formData,
            dataType: "json",
            success: function (response) {
                if (response.success) {
                    Swal.fire({
                        icon: "success",
                        title: "Success",
                        text: response.message,
                        timer: 1500,
                        showConfirmButton: false
                    }).then(() => {
                        location.reload();
                    });
                }
                else {
                    Swal.fire('Error', response.message, 'error');
                }
            },

            error: function (err) {
                console.log(err)
                Swal.fire('Error', 'Server Connection Error', 'error');
            }
        })
    });
});