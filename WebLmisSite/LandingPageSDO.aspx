<%@ Page Title="" Language="C#" MasterPageFile="~/SDOMaster.master" AutoEventWireup="true" CodeFile="LandingPageSDO.aspx.cs" Inherits="LandingPageSDO" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <div class="workarea">
        <div class="container pt-5">
            <div class="row mt-5 mb-5">
                <div class="col-md-12">
                    <h2 class="hedline">Please Select Taluka</h2>
                </div>
            </div>

            <div class="row mt-5 mb-5">
                <div class="col-md-6">
                    <div class="form-group">
                         <asp:Label ID="Label1" runat="server" CssClass="lbl1" Text="जिल्हा"></asp:Label>
                        <asp:DropDownList ID="ddlDistrict" runat="server" AutoPostBack="true" CssClass="form-control" OnSelectedIndexChanged="ddlDistrict_SelectedIndexChanged"></asp:DropDownList>
                    </div>
                </div>
                <div class="col-md-6">
                    <div class="form-group">
                        <asp:Label ID="Label2" runat="server" CssClass="lbl1" Text="तालुका"></asp:Label>
                        <asp:DropDownList ID="ddlTaluka" runat="server" AutoPostBack="true" CssClass="form-control" OnSelectedIndexChanged="ddlTaluka_SelectedIndexChanged"></asp:DropDownList>
                    </div>
                </div>
            </div>
        </div>
    </div>

    
</asp:Content>

