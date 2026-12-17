//确保dom
document.addEventListener("DOMContentLoaded", function (){
    var loader = document.getElementById("startup-loader");

    //安全检查:如果页面上根本没有loader元素,就不跑一下的代码,防止报错
    if (!loader)
    {
        return;
    }

    //检查sessionStorage以前有没有看过这个动画?
    if (sessionStorage.getItem("hasSeenStartup"))
    {
        //已经看过了(比如刷新页面、点击菜单跳转)
        //动作,立即隐藏,不要有任何延迟 也不要播放动画
        loader.style.display = "none";
        loader.remove();//直接从DOM删除
    }

    else
    {
        //第一次来(刚登入)

        //已经看过了不要再显示
        sessionStorage.setItem("hasSeenStartup", "true")

        //延迟 -> 上拉 -> 销毁
        setTimeout(function () {

            //开始上拉动画 (CSS class 生效)
            loader.classList.add("slide-up");

            //动画结束后(0.8秒)，销毁整个元素
            setTimeout(function () {
                loader.remove();
            }, 800);

        }, 300); //稍微延迟300ms
    }
    
});