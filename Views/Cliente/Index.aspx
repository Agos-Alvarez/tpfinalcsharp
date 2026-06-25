<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/SiteApp.Master" Inherits="System.Web.Mvc.ViewPage<List<WebDemo.Models.ClienteModelViewList>>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
	Clientes
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<%
    var page = (int)(ViewData["Page"] ?? 1);
    var totalPages = (int)(ViewData["TotalPages"] ?? 1);
    var total = (int)(ViewData["Total"] ?? 0);
%>
<div class="d-sm-flex align-items-center justify-content-between mb-4">
    <h1 class="h3 mb-0 text-gray-800"><i class="fas fa-users text-primary mr-2"></i>Clientes</h1>
    <a href="/Cliente/Create" class="btn btn-primary shadow-sm">
        <i class="fas fa-plus fa-sm mr-1"></i>Agregar
    </a>
</div>

<div class="card shadow mb-4">
    <div class="card-header py-3">
        <h6 class="m-0 font-weight-bold text-primary">Listado de Clientes</h6>
    </div>
    <div class="card-body">
        <div class="table-responsive">
            <table class="table table-hover table-bordered mb-0">
                <thead class="thead-light">
                    <tr>
                        <th>Cuil</th>
                        <th>Razon Social</th>
                        <th>Email</th>
                        <th>Direccion</th>
                        <th>Localidad</th>
                        <th>Celular</th>
                        <th class="text-center">Tipo</th>
                        <th class="text-center">Acciones</th>
                    </tr>
                </thead>
                <tbody>
                    <% if (Model != null && Model.Count > 0)
                        {
                            foreach (var item in Model)
                            { %>
                    <tr>
                        <td><%: item.Cuil %></td>
                        <td><%: item.RazonSocial %></td>
                        <td><%: item.Email %></td>
                        <td><%: item.Direccion %></td>
                        <td><%: item.Localidad %></td>
                        <td><%: item.Celular %></td>
                        <td class="text-center">
                           <% if (item.Mayorista)
                               { %>
                                <span class="badge badge-success">Mayorista</span>
                            <%} else { %>
                                <span class = "badge badge-secondary">Minorista</span>
                            <% } %>
                         </td>
                            <td class="text-center">
                                <a href="/Cliente/Show?cuil=<%: item.Cuil %>" class="btn btn-info btn-sm" title="Editar"><i class="fas fa-edit"></i></a>
                                <form method="post" action="/Cliente/Delete" style="display:inline" class="delete-form">
                                    <input type="hidden" name="cuil" value="<%: item.Cuil %>" />
                                    <button type="button" class="btn btn-danger btn-sm btn-delete-cliente" title="Eliminar"><i class="fas fa-trash"></i></button>
                                </form>
                            </td>
                        </tr>
                        <%   }

                         } else { %>
                    <tr>
                        <td colspan="8" class="text-center text-muted py-4">
                            <i class="fas fa-inbox fa-2x d-block mb-2"></i>No hay clientes registrados
                        </td>
                    </tr>
                    <% } %>
                </tbody>
            </table>
        </div>

        <div class="d-flex flex-wrap align-items-center justify-content-between mt-3">
            <div class="text-muted small">
                <i class="fas fa-info-circle mr-1"></i>Total: <%= total %> cliente(s) &mdash; P&aacute;gina <%= page %> de <%= totalPages %>
            </div>
            <% if (totalPages > 1) { %>
            <nav>
                <ul class="pagination pagination-sm mb-0">
                    <li class="page-item <%= page <= 1 ? "disabled" : "" %>">
                        <a class="page-link" href="/Cliente/?page=1"><i class="fas fa-angle-double-left"></i></a>
                    </li>
                    <li class="page-item <%= page <= 1 ? "disabled" : "" %>">
                        <a class="page-link" href="/Cliente/?page=<%= page - 1 %>"><i class="fas fa-angle-left"></i></a>
                    </li>
                    <% 
                        int from = Math.Max(1, page - 2);
                        int to = Math.Min(totalPages, page + 2);
                        for (int p = from; p <= to; p++)
                        {
                    %>
                    <li class="page-item <%= p == page ? "active" : "" %>">
                        <a class="page-link" href="/Cliente/?page=<%= p %>"><%= p %></a>
                    </li>
                    <% } %>
                    <li class="page-item <%= page >= totalPages ? "disabled" : "" %>">
                        <a class="page-link" href="/Cliente/?page=<%= page + 1 %>"><i class="fas fa-angle-right"></i></a>
                    </li>
                    <li class="page-item <%= page >= totalPages ? "disabled" : "" %>">
                        <a class="page-link" href="/Cliente/?page=<%= totalPages %>"><i class="fas fa-angle-double-right"></i></a>
                    </li>
                </ul>
            </nav>
            <% } %>
        </div>
    </div>
</div>
<script src="../../Content/js/sweetalert2.js"></script>
<script type="text/javascript">
    document.querySelectorAll('.btn-delete-cliente').forEach(function (btn) {
        btn.addEventListener('click', function (e) {
            var form = this.closest('form.delete-form');
            Swal.fire({
                title: '¿Eliminar cliente?',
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
    });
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
