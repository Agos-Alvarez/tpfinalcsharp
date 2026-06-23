<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/SiteApp.Master" Inherits="System.Web.Mvc.ViewPage<List<WebDemo.Models.ActaInspModelViewList>>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Listado de Actas de Infracciones
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<%
    var search     = (ViewData["Search"]     ?? "") as string;
    var sortField  = (ViewData["SortField"]  ?? "fecha") as string;
    var sortDir    = (ViewData["SortDir"]    ?? "desc") as string;
    var page       = (int)(ViewData["Page"]       ?? 1);
    var totalPages = (int)(ViewData["TotalPages"] ?? 1);
    var total      = (int)(ViewData["Total"]      ?? 0);

    Func<string, string> q = (string extra) => {
        return "search=" + Url.Encode(search) + "&sortField=" + sortField + "&sortDir=" + sortDir + extra;
    };
%>

<div class="card shadow mb-4">
    <div class="card-header py-3 d-flex flex-wrap align-items-center justify-content-between">
        <h6 class="m-0 font-weight-bold text-primary"><i class="fas fa-filter mr-1"></i>Filtros</h6>
        <div>
            <a href="/ActaInsp/ExportarListado?search=<%= Url.Encode(search) %>&sortField=<%= sortField %>&sortDir=<%= sortDir %>" class="btn btn-success btn-sm">
                <i class="fas fa-file-csv mr-1"></i>Exportar CSV
            </a>
        </div>
    </div>
    <div class="card-body">
        <form method="get" action="/ActaInsp/Listado" class="mb-3">
            <div class="form-row align-items-end">
                <div class="col-md-8 mb-2 mb-md-0">
                    <label class="sr-only" for="search">Buscar</label>
                    <div class="input-group">
                        <div class="input-group-prepend">
                            <span class="input-group-text"><i class="fas fa-search"></i></span>
                        </div>
                        <input type="text" name="search" id="search" class="form-control"
                               placeholder="Buscar por barco, inspector, observaciones o fecha..."
                               value="<%= search %>" />
                    </div>
                </div>
                <div class="col-md-2 mb-2 mb-md-0">
                    <button type="submit" class="btn btn-primary btn-block"><i class="fas fa-search mr-1"></i>Buscar</button>
                </div>
                <div class="col-md-2">
                    <a href="/ActaInsp/Listado" class="btn btn-secondary btn-block"><i class="fas fa-undo mr-1"></i>Limpiar</a>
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
                                new[] { "fecha",     "Fecha" },
                                new[] { "inspector", "Inspector" },
                                new[] { "importe",   "Importe" },
                            };
                            foreach (var col in cols)
                            {
                                var f       = col[0];
                                var label   = col[1];
                                var nextDir = (sortField == f && sortDir == "asc") ? "desc" : "asc";
                                var icon    = "";
                                if (sortField == f)
                                    icon = sortDir == "asc" ? " <i class=\"fas fa-sort-up\"></i>" : " <i class=\"fas fa-sort-down\"></i>";
                        %>
                        <th>
                            <a href="/ActaInsp/Listado?search=<%= Url.Encode(search) %>&sortField=<%= f %>&sortDir=<%= nextDir %>&page=1"
                               class="text-dark text-decoration-none">
                                <%= label %><%= icon %>
                            </a>
                        </th>
                        <% } %>
                        <th>Campana</th>
                        <th>Observaciones</th>
                        <th class="text-center">Estado</th>
                        <th class="text-center" style="width:80px;">Acciones</th>
                    </tr>
                </thead>
                <tbody>
                    <% if (Model != null && Model.Count > 0)
                       {
                           foreach (var item in Model)
                           { %>
                    <tr class="<%= item.Anulada ? "table-secondary" : "" %>">
                        <td><%: item.Fecha %></td>
                        <td><%: item.Inspector %></td>
                        <td class="text-right">$ <%: item.Importe.ToString("N2") %></td>
                        <td><%: item.Campania %></td>
                        <td><%: item.Observaciones %></td>
                        <td class="text-center">
                            <% if (item.Anulada) { %>
                                <span class="badge badge-secondary">Anulada</span>
                            <% } else { %>
                                <span class="badge badge-danger">Vigente</span>
                            <% } %>
                        </td>
                        <td class="text-center">
                            <a href="/ActaInsp/Show?codigo=<%: item.Codigo %>"
                               class="btn btn-info btn-sm" title="Editar">
                                <i class="fas fa-edit"></i>
                            </a>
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
                                No se encontraron actas para "<%= search %>"
                            <% } else { %>
                                No hay actas registradas
                            <% } %>
                        </td>
                    </tr>
                    <% } %>
                </tbody>
            </table>
        </div>

        <div class="d-flex flex-wrap align-items-center justify-content-between mt-3">
            <div class="text-muted small">
                <i class="fas fa-info-circle mr-1"></i>Total: <%= total %> acta(s) - Pagina <%= page %> de <%= totalPages %>
            </div>
            <% if (totalPages > 1) { %>
            <nav>
                <ul class="pagination pagination-sm mb-0">
                    <li class="page-item <%= page <= 1 ? "disabled" : "" %>">
                        <a class="page-link" href="/ActaInsp/Listado?<%= q("&page=1") %>"><i class="fas fa-angle-double-left"></i></a>
                    </li>
                    <li class="page-item <%= page <= 1 ? "disabled" : "" %>">
                        <a class="page-link" href="/ActaInsp/Listado?<%= q("&page=" + (page - 1)) %>"><i class="fas fa-angle-left"></i></a>
                    </li>
                    <%
                        int from = Math.Max(1, page - 2);
                        int to   = Math.Min(totalPages, page + 2);
                        for (int p = from; p <= to; p++) { %>
                    <li class="page-item <%= p == page ? "active" : "" %>">
                        <a class="page-link" href="/ActaInsp/Listado?<%= q("&page=" + p) %>"><%= p %></a>
                    </li>
                    <% } %>
                    <li class="page-item <%= page >= totalPages ? "disabled" : "" %>">
                        <a class="page-link" href="/ActaInsp/Listado?<%= q("&page=" + (page + 1)) %>"><i class="fas fa-angle-right"></i></a>
                    </li>
                    <li class="page-item <%= page >= totalPages ? "disabled" : "" %>">
                        <a class="page-link" href="/ActaInsp/Listado?<%= q("&page=" + totalPages) %>"><i class="fas fa-angle-double-right"></i></a>
                    </li>
                </ul>
            </nav>
            <% } %>
        </div>
    </div>
</div>
</asp:Content>
