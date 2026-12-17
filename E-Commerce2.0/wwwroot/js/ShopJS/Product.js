// Add to Cart Function
function addToCart(productId) {
    console.log("Add Products ID: " + productId);

    $.ajax({
        url: '/Shop/AddToCart',
        type: 'POST',
        
        data: {
            productId: productId,
            quantity: 1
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
            } else {
                
                if (response.requireLogin) {
                    Swal.fire({
                        icon: 'warning',
                        title: 'Login Required',
                        text: response.message,
                        showCancelButton: true,
                        confirmButtonText: 'Login Now',
                        cancelButtonText: 'Cancel'
                    }).then((result) => {
                        if (result.isConfirmed) {
                            window.location.href = '/User/UserLogin'; // Redirect to login
                        }
                    });
                } else {
                    Swal.fire('Error', response.message || 'Something went wrong', 'error');
                }
            }
        },
        error: function (xhr, status, error) {
            console.error("AJAX Error:", error);
            Swal.fire('Error', 'Failed to communicate with server', 'error');
        }
    });
}

// Add to Wishlist Function
function addToWishlist(productId) {
    $.ajax({
        url: '/Shop/AddToWishList',
        type: 'POST',
        // 🟢 FIX 1: Correct data format
        data: { id: productId },
        success: function (response) {
            if (response.success) {
                Swal.fire({
                    icon: 'success',
                    title: 'Saved!',
                    text: response.message,
                    timer: 1500,
                    showConfirmButton: false
                });
            }
            // 🟢 FIX 2: Handle "Login Required"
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
                Swal.fire({
                    icon: 'info',
                    title: 'Note',
                    text: response.message
                });
            }
        },
        error: function () {
            Swal.fire('Error', 'Failed to add to wishlist.', 'error');
        }
    });
}