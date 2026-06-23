<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/SiteApp.Master" Inherits="System.Web.Mvc.ViewPage<WebDemo.Models.MateriaPModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Editar Materia Prima
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<div class="card shadow mb-4">
    <div class="card-header py-3">
        <h5 class="m-0 font-weight-bold text-primary">
            <i class="fas fa-boxes mr-2"></i>Materia Prima #<%: Model.Codigo %>
        </h5>
    </div>
    <div class="card-body">
    <% using (Html.BeginForm("Update", "MateriaP", FormMethod.Post)) { %>
        <%: Html.ValidationSummary("Verificar datos ingresados.") %>
        <%: Html.HiddenFor(m => m.Codigo) %>
        <%: Html.HiddenFor(m => m.IsNew) %>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-ship text-primary mr-1"></i>Campana de origen</label>
            <div class="col-sm-6">
                <%: Html.DropDownListFor(m => m.CodCamp, Model.CampaniasList, "Seleccione campana...", new { @class = "form-control" }) %>
                <%: Html.ValidationMessageFor(m => m.CodCamp, "", new { @class = "text-danger" }) %>
            </div>
        </div>

        <hr />
        <h6 class="font-weight-bold text-gray-700 mb-3"><i class="fas fa-fish mr-1"></i>Cajones en acopio</h6>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label">Cajones langostino</label>
            <div class="col-sm-3">
                <%: Html.TextBoxFor(m => m.CantCaj1, new { @class = "form-control", @type = "number", @min = "0" }) %>
                <%: Html.ValidationMessageFor(m => m.CantCaj1, "", new { @class = "text-danger" }) %>
            </div>
        </div>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label">Cajones merluza</label>
            <div class="col-sm-3">
                <%: Html.TextBoxFor(m => m.CantCaj2, new { @class = "form-control", @type = "number", @min = "0" }) %>
                <%: Html.ValidationMessageFor(m => m.CantCaj2, "", new { @class = "text-danger" }) %>
            </div>
        </div>

        <hr />
        <div class="form-group row">
            <div class="col-sm-3"></div>
            <div class="col-sm-5">
                <a href="/MateriaP/" class="btn btn-secondary"><i class="fas fa-times mr-1"></i>Cancelar</a>
                <button type="submit" class="btn btn-primary"><i class="fas fa-save mr-1"></i>Actualizar</button>
            </div>
        </div>
    <% } %>
    </div>
</div>

<script src="../../Content/js/sweetalert2.js"></script>
<script type="text/javascript">
    <% if (TempData["Success"] != null) { %>
    window.setTimeout(function () {
        Swal.fire({ type: 'success', title: 'Exito', text: '<%: TempData["Success"] %>',
            confirmButtonColor: '#4e73df', timer: 3000, timerProgressBar: true });
    }, 100);
    <% } %>
</script>
</asp:Content>
