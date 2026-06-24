<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/SiteApp.Master" Inherits="System.Web.Mvc.ViewPage<WebDemo.Models.ClienteModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
	Crear nuevo cliente
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<div class="card shadow mb-4">
    <div class="card-header py-3 d-flex align-items-center">
        <h5 class="m-0 font-weight-bold text-primary"><i class="fas fa-user-plus mr-2"></i>Nuevo Cliente</h5>
    </div>
    <div class="card-body">
    <% using (Html.BeginForm("Create","Cliente", FormMethod.Post )) { %>
        <%: Html.ValidationSummary("Verificar Cliente no creado.") %>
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
<script src="../../Content/js/sweetalert2.js"></script>
</asp:Content>
