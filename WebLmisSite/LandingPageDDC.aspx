<%@ Page Title="" Language="C#" MasterPageFile="~/DDCMaster.master" AutoEventWireup="true" CodeFile="LandingPageDDC.aspx.cs" Inherits="LandingPageDDC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <div class="workarea">
        <div class="container mt-5">
            <div class="row mt-5 mb-5">
                <div class="col-md-12">
                    <h2 class="hedline">Please Select Taluka</h2>
                </div>
            </div>
            <div class="row mt-2">
                <div class="col-md-6">
                    <div class="form-group">
                        <asp:Label ID="Label1"  CssClass="lbl1" runat="server" Text="जिल्हा"></asp:Label>
                        <asp:DropDownList ID="ddlDistrict" runat="server" AutoPostBack="true" CssClass="form-control" OnSelectedIndexChanged="ddlDistrict_SelectedIndexChanged"></asp:DropDownList>
                    </div>
                </div>
                <div class="col-md-6">
                    <div class="form-group">
                        <asp:Label ID="Label2" runat="server"  CssClass="lbl1" Text="तालुका"></asp:Label>
                        <asp:DropDownList ID="ddlTaluka" runat="server"   AutoPostBack="true"  CssClass="form-control" OnSelectedIndexChanged="ddlTaluka_SelectedIndexChanged"> </asp:DropDownList>
                    </div>
                </div>
            </div>
        </div>
    </div>


      <table align="left" style="width: 100%; float: right">
        <tr>
            <td style="width: 232px">&nbsp;</td>
            <td style="width: 120px">&nbsp;</td>
            <td style="width: 223px">&nbsp;</td>
            <td style="width: 130px">&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td style="width: 232px">&nbsp;</td>
            <td style="width: 120px">&nbsp;</td>
            <td style="width: 223px">&nbsp;</td>
            <td style="width: 130px">&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td style="width: 232px">&nbsp;</td>
            <td style="width: 120px">&nbsp; </td>
            <td style="width: 223px">
                
            </td>
            <td style="width: 130px"> </td>
            <td>
                
            </td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td style="width: 232px">&nbsp;</td>
            <td style="width: 120px">&nbsp;</td>
            <td style="width: 223px">&nbsp;</td>
            <td style="width: 130px">&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td style="width: 232px">&nbsp;</td>
            <td style="width: 120px">&nbsp;</td>
            <td style="width: 223px">&nbsp;</td>
            <td style="width: 130px">&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td style="width: 232px">&nbsp;</td>
            <td style="width: 120px">&nbsp;</td>
            <td style="width: 223px">&nbsp;</td>
            <td style="width: 130px">&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td style="width: 232px">&nbsp;</td>
            <td style="width: 120px">&nbsp;</td>
            <td style="width: 223px">&nbsp;</td>
            <td style="width: 130px">&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td style="width: 232px">&nbsp;</td>
            <td style="width: 120px">&nbsp;</td>
            <td style="width: 223px">&nbsp;</td>
            <td style="width: 130px">&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
    </table>

</asp:Content>

