<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/SiteApp.Master" Inherits="System.Web.Mvc.ViewPage<WebDemo.Models.CampaniaModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Editar campana
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<div class="card shadow mb-4">
    <div class="card-header py-3">
        <h5 class="m-0 font-weight-bold text-primary">
            <i class="fas fa-ship mr-2"></i>Campana #<%: Model.Codigo %>
        </h5>
    </div>
    <div class="card-body">
    <% using (Html.BeginForm("Update", "Campania", FormMethod.Post)) { %>
        <%: Html.ValidationSummary("Verificar datos ingresados.") %>
        <%: Html.HiddenFor(m => m.Codigo) %>
        <%: Html.HiddenFor(m => m.IsNew) %>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-ship text-primary mr-1"></i>Barco</label>
            <div class="col-sm-5">
                <%: Html.DropDownListFor(m => m.MatBarco, Model.BarcosList, "Seleccione barco...", new { @class = "form-control" }) %>
                <%: Html.ValidationMessageFor(m => m.MatBarco, "", new { @class = "text-danger" }) %>
            </div>
            <% if (ViewData["TipoBarco"] != null) { %>
            <div class="col-sm-4">
                <span class="badge badge-secondary mt-2" style="font-size:0.9rem;">
                    Tipo: <%: ViewData["TipoBarco"] %>
                </span>
            </div>
            <% } %>
        </div>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-map-marker-alt text-primary mr-1"></i>Puerto de salida</label>
            <div class="col-sm-5">
                <%: Html.DropDownListFor(m => m.CodLugO, Model.LugaresOrigenList, "Seleccione puerto...", new { @class = "form-control" }) %>
                <%: Html.ValidationMessageFor(m => m.CodLugO, "", new { @class = "text-danger" }) %>
            </div>
        </div>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-map-pin text-primary mr-1"></i>Puerto de llegada</label>
            <div class="col-sm-5">
                <%: Html.DropDownListFor(m => m.CodLugD, Model.LugaresDestinoList, "Seleccione puerto...", new { @class = "form-control" }) %>
                <%: Html.ValidationMessageFor(m => m.CodLugD, "", new { @class = "text-danger" }) %>
            </div>
        </div>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-user-tie text-primary mr-1"></i>Inspector designado</label>
            <div class="col-sm-5">
                <%: Html.DropDownListFor(m => m.MatInspector, Model.InspectoresList, "Seleccione inspector...", new { @class = "form-control" }) %>
                <%: Html.ValidationMessageFor(m => m.MatInspector, "", new { @class = "text-danger" }) %>
            </div>
        </div>

        <hr />
        <h6 class="font-weight-bold text-gray-700 mb-3"><i class="fas fa-calendar-alt mr-1"></i>Fechas</h6>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label">Fecha inicio</label>
            <div class="col-sm-3">
                <%: Html.TextBoxFor(m => m.FDesde, "{0:yyyy-MM-dd}", new { @class = "form-control", @type = "date" }) %>
                <%: Html.ValidationMessageFor(m => m.FDesde, "", new { @class = "text-danger" }) %>
            </div>
        </div>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label">Fecha fin estimada</label>
            <div class="col-sm-3">
                <%: Html.TextBoxFor(m => m.FHasta, "{0:yyyy-MM-dd}", new { @class = "form-control", @type = "date" }) %>
                <%: Html.ValidationMessageFor(m => m.FHasta, "", new { @class = "text-danger" }) %>
            </div>
        </div>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label">Fecha finalizacion real</label>
            <div class="col-sm-3">
                <%: Html.TextBoxFor(m => m.FFinaliza, "{0:yyyy-MM-dd}", new { @class = "form-control", @type = "date" }) %>
                <%: Html.ValidationMessageFor(m => m.FFinaliza, "", new { @class = "text-danger" }) %>
            </div>
            <div class="col-sm-4">
                <div class="alert alert-info py-2 mb-0" style="font-size:0.85rem;">
                    <i class="fas fa-info-circle mr-1"></i>
                    Extension por bodega completa segun tipo de barco:<br/>
                    <strong>Costero:</strong> +1 sem &bull;
                    <strong>Media dist.:</strong> +2 sem &bull;
                    <strong>Aguas lejanas:</strong> +1 mes &bull;
                    <strong>Altura:</strong> +2 meses
                </div>
            </div>
        </div>

        <hr />
        <h6 class="font-weight-bold text-gray-700 mb-3"><i class="fas fa-boxes mr-1"></i>Captura (cajones por especie)</h6>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label">Cajones langostino</label>
            <div class="col-sm-3">
                <%: Html.TextBoxFor(m => m.CantCjEsp1, new { @class = "form-control", @type = "number", @min = "0" }) %>
                <%: Html.ValidationMessageFor(m => m.CantCjEsp1, "", new { @class = "text-danger" }) %>
            </div>
        </div>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label">Cajones merluza</label>
            <div class="col-sm-3">
                <%: Html.TextBoxFor(m => m.CantCjEsp2, new { @class = "form-control", @type = "number", @min = "0" }) %>
                <%: Html.ValidationMessageFor(m => m.CantCjEsp2, "", new { @class = "text-danger" }) %>
            </div>
        </div>

        <hr />
        <div class="form-group row">
            <div class="col-sm-3"></div>
            <div class="col-sm-5">
                <a href="/Campania/" class="btn btn-secondary"><i class="fas fa-times mr-1"></i>Cancelar</a>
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
