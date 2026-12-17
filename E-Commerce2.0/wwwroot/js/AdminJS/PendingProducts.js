function approveProduct(id) {
    Swal.fire({
        title: 'Approve this product?',
        text: "It will become live on the shop immediately.",
        icon: 'question',
        showCancelButton: true,
        confirmButtonColor: '#28a745',
        cancelButtonColor: '#6c757d',
        confirmButtonText: 'Yes, Approve it!'
    }).then((result) => {
        if (result.isConfirmed) {
            $.ajax({
                url: '/Admin/ApproveProduct',
                type: 'POST',
                data: { id: id },
                success: function (res) {
                    if (res.success) {
                        Swal.fire('Approved!', res.message, 'success').then(() => location.reload());
                    } else {
                        Swal.fire('Error', res.message, 'error');
                    }
                }
            });
        }
    });
}

// === 拒绝商品 ===
function rejectProduct(id) {
    Swal.fire({
        title: 'Reject this product?',
        text: "The seller will see the status as Rejected.",
        icon: 'warning',
        showCancelButton: true,
        confirmButtonColor: '#dc3545', // 红色
        cancelButtonColor: '#6c757d',
        confirmButtonText: 'Yes, Reject it'
    }).then((result) => {
        if (result.isConfirmed) {
            $.ajax({
                url: '/Admin/RejectProduct',
                type: 'POST',
                data: { id: id },
                success: function (res) {
                    if (res.success) {
                        Swal.fire('Rejected', res.message, 'info').then(() => location.reload());
                    } else {
                        Swal.fire('Error', res.message, 'error');
                    }
                }
            });
        }
    });
}