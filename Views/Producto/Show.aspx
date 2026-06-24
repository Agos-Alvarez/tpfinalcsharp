<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/SiteApp.Master" Inherits="System.Web.Mvc.ViewPage<WebDemo.Models.ProductoModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Editar producto
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<div class="card shadow mb-4">
    <div class="card-header py-3">
        <h5 class="m-0 font-weight-bold text-primary">
            <i class="fas fa-box mr-2"></i>Producto #<%: Model.Codigo %>
        </h5>
    </div>
    <div class="card-body">
    <% using (Html.BeginForm("Update", "Producto", FormMethod.Post)) { %>
        <%: Html.ValidationSummary("Verificar datos ingresados.") %>
        <%: Html.HiddenFor(m => m.Codigo) %>
        <%: Html.HiddenFor(m => m.IsNew) %>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-industry text-primary mr-1"></i>Lote de produccion</label>
            <div class="col-sm-6">
                <%: Html.DropDownListFor(m => m.CodLote, Model.LotesList, "Seleccione lote...", new { @class = "form-control" }) %>
                <%: Html.ValidationMessageFor(m => m.CodLote, "", new { @class = "text-danger" }) %>
            </div>
        </div>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-tag text-primary mr-1"></i>Descripcion</label>
            <div class="col-sm-6">
                <%: Html.TextBoxFor(m => m.Descripcion, new { @class = "form-control", @maxlength = "80" }) %>
                <%: Html.ValidationMessageFor(m => m.Descripcion, "", new { @class = "text-danger" }) %>
            </div>
        </div>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-weight-hanging text-primary mr-1"></i>Contenido (kg/unid)</label>
            <div class="col-sm-3">
                <%: Html.TextBoxFor(m => m.Contenido, new { @class = "form-control", @type = "number", @step = "0.01", @min = "0" }) %>
                <%: Html.ValidationMessageFor(m => m.Contenido, "", new { @class = "text-danger" }) %>
            </div>
        </div>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-dollar-sign text-primary mr-1"></i>Precio ($)</label>
            <div class="col-sm-3">
                <%: Html.TextBoxFor(m => m.Precio, new { @class = "form-control", @type = "number", @step = "0.01", @min = "0" }) %>
                <%: Html.ValidationMessageFor(m => m.Precio, "", new { @class = "text-danger" }) %>
            </div>
        </div>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-cubes text-primary mr-1"></i>Stock (unidades)</label>
            <div class="col-sm-3">
                <%: Html.TextBoxFor(m => m.Stock, new { @class = "form-control", @type = "number", @step = "1", @min = "0" }) %>
                <%: Html.ValidationMessageFor(m => m.Stock, "", new { @class = "text-danger" }) %>
            </div>
        </div>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-toggle-on text-primary mr-1"></i>Disponible</label>
            <div class="col-sm-5 d-flex align-items-center">
                <%: Html.CheckBoxFor(m => m.Disponible, new { @id = "chkDisponible" }) %>
                <label for="chkDisponible" class="mb-0 ml-2 text-muted" style="font-size:0.9rem;">El producto esta disponible para la venta</label>
            </div>
        </div>

        <hr />
        <div class="form-group row">
            <div class="col-sm-3"></div>
            <div class="col-sm-5">
                <a href="/Producto/" class="btn btn-secondary"><i class="fas fa-times mr-1"></i>Cancelar</a>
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
        Swal.fire({ type: "success", title: "Exito", text: "<%: TempData["Success"] %>",
            confirmButtonColor: "#4e73df", timer: 3000, timerProgressBar: true });
    }, 100);
    <% } %>
</script>
</asp:Content>
