<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/SiteApp.Master" Inherits="System.Web.Mvc.ViewPage<List<WebDemo.Models.LocalidadModel>>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Listado de Localidades
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<%
    var search     = (ViewData["Search"]     ?? "") as string;
    var sortField  = (ViewData["SortField"]  ?? "nombre") as string;
    var sortDir    = (ViewData["SortDir"]    ?? "asc") as string;
    var page       = (int)(ViewData["Page"]       ?? 1);
    var totalPages = (int)(ViewData["TotalPages"] ?? 1);
    var total      = (int)(ViewData["Total"]      ?? 0);

    Func<string, string> q = (string extra) =>
        "search=" + Url.Encode(search) + "&sortField=" + sortField + "&sortDir=" + sortDir + extra;
%>

<div class="d-sm-flex align-items-center justify-content-between mb-4">
    <h1 class="h3 mb-0 text-gray-800">
        <i class="fas fa-map-marker-alt text-primary mr-2"></i>Localidades
    </h1>
    <a href="/Localidad/Create" class="btn btn-primary shadow-sm">
        <i class="fas fa-plus fa-sm mr-1"></i>Agregar
    </a>
</div>

<div class="card shadow mb-4">
    <div class="card-header py-3 d-flex flex-wrap align-items-center justify-content-between">
        <h6 class="m-0 font-weight-bold text-primary">
            <i class="fas fa-filter mr-1"></i>Filtros
        </h6>
        <a href="/Localidad/ExportarListado?search=<%= Url.Encode(search) %>&sortField=<%= sortField %>&sortDir=<%= sortDir %>"
           class="btn btn-success btn-sm">
            <i class="fas fa-file-csv mr-1"></i>Exportar CSV
        </a>
    </div>
    <div class="card-body">

        <form method="get" action="/Localidad/Listado" class="mb-3">
            <div class="form-row align-items-end">
                <div class="col-md-8 mb-2 mb-md-0">
                    <div class="input-group">
                        <div class="input-group-prepend">
                            <span class="input-group-text"><i class="fas fa-search"></i></span>
                        </div>
                        <input type="text" name="search" class="form-control"
                               placeholder="Buscar por codigo o nombre..."
                               value="<%= search %>" />
                    </div>
                </div>
                <div class="col-md-2 mb-2 mb-md-0">
                    <button type="submit" class="btn btn-primary btn-block">
                        <i class="fas fa-search mr-1"></i>Buscar
                    </button>
                </div>
                <div class="col-md-2">
                    <a href="/Localidad/Listado" class="btn btn-secondary btn-block">
                        <i class="fas fa-undo mr-1"></i>Limpiar
                    </a>
                </div>
            </div>
            <input type="hidden" name="sortField" value="<%= sortField %>" />
            <input type="hidden" name="sortDir"   value="<%= sortDir %>" />
            <input type="hidden" name="page"       value="1" />
        </form>

        <div class="table-responsive">
            <table class="table table-hover table-bordered mb-0">
                <thead class="thead-light">
                    <tr>
                        <%
                            string[][] cols = new string[][] {
                                new[] { "codigo", "C&oacute;digo Postal" },
                                new[] { "nombre", "Nombre" }
                            };
                            foreach (var col in cols)
                            {
                                var f       = col[0];
                                var lbl     = col[1];
                                var nextDir = (sortField == f && sortDir == "asc") ? "desc" : "asc";
                                var icon    = "";
                                if (sortField == f)
                                    icon = sortDir == "asc"
                                        ? " <i class=\"fas fa-sort-up\"></i>"
                                        : " <i class=\"fas fa-sort-down\"></i>";
                        %>
                        <th>
                            <a href="/Localidad/Listado?search=<%= Url.Encode(search) %>&sortField=<%= f %>&sortDir=<%= nextDir %>&page=1"
                               class="text-dark text-decoration-none">
                                <%= lbl %><%= icon %>
                            </a>
                        </th>
                        <% } %>
                        <th class="text-center" style="width:90px;">Acciones</th>
                    </tr>
                </thead>
                <tbody>
                    <% if (Model != null && Model.Count > 0)
                       {
                           foreach (var item in Model)
                           { %>
                    <tr>
                        <td><%: item.CodigoPostal %></td>
                        <td><%: item.Nombre %></td>
                        <td class="text-center">
                            <a href="/Localidad/Show?codigo=<%: item.CodigoPostal %>"
                               class="btn btn-info btn-sm" title="Editar">
                                <i class="fas fa-edit"></i>
                            </a>
                            <form method="post" action="/Localidad/Delete" style="display:inline"
                                  class="delete-form">
                                <input type="hidden" name="codigo" value="<%: item.CodigoPostal %>" />
                                <button type="button" class="btn btn-danger btn-sm btn-delete" title="Eliminar">
                                    <i class="fas fa-trash"></i>
                                </button>
                            </form>
                        </td>
                    </tr>
                    <%     }
                       }
                       else
                       { %>
                    <tr>
                        <td colspan="3" class="text-center text-muted py-4">
                            <i class="fas fa-inbox fa-2x d-block mb-2"></i>
                            <% if (!string.IsNullOrEmpty(search)) { %>
                                No se encontraron localidades para "<%= search %>"
                            <% } else { %>
                                No hay localidades registradas
                            <% } %>
                        </td>
                    </tr>
                    <% } %>
                </tbody>
            </table>
        </div>

        <div class="d-flex flex-wrap align-items-center justify-content-between mt-3">
            <div class="text-muted small">
                <i class="fas fa-info-circle mr-1"></i>
                Total: <%= total %> localidad(es) &mdash; P&aacute;gina <%= page %> de <%= totalPages %>
            </div>
            <% if (totalPages > 1) { %>
            <nav>
                <ul class="pagination pagination-sm mb-0">
                    <li class="page-item <%= page <= 1 ? "disabled" : "" %>">
                        <a class="page-link" href="/Localidad/Listado?<%= q("&page=1") %>">
                            <i class="fas fa-angle-double-left"></i>
                        </a>
                    </li>
                    <li class="page-item <%= page <= 1 ? "disabled" : "" %>">
                        <a class="page-link" href="/Localidad/Listado?<%= q("&page=" + (page - 1)) %>">
                            <i class="fas fa-angle-left"></i>
                        </a>
                    </li>
                    <%
                        int from = Math.Max(1, page - 2);
                        int to   = Math.Min(totalPages, page + 2);
                        for (int p = from; p <= to; p++) { %>
                    <li class="page-item <%= p == page ? "active" : "" %>">
                        <a class="page-link" href="/Localidad/Listado?<%= q("&page=" + p) %>">
                            <%= p %>
                        </a>
                    </li>
                    <% } %>
                    <li class="page-item <%= page >= totalPages ? "disabled" : "" %>">
                        <a class="page-link" href="/Localidad/Listado?<%= q("&page=" + (page + 1)) %>">
                            <i class="fas fa-angle-right"></i>
                        </a>
                    </li>
                    <li class="page-item <%= page >= totalPages ? "disabled" : "" %>">
                        <a class="page-link" href="/Localidad/Listado?<%= q("&page=" + totalPages) %>">
                            <i class="fas fa-angle-double-right"></i>
                        </a>
                    </li>
                </ul>
            </nav>
            <% } %>
        </div>

    </div>
</div>

<script src="../../Content/js/sweetalert2.js"></script>
<script type="text/javascript">
    $(document).on('click', '.btn-delete', function () {
        var form = $(this).closest('form.delete-form');
        Swal.fire({
            title: '¿Eliminar localidad?',
            text: 'Esta acción no se puede deshacer.',
            type: 'warning',
            showCancelButton: true,
            confirmButtonColor: '#e74a3b',
            cancelButtonColor: '#858796',
            confirmButtonText: 'Sí, eliminar',
            cancelButtonText: 'Cancelar'
        }).then(function (result) {
            if (result.value) form.submit();
        });
    });
    <% if (TempData["Success"] != null) { %>
    window.setTimeout(function () {
        Swal.fire({
            type: 'success',
            title: 'Operación exitosa',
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
