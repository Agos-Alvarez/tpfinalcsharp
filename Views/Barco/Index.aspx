<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/SiteApp.Master"
    Inherits="System.Web.Mvc.ViewPage<List<WebDemo.Models.BarcoModelViewList>>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Barcos
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<%
    var page = (int)(ViewData["Page"] ?? 1);
    var totalPages = (int)(ViewData["TotalPages"] ?? 1);
    var total = (int)(ViewData["Total"] ?? 0);
%>

    <div class="d-sm-flex align-items-center justify-content-between mb-4">
        <h1 class="h3 mb-0 text-gray-800"><i class="fas fa-ship text-primary mr-2"></i>Barcos</h1>
        <div>
            <a href="/Barco/Listado" class="btn btn-success shadow-sm mr-2">
                <i class="fas fa-list fa-sm mr-1"></i>Listado avanzado
            </a>
            <a href="/Barco/Create" class="btn btn-primary shadow-sm">
                <i class="fas fa-plus fa-sm mr-1"></i>Agregar
            </a>
        </div>
    </div>

<div class="card shadow mb-4">
    <div class="card-header py-3">
        <h6 class="m-0 font-weight-bold text-primary">Listado de Barcos</h6>
    </div>
    <div class="card-body">
        <div class="table-responsive">
            <table class="table table-hover table-bordered mb-0">
                <thead class="thead-light">
                    <tr>
                        <th>Matrícula</th>
                        <th>Nombre</th>
                        <th>Año</th>
                        <th>Capacidad</th>
                        <th>Tipo</th>
                        <th class="text-center">Activo</th>
                        <th class="text-center">Acciones</th>
                    </tr>
                </thead>
                <tbody>
                    <% if (Model != null && Model.Count > 0)
                       {
                           foreach (var item in Model)
                           { %>
                    <tr>
                        <td><%: item.Matricula %></td>
                        <td><%: item.Nombre %></td>
                        <td><%: item.AnioCrea %></td>
                        <td><%: item.Capacidad %></td>
                        <td><% if (item.Tipo == 1) { %>Costero
                            <% } else if (item.Tipo == 2) { %> Media distancia
                            <% } else if (item.Tipo == 3) { %>Aguas lejanas
                            <% } else if (item.Tipo == 4) { %>Altura prolongada
                            <% } else { %>-<% } %>
                        </td>
                        <td class="text-center">
                            <% if (item.Activo) { %>
                            <span class="badge badge-success">Activo</span>
                            <% } else { %>
                            <span class="badge badge-secondary">Inactivo</span>
                            <% } %>
                        </td>
                        <td class="text-center">
                            <a href="/Barco/Show/<%: item.Matricula %>" class="btn btn-info btn-sm" title="Editar"><i class="fas fa-edit"></i></a>
                            <form method="post" action="/Barco/Delete" style="display:inline" class="delete-form">
                                <input type="hidden" name="matricula" value="<%: item.Matricula %>" />
                                <button type="button" class="btn btn-danger btn-sm btn-delete-barco" title="Eliminar"><i class="fas fa-trash"></i></button>
                            </form>
                        </td>
                    </tr>
                    <%     }
                       }
                       else
                       { %>
                    <tr>
                        <td colspan="7" class="text-center text-muted py-4">
                            <i class="fas fa-inbox fa-2x d-block mb-2"></i>No hay barcos registrados
                        </td>
                    </tr>
                    <% } %>
                </tbody>
            </table>
        </div>

        <div class="d-flex flex-wrap align-items-center justify-content-between mt-3">
            <div class="text-muted small">
                <i class="fas fa-info-circle mr-1"></i>Total: <%= total %> barco(s) &mdash; P&aacute;gina <%= page %> de <%= totalPages %>
            </div>
            <% if (totalPages > 1) { %>
            <nav>
                <ul class="pagination pagination-sm mb-0">
                    <li class="page-item <%= page <= 1 ? "disabled" : "" %>">
                        <a class="page-link" href="/Barco/?page=1"><i class="fas fa-angle-double-left"></i></a>
                    </li>
                    <li class="page-item <%= page <= 1 ? "disabled" : "" %>">
                        <a class="page-link" href="/Barco/?page=<%= page - 1 %>"><i class="fas fa-angle-left"></i></a>
                    </li>
                    <%
                        int from = Math.Max(1, page - 2);
                        int to = Math.Min(totalPages, page + 2);
                        for (int p = from; p <= to; p++) {
                    %>
                    <li class="page-item <%= p == page ? "active" : "" %>">
                        <a class="page-link" href="/Barco/?page=<%= p %>"><%= p %></a>
                    </li>
                    <% } %>
                    <li class="page-item <%= page >= totalPages ? "disabled" : "" %>">
                        <a class="page-link" href="/Barco/?page=<%= page + 1 %>"><i class="fas fa-angle-right"></i></a>
                    </li>
                    <li class="page-item <%= page >= totalPages ? "disabled" : "" %>">
                        <a class="page-link" href="/Barco/?page=<%= totalPages %>"><i class="fas fa-angle-double-right"></i></a>
                    </li>
                </ul>
            </nav>
            <% } %>
        </div>
    </div>
</div>
<script src="/Content/js/sweetalert2.js"></script>
<script type="text/javascript">
    document.querySelectorAll('.btn-delete-barco').forEach(function (btn) {
        btn.addEventListener('click', function () {
            var form = this.closest('form.delete-form');
            Swal.fire({
                title: '¿Eliminar barco?',
                text: 'Esta accion no se puede deshacer.',
                type: 'warning',
                showCancelButton: true,
                confirmButtonColor: '#e74a3b',
                cancelButtonColor: '#858796',
                confirmButtonText: 'S&iacute;, eliminar',
                cancelButtonText: 'Cancelar'
            }).then(function (result) {
                if (result.value) form.submit();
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
</script>
</asp:Content>