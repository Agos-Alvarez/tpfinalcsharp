<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/SiteApp.Master" Inherits="System.Web.Mvc.ViewPage<List<WebDemo.Models.ActaInspModelViewList>>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Actas de Infracciones
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<%
    var page       = (int)(ViewData["Page"]       ?? 1);
    var totalPages = (int)(ViewData["TotalPages"] ?? 1);
    var total      = (int)(ViewData["Total"]      ?? 0);
%>
<div class="d-sm-flex align-items-center justify-content-between mb-4">
    <h1 class="h3 mb-0 text-gray-800"><i class="fas fa-file-alt text-primary mr-2"></i>Actas de Infracciones</h1>
    <div>
        <a href="/ActaInsp/Listado" class="btn btn-success shadow-sm mr-2">
            <i class="fas fa-list fa-sm mr-1"></i>Listado avanzado
        </a>
        <a href="/ActaInsp/Create" class="btn btn-primary shadow-sm">
            <i class="fas fa-plus fa-sm mr-1"></i>Nueva acta
        </a>
    </div>
</div>

<div class="card shadow mb-4">
    <div class="card-header py-3">
        <h6 class="m-0 font-weight-bold text-primary">Listado de Actas</h6>
    </div>
    <div class="card-body">
        <div class="table-responsive">
            <table class="table table-hover table-bordered mb-0">
                <thead class="thead-light">
                    <tr>
                        <th>Cod.</th>
                        <th>Fecha</th>
                        <th>Campana</th>
                        <th>Inspector</th>
                        <th>Observaciones</th>
                        <th class="text-right">Importe</th>
                        <th class="text-center">Estado</th>
                        <th class="text-center">Acciones</th>
                    </tr>
                </thead>
                <tbody>
                    <% if (Model != null && Model.Count > 0)
                       {
                           foreach (var item in Model)
                           { %>
                    <tr class="<%= item.Anulada ? "table-secondary" : "" %>">
                        <td><%: item.Codigo %></td>
                        <td><%: item.Fecha %></td>
                        <td>
                            <a href="/Campania/Show?codigo=<%: item.CodCamp %>" class="text-primary">
                                <i class="fas fa-external-link-alt mr-1"></i><%: item.Campania %>
                            </a>
                        </td>
                        <td><%: item.Inspector %></td>
                        <td><%: item.Observaciones %></td>
                        <td class="text-right">$ <%: item.Importe.ToString("N2") %></td>
                        <td class="text-center">
                            <% if (item.Anulada) { %>
                                <span class="badge badge-secondary">Anulada</span>
                            <% } else { %>
                                <span class="badge badge-danger">Vigente</span>
                            <% } %>
                        </td>
                        <td class="text-center">
                            <a href="/ActaInsp/Show?codigo=<%: item.Codigo %>" class="btn btn-info btn-sm" title="Editar">
                                <i class="fas fa-edit"></i>
                            </a>
                        </td>
                    </tr>
                    <%     }
                       }
                       else
                       { %>
                    <tr>
                        <td colspan="8" class="text-center text-muted py-4">
                            <i class="fas fa-inbox fa-2x d-block mb-2"></i>No hay actas registradas
                        </td>
                    </tr>
                    <% } %>
                </tbody>
            </table>
        </div>

        <div class="d-flex flex-wrap align-items-center justify-content-between mt-3">
            <div class="text-muted small">
                <i class="fas fa-info-circle mr-1"></i>
                Total: <%= total %> acta(s) - Pagina <%= page %> de <%= totalPages %>
            </div>
            <% if (totalPages > 1) { %>
            <nav>
                <ul class="pagination pagination-sm mb-0">
                    <li class="page-item <%= page <= 1 ? "disabled" : "" %>">
                        <a class="page-link" href="/ActaInsp/?page=1"><i class="fas fa-angle-double-left"></i></a>
                    </li>
                    <li class="page-item <%= page <= 1 ? "disabled" : "" %>">
                        <a class="page-link" href="/ActaInsp/?page=<%= page - 1 %>"><i class="fas fa-angle-left"></i></a>
                    </li>
                    <%
                        int from = Math.Max(1, page - 2);
                        int to   = Math.Min(totalPages, page + 2);
                        for (int p = from; p <= to; p++) { %>
                    <li class="page-item <%= p == page ? "active" : "" %>">
                        <a class="page-link" href="/ActaInsp/?page=<%= p %>"><%= p %></a>
                    </li>
                    <% } %>
                    <li class="page-item <%= page >= totalPages ? "disabled" : "" %>">
                        <a class="page-link" href="/ActaInsp/?page=<%= page + 1 %>"><i class="fas fa-angle-right"></i></a>
                    </li>
                    <li class="page-item <%= page >= totalPages ? "disabled" : "" %>">
                        <a class="page-link" href="/ActaInsp/?page=<%= totalPages %>"><i class="fas fa-angle-double-right"></i></a>
                    </li>
                </ul>
            </nav>
            <% } %>
        </div>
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
