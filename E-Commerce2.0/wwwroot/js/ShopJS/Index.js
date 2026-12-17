// Do NOT put this inside $(document).ready()
function addToCart(productId) {
    console.log("Adding product " + productId);

    $.ajax({
        url: '/Shop/AddToCart',
        type: 'POST',
        data: { productId: productId, quantity: 1 },
        success: function (response) {
            if (response.success) {
                Swal.fire({ icon: 'success', title: 'Added!', text: response.message, showConfirmButton: false, timer: 1500 });
            } else if (response.requireLogin) {
                Swal.fire({
                    icon: 'warning',
                    title: 'Login Required',
                    text: response.message,
                    showCancelButton: true,
                    confirmButtonText: 'Login'
                }).then((result) => {
                    if (result.isConfirmed) window.location.href = '/User/UserLogin';
                });
            } else {
                Swal.fire('Error', response.message, 'error');
            }
        },
        error: function (xhr) {
            console.log(xhr.responseText); // This will help debug 500 errors
            Swal.fire('Error', 'Server Error. Check console.', 'error');
        }
    });
}