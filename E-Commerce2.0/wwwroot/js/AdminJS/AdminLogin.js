$(document).ready(function () {
    //页面加载完成后执行

    function loadUserProfile() {
        //发去Ajax请求
        $.ajax({
            url: "/Admin/GetAdminName", //链接Method
            type: "GET",                //拿数据所以使用"GET"
            dataType: "json",           //回传Json格式
            success: function (response) {
                //后端处理成功,回传了response包裹
                console.log("AdminMessage:", response);

                if (response.success)
                { //情况A：后端说"Success"
                  //找到ID为layoutAdminName 的标签 (通常再右上角)
                  //把它的文字改成后端传来的adminName
                    $("#layoutAdminName").text(response.adminName);
                }
                else
                { //情况B ：后端说"False"(通常是Session过期了)
                  //弹窗警告

                    alert("Your login has expired. Please log in again.");
                    window.location.href = "/Admin/AdminLogin";
                  //强制踢回登入页
                }
            },
            //这个是一个回调函数(CallBack Function),当Ajax请求失败会有三个参数
            error: function (xhr, status, error) {
                //"xhr"完整报告单
                //404：找不到页面 ，500服务器内部错误,401/403没权限,
                console.log("Errorcode (Status Code):", xhr.status);
                //Status 简短的字符串,描述错误的类型
                //如果网络断了，或者后端崩了

                console.log("ErrorMessage (Status Code):", error);

                //error
                //HTTP状态文本(捕获到的异常对象)

                console.log("Server returned details:", xhr.responseText);

                alert("A system error has occurred. Please contact the administrator! Error code:" + xhr.status);
            }
        });
    }
    //执行上面的函数
    loadUserProfile();

});

