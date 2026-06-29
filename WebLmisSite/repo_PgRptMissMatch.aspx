<%@ Page Language="C#" AutoEventWireup="true" Async="true" MasterPageFile="~/InnerMaster.master" MaintainScrollPositionOnPostback="true"  CodeFile="repo_PgRptMissMatch.aspx.cs" Inherits="PgRptMissMatch" Title="" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ OutputCache Location="None" VaryByParam="None" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server" >

    <!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">

    

    <link href="CSS/StyleSheet.css" rel="stylesheet" type="text/css" charset="utf-8" />

<body>
   
        <div>
            <br />
            <asp:Panel ID="Panel8" runat="server" CssClass="all_pnl95">
           
                     <div class="row">
                <br /> 
                    <div  >
                        <center>
                        <asp:Label ID="Label24" runat="server" CssClass="form_lbl">फरक असलेला खाता क्रमांक : </asp:Label>
                           <asp:DropDownList ID="ddlVillage" runat="server" Width="131px" AutoPostBack="True" OnSelectedIndexChanged="ddlVillage_SelectedIndexChanged" Height="22px" Font-Size="Medium"  >
                        </asp:DropDownList><br />
                            <asp:Label ID="lblerrkhatakarmanknivda" runat="server" CssClass="form_lbl" ForeColor="Red" Visible="False"></asp:Label>
                            <br />   
                   </center>
                             </div>
                                
                   
                    <div >
                        <center>
                       <asp:Label ID="lblmissmatchNam" runat="server" CssClass="form_lbl" Visible="False">फरक असलेले नाव : </asp:Label>
                        <asp:Label ID="lblMissmatchName" runat="server" CssClass="form_lbl" Visible="False"></asp:Label>
</center>
                    </div>
                        <br/>
                        
                    </div>
            
                
  <div style="width:100%;  ">
       <div style="width: 46%; float:left; margin:1%;">
                <center>
                 <asp:Label ID="Label1" runat="server" CssClass="form_lbl" Visible="False">फॉर्म ७ खाता </asp:Label>
                   </center>
           </div>
        <div style="width: 46%; float:left; margin:1%;">
                <center>
              <asp:Label ID="Label2" runat="server" CssClass="form_lbl" Visible="False">खाता मास्टर </asp:Label>
                   </center>
           </div>
       </div>
                  
             <div style="width:100%;  ">
                
      <div style="width: 46%; float:left; margin:1%; background-color: #A6ACAF;">
            
                <asp:GridView ID="gdvform7khata" runat="server" AutoGenerateColumns="False" CellPadding="1"
                    CssClass="grid"
                    BorderStyle="None" BorderWidth="1px" CellSpacing="3">
                    <FooterStyle />
                    <RowStyle />
                    <PagerStyle VerticalAlign="Top" />
                    <SelectedRowStyle />
                    <HeaderStyle VerticalAlign="Top" />
                    <Columns>
                       <asp:TemplateField HeaderText="सर्वे क्रमांक">
                                 <ItemTemplate>
                                     <asp:Label ID="lblColumn3" runat="server" CssClass="form_lbl" Enabled="true" Text='<%# Eval("ServeyNo") %>'></asp:Label>
                                 </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Center" />
                             </asp:TemplateField>
                        <asp:TemplateField HeaderText="नाव">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn" runat="server" Enabled="true" Text='<%# Eval("fname") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="वडिलांचे नाव">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn1" runat="server" Enabled="true" Text='<%# Eval("mname") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="आडनाव">
                            <ItemTemplate>
                                <asp:Label ID="lblColumn2" runat="server" Enabled="true" Text='<%# Eval("lname") %>'
                                    CssClass="form_lbl"></asp:Label>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>                                                  
                    
                    </Columns>
                    <FooterStyle CssClass="gridfooter" />
                    <PagerStyle CssClass="gridpager" />
                    <SelectedRowStyle CssClass="gridselectdrow" />
                    <HeaderStyle CssClass="gridheader" />
                    <RowStyle CssClass="gridrow" />
                </asp:GridView>

</div>

 
     <div style="width: 46%; float:left; margin: 1%; background-color: #FAD7A0;">
          
                     <asp:GridView ID="gdvholder_detail" runat="server" AutoGenerateColumns="False" BorderStyle="None" BorderWidth="1px" CellPadding="1" CellSpacing="3" CssClass="grid">
                         <FooterStyle />
                         <RowStyle />
                         <PagerStyle VerticalAlign="Top" />
                         <SelectedRowStyle />
                         <HeaderStyle VerticalAlign="Top" />
                         <Columns>
                             
                             <asp:TemplateField HeaderText="नाव">
                                 <ItemTemplate>
                                     <asp:Label ID="lblColumn3" runat="server" CssClass="form_lbl" Enabled="true" Text='<%# Eval("fname") %>'></asp:Label>
                                 </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Center" />
                             </asp:TemplateField>
                             <asp:TemplateField HeaderText="वडिलांचे नाव">
                                 <ItemTemplate>
                                     <asp:Label ID="lblColumn4" runat="server" CssClass="form_lbl" Enabled="true" Text='<%# Eval("mname") %>'></asp:Label>
                                 </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Center" />
                             </asp:TemplateField>
                             <asp:TemplateField HeaderText="आडनाव">
                                 <ItemTemplate>
                                     <asp:Label ID="lblColumn5" runat="server" CssClass="form_lbl" Enabled="true" Text='<%# Eval("lname") %>'></asp:Label>
                                 </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Center" />
                             </asp:TemplateField>
                         </Columns>
                         <FooterStyle CssClass="gridfooter" />
                         <PagerStyle CssClass="gridpager" />
                         <SelectedRowStyle CssClass="gridselectdrow" />
                         <HeaderStyle CssClass="gridheader" />
                         <RowStyle CssClass="gridrow" />
                     </asp:GridView>
</div>

</div>

                   <div class="clear_br">
                    <br />
                </div>
       
             
                         
              
                    
            </asp:Panel>
        </div>
    
</body>
</html></asp:Content>
