<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/SiteApp.Master" Inherits="System.Web.Mvc.ViewPage<WebDemo.Models.LoteProdModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Editar Lote de Produccion
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<div class="card shadow mb-4">
    <div class="card-header py-3">
        <h5 class="m-0 font-weight-bold text-primary">
            <i class="fas fa-industry mr-2"></i>Lote de Produccion #<%: Model.Codigo %>
        </h5>
    </div>
    <div class="card-body">
    <% using (Html.BeginForm("Update", "LoteProd", FormMethod.Post)) { %>
        <%: Html.ValidationSummary("Verificar datos ingresados.") %>
        <%: Html.HiddenFor(m => m.Codigo) %>
        <%: Html.HiddenFor(m => m.IsNew) %>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-calendar text-primary mr-1"></i>Fecha de procesamiento</label>
            <div class="col-sm-3">
                <%: Html.TextBox("Fecha", Model.Fecha.ToString("yyyy-MM-dd"), new { @class = "form-control", @type = "date" }) %>
                <%: Html.ValidationMessageFor(m => m.Fecha, "", new { @class = "text-danger" }) %>
            </div>
        </div>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-boxes text-primary mr-1"></i>Materia prima</label>
            <div class="col-sm-6">
                <%: Html.DropDownListFor(m => m.CodMateria, Model.MateriaPList, "Seleccione materia prima...", new { @class = "form-control" }) %>
                <%: Html.ValidationMessageFor(m => m.CodMateria, "", new { @class = "text-danger" }) %>
            </div>
        </div>

        <% if (ViewData["CodCamp"] != null) { %>
        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-ship text-primary mr-1"></i>Barco / Campa�a</label>
            <div class="col-sm-6 col-form-label">
                <a href="/Barco/Show/<%: ViewData["MatBarco"] %>" class="btn btn-outline-info btn-sm mr-2">
                    <i class="fas fa-ship mr-1"></i><%: ViewData["BarcoNombre"] %>
                </a>
                <a href="/Campania/Show?codigo=<%: ViewData["CodCamp"] %>" class="btn btn-outline-secondary btn-sm">
                    <i class="fas fa-anchor mr-1"></i>Campa�a #<%: ViewData["CodCamp"] %>
                </a>
            </div>
        </div>
        <% } %>

        <hr />
        <div class="form-group row">
            <div class="col-sm-3"></div>
            <div class="col-sm-5">
                <a href="/LoteProd/" class="btn btn-secondary"><i class="fas fa-times mr-1"></i>Cancelar</a>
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
