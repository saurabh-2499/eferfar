<%@ Page Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true" Async="true"  CodeFile="repo_8aDemand.aspx.cs" Inherits="repo_8aDemand" Title="गाव नमुना आठ-अ" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">   

    <style type="text/css" charset="utf-8">
         
        
  .blinking{
    animation:blinkingText 0.8s infinite;
}
@keyframes blinkingText{
    0%{     color: #000;   background-color:yellow; }
    20%{    color: transparent; }
    40%{    color: white;background-color:blue; }
    60%{    color:transparent;  }
    80%{   color: yellow;    background-color:red;}
}


</style>

    
      <script type="text/javascript">        

          function PopUpWindow() {

              var lbltext = document.getElementById("<%=Label3.ClientID%>").innerHTML;
            OpenWindow = window.open("", null, "height=650, width=1100,toolbar=no,scrollbars=yes,menubar=no");
            OpenWindow.document.write(lbltext);
            if (OpenWindow.print()) {
                OpenWindow.close();
            }


        }


   


    </script>

    <asp:Panel ID="pnl2" runat="server" Height="80%" Style="z-index: 100; left: 9px; top: 43px"
        Width="100%" BorderStyle="Solid" ScrollBars="Both" Visible="False">
        <table style="z-index: 100; left: 0px; width: 100%; top: 0px; height: 49px">
            <tr>
                <td style="width: 10%; height: 83px; vertical-align: top; text-align: left;">&nbsp</td>
                <td style="width: 90%; height: 83px;">
                      <div class="column_margin5p ">
                        <asp:Label ID="Label24" runat="server" CssClass="form_lbl">गाव : </asp:Label>
                    </div> <asp:DropDownList ID="ddlVillage" runat="server" Width="100px" AutoPostBack="True" OnSelectedIndexChanged="ddlVillage_SelectedIndexChanged"  >
                        </asp:DropDownList><br /><br />   <asp:RequiredFieldValidator ID="rfvddlmut" runat="server" ControlToValidate="ddlVillage" InitialValue="--निवडा--" SetFocusOnError="true"
                                                    CssClass="form_lbl" ErrorMessage="गाव निवडा...!!!" ValidationGroup="Valid" ></asp:RequiredFieldValidator>
                    <asp:Label ID="lblErrorMSG" runat="server" ForeColor="#FF3300"></asp:Label>
                </td>
            </tr>
          <%-- <tr>
                <td style="width: 10%; height: 83px; vertical-align: top; text-align: left;">&nbsp;</td>
                <td style="width: 90%; height: 83px;">
                    <asp:RadioButtonList ID="rdbLandType" runat="server" AutoPostBack="true" Font-Bold="True" Font-Size="Large" OnSelectedIndexChanged="rdbLandType_SelectedIndexChanged" RepeatDirection="Horizontal" Width="182px">
                        <asp:ListItem Selected="True" Value="कृषिक">कृषिक</asp:ListItem>
                        <asp:ListItem>अकृषिक</asp:ListItem>
                    </asp:RadioButtonList>
                    <asp:Label ID="lblErrorMSG" runat="server" ForeColor="#FF3300"></asp:Label>
                </td>
            </tr>--%>
            <tr>
                <td style="width: 10%; height: 83px; vertical-align: top; text-align: left;">&nbsp;
                    <asp:Image ID="btnPrint" runat="server" Height="34px" ImageUrl="~/Image/print.JPG" onclick="PopUpWindow()" Visible="False" Width="46px" />
                    &nbsp;<br /> &nbsp;&nbsp;&nbsp;<asp:ImageButton ID="btnExportToExcel" runat="server" Height="52px" ImageUrl="~/Image/excel.png" OnClick="btnExportToExcel_Click" Width="50px" />
                </td>
                <td style="width: 90%; height: 83px;">
                    <asp:Label ID="Label3" runat="server" BackColor="White" Text="Label"></asp:Label>
                </td>
            </tr>
        </table>

    </asp:Panel>

    <asp:Panel runat="server" ID="pnl1" Width="100%" Visible="False">



        <table width="100%">



            <tr>
                <td style="width: 100px"></td>
                <td style="width: 100px"></td>
                <td style="width: 100px"></td>
                <td style="width: 100px"></td>
                <td style="width: 100px"></td>
                <td style="width: 100px"></td>
                <td align="center" colspan="7">
                    <asp:Label ID="Label14" runat="server" Font-Bold="True" Font-Size="X-Large"
                        Height="24px" Text="गाव नमुना आठ-अ" Width="223px" CssClass="HeadingFont"></asp:Label></td>
                <td style="width: 100px"></td>
                <td style="width: 365px"></td>
                <td style="width: 100px"></td>
                <td style="width: 100px"></td>
            </tr>
            <tr>
                <td style="width: 100px"></td>
                <td style="width: 100px"></td>
                <td style="width: 100px"></td>
                <td style="width: 100px"></td>
                <td style="width: 100px;"></td>
                <td style="width: 100px"></td>
                <td align="center" colspan="7">
                    <asp:Label ID="Label37" runat="server" Font-Bold="True" Font-Size="X-Large" CssClass="TitleFont"
                        Height="25px" Text="धारण जमिनींची नोंदवही" Width="415px"></asp:Label></td>
                <td style="width: 100px"></td>
                <td style="width: 365px;"></td>
                <td style="width: 100px"></td>
                <td style="width: 100px"></td>
            </tr>
            <tr>
                <td style="width: 100px; height: 23px;"></td>
                <td style="width: 100px; height: 23px;"></td>
                <td style="width: 100px; height: 23px;"></td>
                <td style="width: 100px; height: 23px;"></td>
                <td style="width: 100px; height: 23px;"></td>
                <td style="width: 100px; height: 23px;"></td>
                <td style="width: 100px; height: 23px;"></td>
                <td style="width: 100px; height: 23px;"></td>
                <td style="width: 100px; height: 23px;"></td>
                <td style="width: 100px; height: 23px;"></td>
                <td style="width: 100px; height: 23px;"></td>
                <td style="width: 100px; height: 23px;"></td>
                <td style="width: 100px; height: 23px;"></td>
                <td style="width: 100px; height: 23px;"></td>
                <td style="width: 365px; height: 23px;"></td>
                <td style="width: 100px; height: 23px;"></td>
                <td style="width: 100px; height: 23px;"></td>
            </tr>
            <tr>
                <td style="width: 100px"></td>
                <td style="width: 100px"></td>
                <td style="width: 100px"></td>
                <td style="width: 100px"></td>
                <td style="width: 100px"></td>
                <td style="width: 100px"></td>
                <td style="width: 100px"></td>
                <td style="width: 100px"></td>
                <td style="width: 100px"></td>
                <td colspan="3"></td>
                <td style="width: 100px"></td>
                <td style="width: 100px"></td>
                <td style="width: 365px"></td>
                <td style="width: 100px"></td>
                <td style="width: 100px"></td>
            </tr>
            <tr>
                <td style="width: 100px"></td>
                <td style="width: 100px"></td>
                <td style="width: 100px"></td>
                <td style="width: 100px"></td>
                <td style="width: 100px"></td>
                <td style="width: 100px"></td>
                <td style="width: 100px"></td>
                <td style="width: 100px"></td>
                <td style="width: 100px">
                    <asp:Label ID="Label1" runat="server" Height="21px" Text="नाव " Width="58px" CssClass="LabelFont"></asp:Label></td>
                <td colspan="3">
                    <asp:DropDownList ID="ddlName" runat="server" Width="254px" AutoPostBack="True" OnSelectedIndexChanged="ddlName_SelectedIndexChanged1" CssClass="DropDownFont">
                        <asp:ListItem></asp:ListItem>
                    </asp:DropDownList></td>
                <td style="width: 100px"></td>
                <td style="width: 100px"></td>
                <td style="width: 365px"></td>
                <td style="width: 100px"></td>
                <td style="width: 100px"></td>
            </tr>
            <tr>
                <td colspan="4"></td>
                <td style="width: 100px"></td>
                <td style="width: 100px"></td>
                <td style="width: 100px"></td>
                <td style="width: 100px"></td>
                <td style="width: 100px">
                    <asp:Label ID="Label2" runat="server" Height="21px" Text="खाते क्रमांक" Width="70px" CssClass="LabelFont"></asp:Label></td>
                <td colspan="3">
                    <asp:DropDownList ID="ddlKhata_no" runat="server" Width="132px" AutoPostBack="True" OnSelectedIndexChanged="ddlKhata_no_SelectedIndexChanged" CssClass="DropDownFont">
                        <asp:ListItem></asp:ListItem>
                    </asp:DropDownList></td>
                <td style="width: 100px"></td>
                <td colspan="4">&nbsp;<asp:Button ID="btnShow" runat="server" OnClick="btnShow_Click" Text="गाव नमुना" CssClass="form_lbl" OnClientClick="showDiv();" />
                    &nbsp;
                &nbsp; &nbsp;
                
               
                  
                </td>
            </tr>
            <tr>
                <td colspan="17" style="height: 62px" align="center">
                 </td>

            </tr>
        </table>
    </asp:Panel>  



    <asp:HiddenField ID="hfKhata_no" runat="server" />

    <asp:HiddenField ID="hfFname" runat="server" OnValueChanged="HiddenField1_ValueChanged" />
    <asp:HiddenField ID="hfMname" runat="server" />
    <asp:HiddenField ID="hfLname" runat="server" />

    <asp:HiddenField ID="hf3" runat="server" />

</asp:Content>

