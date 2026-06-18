<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/SiteApp.Master"
    Inherits="System.Web.Mvc.ViewPage<WebDemo.Models.BarcoModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Crear nuevo barco
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<div class="card shadow mb-4">
    <div class="card-header py-3 d-flex align-items-center">
        <h5 class="m-0 font-weight-bold text-primary"><i class="fas fa-plus-circle mr-2"></i>Nuevo Barco</h5>
    </div>
    <div class="card-body">
    <% using (Html.BeginForm("Create", "Barco", FormMethod.Post)) { %>
        <%: Html.ValidationSummary("Verificar Barco no creado.") %>
        <%: Html.HiddenFor(m => m.IsNew) %>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-hashtag text-primary mr-1"></i>Matrícula</label>
            <div class="col-sm-5">
                <%: Html.TextBoxFor(m => m.Matricula, new { @class = "form-control" }) %>
                <%: Html.ValidationMessageFor(m => m.Matricula, "", new { @class = "text-danger" }) %>
            </div>
        </div>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-ship text-primary mr-1"></i>Nombre</label>
            <div class="col-sm-5">
                <%: Html.TextBoxFor(m => m.Nombre, new { @class = "form-control" }) %>
                <%: Html.ValidationMessageFor(m => m.Nombre, "", new { @class = "text-danger" }) %>
            </div>
        </div>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-calendar-alt text-primary mr-1"></i>Año de creación</label>
            <div class="col-sm-5">
                <%: Html.TextBoxFor(m => m.AnioCrea, new { @class = "form-control" }) %>
                <%: Html.ValidationMessageFor(m => m.AnioCrea, "", new { @class = "text-danger" }) %>
            </div>
        </div>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-weight-hanging text-primary mr-1"></i>Capacidad</label>
            <div class="col-sm-5">
                <%: Html.TextBoxFor(m => m.Capacidad, new { @class = "form-control" }) %>
                <%: Html.ValidationMessageFor(m => m.Capacidad, "", new { @class = "text-danger" }) %>
            </div>
        </div>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-list-ol text-primary mr-1"></i>Tipo</label>
            <div class="col-sm-5">
                <%: Html.TextBoxFor(m => m.Tipo, new { @class = "form-control" }) %>
                <%: Html.ValidationMessageFor(m => m.Tipo, "", new { @class = "text-danger" }) %>
            </div>
        </div>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-toggle-on text-primary mr-1"></i>Activo</label>
            <div class="col-sm-5 d-flex align-items-center">
                <%: Html.CheckBoxFor(m => m.Activo) %>
            </div>
        </div>

        <hr />
        <div class="form-group row">
            <div class="col-sm-3"></div>
            <div class="col-sm-5">
                <a href="/Barco/" class="btn btn-secondary"><i class="fas fa-times mr-1"></i>Cancelar</a>
                <button type="submit" class="btn btn-primary"><i class="fas fa-save mr-1"></i>Guardar</button>
            </div>
        </div>
    <% } %>
    </div>
</div>
<script src="/Content/js/sweetalert2.js"></script>
</asp:Content>