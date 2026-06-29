<%@ Page Language="C#" AutoEventWireup="true" Async="true"  CodeFile="repo_rpt_survey_chk.aspx.cs" Inherits="rpt_survey_chk" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<script type="text/javascript" language="javascript">
function ECTOther()
    {
      // var txt="प्रतिबंधीत सर्व्हे / गट क्रमांक";
        alert(txt+"\n " +document.getElementById("<%=hfRptName.ClientID%>").value +" मध्ये त्रुटी असल्यामुळे जमाबंदी आयुक्त कार्यालय यांचे परिपत्रक क्रमांक/रा.भू.अ.आ.का.४/डे.दु.आ./प्र.क्रमांक १७/२०१४ दि. २३/०७/२०१४ अन्वये हा सर्व्हे क्रमांक इ-फ़ेरफ़ार घेण्यासाठी सध्य: प्रतिबंधीत आहे सबब हा फ़ेरफ़ार या सर्व्हे / गट क्रमांकावर घेता येनार नाही याची नोद घ्यावी !!!");
    }
</script>
<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Survey Check Up</title>
    <style type="text/css" charset="utf-8">
        @media print {
   thead {display: table-header-group;}
   tbody (display: table-footer-group;)
}
</style>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    <asp:Label ID="lbl_error" runat="server" ForeColor="Red" Font-Names="Sakal Marathi"></asp:Label>
     
            <asp:HiddenField ID="hftype" runat="server" />
            
            <asp:HiddenField ID="hfCcode" runat="server" />
            <asp:HiddenField ID="hdfMutno" runat="server" />
            <asp:HiddenField ID="hdfccode" runat="server" />
            <asp:HiddenField ID="hdfMutType" runat="server" />
            <asp:HiddenField ID="hdfMutName" runat="server" />
            <asp:HiddenField ID="hdfuserid" runat="server" />
        <asp:HiddenField ID="hfRptName" runat="server" />
    </div>
    </form>
</body>
</html>
