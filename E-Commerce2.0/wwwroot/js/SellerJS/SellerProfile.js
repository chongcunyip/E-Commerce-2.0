document.addEventListener("DOMContentLoaded", function () {


    var statusInput = document.getElementById("profile-incomplete-flag");


    console.log("Input found:", statusInput);
    if (statusInput) console.log("Value is:", statusInput.value);


    if (statusInput && statusInput.value === "true") {

        // 延迟 1 秒弹窗
        setTimeout(function () {
            
            if (typeof Swal === 'undefined') {
                console.error("SweetAlert2 is not loaded!");
                alert("Profile Incomplete! (SweetAlert2 plugin missing)"); 
                return;
            }

            Swal.fire({
                title: 'Incomplete Profile',
                text: "You haven't set up your Shop Name or Phone Number yet. Please complete your profile to start selling.",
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