<%@ Page Language="C#" MasterPageFile="~/Views/Shared/SiteApp.Master" Inherits="System.Web.Mvc.ViewPage" %>

<asp:Content ID="aboutTitle" ContentPlaceHolderID="TitleContent" runat="server">
    Acerca de nosotros
</asp:Content>

<asp:Content ID="aboutContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card shadow mb-4">
        <div class="card-header py-3">
            <h2>Quienes somos (Grupo N°4)</h2> 
        </div>
        <div class="card-body">
            <div class="table-responsive">
                <table class="table table-hover table-bordered mb-0">
                    <thead class="thead-light">
                    <tr>
                        <th>Un capo</th>
                        <th>Otro capo</th>
                        <th>Una capa</th>
                        <th>Este safa</th>
                    </tr>
                </thead>
                <tbody>
                    <td>Alex Villanueva</td>
                    <td>Alejandro Sequeira</td>
                    <td>Agostina Alvarez</td>
                    <td>Mauricio Saldivia</td>
                </tbody>
                </table>

            </div>
        </div>


    </div>
</asp:Content>
