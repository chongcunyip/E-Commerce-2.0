document.addEventListener("DOMContentLoaded", function () {

    // =========================================================
    // 🟢 1. 核心任务：关闭 Loading 动画 (否则会一直白屏)
    // =========================================================
    var loader = document.getElementById("startup-loader");
    if (loader) {
        setTimeout(function () {
            loader.style.display = "none";
        }, 800); // 0.8秒后自动消失
    }

    // =========================================================
    // 🟢 2. 弹窗逻辑 (Success / Warning)
    // =========================================================
    var successInput = document.getElementById("profile-update-success");
    var statusInput = document.getElementById("profile-incomplete-flag");

    // 优先：如果是刚更新完资料回来 -> 弹成功提示
    if (successInput && successInput.value === "true") {
        setTimeout(function () {
            Swal.fire({
                title: 'All Set!',
                text: "Your profile has been updated successfully. You are ready to go!",
                icon: 'success',
                confirmButtonText: 'Great!',
                confirmButtonColor: '#198754'
            });
        }, 900); // 稍微比 Loading 晚一点点弹
        return; // 这里的 return 保证了不会同时弹下面的 Warning
    }

    // 其次：如果资料不完整 -> 弹警告
    if (statusInput && statusInput.value === "true") {
        setTimeout(function () {
            if (typeof Swal === 'undefined') return;
            Swal.fire({
                title: 'Incomplete Profile',
                text: "You haven't set up your Shop Name or Phone Number yet.",
                icon: 'warning',
                showCancelButton: true,
                confirmButtonColor: '#3085d6',
                cancelButtonColor: '#d33',
                confirmButtonText: 'Go to Settings',
                cancelButtonText: 'Remind me later'
            }).then((result) => {
                if (result.isConfirmed) {
                    window.location.href = '/Seller/Profile';
                }
            });
        }, 1000);
    }
});


// 只有在 jQuery 加载后才运行，防止报错
if (typeof $ !== 'undefined') {
    $(document).ready(function () {
        // 稍微延迟执行，不要跟动画抢资源
        setTimeout(function () {
            var nameLabel = $("#layoutSellerName");
            // 只有当页面上真的有这个 ID，且它是空的时候，才去后台拉取
            if (nameLabel.length > 0 && nameLabel.text().trim() === "") {
                $.ajax({
                    url: "/Seller/GetSellerName",
                    type: "GET",
                    dataType: "json",
                    success: function (response) {
                        if (response.success) {
                            nameLabel.text(response.SellerName);
                        }
                    },
                    error: function () {
                        console.warn("Silent check: Failed to update name via AJAX.");
                    }
                });
            }
        }, 1500);
    });
}