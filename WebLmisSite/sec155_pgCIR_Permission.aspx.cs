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
            Cache[Page.Request.FilePath + "page_heading"] = "फेरफारासाठी तहसीलदार यांची सर्व्हेनिहाय परवानगी";
        }
         
    }
    protected void rdblCIROptions_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rdblCIROptions.SelectedValue == "1")
        {
            Session["option"] =1;
            Response.Redirect("sec155_pgAreaUnitCorrectSurvey.aspx", false);
        }
        else if (rdblCIROptions.SelectedValue == "2")
        {
            Session["option"] = 2;
            Response.Redirect("sec155_pgAreaUnitCorrectSurveyNo.aspx", false);
        }
        else if (rdblCIROptions.SelectedValue =="3")
        {
            Session["option"] = 2;
            Response.Redirect("sec155_pgAh1FerfarPermission.aspx", false);
        }

         //This is commented on 01-06-2019
        //if (rdblCIROptions.SelectedValue == "2")
        //{
        //    Session["option"] = 2;
        //    Response.Redirect("pgAh1permission.aspx", false);
        //}
    }
}