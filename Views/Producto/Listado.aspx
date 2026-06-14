<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/SiteApp.Master" Inherits="System.Web.Mvc.ViewPage<List<WebDemo.Models.ProductoModelViewList>>"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
	Listado  de productos
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <h2>Listado de productos</h2>

    <table>
    <%foreach (var item in Model)
      { %>
                           
                    <tr>
                        <td><%: item.Codigo %></td>
                        <td><%: item.Descripcion %></td>
                      </tr>       
                           <%} %>
    </table>
</asp:Content>
