<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/SiteApp.Master" Inherits="System.Web.Mvc.ViewPage<WebDemo.Models.ActaInspModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Nueva Acta de Infraccion
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<div class="card shadow mb-4">
    <div class="card-header py-3">
        <h5 class="m-0 font-weight-bold text-primary">
            <i class="fas fa-file-alt mr-2"></i>Nueva Acta de Infraccion
        </h5>
    </div>
    <div class="card-body">
    <% using (Html.BeginForm("Create", "ActaInsp", FormMethod.Post)) { %>
        <%: Html.ValidationSummary("Verificar datos ingresados.") %>
        <%: Html.HiddenFor(m => m.IsNew) %>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-calendar text-primary mr-1"></i>Fecha</label>
            <div class="col-sm-3">
                <%: Html.TextBoxFor(m => m.Fecha, "{0:yyyy-MM-dd}", new { @class = "form-control", @type = "date" }) %>
                <%: Html.ValidationMessageFor(m => m.Fecha, "", new { @class = "text-danger" }) %>
            </div>
        </div>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-ship text-primary mr-1"></i>Campana</label>
            <div class="col-sm-6">
                <%: Html.DropDownListFor(m => m.CodCamp, Model.CampaniasList, "Seleccione campana...", new { @class = "form-control" }) %>
                <%: Html.ValidationMessageFor(m => m.CodCamp, "", new { @class = "text-danger" }) %>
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
                <small class="text-muted">Describir el tipo de infraccion y el detalle de la sancion.</small>
            </div>
        </div>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-dollar-sign text-primary mr-1"></i>Importe ($)</label>
            <div class="col-sm-3">
                <%: Html.TextBoxFor(m => m.Importe, new { @class = "form-control", @type = "number", @step = "0.01", @min = "0" }) %>
                <%: Html.ValidationMessageFor(m => m.Importe, "", new { @class = "text-danger" }) %>
            </div>
            <div class="col-sm-4">
                <div class="alert alert-warning py-2 mb-0" style="font-size:0.85rem;">
                    <i class="fas fa-info-circle mr-1"></i>
                    El descargo del capitan y la anulacion del acta se gestionan al editar.
                </div>
            </div>
        </div>

        <hr />
        <div class="form-group row">
            <div class="col-sm-3"></div>
            <div class="col-sm-5">
                <a href="/ActaInsp/" class="btn btn-secondary"><i class="fas fa-times mr-1"></i>Cancelar</a>
                <button type="submit" class="btn btn-primary"><i class="fas fa-save mr-1"></i>Guardar</button>
            </div>
        </div>
    <% } %>
    </div>
</div>
</asp:Content>
