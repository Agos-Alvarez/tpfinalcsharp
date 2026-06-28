<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/SiteApp.Master" Inherits="System.Web.Mvc.ViewPage<dynamic>" %>
<%@ Import Namespace="Nautilus.db" %>
<%@ Import Namespace="System.Linq" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Inicio - Pesquera Nautilus
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<%
    var totalClientes  = (int)(ViewData["TotalClientes"]  ?? 0);
    var totalProductos = (int)(ViewData["TotalProductos"] ?? 0);
    var totalCampanias = (int)(ViewData["TotalCampanias"] ?? 0);
    var totalFacturas  = (int)(ViewData["TotalFacturas"]  ?? 0);
    var totalBarcos    = (int)(ViewData["TotalBarcos"]    ?? 0);
    var ultimasFacturas  = ViewData["UltimasFacturas"]  as List<Factura>;
    var stockBajo        = ViewData["StockBajo"]        as List<Producto>;
    var campaniasActivas = ViewData["CampaniasActivas"] as List<Campania>;
%>

<div class="d-sm-flex align-items-center justify-content-between mb-4">
    <h1 class="h3 mb-0 text-gray-800"><i class="fas fa-tachometer-alt text-primary mr-2"></i>Panel de control</h1>
    <span class="text-muted small"><i class="fas fa-calendar mr-1"></i><%= DateTime.Now.ToString("dd/MM/yyyy") %></span>
</div>

<div class="row mb-4">

    <div class="col-xl-2 col-md-4 col-sm-6 mb-3">
        <a href="/Cliente" style="text-decoration:none;">
        <div class="card border-left-primary shadow h-100 py-2">
            <div class="card-body">
                <div class="row no-gutters align-items-center">
                    <div class="col mr-2">
                        <div class="text-xs font-weight-bold text-primary text-uppercase mb-1">Clientes</div>
                        <div class="h5 mb-0 font-weight-bold text-gray-800"><%= totalClientes %></div>
                    </div>
                    <div class="col-auto"><i class="fas fa-users fa-2x text-gray-300"></i></div>
                </div>
            </div>
        </div>
        </a>
    </div>

    <div class="col-xl-2 col-md-4 col-sm-6 mb-3">
        <a href="/Producto" style="text-decoration:none;">
        <div class="card border-left-success shadow h-100 py-2">
            <div class="card-body">
                <div class="row no-gutters align-items-center">
                    <div class="col mr-2">
                        <div class="text-xs font-weight-bold text-success text-uppercase mb-1">Productos</div>
                        <div class="h5 mb-0 font-weight-bold text-gray-800"><%= totalProductos %></div>
                    </div>
                    <div class="col-auto"><i class="fas fa-box fa-2x text-gray-300"></i></div>
                </div>
            </div>
        </div>
        </a>
    </div>

    <div class="col-xl-2 col-md-4 col-sm-6 mb-3">
        <a href="/Campania" style="text-decoration:none;">
        <div class="card border-left-info shadow h-100 py-2">
            <div class="card-body">
                <div class="row no-gutters align-items-center">
                    <div class="col mr-2">
                        <div class="text-xs font-weight-bold text-info text-uppercase mb-1">Campanas</div>
                        <div class="h5 mb-0 font-weight-bold text-gray-800"><%= totalCampanias %></div>
                    </div>
                    <div class="col-auto"><i class="fas fa-ship fa-2x text-gray-300"></i></div>
                </div>
            </div>
        </div>
        </a>
    </div>

    <div class="col-xl-2 col-md-4 col-sm-6 mb-3">
        <a href="/Factura" style="text-decoration:none;">
        <div class="card border-left-warning shadow h-100 py-2">
            <div class="card-body">
                <div class="row no-gutters align-items-center">
                    <div class="col mr-2">
                        <div class="text-xs font-weight-bold text-warning text-uppercase mb-1">Facturas</div>
                        <div class="h5 mb-0 font-weight-bold text-gray-800"><%= totalFacturas %></div>
                    </div>
                    <div class="col-auto"><i class="fas fa-file-invoice fa-2x text-gray-300"></i></div>
                </div>
            </div>
        </div>
        </a>
    </div>

    <div class="col-xl-2 col-md-4 col-sm-6 mb-3">
        <a href="/Barco" style="text-decoration:none;">
        <div class="card border-left-danger shadow h-100 py-2">
            <div class="card-body">
                <div class="row no-gutters align-items-center">
                    <div class="col mr-2">
                        <div class="text-xs font-weight-bold text-danger text-uppercase mb-1">Barcos</div>
                        <div class="h5 mb-0 font-weight-bold text-gray-800"><%= totalBarcos %></div>
                    </div>
                    <div class="col-auto"><i class="fas fa-anchor fa-2x text-gray-300"></i></div>
                </div>
            </div>
        </div>
        </a>
    </div>

</div>

