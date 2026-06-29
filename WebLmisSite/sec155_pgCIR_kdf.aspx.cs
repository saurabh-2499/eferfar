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

    clsCommonFunction objclsCommFun;
    clscommonfunedit objclscommfunedit;


    protected void page_Init(object sender, EventArgs e)
    {
        // page init event is used for remove cache and initiate class library class objects
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

        objclsCommFun = new clsCommonFunction((clsUser)Session["User"]);
        objclscommfunedit = new clscommonfunedit((clsUser)Session["User"]);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            //Boolean flag = objclsCommFun.FunIsReWriteDeclationDone((string)Session["DataBaseName"], (string)Session["SchemaName"]);
            //if (flag == false)
            //{
            //    rdblCIROptions.Enabled = false;
            //    string popupScript = "<script language='javascript'>alert('सदर तालुक्याचे प्रख्यापन झाल्यानंतरच आपणास कलम १५५ चे फेरफार घेता येतील याची नोंद घ्यावी.');</script>";
            //    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            //    return;
            //}
            Cache[Page.Request.FilePath + "page_heading"] = "१५५ च्या आदेशाच्या दुरुस्तीची माहिती भरणे";

        }
         
    }
    protected void rdblCIROptions_SelectedIndexChanged(object sender, EventArgs e)
    {

        //Boolean flag = objclsCommFun.FunIsReWriteDeclationDone((string)Session["DataBaseName"], (string)Session["SchemaName"]);
        //if (flag == false)
        //{
        //    rdblCIROptions.Enabled = false;
        //    string popupScript = "<script language='javascript'>alert('सदर तालुक्याचे प्रख्यापन झाल्यानंतरच आपणास कलम १५५ चे फेरफार घेता येतील याची नोंद घ्यावी.');</script>";
        //    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        //    return;
        //}

        if (rdblCIROptions.SelectedValue == "1")
        {
            Session["option"] = 1;

            int village_trans_cnt = 0;


            string max_trans_cnt = objclsCommFun.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_mut_kd", " max(edit_trans_no)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and report_status='Generated' and lock_flag='Lock' ", "");

            if (max_trans_cnt == "")
            {
                village_trans_cnt = 1;
            }
            else
            {
                village_trans_cnt = Convert.ToInt32(max_trans_cnt) + 1;
            }
            Session["village_trans_cnt"] = village_trans_cnt;

            /*For Pde Name corrections */
            Session["pde_pin"] = string.Empty;
            Session["pde_pin1"] = string.Empty;
            Session["pde_pin2"] = string.Empty;
            Session["pde_pin3"] = string.Empty;
            Session["pde_pin4"] = string.Empty;
            Session["pde_pin5"] = string.Empty;
            Session["pde_pin6"] = string.Empty;
            Session["pde_pin7"] = string.Empty;
            Session["pde_pin8"] = string.Empty;

            /*-------End of Pde Name Corrections */


            Response.Redirect("repo_View712_kdf.aspx", false);


            //या सुविधेमध्ये काही सुधारणा होत असुन, तृत ही सुविधा बंद ठेवण्यात आली आहे.
            //आपल्या  जिल्हाच्या सर्वरवर  khata_durusti  हे स्वंतत्र मॉड्युल देण्यात आले आहे .आदेशाने खात्यात दुरुस्तीसाठी सदर यु.आर.एल.(url) चा उपयोग करावा.  
            ////string popupScript = "<script language='javascript'>alert('आपल्या जिल्हाच्या सर्वरवर     khata_durusti    हे स्वंतत्र मॉड्युल देण्यात आले आहे. आदेशाने खात्यात दुरुस्तीसाठी सदर यु.आर.एल.(url)चा उपयोग करावा.');</script>";
            ////ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            ////return;



        }
        //if (rdblCIROptions.SelectedValue == "2")
        //{
        //    Session["option"] =2;
        //    Response.Redirect("sec155_pgFerfarNoChange.aspx", false);
        //}
        //if (rdblCIROptions.SelectedValue =="3")
        //{
        //    Session["option"] = 3;
        //    Response.Redirect("sec155_pgNew712AddEntry.aspx", false);
        //}
        //if (rdblCIROptions.SelectedValue == "4")
        //{
        //    Session["option"] = 4;
        //    Response.Redirect("pgOtherRightsChanges.aspx", false);
        //}
        //if (rdblCIROptions.SelectedValue == "5")
        //{
        //    Session["option"] = 5;
        //    Response.Redirect("sec155_pgTenureChanges.aspx", false);
        //}
        //if (rdblCIROptions.SelectedValue == "6")
        //{
        //    Session["option"] = 6;
        //    Response.Redirect("pgAhwal1corrections.aspx", false);
        //}
        //if (rdblCIROptions.SelectedValue == "7")
        //{
        //    Session["option"] = 7;
        //    Response.Redirect("pgDealAndRemarkCRI.aspx", false);
        //}
        //if (rdblCIROptions.SelectedValue == "8")
        //{
        //    Session["option"] = 8;
        //    Response.Redirect("pgAreaCorrections.aspx", false);
        //}
        //if (rdblCIROptions.SelectedValue == "9")
        //{
        //    Session["option"] = 9;
        //    Response.Redirect("pgAreaUnitCorrections.aspx", false);
        //}
        //if (rdblCIROptions.SelectedValue == "10")
        //{
        //    Session["option"] = 10;
        //    Response.Redirect("pgAreaUnitCorrectSurvey.aspx", false);
        //}
        //if (rdblCIROptions.SelectedValue == "11")
        //{
        //    Session["option"] = 11;
        //    Response.Redirect("pgclose712Opennew712.aspx", false);
        //}
        //if (rdblCIROptions.SelectedValue == "12")
        //{
        //    Session["option"] = 11;
        //    Response.Redirect("pgNAOrderCancel.aspx", false);
        //}

    }
}