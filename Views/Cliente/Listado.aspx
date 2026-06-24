<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/SiteApp.Master" Inherits="System.Web.Mvc.ViewPage<List<WebDemo.Models.ClienteModelViewList>>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
	Listado de Clientes
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<%
    var search = (ViewData["Search"] ?? "") as string;
    var sortField = (ViewData["SortField"] ?? "razonSocial") as string;
    var sortDir = (ViewData["SortDir"] ?? "asc") as string;
    var page = (int)(ViewData["Page"] ?? 1);
    var totalPages = (int)(ViewData["TotalPages"] ?? 1);
    var total = (int)(ViewData["Total"] ?? 0);

    Func<string, string> q = (string extra) => {
        return "search=" + Url.Encode(search) + "&sortField=" + sortField + "&sortDir=" + sortDir + extra;
    };
%>

<div class="card shadow mb-4">
    <div class="card-header py-3 d-flex flex-wrap align-items-center justify-content-between">
        <h6 class="m-0 font-weight-bold text-primary"><i class="fas fa-filter mr-1"></i>Filtros</h6>
        <div>
            <a href="/Cliente/ExportarListado?search=<%= Url.Encode(search) %>&sortField=<%= sortField %>&sortDir=<%= sortDir %>" class="btn btn-success btn-sm">
                <i class="fas fa-file-csv mr-1"></i>Exportar CSV
            </a>
        </div>
    </div>
    <div class="card-body">
        <form method="get" action="/Cliente/Listado" class="mb-3">
            <div class="form-row align-items-end">
                <div class="col-md-8 mb-2 mb-md-0">
                    <label class="sr-only" for="search">Buscar</label>
                    <div class="input-group">
                        <div class="input-group-prepend">
                            <span class="input-group-text"><i class="fas fa-search"></i></span>
                        </div>
                        <input type="text" name="search" id="search" class="form-control" placeholder="Buscar por Cuil, Raz&oacute;n Social, Email, Direcci&oacute;n, Localidad, Celular..." value="<%= search %>" />
                    </div>
                </div>
                <div class="col-md-2 mb-2 mb-md-0">
                    <button type="submit" class="btn btn-primary btn-block"><i class="fas fa-search mr-1"></i>Buscar</button>
                </div>
                <div class="col-md-2">
                    <a href="/Cliente/Listado" class="btn btn-secondary btn-block"><i class="fas fa-undo mr-1"></i>Limpiar</a>
                </div>
            </div>
            <input type="hidden" name="sortField" value="<%= sortField %>" />
            <input type="hidden" name="sortDir" value="<%= sortDir %>" />
            <input type="hidden" name="page" value="1" />
        </form>

        <div class="table-responsive">
            <table class="table table-hover table-bordered mb-0">
                <thead class="thead-light">
                    <tr>
                        <%
                            string[][] cols = new string[][] {
                                new[] { "cuil", "Cuil" },
                                new[] { "razonSocial", "Raz&oacute;n Social" },
                                new[] { "email", "Email" },
                                new[] { "direccion", "Direcci&oacute;n" },
                                new[] { "localidad", "Localidad" },
                                new[] { "celular", "Celular" }
                            };
                            foreach (var col in cols)
                            {
                                var f = col[0];
                                var label = col[1];
                                var nextDir = (sortField == f && sortDir == "asc") ? "desc" : "asc";
                                var icon = "";
                                if (sortField == f)
                                    icon = sortDir == "asc" ? " <i class=\"fas fa-sort-up\"></i>" : " <i class=\"fas fa-sort-down\"></i>";
                        %>
                        <th>
                            <a href="/Cliente/Listado?search=<%= Url.Encode(search) %>&sortField=<%= f %>&sortDir=<%= nextDir %>&page=1" class="text-dark text-decoration-none">
                                <%= label %><%= icon %>
                            </a>
                        </th>
                        <% } %>
                        <th class="text-center">Tipo</th>
                        <th class="text-center" style="width:100px;">Acciones</th>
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
                            <% if (item.Mayorista) { %><span class="badge badge-primary">Mayorista</span><% } else { %><span class="badge badge-secondary">Minorista</span><% } %>
                        </td>
                        <td class="text-center">
                            <a href="/Cliente/Show?cuil=<%: item.Cuil %>" class="btn btn-info btn-sm" title="Editar"><i class="fas fa-edit"></i></a>
                        </td>
                    </tr>
                    <%     }
                       }
                       else
                       { %>
                    <tr>
                        <td colspan="7" class="text-center text-muted py-4">
                            <i class="fas fa-inbox fa-2x d-block mb-2"></i>
                            <% if (!string.IsNullOrEmpty(search)) { %>
                                No se encontraron clientes para "<%= search %>"
                            <% } else { %>
                                No hay clientes registrados
                            <% } %>
                        </td>
                    </tr>
                    <% } %>
                </tbody>
            </table>
        </div>

        <div class="d-flex flex-wrap align-items-center justify-content-between mt-3">
            <div class="text-muted small">
                <i class="fas fa-info-circle mr-1"></i>Total: <%= total %> cliente(s) — P&aacute;gina <%= page %> de <%= totalPages %>
            </div>
            <% if (totalPages > 1) { %>
            <nav>
                <ul class="pagination pagination-sm mb-0">
                    <li class="page-item <%= page <= 1 ? "disabled" : "" %>">
                        <a class="page-link" href="/Cliente/Listado?<%= q("&page=1") %>"><i class="fas fa-angle-double-left"></i></a>
                    </li>
                    <li class="page-item <%= page <= 1 ? "disabled" : "" %>">
                        <a class="page-link" href="/Cliente/Listado?<%= q("&page=" + (page - 1)) %>"><i class="fas fa-angle-left"></i></a>
                    </li>
                    <% 
                        int from = Math.Max(1, page - 2);
                        int to = Math.Min(totalPages, page + 2);
                        for (int p = from; p <= to; p++)
                        {
                    %>
                    <li class="page-item <%= p == page ? "active" : "" %>">
                        <a class="page-link" href="/Cliente/Listado?<%= q("&page=" + p) %>"><%= p %></a>
                    </li>
                    <% } %>
                    <li class="page-item <%= page >= totalPages ? "disabled" : "" %>">
                        <a class="page-link" href="/Cliente/Listado?<%= q("&page=" + (page + 1)) %>"><i class="fas fa-angle-right"></i></a>
                    </li>
                    <li class="page-item <%= page >= totalPages ? "disabled" : "" %>">
                        <a class="page-link" href="/Cliente/Listado?<%= q("&page=" + totalPages) %>"><i class="fas fa-angle-double-right"></i></a>
                    </li>
                </ul>
            </nav>
            <% } %>
        </div>
    </div>
</div>
</asp:Content>
