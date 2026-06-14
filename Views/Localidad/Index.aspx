<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/SiteApp.Master" Inherits="System.Web.Mvc.ViewPage<List<Nautilus.db.Localidad>>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
	Listado de localidades
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

<div class="d-sm-flex align-items-center justify-content-between mb-4">
    <h1 class="h3 mb-0 text-gray-800"><i class="fas fa-map-marker-alt text-primary mr-2"></i>Localidades</h1>
    <a href="/Localidad/Create" class="btn btn-primary btn-sm shadow-sm">
        <i class="fas fa-plus fa-sm mr-1"></i>Agregar
    </a>
</div>
<div class="card shadow mb-4">
    <div class="card-body">
        <table id="list-localidades" class="table table-hover table-bordered mb-0">
            <thead class="thead-light">
                <tr>
                    <th>Codigo Postal</th>
                    <th>Nombre</th>
                    <th class="text-center">Acciones</th>
                </tr>
            </thead>
            <tbody></tbody>
        </table>
    </div>
</div>
<script type="text/javascript" >
    window.setTimeout(function () {
        var table = $('#list-localidades').DataTable({
            "language": { "url": "/Content/js/Spanish.json" },
            "ajax": '/Localidad/Listar',
            "columns": [{ "data": "CodigoPostal" }, { "data": "Nombre" }, { "data": null }],
            "columnDefs": [{ "targets": 2, "className": "text-center", "render": function (data, type, row, meta) {
                return "<a href='/Localidad/Show?codigo=" + row.CodigoPostal + "' class='btn btn-info btn-sm' title='Editar'><i class='fas fa-edit'></i></a>&nbsp;<form method='post' action='/Localidad/Delete' style='display:inline' class='delete-form'><input type='hidden' name='codigo' value='" + row.CodigoPostal + "'/><button type='button' class='btn btn-danger btn-sm btn-delete-localidad' title='Eliminar'><i class='fas fa-trash'></i></button></form>";
            }}],
            "drawCallback": function () {
                $('#list-localidades .btn-delete-localidad').off('click').on('click', function () {
                    var form = $(this).closest('form.delete-form');
                    Swal.fire({
                        title: '¿Eliminar localidad?',
                        text: 'Esta accion no se puede deshacer.',
                        type: 'warning',
                        showCancelButton: true,
                        confirmButtonColor: '#e74a3b',
                        cancelButtonColor: '#858796',
                        confirmButtonText: 'S&iacute;, eliminar',
                        cancelButtonText: 'Cancelar'
                    }).then(function (result) {
                        if (result.value)
                            form.submit();
                    });
                });
            }
        });
    }, 150);
</script>
<script src="../../Content/js/sweetalert2.js"></script>
<script type="text/javascript">
    <% if (TempData["Success"] != null) { %>
    window.setTimeout(function () {
        Swal.fire({
            type: 'success',
            title: 'Operaci&oacute;n exitosa',
            text: '<%: TempData["Success"] %>',
            confirmButtonColor: '#4e73df',
            confirmButtonText: 'Aceptar',
            timer: 3000,
            timerProgressBar: true
        });
    }, 100);
    <% } %>
    <% if (TempData["Error"] != null) { %>
    window.setTimeout(function () {
        Swal.fire({
            type: 'error',
            title: 'Error',
            text: '<%: TempData["Error"] %>',
            confirmButtonColor: '#e74a3b',
            confirmButtonText: 'Aceptar'
        });
    }, 100);
    <% } %>
</script>
</asp:Content>

