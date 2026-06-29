<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" Async="true"  CodeFile="repo_PgAhwal5Correction.aspx.cs" Inherits="repo_PgAhwal5Correction" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=11.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
        <%-- <center>
             <br />
      <asp:Panel ID="pnl" runat="server" Width="85%" Height="500px" ScrollBars="Vertical" BackColor="#CCCCCC" >
     
        <asp:PlaceHolder ID = "PlaceHolder1" runat="server" />
          </asp:Panel>

         </center>--%>
    <script type="text/javascript">
        function PopUpWindow() {

            var lbltext = document.getElementById("<%=Label1.ClientID%>").innerHTML;
            OpenWindow = window.open("", null, "height=650, width=1100,toolbar=no,scrollbars=yes,menubar=no");
            OpenWindow.document.write(lbltext);
            if (OpenWindow.print()) {
                OpenWindow.close();
            }
        }
    </script>          
    
        <asp:Panel ID="pnl2" runat="server" Height="80%" Style="z-index: 100; left: 9px;
                     top: 43px" Width="100%" BorderStyle="Solid" ScrollBars="Both" Visible="True">
                   <table style="z-index: 100; left: 0px; width: 100%; top: 0px;
                        height: 49px">
                        <tr>
                            <td style="width:10%; height: 83px; vertical-align: top; text-align: left;">
                              &nbsp
                              <asp:Image ID="btnPrint" runat="server" Height="34px" ImageUrl="~/Image/print.JPG" onclick="PopUpWindow()" Visible="True" Width="46px" />
                                &nbsp; &nbsp;&nbsp;</td>
                            <td style="width: 90%; height: 83px;">
                             <asp:Label ID="Label1" runat="server" BackColor="White" Text="Label"  ></asp:Label>
    
                            </td>
                        </tr>
                    </table>
                              
                </asp:Panel>
</asp:Content>

