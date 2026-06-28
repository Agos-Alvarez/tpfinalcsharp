<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/SiteApp.Master" Inherits="System.Web.Mvc.ViewPage<WebDemo.Models.ActaInspModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Editar Acta de Infraccion
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<div class="card shadow mb-4">
    <div class="card-header py-3 d-flex align-items-center justify-content-between">
        <h5 class="m-0 font-weight-bold text-primary">
            <i class="fas fa-file-alt mr-2"></i>Acta #<%: Model.Codigo %>
        </h5>
        <% if (Model.Anulada) { %>
            <span class="badge badge-secondary" style="font-size:1rem;">ANULADA</span>
        <% } else { %>
            <span class="badge badge-danger" style="font-size:1rem;">VIGENTE</span>
        <% } %>
    </div>
    <div class="card-body">
    <% using (Html.BeginForm("Update", "ActaInsp", FormMethod.Post)) { %>
        <%: Html.ValidationSummary("Verificar datos ingresados.") %>
        <%: Html.HiddenFor(m => m.Codigo) %>
        <%: Html.HiddenFor(m => m.IsNew) %>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-calendar text-primary mr-1"></i>Fecha</label>
            <div class="col-sm-3">
                <%: Html.TextBox("Fecha", Model.Fecha.ToString("yyyy-MM-dd"), new { @class = "form-control", @type = "date" }) %>
                <%: Html.ValidationMessageFor(m => m.Fecha, "", new { @class = "text-danger" }) %>
            </div>
        </div>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-ship text-primary mr-1"></i>Campana</label>
            <div class="col-sm-6">
                <%: Html.DropDownListFor(m => m.CodCamp, Model.CampaniasList, "Seleccione campana...", new { @class = "form-control" }) %>
                <%: Html.ValidationMessageFor(m => m.CodCamp, "", new { @class = "text-danger" }) %>
                <% if (Model.CodCamp > 0) { %>
                <div class="mt-1">
                    <a href="/Campania/Show?codigo=<%: Model.CodCamp %>" class="btn btn-outline-secondary btn-sm">
                        <i class="fas fa-external-link-alt mr-1"></i>Ver campania
                    </a>
                     <% if (ViewData["MatBarco"] != null) { %>
                     <a href="/Barco/Show/<%: ViewData["MatBarco"] %>" class="btn btn-outline-info btn-sm ml-1">
                        <i class="fas fa-ship mr-1"></i><%: ViewData["BarcoNombre"] %>
                    </a>
                    <% } %>
                </div>
                <% } %>
            </div>
        </div>


        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-user-tie text-primary mr-1"></i>Inspector</label>
            <div class="col-sm-5">
                <%: Html.DropDownListFor(m => m.MatInspector, Model.InspectoresList, "Seleccione inspector...", new { @class = "form-control" }) %>
                <%: Html.ValidationMessageFor(m => m.MatInspector, "", new { @class = "text-danger" }) %>
            </div>
        </div>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-exclamation-triangle text-primary mr-1"></i>Tipo / Observaciones</label>
            <div class="col-sm-6">
                <%: Html.TextAreaFor(m => m.Observaciones, new { @class = "form-control", @rows = "3", @maxlength = "120" }) %>
                <%: Html.ValidationMessageFor(m => m.Observaciones, "", new { @class = "text-danger" }) %>
            </div>
        </div>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-dollar-sign text-primary mr-1"></i>Importe ($)</label>
            <div class="col-sm-3">
                <%: Html.TextBoxFor(m => m.Importe, new { @class = "form-control", @type = "number", @step = "0.01", @min = "0" }) %>
                <%: Html.ValidationMessageFor(m => m.Importe, "", new { @class = "text-danger" }) %>
            </div>
        </div>

        <hr />
        <h6 class="font-weight-bold text-gray-700 mb-3">
            <i class="fas fa-gavel mr-1"></i>Descargo y Anulacion
        </h6>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label">Descargo del capitan</label>
            <div class="col-sm-6">
                <%: Html.TextAreaFor(m => m.Descargo, new { @class = "form-control", @rows = "3", @maxlength = "120" }) %>
                <%: Html.ValidationMessageFor(m => m.Descargo, "", new { @class = "text-danger" }) %>
                <small class="text-muted">Si el capitan justifica la sancion, complete este campo y marque "Anular acta".</small>
            </div>
        </div>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label">Anular acta</label>
            <div class="col-sm-6">
                <div class="custom-control custom-checkbox mt-2">
                    <%: Html.CheckBoxFor(m => m.Anulada, new { @class = "custom-control-input", @id = "chkAnulada" }) %>
                    <label class="custom-control-label" for="chkAnulada">
                        Marcar como anulada (requiere descargo)
                    </label>
                </div>
                <% if (Model.Anulada) { %>
                <div class="alert alert-secondary py-2 mt-2 mb-0" style="font-size:0.85rem;">
                    <i class="fas fa-check-circle mr-1"></i>
                    Esta acta fue anulada porque el capitan justifico la sancion.
                </div>
                <% } %>
            </div>
        </div>

        <hr />
        <div class="form-group row">
            <div class="col-sm-3"></div>
            <div class="col-sm-5">
                <a href="/ActaInsp/" class="btn btn-secondary"><i class="fas fa-times mr-1"></i>Cancelar</a>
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
