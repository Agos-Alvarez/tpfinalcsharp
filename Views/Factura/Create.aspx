<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/SiteApp.Master" Inherits="System.Web.Mvc.ViewPage<WebDemo.Models.FacturaModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Nueva Factura
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<%
    // Leemos las listas directamente desde el modelo
    var clientes = Model.ClientesList;
    var medios = Model.MediosPagoList;
%>

<div class="d-sm-flex align-items-center justify-content-between mb-4">
    <h1 class="h3 mb-0 text-gray-800"><i class="fas fa-plus-circle text-primary mr-2"></i>Nueva Factura</h1>
    <a href="/Factura/" class="btn btn-secondary shadow-sm"><i class="fas fa-arrow-left mr-1"></i>Volver</a>
</div>

<%= Html.ValidationSummary(false, "", new { @class = "alert alert-danger shadow-sm" }) %>

<div class="card shadow mb-4">
    <div class="card-body">
        <form method="post" action="/Factura/Create">
            <div class="row">
                <div class="col-md-2">
                    <div class="form-group">
                        <label class="font-weight-bold">Letra</label>
                        <input type="text" name="Letra" class="form-control" maxlength="1" required />
                    </div>
                </div>
                <div class="col-md-3">
                    <div class="form-group">
                        <label class="font-weight-bold">Serie</label>
                        <input type="number" name="Serie" class="form-control" required />
                    </div>
                </div>
                <div class="col-md-4">
                    <div class="form-group">
                        <label class="font-weight-bold">N&uacute;mero</label>
                        <input type="number" name="Nro" class="form-control" required />
                    </div>
                </div>
                <div class="col-md-3">
                    <div class="form-group">
                        <label class="font-weight-bold">Fecha</label>
                        <input type="date" name="Fecha" class="form-control" value="<%= DateTime.Today.ToString("yyyy-MM-dd") %>" required />
                    </div>
                </div>
            </div>

            <div class="row mt-2">
                <div class="col-md-6">
                    <div class="form-group">
                        <label class="font-weight-bold">Cliente</label>
                        <select name="CuilCliente" class="form-control" required>
                            <option value="">Seleccione un cliente...</option>
                            <% if (clientes != null) {
                                foreach (var c in clientes) { %>
                                    <option value="<%= c.Value %>"><%= c.Text %></option>
                            <% } } %>
                        </select>
                    </div>
                </div>
                
                <div class="col-md-6">
                    <div class="form-group">
                        <label class="font-weight-bold">Medio de Pago</label>
                        <select name="CodMpago" class="form-control" required>
                            <option value="">Seleccione...</option>
                            <% if (medios != null) {
                                foreach (var m in medios) { %>
                                    <option value="<%= m.Value %>"><%= m.Text %></option>
                            <% } } %>
                        </select>
                    </div>
                </div>
            </div>

            <hr class="my-4">
            <button type="submit" class="btn btn-success"><i class="fas fa-save mr-1"></i>Guardar Factura</button>
        </form>
    </div>
</div>
</asp:Content>