<%@ Page Language="C#" AutoEventWireup="true" Async="true" MasterPageFile="~/InnerMaster.master" MaintainScrollPositionOnPostback="true"  CodeFile="repo_rptAllAppMutations.aspx.cs" Inherits="rptAllAppMutations" Title="क्षेत्र निहाय सर्व्हे क्रमांकाची यादी" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<%@ OutputCache Location="None" VaryByParam="None" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server" >
    <script type="text/javascript">
        function checkDate(sender, args) {
            if (sender._selectedDate > new Date()) {
                alert("योग्य  दिनांक  भरा !");
                document.getElementById("<%=txtFromDate.ClientID%>").value = '';
            }
        }

            function checkDateTo(sender, args) {
                if (sender._selectedDate > new Date()) {
                    alert("योग्य  दिनांक  भरा !");
                    document.getElementById("<%=txtToDate.ClientID%>").value = '';
            }
        }

         function functionx(evt) {
             if (evt.charCode > 31 && (evt.charCode < 48 || evt.charCode > 57)) {
                 alert("Allow Only Numbers");
                 return false;
             }
         }
         </script>   
   
        <div>
            <br />
            <asp:Panel ID="Panel8" runat="server" CssClass="all_pnl95">

                    <div class="clear_br">
                        </div>
                <div class="row" >
                      <div class="column_s_wid10">
                        <asp:Label ID="Label27" runat="server" CssClass="form_lbl">गाव : </asp:Label>
                    </div>
                    <div class="column_s_wid10">
                       <asp:DropDownList ID="ddlVillage" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlVillage_SelectedIndexChanged" Width="100px">
                     </asp:DropDownList>
                    </div>
                    <div class="column_18perwomargin">
                       <asp:Label ID="Label26" runat="server" Text="फेरफार पासून" ></asp:Label>
                    </div>
                    <div class="column_womargin">
                        <asp:TextBox ID="txtFromDate" runat="server"   Width="101px"></asp:TextBox>
                         <%--<cc1:CalendarExtender ID="cal_extenderdate" runat="server" TargetControlID="txtFromDate"
                            BehaviorID="CalendarExtendertxtentringDate"
                            PopupButtonID="img1" Format="dd/MM/yyyy" OnClientDateSelectionChanged="checkDate">
                        </cc1:CalendarExtender>--%>

                         &nbsp;</div>
                    <div class="column_womargin">
                        <asp:Label ID="Label29" runat="server" Text="फेरफार पर्यंत" ></asp:Label>
                    </div>
                    <div class="column">
                        <asp:TextBox ID="txtToDate" runat="server"   Width="101px"></asp:TextBox>
                         <%--<cc1:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtToDate"
                            BehaviorID="CalendarExtendertxtentringDate2"
                            PopupButtonID="imgbtnimgdate" Format="dd/MM/yyyy" OnClientDateSelectionChanged="checkDateTo">
                        </cc1:CalendarExtender>--%>

                         &nbsp;</div>
                    <div class="column_womargin">
                        <asp:RequiredFieldValidator ID="rfvddlmut0" runat="server" ControlToValidate="ddlVillage" CssClass="form_lbl" ErrorMessage="गाव निवडा...!!!" InitialValue="--निवडा--" SetFocusOnError="true" ValidationGroup="Valid"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="clear_br">
                </div> 
               

                  <div class="row" >
                    <div class="column_s_wid10">
                        <asp:Label ID="Label1" runat="server" Text="सेवार्थ आयडी" Visible="False" ></asp:Label>
                    </div>
                    <div class="column_s_wid10">
                     <asp:TextBox ID="txtSevarth" runat="server"   Width="101px" Visible="False"></asp:TextBox>
                    </div>
                    <div class="column_womargin">
                      
                        <asp:Button ID="Button3" runat="server" CssClass="form_lbl" Height="39px" OnClick="btnshowreport_Click" Text="Download Excel Report ( Talathi )" ValidationGroup="Valid" />
                      
                    </div>
                    <div class="column_womargin">
                    </div>
                    <div class="column">
                        
                        <asp:Button ID="Button4" runat="server" CssClass="form_lbl" Height="35px" OnClick="Button4_Click" Text="Download Excel Report ( Circle )" />
                        
                    </div>
                    <div class="column_womargin">
                      
                    </div>
                </div>
                <div class="clear_br">
                    <asp:Label ID="Label30" runat="server" Text="फेरफारांचा तपशील बघण्यासाठीच्या सुचना :-</br>१) ODU  मधील फेरफाराचा तपशील बघण्यासाठी ई - फेरफार आज्ञावली मधील अहवाल मेनू मध्ये  ODU  मधून घेतलेल्या  फेरफारांची यादी हा अहवाल बघावा . </br>२) ई - फेरफार मधून घेतलेल्या फेरफाराचा तपशील बघण्यासाठी फेरफार रजिस्टर (संपूर्ण गावाचे अथवा फेरफार नंबर  साठीचे ) बघावे . </br>३) एडिट मधील फेरफाराचा तपशील बघण्यासाठी एडिट मॉडूल मधील फेरफार रजिस्टर बघावे . <br/>४) री - एडिट मधील फेरफाराचा तपशील बघण्यासाठी री - एडिट मॉडूल मधील फेरफार रजिस्टर बघावे ." ForeColor="Red"></asp:Label>
                </div> 
           
                         
                     <br />
                     &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    
                     <br />
                     <br />
                     <asp:Label ID="Label25" runat="server" ></asp:Label>
                <br />
                    
            </asp:Panel>
        </div>
    
</asp:Content>
