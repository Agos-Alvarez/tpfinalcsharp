<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/SiteApp.Master"
    Inherits="System.Web.Mvc.ViewPage<WebDemo.Models.InspectorModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Crear nuevo inspector
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<div class="card shadow mb-4">
    <div class="card-header py-3 d-flex align-items-center">
        <h5 class="m-0 font-weight-bold text-primary"><i class="fas fa-plus-circle mr-2"></i>Nuevo Inspector</h5>
    </div>
    <div class="card-body">
    <% using (Html.BeginForm("Create", "Inspector", FormMethod.Post)) { %>
        <%: Html.ValidationSummary("Verificar Inspector no creado.") %>
        <%: Html.HiddenFor(m => m.IsNew) %>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-hashtag text-primary mr-1"></i>Matrícula</label>
            <div class="col-sm-5">
                <%: Html.TextBoxFor(m => m.Matricula, new { @class = "form-control" }) %>
                <%: Html.ValidationMessageFor(m => m.Matricula, "", new { @class = "text-danger" }) %>
            </div>
        </div>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-user-tie text-primary mr-1"></i>Nombre</label>
            <div class="col-sm-5">
                <%: Html.TextBoxFor(m => m.Nombre, new { @class = "form-control" }) %>
                <%: Html.ValidationMessageFor(m => m.Nombre, "", new { @class = "text-danger" }) %>
            </div>
        </div>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-phone text-primary mr-1"></i>Teléfono</label>
            <div class="col-sm-5">
                <%: Html.TextBoxFor(m => m.Telefono, new { @class = "form-control" }) %>
                <%: Html.ValidationMessageFor(m => m.Telefono, "", new { @class = "text-danger" }) %>
            </div>
        </div>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-city text-primary mr-1"></i>Localidad</label>
            <div class="col-sm-5">
                <%: Html.DropDownListFor(m => m.CodPostal, Model.LocalidadesList, "Seleccione...", new { @class = "form-control" }) %>
                <%: Html.ValidationMessageFor(m => m.CodPostal, "", new { @class = "text-danger" }) %>
            </div>
        </div>

        <hr />
        <div class="form-group row">
            <div class="col-sm-3"></div>
            <div class="col-sm-5">
                <a href="/Inspector/" class="btn btn-secondary"><i class="fas fa-times mr-1"></i>Cancelar</a>
                <button type="submit" class="btn btn-primary"><i class="fas fa-save mr-1"></i>Guardar</button>
            </div>
        </div>
    <% } %>
    </div>
</div>
<script src="/Content/js/sweetalert2.js"></script>
</asp:Content>