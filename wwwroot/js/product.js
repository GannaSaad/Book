// wwwroot/js/product.js
var dataTable;

$(document).ready(function () {
    loadDataTable();
});

function loadDataTable() {
    dataTable = $('#tblData').DataTable({
        ajax: { url: '/admin/product/getall' },
        columns: [
            { data: 'title', width: '25%' },
            { data: 'isbn', width: '15%' },
            { data: 'listPrice', width: '10%' },
            { data: 'author', width: '15%' },
            { data: 'category.name', width: '10%' },
            {
                data: 'id',
                render: function (data) {
                    return `
                    <div class="w-75 btn-group" role="group">
                        <a href="/admin/product/upsert?id=${data}" class="btn btn-primary mx-2">
                            <i class="bi bi-pencil-square"></i> Edit
                        </a>
                        <button type="button"
                                class="btn btn-danger mx-2"
                                onclick="Delete('/admin/product/delete?id=${data}')">
                            <i class="bi bi-trash-fill"></i> Delete
                        </button>
                    </div>`;
                },
                width: '25%'
            }
        ]
    });
}

function Delete(url) {
    if (window.Swal) {
        Swal.fire({
            title: 'Are you sure?',
            text: "You won't be able to revert this!",
            icon: 'warning',
            showCancelButton: true,
            confirmButtonText: 'Yes, delete it!'
        }).then((result) => {
            if (result.isConfirmed) sendDelete(url);
        });
    } else {
        if (confirm('Delete this item?')) sendDelete(url);
    }
}

function sendDelete(url) {
    $.ajax({
        url: url,                // e.g. /admin/product/delete?id=5
        type: 'DELETE',
        success: function (data) {
            if (data && data.success) {
                if (window.toastr) toastr.success(data.message || 'Deleted');
                dataTable.ajax.reload();
            } else {
                if (window.toastr) toastr.error((data && data.message) || 'Delete failed');
                else alert((data && data.message) || 'Delete failed');
            }
        },
        error: function (xhr) {
            if (window.toastr) toastr.error('Server error: ' + (xhr.status || ''));
            else alert('Server error: ' + (xhr.status || ''));
        }
    });
}
