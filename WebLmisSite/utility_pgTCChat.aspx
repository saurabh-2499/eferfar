<%@ Page Language="C#" AutoEventWireup="true"  CodeFile="utility_pgTCChat.aspx.cs" Inherits="pgTCChat" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <meta charset="utf-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <meta http-equiv="refresh" content="180" />
    <script src="Javascript/jquery-3.1.1.js"></script>   
    <link href="Style/bootstrap.min.css" rel="stylesheet" />
    <script src="Style/bootstrap.min.js"></script>
    <script src="stylescript/InputCheck.js"></script>
</head>
<body style="text-align: center; background-image: url(Image/bgcontent_aqua.jpg)">
    <script type="text/javascript">
        window.onload = function () {
            document.getElementById("txtMsg").focus();
        };

    </script>
    <form id="form1" runat="server">
        <div class="row">
            <div style="col-lg-12">
                <asp:Label ID="lblHEading" runat="server" Text="ग्राम महसूल अधिकारी व मंडळ अधीकारी यांच्यामधील फेरफारासंबंधी झालेला संवाद" Font-Bold="True" Font-Size="Larger" ForeColor="Maroon"></asp:Label>
            </div>

        </div>
        <div class="row">

            <div class="col-md-3  col-xs-12">
                <asp:Button ID="btnBAck" runat="server" Text="मागे" OnClick="btnBAck_Click"></asp:Button>
            </div>
            <div class="text-right col-md-1 col-sm-2 col-sm-offset-1  col-xs-6">
                <asp:Label ID="Label24" runat="server" CssClass="form_lbl">गाव : </asp:Label>
            </div>
            <div class="text-left col-md-1 col-sm-2 col-xs-6">
                <asp:DropDownList ID="ddlVillage" runat="server" Width="100px" AutoPostBack="True" OnSelectedIndexChanged="ddlVillage_SelectedIndexChanged">
                </asp:DropDownList>
            </div>
            <div class="text-right col-md-1 col-md-offset-1 col-sm-2 col-sm-offset-1 col-xs-6">
                <asp:Label ID="Label1" runat="server" CssClass="form_lbl">फेरफार : </asp:Label>
            </div>
            <div class="text-left col-md-1 col-sm-2 col-xs-6">
                <asp:DropDownList ID="ddlmutno" runat="server"></asp:DropDownList>
            </div>
            <div class="col-md-1 col-md-offset-1   col-xs-12">
                <asp:Button ID="btnOK" runat="server" Text="Show" OnClick="btnOK_Click"></asp:Button>
            </div>
            <div class="col-md-2"></div>


        </div>

        <div class="row">
            <div class="col-lg-9 col-lg-offset-3 col-md-10 col-lg-offset-2 col-xs-11 col-xs-offset-1" style="text-align: left;">
                <asp:Label ID="Label2" runat="server" Text="" Font-Bold="True" ForeColor="Red"></asp:Label>
            </div>
        </div>

        <div class="row">
            <div class="col-lg-9 col-lg-offset-3 col-md-10 col-lg-offset-2 col-xs-11 col-xs-offset-1" style="text-align: left;">
                <asp:Panel ID="pnl1" runat="server" Style="width: 75%; margin-top: 20px; height: 600px; background-color: white;" ScrollBars="Vertical">
                    <div style="width: 100%;">
                        <asp:Label ID="lblmsg" runat="server" Text=""></asp:Label>
                    </div>
                    <div class="col-sm-6 col-sm-offset-3 col-xs-offset-1 col-xs-10">
                        <asp:TextBox ID="txtMsg" runat="server" Height="100px" MaxLength="200" TextMode="MultiLine" Width="100%" Font-Names="Sakal Marathi" BackColor="#CCFFCC" BorderStyle="Inset"></asp:TextBox>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                     
                    </div>
                    <div class="col-sm-3 col-xs-12">
                         <asp:Button ID="btnSave" runat="server" Text="Send" OnClick="btnSave_Click" BorderStyle="Outset" Font-Bold="True" />
                    </div>
                     <br />
                        <br />
                        <br />
                </asp:Panel>
            </div>
        </div>

    </form>

</body>
</html>
