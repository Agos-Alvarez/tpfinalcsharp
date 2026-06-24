<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/SiteApp.Master" Inherits="System.Web.Mvc.ViewPage<WebDemo.Models.ClienteModel>" %>
<%@ Import Namespace="Nautilus.db" %>
<%@ Import Namespace="System.Linq" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
	Actualizar cliente
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<%
    var facturas = ViewData["Facturas"] as List<Factura>;
%>
<div class="card shadow mb-4">
    <div class="card-header py-3 d-flex align-items-center">
        <h5 class="m-0 font-weight-bold text-primary"><i class="fas fa-user-edit mr-2"></i>Datos de Cliente</h5>
    </div>
    <div class="card-body">
    <% using (Html.BeginForm("Update","Cliente", FormMethod.Post )) { %>
        <%: Html.ValidationSummary("Verificar Cliente no creado.") %>
        <%: Html.HiddenFor(m => m.Cuil)%>        
        <%: Html.HiddenFor(m => m.IsNew)%>        
        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-id-card text-primary mr-1"></i>Cuil</label>
            <div class="col-sm-5">
                <%: Html.TextBoxFor(m => m.Cuil, new { @class = "form-control" })%>
                <%: Html.ValidationMessageFor(m => m.Cuil, "", new { @class = "text-danger" })%>
            </div>
        </div>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-building text-primary mr-1"></i>Razon Social</label>
            <div class="col-sm-5">
                <%: Html.TextBoxFor(m => m.RazonSocial, new { @class = "form-control" })%>
                <%: Html.ValidationMessageFor(m => m.RazonSocial, "", new { @class = "text-danger" })%>
            </div>
        </div>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-city text-primary mr-1"></i>Localidad</label>
            <div class="col-sm-5">
                <%: Html.DropDownListFor(m => m.CodPostal, Model.LocalidadesList, "Seleccione...", new { @class = "form-control" })%>
                <%: Html.ValidationMessageFor(m => m.CodPostal, "", new { @class = "text-danger" })%>
            </div>
        </div>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-map-pin text-primary mr-1"></i>Direccion</label>
            <div class="col-sm-5">
                <%: Html.TextBoxFor(m => m.Direccion, new { @class = "form-control" })%>
                <%: Html.ValidationMessageFor(m => m.Direccion, "", new { @class = "text-danger" })%>
            </div>
        </div>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-envelope text-primary mr-1"></i>Email</label>
            <div class="col-sm-5">
                <%: Html.TextBoxFor(m => m.Email, new { @class = "form-control" })%>
                <%: Html.ValidationMessageFor(m => m.Email, "", new { @class = "text-danger" })%>
            </div>
        </div>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-phone text-primary mr-1"></i>Celular</label>
            <div class="col-sm-5">
                <%: Html.TextBoxFor(m => m.Celular, new { @class = "form-control" })%>
                <%: Html.ValidationMessageFor(m => m.Celular, "", new { @class = "text-danger" })%>
            </div>
        </div>

       <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-users text-primary mr-1"></i>Tipo de cliente</label>
            <div class="col-sm-5 d-flex align-items-center">
                <%: Html.CheckBoxFor(m => m.Mayorista, new { @id = "chkMayorista" }) %>
                <label for="chkMayorista" class="mb-0 ml-2 text-muted" style="font-size:0.9rem;">Es cliente mayorista (distribuidor, industria, institucional)</label>
             </div>
        </div>

        <hr />
        <div class="form-group row">
            <div class="col-sm-3"></div>
            <div class="col-sm-5">
                <a href="/Cliente/" class="btn btn-secondary"><i class="fas fa-times mr-1"></i>Cancelar</a>
                <button type="submit" class="btn btn-primary"><i class="fas fa-save mr-1"></i>Guardar</button>
            </div>
        </div>
    <% } %>
    </div>
</div>

<% if (facturas != null && facturas.Count > 0) { %>
<div class="card shadow mb-4">
    <div class="card-header py-3 d-flex align-items-center justify-content-between">
        <h5 class="m-0 font-weight-bold text-primary"><i class="fas fa-file-invoice mr-2"></i>Facturas del Cliente</h5>
        <a href="/Factura/?cuil=<%= Model.Cuil %>" class="btn btn-primary btn-sm"><i class="fas fa-external-link-alt mr-1"></i>Ver todas</a>
    </div>
    <div class="card-body">
        <div class="table-responsive">
            <table class="table table-hover table-bordered mb-0">
                <thead class="thead-light">
                    <tr>
                        <th>Factura</th>
                        <th>Fecha</th>
                        <th>Medio de Pago</th>
                        <th class="text-right">Total</th>
                        <th class="text-center">Detalle</th>
                    </tr>
                </thead>
                <tbody>
                    <% foreach (var f in facturas) {
                        var detalles = DetalleFactura.FindAllStatic("nro_fact=" + f.Nro + " and serie_fact=" + f.Serie + " and letra_fact='" + f.Letra + "'");
                        float total = 0;
                        if (detalles != null)
                            total = detalles.Sum(d => d.PrecioUnit * d.Cantidad);
                    %>
                    <tr>
                        <td><%= f.Letra %><%= f.Serie.ToString("D4") %>-<%= f.Nro.ToString("D8") %></td>
                        <td><%= f.Fecha.ToString("dd/MM/yyyy") %></td>
                        <td><%= f.MedioPagoObj != null ? f.MedioPagoObj.Descripcion : "-" %></td>
                        <td class="text-right">$ <%= total.ToString("N2") %></td>
                        <td class="text-center">
                            <a href="/Factura/Detail?nro=<%= f.Nro %>&serie=<%= f.Serie %>&letra=<%= f.Letra %>" class="btn btn-info btn-sm" title="Ver detalle"><i class="fas fa-list"></i></a>
                        </td>
                    </tr>
                    <% } %>
                </tbody>
            </table>
        </div>
    </div>
</div>
<% } else { %>
<div class="card shadow mb-4">
    <div class="card-body text-center text-muted py-4">
        <i class="fas fa-file-invoice fa-2x d-block mb-2"></i>El cliente no posee facturas registradas
    </div>
</div>
<% } %>

<script src="../../Content/js/sweetalert2.js"></script>
</asp:Content>
