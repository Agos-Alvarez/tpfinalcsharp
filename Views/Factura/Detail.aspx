<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/SiteApp.Master" Inherits="System.Web.Mvc.ViewPage<dynamic>" %>
<%@ Import Namespace="Nautilus.db" %>
<%@ Import Namespace="System.Linq" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Detalle de Factura
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<%
    var fact     = ViewData["Factura"]   as Factura;
    var detalles = ViewData["Detalles"]  as List<DetalleFactura>;
    var productos = ViewData["Productos"] as List<Producto>;
%>

<% if (fact != null) { %>

<div class="d-sm-flex align-items-center justify-content-between mb-4">
    <h1 class="h3 mb-0 text-gray-800"><i class="fas fa-file-invoice text-primary mr-2"></i>Detalle de Factura</h1>
    <a href="/Factura/" class="btn btn-secondary shadow-sm"><i class="fas fa-arrow-left mr-1"></i>Volver</a>
</div>

<div class="card shadow mb-4">
    <div class="card-header py-3 d-flex align-items-center">
        <h5 class="m-0 font-weight-bold text-primary">
            <i class="fas fa-receipt mr-2"></i>Factura <%= fact.Letra %><%= fact.Serie.ToString("D4") %>-<%= fact.Nro.ToString("D8") %>
        </h5>
    </div>
    <div class="card-body">
        <div class="row mb-3">
            <div class="col-md-6">
                <table class="table table-sm table-borderless mb-0">
                    <tr>
                        <td class="text-muted" style="width:140px;">N&uacute;mero:</td>
                        <td><strong><%= fact.Letra %><%= fact.Serie.ToString("D4") %>-<%= fact.Nro.ToString("D8") %></strong></td>
                    </tr>
                    <tr>
                        <td class="text-muted">Fecha:</td>
                        <td><%= fact.Fecha.ToString("dd/MM/yyyy") %></td>
                    </tr>
                    <tr>
                        <td class="text-muted">Cliente:</td>
                        <td><%= fact.ClienteObj != null ? fact.ClienteObj.RazonSocial : "-" %></td>
                    </tr>
                    <tr>
                        <td class="text-muted">Medio de Pago:</td>
                        <td><%= fact.MedioPagoObj != null ? fact.MedioPagoObj.Descripcion : "-" %></td>
                    </tr>
                </table>
            </div>
        </div>

        <div class="table-responsive">
            <table class="table table-hover table-bordered mb-0">
                <thead class="thead-light">
                    <tr>
                        <th class="text-center" style="width:60px;">Rengl&oacute;n</th>
                        <th>Producto</th>
                        <th class="text-right">Precio Unitario</th>
                        <th class="text-right">Cantidad</th>
                        <th class="text-right">Subtotal</th>
                    </tr>
                </thead>
                <tbody>
                    <% if (detalles != null && detalles.Count > 0) {
                           float total = 0;
                           foreach (var d in detalles) {
                               float subtotal = d.PrecioUnit * d.Cantidad;
                               total += subtotal; %>
                    <tr>
                        <td class="text-center"><%= d.Renglon %></td>
                        <td><%= d.ProductoObj != null ? d.ProductoObj.Descripcion : "Producto #" + d.CodProducto %></td>
                        <td class="text-right">$ <%= d.PrecioUnit.ToString("N2") %></td>
                        <td class="text-right"><%= d.Cantidad %></td>
                        <td class="text-right">$ <%= subtotal.ToString("N2") %></td>
                    </tr>
                    <% } %>
                    <tr class="font-weight-bold">
                        <td colspan="4" class="text-right">Total</td>
                        <td class="text-right">$ <%= total.ToString("N2") %></td>
                    </tr>
                    <% } else { %>
                    <tr>
                        <td colspan="5" class="text-center text-muted py-4">
                            <i class="fas fa-inbox fa-2x d-block mb-2"></i>Sin detalle
                        </td>
                    </tr>
                    <% } %>
                </tbody>
            </table>
        </div>

        <hr class="my-4">
        <h6 class="font-weight-bold text-primary mb-3"><i class="fas fa-plus mr-1"></i>Agregar Producto</h6>
        <form method="post" action="/Factura/AddDetalle" class="bg-light p-3 rounded border">
            <input type="hidden" name="nro_fact"   value="<%= fact.Nro %>" />
            <input type="hidden" name="serie_fact" value="<%= fact.Serie %>" />
            <input type="hidden" name="letra_fact" value="<%= fact.Letra %>" />

            <div class="form-row align-items-end">
                <div class="col-md-5 mb-2">
                    <label class="small font-weight-bold">Producto</label>
                    <select name="cod_producto" id="selProducto" class="form-control form-control-sm" required onchange="autocompletarPrecio(this)">
                        <option value="">Seleccione un producto...</option>
                        <% if (productos != null) {
                            foreach (var p in productos) { %>
                        <option value="<%= p.Codigo %>" data-precio="<%= p.Precio.ToString("F2", System.Globalization.CultureInfo.InvariantCulture) %>">
                            <%= p.Descripcion %> - $ <%= p.Precio.ToString("N2") %>
                        </option>
                        <% } } %>
                    </select>
                </div>
                <div class="col-md-2 mb-2">
                    <label class="small font-weight-bold">Precio Unit.</label>
                    <div class="input-group input-group-sm">
                        <div class="input-group-prepend">
                            <span class="input-group-text">$</span>
                        </div>
                        <input type="number" step="0.01" name="precio_unit" id="inputPrecio" class="form-control" required />
                    </div>
                </div>
                <div class="col-md-2 mb-2">
                    <label class="small font-weight-bold">Cantidad</label>
                    <input type="number" name="cantidad" class="form-control form-control-sm" min="1" value="1" required />
                </div>
                <div class="col-md-3 mb-2">
                    <label class="small font-weight-bold">&nbsp;</label>
                    <button type="submit" class="btn btn-success btn-sm btn-block d-block">
                        <i class="fas fa-check mr-1"></i>Agregar Renglon
                    </button>
                </div>
            </div>
        </form>
    </div>
</div>

<% } else { %>
<div class="card shadow mb-4">
    <div class="card-body text-center text-muted py-4">
        <i class="fas fa-exclamation-triangle fa-2x d-block mb-2"></i>Factura no encontrada
    </div>
</div>
<% } %>

<script src="/Content/js/sweetalert2.js"></script>
<script type="text/javascript">
    function autocompletarPrecio(sel) {
        var opt = sel.options[sel.selectedIndex];
        var precio = opt.getAttribute("data-precio");
        var form = sel.closest("form");
        var inputPrecio = form.querySelector("[name='precio_unit']");
        if (inputPrecio && precio) {
            inputPrecio.value = precio;
        }
    }
        
    <% if (TempData["Success"] != null) { %>
    window.setTimeout(function () {
        Swal.fire({
            type: "success",
            title: "Exito",
            text: "<%: TempData["Success"] %>",
            confirmButtonColor: "#4e73df",
            timer: 3000,
            timerProgressBar: true
        });
    }, 100);
    <% } %>
    <% if (TempData["Error"] != null) { %>
    window.setTimeout(function () {
        Swal.fire({
            type: "error",
            title: "Error",
            text: "<%: TempData["Error"] %>",
            confirmButtonColor: "#e74a3b",
            confirmButtonText: "Cerrar"
        });
    }, 100);
    <% } %>
</script>
</asp:Content>
