<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/SiteApp.Master" Inherits="System.Web.Mvc.ViewPage<WebDemo.Models.BarcoModel>" %>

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
            <label class="col-sm-3 col-form-label"><i class="fas fa-hashtag text-primary mr-1"></i>Matr&iacute;cula</label>
            <div class="col-sm-5">
                <%: Html.TextBoxFor(m => m.Matricula, new { @class = "form-control", @type = "number", @min = "1" }) %>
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
            <label class="col-sm-3 col-form-label"><i class="fas fa-calendar-alt text-primary mr-1"></i>A&ntilde;o de creaci&oacute;n</label>
            <div class="col-sm-3">
                <%: Html.TextBoxFor(m => m.AnioCrea, new { @class = "form-control", @type = "number", @min = "1900", @max = "2100", @placeholder = "Ej: 2005" }) %>
                <%: Html.ValidationMessageFor(m => m.AnioCrea, "", new { @class = "text-danger" }) %>
            </div>
            <div class="col-sm-4">
                <div class="alert alert-info py-2 mb-0" style="font-size:0.85rem;">
                    <i class="fas fa-info-circle mr-1"></i>A&ntilde;o de construcci&oacute;n (ej: 1998, 2010).
                </div>
            </div>
        </div>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-weight-hanging text-primary mr-1"></i>Capacidad (cajones)</label>
            <div class="col-sm-3">
                <%: Html.TextBoxFor(m => m.Capacidad, new { @class = "form-control", @type = "number", @min = "0", @step = "1" }) %>
                <%: Html.ValidationMessageFor(m => m.Capacidad, "", new { @class = "text-danger" }) %>
            </div>
        </div>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-list-ol text-primary mr-1"></i>Tipo</label>
            <div class="col-sm-6">
                <%: Html.DropDownListFor(m => m.Tipo, ViewData["TiposList"] as List<System.Web.Mvc.SelectListItem>, "Seleccione tipo...", new { @class = "form-control" }) %>
                <%: Html.ValidationMessageFor(m => m.Tipo, "", new { @class = "text-danger" }) %>
                <small class="text-muted">Determina la extensi&oacute;n de campa&ntilde;a si se completa la bodega.</small>
            </div>
        </div>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-toggle-on text-primary mr-1"></i>Activo</label>
            <div class="col-sm-5 d-flex align-items-center">
                <%: Html.CheckBoxFor(m => m.Activo, new { @id = "chkActivo" }) %>
                <label for="chkActivo" class="mb-0 ml-2 text-muted" style="font-size:0.9rem;">El barco est&aacute; en servicio</label>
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
