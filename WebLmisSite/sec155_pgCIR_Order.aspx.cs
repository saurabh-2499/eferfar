using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NIC.WebLMISLibrary;
using System.Data.Common;
using Npgsql;
public partial class pgCIR : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!Page.IsPostBack)
        {
            Cache[Page.Request.FilePath + "page_heading"] = "तहसीलदार यांच्या आदेशाच्या फेरफाराची माहिती भरणे";
        }
         
    }
    protected void rdblCIROptions_SelectedIndexChanged(object sender, EventArgs e)
    {
        ////20-06-2025 as per received mail Regarding changes in e -ferfar by Aurangabad Help desk as per narake maam instructions
        // 1) आदेशाने नवीन ७/१२ व आदेशाने हस्तलिखित नवीन ७/१२ तयार करणे या दोन्ही सुविधा संपूर्णतः बंद करणे.
        ////if (rdblCIROptions.SelectedValue == "1")
        ////{
        ////    Session["option"] = 3;
        ////    Response.Redirect("sec155_pgNew712AddEntryOrder.aspx", false);
        ////    //या सुविधेमध्ये काही सुधारणा होत असुन, तृत ही सुविधा बंद ठेवण्यात आली आहे.
        ////    //आपल्या  जिल्हाच्या सर्वरवर  khata_durusti  हे स्वंतत्र मॉड्युल देण्यात आले आहे .आदेशाने खात्यात दुरुस्तीसाठी सदर यु.आर.एल.(url) चा उपयोग करावा.  
        ////    ////string popupScript = "<script language='javascript'>alert('आपल्या जिल्हाच्या सर्वरवर     khata_durusti    हे स्वंतत्र मॉड्युल देण्यात आले आहे. आदेशाने खात्यात दुरुस्तीसाठी सदर यु.आर.एल.(url)चा उपयोग करावा.');</script>";
        ////    ////ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        ////    ////return;
        ////}

        if (rdblCIROptions.SelectedValue == "1")
        {
            Session["option"] = 3;
            Response.Redirect("sec155_pgNew712AddEntryOrder.aspx", false);
            //या सुविधेमध्ये काही सुधारणा होत असुन, तृत ही सुविधा बंद ठेवण्यात आली आहे.
            //आपल्या  जिल्हाच्या सर्वरवर  khata_durusti  हे स्वंतत्र मॉड्युल देण्यात आले आहे .आदेशाने खात्यात दुरुस्तीसाठी सदर यु.आर.एल.(url) चा उपयोग करावा.  
            ////string popupScript = "<script language='javascript'>alert('आपल्या जिल्हाच्या सर्वरवर     khata_durusti    हे स्वंतत्र मॉड्युल देण्यात आले आहे. आदेशाने खात्यात दुरुस्तीसाठी सदर यु.आर.एल.(url)चा उपयोग करावा.');</script>";
            ////ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            ////return;
        }
        if (rdblCIROptions.SelectedValue == "2")
        {
            Session["option"] =2;
            Response.Redirect("sec15_pgFerfarNoChange.aspx", false);
        }

        ////20-06-2025 as per received mail Regarding changes in e -ferfar by Aurangabad Help desk as per narake maam instructions
        //  1) आदेशाने नवीन ७/१२ व आदेशाने हस्तलिखित नवीन ७/१२ तयार करणे या दोन्ही सुविधा संपूर्णतः बंद करणे.
        ////if (rdblCIROptions.SelectedValue =="3")
        ////{
        ////    Session["option"] = 3;
        ////    Response.Redirect("sec155_pgNew712AddEntry.aspx", false);
        ////}


        ////20-06-2025 as per received mail Regarding changes in e -ferfar by Aurangabad Help desk as per narake maam instructions
        ////  1) आदेशाने नवीन ७/१२ व आदेशाने हस्तलिखित नवीन ७/१२ तयार करणे या दोन्ही सुविधा संपूर्णतः बंद करणे.
        if (rdblCIROptions.SelectedValue =="3")
        {
            Session["option"] = 3;
            Response.Redirect("sec155_pgNew712AddEntry.aspx", false);
        }

        if (rdblCIROptions.SelectedValue == "4")
        {
            Session["option"] = 4;
            Response.Redirect("sec155_pgOtherRightsChanges.aspx", false);
        }
        if (rdblCIROptions.SelectedValue == "5")
        {
            Session["option"] = 5;
            Response.Redirect("sec155_pgTenureChanges.aspx", false);
        }
        if (rdblCIROptions.SelectedValue == "6")
        {
            Session["option"] = 6;
            Response.Redirect("sec155_pgAhwal1corrections.aspx", false);
        }
        if (rdblCIROptions.SelectedValue == "7")
        {
            Session["option"] = 7;
            Response.Redirect("sec155_pgDealAndRemarkCRI.aspx", false);
        }
        if (rdblCIROptions.SelectedValue == "8")
        {
            Session["option"] = 8;
            Response.Redirect("sec155_pgAreaCorrections.aspx", false);
        }
        if (rdblCIROptions.SelectedValue == "9")
        {
            Session["option"] = 9;
            Response.Redirect("sec155_pgAreaUnitCorrections.aspx", false);
        }
        if (rdblCIROptions.SelectedValue == "10")
        {
            Session["option"] = 10;
            Response.Redirect("sec155_pgAreaUnitCorrectSurvey.aspx", false);
        }
        if (rdblCIROptions.SelectedValue == "11")
        {
            Session["option"] = 11;
            Response.Redirect("sec155_pgclose712Opennew712.aspx", false);
        }
        if (rdblCIROptions.SelectedValue == "12")
        {
            Session["option"] = 11;
            Response.Redirect("sec155_pgNAOrderCancel.aspx", false);
        }

    }
}