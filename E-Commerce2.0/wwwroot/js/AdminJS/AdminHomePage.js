//确保dom
document.addEventListener("DOMContentLoaded", function () {

    //稍微延迟300ms这里的目的是防止页面还没渲染好白板就拉上去了
    
    setTimeout(function () {
        var loader = document.getElementById("startup-loader");

        if (loader) {

            //开始上拉动画
            loader.classList.add("slide-up");


            //动画结束后(0.8秒)，销毁整个元素，防止挡住鼠标点击
            setTimeout(function () {
                loader.style.display = 'none';
            }, 800);
        }
    }, 300);
});

