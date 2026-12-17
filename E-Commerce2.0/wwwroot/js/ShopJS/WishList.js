function addToCart(productId) {
    console.log("Adding Product ID from Wishlist: " + productId);

 
    var quantity = 1;

    $.ajax({
        url: '/Shop/AddToCart',
        type: 'POST', 
        data: {
            productId: productId,
            quantity: quantity
        },
        success: function (response) {
            if (response.success) {
                Swal.fire({
                    icon: 'success',
                    title: 'Success!',
                    text: response.message,
                    showConfirmButton: false,
                    timer: 1500
                });
            }
            else if (response.requireLogin) {
                Swal.fire({
                    icon: 'warning',
                    title: 'Login Required',
                    text: response.message,
                    showCancelButton: true,
                    confirmButtonText: 'Login Now'
                }).then((result) => {
                    if (result.isConfirmed) {
                        window.location.href = '/User/UserLogin';
                    }
                });
            }
            else {
                Swal.fire('Error', response.message || 'Unknown error', 'error');
            }
        },
        error: function (xhr, status, error) {
            console.error("AJAX Error:", error);
            Swal.fire('Error', 'Failed to communicate with server', 'error');
        }
    });
}