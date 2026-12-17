function previewImages(input) {
    var container = document.getElementById('previewContainer');
    var placeholder = document.getElementById('placeholderText');

    // 1. 清空预览区域
    container.innerHTML = '';

    if (input.files && input.files.length > 0) {
        // 2. 循环处理每一个被选中的文件
        Array.from(input.files).forEach(file => {
            var reader = new FileReader();

            reader.onload = function (e) {
                // 创建图片容器 div (为了好看，给个包装)
                var imgWrapper = document.createElement('div');
                imgWrapper.className = 'position-relative m-2 border rounded shadow-sm animate__animated animate__fadeIn';
                imgWrapper.style.width = '120px';
                imgWrapper.style.height = '120px';
                imgWrapper.style.overflow = 'hidden';
                imgWrapper.style.backgroundColor = '#fff';

                // 创建图片元素
                var img = document.createElement('img');
                img.src = e.target.result;
                img.style.width = '100%';
                img.style.height = '100%';
                img.style.objectFit = 'cover'; // 保持比例填充

                // 把图片放进容器，再放进预览区
                imgWrapper.appendChild(img);
                container.appendChild(imgWrapper);
            }
            reader.readAsDataURL(file);
        });
    } else {
        // 3. 如果没选文件，把占位符放回去
        container.innerHTML = `lass="placeholder-text text-center mt-5">
                <i class="bi bi-cloud-
            <div id="placeholderText" cupload" style="font-size: 3rem; color: #adb5bd;"></i>
                <p class="mt-2 text-muted">No images selected</p>
            </div>
        `;
    }
}


document.addEventListener("DOMContentLoaded", function () {
    const form = document.querySelector("form");

    if (form) {
        form.addEventListener("submit", function (e) {

            // 获取输入框的值
            const priceInput = document.querySelector("input[name='Price']");
            const stockInput = document.querySelector("input[name='StockQuantity']");

            const price = parseFloat(priceInput.value);
            const stock = parseInt(stockInput.value);

            //验证价格不能为负
            if (price < 0) {
                e.preventDefault(); // 阻止表单提交
                Swal.fire({
                    icon: 'error',
                    title: 'Invalid Price',
                    text: 'Price cannot be negative!',
                    confirmButtonColor: '#d33'
                });
                return;
            }

            //验证库存不能为负
            if (stock < 0) {
                e.preventDefault(); // 阻止表单提交
                Swal.fire({
                    icon: 'error',
                    title: 'Invalid Stock',
                    text: 'Stock Quantity cannot be negative!',
                    confirmButtonColor: '#d33'
                });
                return;
            }
        });
    }
});
