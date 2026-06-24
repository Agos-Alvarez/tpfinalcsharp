<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/SiteApp.Master" Inherits="System.Web.Mvc.ViewPage<WebDemo.Models.BarcoModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Actualizar barco
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<%
    List<WebDemo.Models.BarcoTripulanteViewItem> tripulacion;
    if (ViewData["Tripulacion"] != null)
        tripulacion = (List<WebDemo.Models.BarcoTripulanteViewItem>)ViewData["Tripulacion"];
    else
        tripulacion = new List<WebDemo.Models.BarcoTripulanteViewItem>();

    List<System.Web.Mvc.SelectListItem> disponibles;
    if (ViewData["TripulantesDisponibles"] != null)
        disponibles = (List<System.Web.Mvc.SelectListItem>)ViewData["TripulantesDisponibles"];
    else
        disponibles = new List<System.Web.Mvc.SelectListItem>();
%>

<%-- CARD 1: Datos del barco --%>
<div class="card shadow mb-4">
    <div class="card-header py-3 d-flex align-items-center">
        <h5 class="m-0 font-weight-bold text-primary"><i class="fas fa-edit mr-2"></i>Datos de Barco</h5>
    </div>
    <div class="card-body">
    <% using (Html.BeginForm("Update", "Barco", FormMethod.Post)) { %>
        <%: Html.ValidationSummary("Verificar Barco no actualizado.") %>
        <%: Html.HiddenFor(m => m.Matricula) %>
        <%: Html.HiddenFor(m => m.IsNew) %>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-hashtag text-primary mr-1"></i>Matr&iacute;cula</label>
            <div class="col-sm-5">
                <%: Html.TextBoxFor(m => m.Matricula, new { @class = "form-control", @readonly = "readonly" }) %>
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
                <%: Html.TextBoxFor(m => m.AnioCrea, new { @class = "form-control", @type = "number", @min = "1900", @max = "2100" }) %>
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

<%-- CARD 2: Tripulacion --%>
<div class="card shadow mb-4">
    <div class="card-header py-3">
        <h6 class="m-0 font-weight-bold text-primary"><i class="fas fa-users mr-2"></i>Tripulaci&oacute;n asignada</h6>
    </div>
    <div class="card-body">
        <div class="table-responsive">
            <table class="table table-hover table-bordered mb-0">
                <thead class="thead-light">
                    <tr>
                        <th>CUIL</th>
                        <th>Tripulante</th>
                        <th>Desde</th>
                        <th>Hasta</th>
                        <th class="text-center">Acciones</th>
                    </tr>
                </thead>
                <tbody>
                    <% if (tripulacion.Count > 0) { %>
                    <% foreach (var t in tripulacion) { %>
                    <tr>
                        <td><%: t.CuilTripulante %></td>
                        <td><%: t.NombreTripulante %></td>
                        <td><%: t.FDesde.ToString("dd/MM/yyyy") %></td>
                        <td>
                            <% if (t.FHasta.HasValue) { %>
                                <%: t.FHasta.Value.ToString("dd/MM/yyyy") %>
                            <% } else { %>
                                -
                            <% } %>
                        </td>
                        <td class="text-center">
                            <a href="/Barco/QuitarTripulante?matBarco=<%: t.MatBarco %>&cuilTripulante=<%: t.CuilTripulante %>&fDesde=<%: t.FDesdeStr %>"
                               class="btn btn-danger btn-sm" title="Quitar"
                               onclick="return confirm('Quitar tripulante del barco?');">
                                <i class="fas fa-user-minus"></i>
                            </a>
                        </td>
                    </tr>
                    <% } %>
                    <% } else { %>
                    <tr>
                        <td colspan="5" class="text-center text-muted py-3">
                            <i class="fas fa-inbox fa-2x d-block mb-2"></i>Sin tripulantes asignados
                        </td>
                    </tr>
                    <% } %>
                </tbody>
            </table>
        </div>

        <hr />
        <h6 class="font-weight-bold text-primary mt-3"><i class="fas fa-user-plus mr-2"></i>Asignar tripulante</h6>
        <% using (Html.BeginForm("AsignarTripulante", "Barco", FormMethod.Post)) { %>
            <%: Html.Hidden("matBarco", Model.Matricula) %>
            <div class="form-group row">
                <label class="col-sm-3 col-form-label">Tripulante</label>
                <div class="col-sm-5">
                    <select name="cuilTripulante" class="form-control">
                        <% foreach (var op in disponibles) { %>
                        <option value="<%: op.Value %>"><%: op.Text %></option>
                        <% } %>
                    </select>
                </div>
            </div>
            <div class="form-group row">
                <label class="col-sm-3 col-form-label">Fecha desde</label>
                <div class="col-sm-5">
                    <input type="date" name="fDesde" class="form-control" />
                </div>
            </div>
            <div class="form-group row">
                <label class="col-sm-3 col-form-label">Fecha hasta <small class="text-muted">(opcional)</small></label>
                <div class="col-sm-5">
                    <input type="date" name="fHasta" class="form-control" />
                </div>
            </div>
            <div class="form-group row">
                <div class="col-sm-3"></div>
                <div class="col-sm-5">
                    <button type="submit" class="btn btn-success">
                        <i class="fas fa-user-plus mr-1"></i>Asignar
                    </button>
                </div>
            </div>
        <% } %>
    </div>
</div>

<script src="/Content/js/sweetalert2.js"></script>
<script type="text/javascript">
    <% if (TempData["Success"] != null) { %>
    window.setTimeout(function () {
        Swal.fire({
            type: "success",
            title: "Operacion exitosa",
            text: "<%: TempData["Success"] %>",
            confirmButtonColor: "#4e73df",
            confirmButtonText: "Aceptar",
            timer: 3000,
            timerProgressBar: true
        });
    }, 100);
    <% } %>
    <% if (TempData["Error"] != null) { %>
    window.setTimeout(function () {
        Swal.fire({
            type: "error",
            title: "Error",
            text: "<%: TempData["Error"] %>",
            confirmButtonColor: "#e74a3b",
            confirmButtonText: "Cerrar"
        });
    }, 100);
    <% } %>
</script>
</asp:Content>
