    $(document).ready(function () {

        //页面加载完毕,立即执行加载数据
        loadData();
    });

    function loadData() {
        $.ajax({
            url: "/Admin/GetSellerData",//后端接口
            type: "GET",
            dataType: "json",
            success: function (response) {

                //拿到Json 数据
                var data = response.data;
                var html = '';

                $.each(data, function (index, item) {
                    html += "<tr>";

                    // 1. SellerID
                    html += '<td class="ps-4 fw-bold text-secondary">#' + item.id + '</td>';

                    // 2. Seller Name
                    html += '<td><div class="fw-bold">' + item.name + '</div></td>';

                    // 3. Email
                    html += '<td>' + item.email + '</td>';

                    // 4. Shop Name
                    html += '<td><span class="text-primary">' + item.shop + '</span></td>';
                    // 5. Created Account
                    var dateDisplay = item.createAccount ? item.createAccount : '-';
                    html += '<td class="text-muted small"><i class="bi bi-clock"></i> ' + dateDisplay + '</td>';

                    // 6. Phone Number
                    html += '<td>' + (item.phone ? item.phone : '-') + '</td>';

                    // 7. Status
                    var statusBadge = '';
                    if (item.status == "Active") {
                        statusBadge = '<span class="badge bg-success rounded-pill px-3">Active</span>';
                    }

                    else if (item.status == "Inactive")
                    {
                        statusBadge = '<span class="badge bg-warning text-dark rounded-pill px-3">Inactive</span>';
                    }

                    else if (item.status == "Banned")
                    {
                        statusBadge = '<span class="badge bg-danger rounded-pill px-3">Banned</span>';
                    }
                    else
                    {
                        statusBadge = '<span class="badge bg-secondary rounded-pill px-3">' + item.status + '</span>';
                    }

                    html += '<td>' + statusBadge + '</td>';

                
                    html += '<td class="text-center">';
                    html += '  <div class="btn-group btn-group-sm">';
                    html += '    <a href="/Admin/DisplaySellerProfile/' + item.id + '" class="btn btn-outline-secondary" title="Edit"><i class="bi bi-pencil-square"></i></a>';
                    html += '  </div>';
                    html += '</td>';

                    html += "</tr>";
                });
                    
                $('#sellerTable tbody').html(html   );
            },
            error: function (err) {
                alert('Data error');
                console.log(err);
            }
        });
    }