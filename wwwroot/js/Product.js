var dataTable;
$(document).ready(function(){
    loadDataTable();
})
function loadDataTable() {
    dataTable = $('#tblData').DataTable({
        "ajax": {
            "url": "/Admin/Product/GetAll"
        },
        "columns": [
            { "data": "title", "width": "10%" },
            { "data": "description", "width": "20%" },
            { "data": "author", "width": "15%" },
            { "data": "isbn", "width": "10%" },
            { "data": "price", "width": "15%"},
            {
                "data": "id",
                "render": function (data) {
                    return `
                    <div class="text-center">
                    <a href ="/Admin/Product/Upsert/${data}" class="btn btn-info">
                     <i class="fa-solid fa-pen-to-square"></i>
                    </a>
                    <a class="btn btn-danger" onclick=Delete('/Admin/Product/Delete/${data}')>
                      <i class="fa-solid fa-delete-left"></i>
                    </a>
                    </div>
                    `;
                }
            }
        ]
    })
}
function Delete(url) {
    swal({
        title: "want to delete?",
        text: "delete information",
        icon: "warning",
        buttons: true,
        dangerModel: true
    }).then((willDelete) => {
        if (willDelete) {
            $.ajax({
                url: url,
                type: "DELETE",
                success: function (data) {
                    if (data.success) {
                        toastr.success(data.message);
                        dataTable.ajax.reload();
                    }
                    else {
                        toastr.error(data.message);
                    }
                }
            })
        }
    })
}