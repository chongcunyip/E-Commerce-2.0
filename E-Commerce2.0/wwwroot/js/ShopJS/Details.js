
$(document).ready(function () {
    // 点击 "+" 号
    $('.plus').click(function () {
        var $numberSpan = $(this).siblings('.number'); // 找到旁边的数字
        var currentValue = parseInt($numberSpan.text()); // 获取当前数字

        // 如果读取失败，默认设为1
        if (isNaN(currentValue)) currentValue = 1;

        // 这里可以加库存检查，比如 if (currentValue < maxStock)
        $numberSpan.text(currentValue + 1); // 数字 + 1
    });

    // 点击 "-" 号
    $('.minus').click(function () {
        var $numberSpan = $(this).siblings('.number'); // 找到旁边的数字
        var currentValue = parseInt($numberSpan.text());

        if (isNaN(currentValue)) currentValue = 1;

        if (currentValue > 1) { // 只有大于 1 时才允许减少
            $numberSpan.text(currentValue - 1);
        }
    });
});


function addToCart(productId) {
   
    var quantityText = $(".number").text();
    var quantity = parseInt(quantityText);

   
    if (isNaN(quantity) || quantity < 1) {
        quantity = 1;
    }

    $.ajax({
        url: '/Shop/AddToCart',
        type: 'POST',
        data: {
            productId: productId,
            quantity: quantity // 把动态数量传给后台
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
                Swal.fire('Error', response.message, 'error');
            }
        },
        error: function () {
            Swal.fire('Error', 'Failed to communicate with server', 'error');
        }
    });
}
function addToWishlist(productId) {
    $.ajax({
        url: '/Shop/AddToWishList',
        type: 'POST',
        data: { id: productId },
        success: function (response) {
            if (response.success) {

                var $icon = $("#wishlist-icon-" + productId);

                $icon.removeClass("bi-heart").addClass("bi-heart-fill text-danger").css("color", "");
                // 成功
                Swal.fire({
                    icon: 'success',
                    title: 'Saved!',
                    text: response.message,
                    timer: 1500,
                    showConfirmButton: false
                });
            }
            else if (response.requireLogin) {
                // 需要登录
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
                
                var $icon = $("#wishlist-icon-" + productId);
                $icon.removeClass("bi-heart").addClass("bi-heart-fill text-danger").css("color", "");
                Swal.fire({ icon: 'info', title: 'Note', text: response.message });
            }
        },
        error: function () {
            Swal.fire('Error', 'Failed to add to wishlist.', 'error');
        }
    });
}