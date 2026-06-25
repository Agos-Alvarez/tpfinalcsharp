<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/SiteApp.Master" Inherits="System.Web.Mvc.ViewPage<dynamic>" %>
<%@ Import Namespace="Nautilus.db" %>
<%@ Import Namespace="System.Linq" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
	Facturaci&oacute;n
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<%
    var facturas = ViewData["Facturas"] as List<Factura>;
    var cuilFiltro = ViewData["CuilFiltro"] as string;
    var clientes = ViewData["Clientes"] as List<Cliente>;
%>
<div class="d-sm-flex align-items-center justify-content-between mb-4">
    <h1 class="h3 mb-0 text-gray-800"><i class="fas fa-file-invoice text-primary mr-2"></i>Facturaci&oacute;n</h1>
    <a href="/Factura/Create" class="btn btn-primary shadow-sm"><i class="fas fa-plus fa-sm text-white-50 mr-1"></i>Nueva Factura</a>
</div>

<div class="card shadow mb-4">
    <div class="card-header py-3 d-flex flex-wrap align-items-center justify-content-between">
        <h6 class="m-0 font-weight-bold text-primary"><i class="fas fa-filter mr-1"></i>Filtros</h6>
        <% if (!string.IsNullOrEmpty(cuilFiltro)) { %>
        <a href="/Factura/" class="btn btn-secondary btn-sm"><i class="fas fa-undo mr-1"></i>Limpiar filtro</a>
        <% } %>
    </div>
    <div class="card-body">
        <form method="get" action="/Factura/" class="mb-3">
            <div class="form-row align-items-end">
                <div class="col-md-8 mb-2 mb-md-0">
                    <label class="sr-only" for="cuil">Cliente</label>
                    <select name="cuil" id="cuil" class="form-control">
                        <option value="">Todos los clientes</option>
                        <% if (clientes != null) {
                            foreach (var c in clientes) {
                                var selected = (cuilFiltro == c.Cuil) ? " selected" : "";
                        %>
                        <option value="<%= c.Cuil %>"<%= selected %>><%= c.RazonSocial %></option>
                        <% } } %>
                    </select>
                </div>
                <div class="col-md-2 mb-2 mb-md-0">
                    <button type="submit" class="btn btn-primary btn-block"><i class="fas fa-search mr-1"></i>Filtrar</button>
                </div>
            </div>
        </form>
        <div class="table-responsive">
            <table class="table table-hover table-bordered mb-0">
                <thead class="thead-light">
                    <tr>
                        <th>Factura</th>
                        <th>Fecha</th>
                        <th>Cliente</th>
                        <th>Medio de Pago</th>
                        <th class="text-right">Total</th>
                        <th class="text-center">Detalle</th>
                    </tr>
                </thead>
                <tbody>
                    <% if (facturas != null && facturas.Count > 0)
                       {
                           foreach (var f in facturas)
                           {
                               var detalles = DetalleFactura.FindAllStatic("nro_fact=" + f.Nro + " and serie_fact=" + f.Serie + " and letra_fact='" + f.Letra + "'");
                               float total = 0;
                               if (detalles != null)
                                   total = detalles.Sum(d => d.PrecioUnit * d.Cantidad);
                    %>
                    <tr>
                        <td><%= f.Letra %><%= f.Serie.ToString("D4") %>-<%= f.Nro.ToString("D8") %></td>
                        <td><%= f.Fecha.ToString("dd/MM/yyyy") %></td>
                        <td><%= f.ClienteObj != null ? f.ClienteObj.RazonSocial : "-" %></td>
                        <td><%= f.MedioPagoObj != null ? f.MedioPagoObj.Descripcion : "-" %></td>
                        <td class="text-right">$ <%= total.ToString("N2") %></td>
                        <td class="text-center">
                            <a href="/Factura/Detail?nro=<%= f.Nro %>&serie=<%= f.Serie %>&letra=<%= f.Letra %>" class="btn btn-info btn-sm" title="Ver detalle"><i class="fas fa-list"></i></a>
                        </td>
                    </tr>
                    <%     }
                       }
                       else
                       { %>
                    <tr>
                        <td colspan="6" class="text-center text-muted py-4">
                            <i class="fas fa-inbox fa-2x d-block mb-2"></i>No hay facturas registradas
                        </td>
                    </tr>
                    <% } %>
                </tbody>
            </table>
        </div>
    </div>
</div>
</asp:Content>
