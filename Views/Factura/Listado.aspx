<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/SiteApp.Master" Inherits="System.Web.Mvc.ViewPage<dynamic>" %>
<%@ Import Namespace="Nautilus.db" %>
<%@ Import Namespace="System.Linq" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Listado de Facturas
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<%
    var facturas   = ViewData["Facturas"]   as List<Factura>;
    var search     = ViewData["Search"]     as string;
    var sortField  = ViewData["SortField"]  as string;
    var sortDir    = ViewData["SortDir"]    as string;
    var page       = (int)(ViewData["Page"]       ?? 1);
    var totalPages = (int)(ViewData["TotalPages"] ?? 1);
    var total      = (int)(ViewData["Total"]      ?? 0);

    Func<string, string, string> sortUrl = (field, label) => {
        var dir = (sortField == field && sortDir != "desc") ? "desc" : "asc";
        return "/Factura/Listado?search=" + (search ?? "") + "&sortField=" + field + "&sortDir=" + dir + "&page=1";
    };
    Func<string, string> sortIcon = field => {
        if (sortField != field) return "<i class='fas fa-sort text-muted'></i>";
        return sortDir == "desc" ? "<i class='fas fa-sort-down'></i>" : "<i class='fas fa-sort-up'></i>";
    };
%>
<div class="d-sm-flex align-items-center justify-content-between mb-4">
    <h1 class="h3 mb-0 text-gray-800"><i class="fas fa-file-invoice text-primary mr-2"></i>Listado de Facturas</h1>
    <div>
        <a href="/Factura/ExportarListado?search=<%= search %>" class="btn btn-success shadow-sm mr-2">
            <i class="fas fa-file-csv fa-sm mr-1"></i>Exportar CSV
        </a>
        <a href="/Factura/" class="btn btn-secondary shadow-sm"><i class="fas fa-arrow-left mr-1"></i>Volver</a>
    </div>
</div>

<div class="card shadow mb-4">
    <div class="card-header py-3">
        <form method="get" action="/Factura/Listado" class="form-inline">
            <input type="text" name="search" value="<%= search %>" class="form-control form-control-sm mr-2" placeholder="Buscar por numero, cliente..." style="min-width:250px" />
            <input type="hidden" name="sortField" value="<%= sortField %>" />
            <input type="hidden" name="sortDir"   value="<%= sortDir %>" />
            <button type="submit" class="btn btn-primary btn-sm mr-2"><i class="fas fa-search mr-1"></i>Buscar</button>
            <% if (!string.IsNullOrEmpty(search)) { %>
            <a href="/Factura/Listado" class="btn btn-secondary btn-sm"><i class="fas fa-undo mr-1"></i>Limpiar</a>
            <% } %>
        </form>
    </div>
    <div class="card-body">
        <div class="table-responsive">
            <table class="table table-hover table-bordered mb-0">
                <thead class="thead-light">
                    <tr>
                        <th><a href="<%= sortUrl("nro", "Nro") %>" class="text-dark">Factura <%=sortIcon("nro")%></a></th>
                        <th><a href="<%= sortUrl("fecha", "Fecha") %>" class="text-dark">Fecha <%=sortIcon("fecha")%></a></th>
                        <th>Cliente</th>
                        <th>Medio de Pago</th>
                        <th class="text-right"><a href="<%= sortUrl("letra", "Letra") %>" class="text-dark">Letra <%=sortIcon("letra")%></a></th>
                        <th class="text-right">Total</th>
                        <th class="text-center">Acciones</th>
                    </tr>
                </thead>
                <tbody>
                    <% if (facturas != null && facturas.Count > 0) {
                           foreach (var f in facturas) {
                               var detalles = DetalleFactura.FindAllStatic("nro_fact=" + f.Nro + " and serie_fact=" + f.Serie + " and letra_fact='" + f.Letra + "'");
                               float tot = 0;
                               if (detalles != null) tot = detalles.Sum(d => d.PrecioUnit * d.Cantidad);
                    %>
                    <tr>
                        <td><%= f.Letra %><%= f.Serie.ToString("D4") %>-<%= f.Nro.ToString("D8") %></td>
                        <td><%= f.Fecha.ToString("dd/MM/yyyy") %></td>
                        <td><%= f.ClienteObj != null ? f.ClienteObj.RazonSocial : "-" %></td>
                        <td><%= f.MedioPagoObj != null ? f.MedioPagoObj.Descripcion : "-" %></td>
                        <td class="text-right"><%= f.Letra %></td>
                        <td class="text-right">$ <%= tot.ToString("N2") %></td>
                        <td class="text-center">
                            <a href="/Factura/Detail?nro=<%= f.Nro %>&serie=<%= f.Serie %>&letra=<%= f.Letra %>" class="btn btn-info btn-sm" title="Ver detalle"><i class="fas fa-list"></i></a>
                        </td>
                    </tr>
                    <% } } else { %>
                    <tr>
                        <td colspan="7" class="text-center text-muted py-4">
                            <i class="fas fa-inbox fa-2x d-block mb-2"></i>No hay facturas
                        </td>
                    </tr>
                    <% } %>
                </tbody>
            </table>
        </div>

        <div class="d-flex flex-wrap align-items-center justify-content-between mt-3">
            <div class="text-muted small">
                <i class="fas fa-info-circle mr-1"></i>Total: <%= total %> factura(s) &mdash; P&aacute;gina <%= page %> de <%= totalPages %>
            </div>
            <% if (totalPages > 1) { %>
            <nav>
                <ul class="pagination pagination-sm mb-0">
                    <li class="page-item <%= page <= 1 ? "disabled" : "" %>">
                        <a class="page-link" href="/Factura/Listado?search=<%= search %>&sortField=<%= sortField %>&sortDir=<%= sortDir %>&page=1"><i class="fas fa-angle-double-left"></i></a>
                    </li>
                    <li class="page-item <%= page <= 1 ? "disabled" : "" %>">
                        <a class="page-link" href="/Factura/Listado?search=<%= search %>&sortField=<%= sortField %>&sortDir=<%= sortDir %>&page=<%= page - 1 %>"><i class="fas fa-angle-left"></i></a>
                    </li>
                    <%
                        int from = Math.Max(1, page - 2);
                        int to   = Math.Min(totalPages, page + 2);
                        for (int p = from; p <= to; p++) { %>
                    <li class="page-item <%= p == page ? "active" : "" %>">
                        <a class="page-link" href="/Factura/Listado?search=<%= search %>&sortField=<%= sortField %>&sortDir=<%= sortDir %>&page=<%= p %>"><%= p %></a>
                    </li>
                    <% } %>
                    <li class="page-item <%= page >= totalPages ? "disabled" : "" %>">
                        <a class="page-link" href="/Factura/Listado?search=<%= search %>&sortField=<%= sortField %>&sortDir=<%= sortDir %>&page=<%= page + 1 %>"><i class="fas fa-angle-right"></i></a>
                    </li>
                    <li class="page-item <%= page >= totalPages ? "disabled" : "" %>">
                        <a class="page-link" href="/Factura/Listado?search=<%= search %>&sortField=<%= sortField %>&sortDir=<%= sortDir %>&page=<%= totalPages %>"><i class="fas fa-angle-double-right"></i></a>
                    </li>
                </ul>
            </nav>
            <% } %>
        </div>
    </div>
</div>
</asp:Content>
