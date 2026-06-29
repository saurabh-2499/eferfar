<%@ Page Title="" Language="C#" MasterPageFile="~/InnerMaster.master" AutoEventWireup="true"  CodeFile="utility_pgKhataRearrangement.aspx.cs" Inherits="utility_pgKhataRearrangement" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
        <style type="text/css" charset="utf-8">
         
          tr:hover { 
   background-color: #fff333;
}
</style>
    <script type="text/javascript">
        function CheckOne(obj) {          
           
            var grid = obj.parentNode.parentNode.parentNode;
            var inputs = grid.getElementsByTagName("input");
            for (var i = 0; i < inputs.length; i++) {
                if (inputs[i].type == "checkbox") {
                    if (obj.checked && inputs[i] != obj && inputs[i].checked) {
                        inputs[i].checked = false;
                    }
                }
            }
        }

        // Get the instance of PageRequestManager.
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        // Add initializeRequest and endRequest
        prm.add_initializeRequest(prm_InitializeRequest);
        prm.add_endRequest(prm_EndRequest);

        // Called when async postback begins
        function prm_InitializeRequest(sender, args) {
            // get the divImage and set it to visible
            var panelProg = $get('divImage');
            panelProg.style.display = '';
            // reset label text
            var lbl = $get('<%= this.lblText.ClientID %>');
            lbl.innerHTML = 'Loading......';
        }

        // Called when async postback ends
        function prm_EndRequest(sender, args) {
            // get the divImage and hide it again
            var panelProg = $get('divImage');
            panelProg.style.display = 'none';
        }
        </script>
      <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
              <div align="center">
              <br />
                  </div>
            <div class="row">
                <div align="center">
                    <asp:Label ID="lblmsg" runat="server" Text="" ></asp:Label>
                   </div>
            </div>
            <br />
    <div class="row" align="center">
            <div align="center" style="width:50%;text-align:center;">
                <asp:Button ID="btnKhataRearrangement" runat="server" Text="खाता क्रमांक पुनर्रचना करणे" CssClass="form_lbl" OnClick="btnKhataRearrangement_Click" />
                </div>

         <div align="center">
              <br />
                </div>
       
        </div>

              <div id="divImage" style="display: none">
                         <div id="blur">

                <asp:Panel ID="Panel3" runat="server" CssClass="PanelPopUp" Style="left: 42%; position: absolute; top: 35%" Width="300" Height="100">
              
                        <img alt="" src="Image/process.gif"  width="200px" height="300px" />
                     <asp:Label ID="lblText" runat="server" Font-Bold="true" ForeColor="White" Font-Size="Medium" Text=""></asp:Label>
                    </asp:Panel>
            </div>
                    </div>  
            </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

