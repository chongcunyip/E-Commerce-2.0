function confirmDelete(id, isPermanently) {

  
    var titleText = isPermanently ? 'Permanently Delete?' : 'Move to Trash?';
    var bodyText = isPermanently
        ? "This action CANNOT be undone! Data will be lost forever."
        : "The item will be moved to Deleted status.";
    var confirmBtnText = isPermanently ? 'Yes, Delete Forever!' : 'Yes, Move to Trash';
    var btnColor = isPermanently ? '#d33' : '#f0ad4e'; // 永久删除用红色，软删除用橙色

    Swal.fire({
        title: titleText,
        text: bodyText,
        icon: 'warning',
        showCancelButton: true,
        confirmButtonColor: btnColor,
        cancelButtonColor: '#3085d6',
        confirmButtonText: confirmBtnText
    }).then((result) => {
        if (result.isConfirmed) {
            // 发送 AJAX 请求
            $.ajax({
                url: '/Admin/DeleteProduct', 
                type: 'POST',
                data: { id: id },
                success: function (res) {
                    if (res.success) {
                        Swal.fire(
                            'Done!',
                            res.message,    
                            'success'
                        ).then(() => {
                            
                            window.location.href = "/Admin/ProductList";;
                        });
                    } else {
                        Swal.fire('Error', res.message, 'error');
                    }
                },
                error: function () {
                    Swal.fire('Error', 'Server communication failed', 'error');
                }
            });
        }
    });
}