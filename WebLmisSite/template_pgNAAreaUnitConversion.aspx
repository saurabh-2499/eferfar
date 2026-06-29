<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true"  CodeFile="template_pgNAAreaUnitConversion.aspx.cs" Inherits="pgNAAreaUnitConversion" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
    <div style="text-align:center;">

           <asp:Panel ID="Panel10" runat="server" Height="100px">                 
                    
                    <center>
                        <asp:Label ID="Label1" runat="server" Text="हे.आर.चौ.मी. एकक असलेले NA ७/१२ आर.चौ.मी. एकक मध्ये सामाविष्ठ करणे" Font-Bold="True" Font-Size="Large" ForeColor="#FF9933"></asp:Label>
                        <br />
                        <br />
                        <asp:Label ID="lblVillage" runat="server" Text="गाव निवडा :" Font-Bold="true" CssClass="form_lbl"></asp:Label>
                        <asp:DropDownList ID="ddlVillage" Height="25px" runat="server"  CssClass="form_lbl" AutoPostBack="false">
                        </asp:DropDownList> 
                        <br />
                        <br />
        <br />
                        </center>
                        </asp:Panel>
        <br />
        <asp:Button ID="btnConvert" runat="server" Text=" एकक आर.चौ.मी. मध्ये सामाविष्ठ करा " OnClick="btnConvert_Click" />
    </div>
              </ContentTemplate>        
    </asp:UpdatePanel>


     <asp:UpdateProgress ID="UpdateProgress1" AssociatedUpdatePanelID="UpdatePanel1" runat="server" >
                    <ProgressTemplate>                                               
                   <div id="blur" >
               
                         <asp:Panel ID="PanelProgress" runat="server" CssClass="PanelPopUp" Style="left: 42%;  position: absolute; top: 35%" Width="300" Height="100">
                             <br />
                                         <img src="Image/process.gif"   width="200px" height="300px"/>
                         <br />
                         <br />
                        <br />
                        
                    </asp:Panel> 
                       </div>                          
                    </ProgressTemplate>
                </asp:UpdateProgress> 
</asp:Content>

