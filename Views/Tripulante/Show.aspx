<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/SiteApp.Master"
    Inherits="System.Web.Mvc.ViewPage<WebDemo.Models.TripulanteModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Actualizar tripulante
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<div class="card shadow mb-4">
    <div class="card-header py-3 d-flex align-items-center">
        <h5 class="m-0 font-weight-bold text-primary"><i class="fas fa-edit mr-2"></i>Datos de Tripulante</h5>
    </div>
    <div class="card-body">
    <% using (Html.BeginForm("Update", "Tripulante", FormMethod.Post)) { %>
        <%: Html.ValidationSummary("Verificar Tripulante no actualizado.") %>
        <%: Html.HiddenFor(m => m.Cuil) %>
        <%: Html.HiddenFor(m => m.IsNew) %>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-id-card text-primary mr-1"></i>CUIL</label>
            <div class="col-sm-5">
                <%: Html.TextBoxFor(m => m.Cuil, new { @class = "form-control", @readonly = "readonly" }) %>
            </div>
        </div>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-user text-primary mr-1"></i>Apellido</label>
            <div class="col-sm-5">
                <%: Html.TextBoxFor(m => m.Apellido, new { @class = "form-control" }) %>
                <%: Html.ValidationMessageFor(m => m.Apellido, "", new { @class = "text-danger" }) %>
            </div>
        </div>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-user text-primary mr-1"></i>Nombres</label>
            <div class="col-sm-5">
                <%: Html.TextBoxFor(m => m.Nombres, new { @class = "form-control" }) %>
                <%: Html.ValidationMessageFor(m => m.Nombres, "", new { @class = "text-danger" }) %>
            </div>
        </div>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label"><i class="fas fa-map-pin text-primary mr-1"></i>Dirección</label>
            <div class="col-sm-5">
                <%: Html.TextBoxFor(m => m.Direccion, new { @class = "form-control" }) %>
                <%: Html.ValidationMessageFor(m => m.Direccion, "", new { @class = "text-danger" }) %>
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
        <div class="form-group row">
            <label class="col-sm-3 col-form-label">
                <i class="fas fa-anchor text-primary mr-1"></i>Capitán
            </label>
            <div class="col-sm-5 d-flex align-items-center">
                <%: Html.CheckBoxFor(m => m.EsCapitan) %>
                <span class="ml-2 text-muted small">Marcar si este tripulante es capitán de barco</span>
            </div>
        </div>

        <div class="form-group row">
            <label class="col-sm-3 col-form-label">
                <i class="fas fa-anchor text-primary mr-1"></i>Capitán
            </label>
            <div class="col-sm-5 d-flex align-items-center">
                <%: Html.CheckBoxFor(m => m.EsCapitan) %>
                <span class="ml-2 text-muted small">Marcar si este tripulante es capitán de barco</span>
            </div>
        </div>

        <hr />
        <div class="form-group row">
            <div class="col-sm-3"></div>
            <div class="col-sm-5">
                <a href="/Tripulante/" class="btn btn-secondary"><i class="fas fa-times mr-1"></i>Cancelar</a>
                <button type="submit" class="btn btn-primary"><i class="fas fa-save mr-1"></i>Guardar</button>
            </div>
        </div>
    <% } %>
    <hr class="my-4" />
        <h5 class="font-weight-bold text-primary mb-3"><i class="fas fa-ship mr-2"></i>Historial de Campa&ntilde;as</h5>
        
        <div class="table-responsive">
            <table class="table table-bordered table-hover shadow-sm">
                <thead class="thead-light">
                    <tr>
                        <th>Barco</th>
                        <th>Campa&ntilde;a (C&oacute;d)</th>
                        <th>Fecha Desde</th>
                        <th>Fecha Hasta</th>
                    </tr>
                </thead>
                <tbody>
                    <% if (Model.HistorialCampanias != null && Model.HistorialCampanias.Count > 0) { %>
                        <% foreach(var camp in Model.HistorialCampanias) { %>
                            <tr>
                                <td class="font-weight-bold"><%= camp.NombreBarco %></td>
                                <td><%= camp.CodigoCampania.HasValue ? camp.CodigoCampania.Value.ToString() : "N/A" %></td>
                                <td><%= camp.FechaDesde.ToString("dd/MM/yyyy") %></td>
                                <td>
                                    <% if (camp.FechaHasta.HasValue) { %>
                                        <%= camp.FechaHasta.Value.ToString("dd/MM/yyyy") %>
                                    <% } else { %>
                                        <span class="badge badge-success">En curso</span>
                                    <% } %>
                                </td>
                            </tr>
                        <% } %>
                    <% } else { %>
                        <tr>
                            <td colspan="4" class="text-center text-muted py-3">
                                <i class="fas fa-info-circle mr-1"></i>El tripulante no registra campa&ntilde;as.
                            </td>
                        </tr>
                    <% } %>
                </tbody>
            </table>
        </div>
    </div>
</div>
<script src="/Content/js/sweetalert2.js"></script>
</asp:Content>