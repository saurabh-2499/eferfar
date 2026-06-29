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
    clsCommonFunction obj;

    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

       
        obj = new clsCommonFunction((clsUser)Session["User"]);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
         
            ////Boolean flag = obj.FunIsReWriteDeclationDone((string)Session["DataBaseName"], (string)Session["SchemaName"]);
            ////if (flag == false)
            ////{
            ////    rdblCIROptions.Enabled = false;
            ////    string popupScript = "<script language='javascript'>alert('सदर तालुक्याचे प्रख्यापन झाल्यानंतरच आपणास कलम १५५ चे फेरफार घेता येतील याची नोंद घ्यावी.');</script>";
            ////    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            ////    return;
            ////}
            Cache[Page.Request.FilePath + "page_heading"] = "कलम १५५ च्या फेरफाराची माहिती भरणे";

            Session["pde_pin"]=string.Empty;
            Session["pde_pin1"]=string.Empty;
            Session["pde_pin2"]=string.Empty;
            Session["pde_pin3"]=string.Empty;
            Session["pde_pin4"]=string.Empty;
            Session["pde_pin5"]=string.Empty;
            Session["pde_pin6"]=string.Empty;
            Session["pde_pin7"]=string.Empty;
            Session["pde_pin8"]=string.Empty;
        }
         
    }
    protected void rdblCIROptions_SelectedIndexChanged(object sender, EventArgs e)
    {
        ////Boolean flag = obj.FunIsReWriteDeclationDone((string)Session["DataBaseName"], (string)Session["SchemaName"]);
        ////if (flag == false)
        ////{
        ////    rdblCIROptions.Enabled = false;
        ////    string popupScript = "<script language='javascript'>alert('सदर तालुक्याचे प्रख्यापन झाल्यानंतरच आपणास कलम १५५ चे फेरफार घेता येतील याची नोंद घ्यावी.');</script>";
        ////    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        ////    return;
        ////}

        if (rdblCIROptions.SelectedValue == "1")
        {
            Session["option"] = 1;
            Response.Redirect("repo_View712_kdf.aspx", false);
            //या सुविधेमध्ये काही सुधारणा होत असुन, तृत ही सुविधा बंद ठेवण्यात आली आहे.
            //आपल्या  जिल्हाच्या सर्वरवर  khata_durusti  हे स्वंतत्र मॉड्युल देण्यात आले आहे .आदेशाने खात्यात दुरुस्तीसाठी सदर यु.आर.एल.(url) चा उपयोग करावा.  
            ////string popupScript = "<script language='javascript'>alert('आपल्या जिल्हाच्या सर्वरवर     khata_durusti    हे स्वंतत्र मॉड्युल देण्यात आले आहे. आदेशाने खात्यात दुरुस्तीसाठी सदर यु.आर.एल.(url)चा उपयोग करावा.');</script>";
            ////ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            ////return;
        }
        if (rdblCIROptions.SelectedValue == "2")
        {
            Session["option"] =2;
            Response.Redirect("sec155_pgFerfarNoChange.aspx", false);
        }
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

        if (rdblCIROptions.SelectedValue == "14")
        {
            Session["option"] = 14;
            Response.Redirect("sec155_pgSubTenureChanges.aspx", false);
        }

        if (rdblCIROptions.SelectedValue == "15")
        {
            Session["option"] = 14;
            Response.Redirect("sec155_pgform1cUpdation.aspx", false);
        }

        if (rdblCIROptions.SelectedValue == "16")
        {
            Session["option"] = 16;
            Response.Redirect("sec155_pgBigMutNoChange.aspx", false);
        }


        if (rdblCIROptions.SelectedValue == "17")
        {
            Session["option"] = 17;
            Response.Redirect("sec155_pgTenure3SubtenureCorrections.aspx", false);
        }

        if (rdblCIROptions.SelectedValue == "18")
        {
            Session["option"] = 18;
            Response.Redirect("sec155_pgTenureCorrectionsOrder.aspx", false);
        }
    }
}