<div class="row">
    <div class="col-lg-6 mb-4">
        <div class="card shadow">
            <div class="card-header py-3 d-flex align-items-center justify-content-between">
                <h6 class="m-0 font-weight-bold text-primary"><i class="fas fa-file-invoice mr-2"></i>Ultimas facturas</h6>
                <a href="/Factura" class="btn btn-sm btn-outline-primary">Ver todas</a>
            </div>
            <div class="card-body p-0">
                <table class="table table-sm table-hover mb-0">
                    <thead class="thead-light">
                        <tr>
                            <th>Numero</th>
                            <th>Fecha</th>
                            <th>Cliente</th>
                            <th class="text-center">Ver</th>
                        </tr>
                    </thead>
                    <tbody>
                        <% if (ultimasFacturas != null && ultimasFacturas.Count > 0) {
                               foreach (var f in ultimasFacturas) { %>
                        <tr>
                            <td><%= f.Letra %><%= f.Serie.ToString("D4") %>-<%= f.Nro.ToString("D8") %></td>
                            <td><%= f.Fecha.ToString("dd/MM/yyyy") %></td>
                            <td><%= f.ClienteObj != null ? f.ClienteObj.RazonSocial : "-" %></td>
                            <td class="text-center">
                                <a href="/Factura/Detail?nro=<%= f.Nro %>&serie=<%= f.Serie %>&letra=<%= f.Letra %>" class="btn btn-info btn-sm"><i class="fas fa-eye"></i></a>
                            </td>
                        </tr>
                        <% } } else { %>
                        <tr><td colspan="4" class="text-center text-muted py-3">Sin facturas</td></tr>
                        <% } %>
                    </tbody>
                </table>
            </div>
        </div>
    </div>

    <div class="col-lg-6 mb-4">
        <div class="card shadow">
            <div class="card-header py-3 d-flex align-items-center justify-content-between">
                <h6 class="m-0 font-weight-bold text-warning"><i class="fas fa-exclamation-triangle mr-2"></i>Stock bajo (menos de 10 unidades)</h6>
                <a href="/Producto" class="btn btn-sm btn-outline-warning">Ver productos</a>
            </div>
            <div class="card-body p-0">
                <table class="table table-sm table-hover mb-0">
                    <thead class="thead-light">
                        <tr>
                            <th>Producto</th>
                            <th class="text-right">Stock</th>
                            <th class="text-right">Precio</th>
                        </tr>
                    </thead>
                    <tbody>
                        <% if (stockBajo != null && stockBajo.Count > 0) {
                               foreach (var p in stockBajo) { %>
                        <tr class="<%= p.Stock == 0 ? "table-danger" : "table-warning" %>">
                            <td><%= p.Descripcion %></td>
                            <td class="text-right font-weight-bold"><%= (int)p.Stock %></td>
                            <td class="text-right">$ <%= p.Precio.ToString("N2") %></td>
                        </tr>
                        <% } } else { %>
                        <tr><td colspan="3" class="text-center text-muted py-3"><i class="fas fa-check-circle text-success mr-1"></i>Todos los productos tienen stock suficiente</td></tr>
                        <% } %>
                    </tbody>
                </table>
            </div>
        </div>
    </div>

    <div class="col-lg-12 mb-4">
        <div class="card shadow">
            <div class="card-header py-3 d-flex align-items-center justify-content-between">
                <h6 class="m-0 font-weight-bold text-info"><i class="fas fa-ship mr-2"></i>Campa&ntilde;as vigentes</h6>
                <a href="/Campania" class="btn btn-sm btn-outline-info">Ver todas</a>
            </div>
            <div class="card-body p-0">
                <table class="table table-sm table-hover mb-0">
                    <thead class="thead-light">
                        <tr>
                            <th>Codigo</th>
                            <th>Barco</th>
                            <th>Desde</th>
                            <th>Hasta (plan)</th>
                            <th class="text-center">Ver</th>
                        </tr>
                    </thead>
                    <tbody>
                        <% if (campaniasActivas != null && campaniasActivas.Count > 0) {
                               foreach (var c in campaniasActivas) { %>
                        <tr>
                            <td>#<%= c.Codigo %></td>
                            <td><%= c.BarcoObj != null ? c.BarcoObj.Nombre : "-" %></td>
                            <td><%= c.FDesde.ToString("dd/MM/yyyy") %></td>
                            <td><%= c.FHasta.ToString("dd/MM/yyyy") %></td>
                            <td class="text-center">
                                <a href="/Campania/Show?codigo=<%= c.Codigo %>" class="btn btn-info btn-sm"><i class="fas fa-eye"></i></a>
                            </td>
                        </tr>
                        <% } } else { %>
                        <tr><td colspan="5" class="text-center text-muted py-3">No hay campanas vigentes</td></tr>
                        <% } %>
                    </tbody>
                </table>
            </div>
        </div>
    </div>
</div>

</asp:Content>
