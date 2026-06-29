using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Text.RegularExpressions;
using System.IO;
using NIC.WebLMISLibrary;
using System.Diagnostics;
using Npgsql;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel;
using System.Reflection;

public partial class template_change_deal : System.Web.UI.Page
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
        if (!IsPostBack)
        {
            DataSet ds = obj.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mutregister ", "distinct mut_no", "ccode = '" + Convert.ToString(Session["ccode"]) + "' and mut_type='16' and table_name='SRO' and notice_inti_date is null", "mut_no");
            ddlMut.DataSource = ds.Tables[0].DefaultView;
            ddlMut.DataValueField = ds.Tables[0].Columns[0].ColumnName;
            ddlMut.DataTextField = ds.Tables[0].Columns[0].ColumnName;
            ddlMut.DataBind();
            ddlMut.Items.Insert(0, "-------Select Item------");
            ddlMut.SelectedIndex = 0;
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (ddlMut.SelectedIndex != 0 || txtDeal.Text != "")
        {
            int i = obj.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_deal ", "count(*)", "ccode = '" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + ddlMut.SelectedValue, "");
            if (i > 0)
            {
                obj.funUpdateValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_deal", "deal_text_original=deal_text,deal_text='" + txtDeal.Text + "'", "ccode = '" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + ddlMut.SelectedValue, Convert.ToString(Session["UserName"]));
           
            }
            else
            {
                obj.funInsertValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_deal", "ccode,mut_no,deal_text", "'" + Convert.ToString(Session["ccode"]) + "' , " + ddlMut.SelectedValue + ",'" + txtDeal.Text + "'", Convert.ToString(Session["UserName"]));
            }
            string popupScript = "<script language='javascript'>alert('माहिती साठवली');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            btnSave.Enabled = false;
        }
        else
        {
            string popupScript = "<script language='javascript'>alert('कृपया, योग्य माहिती भरा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            
        }
    }
    protected void ddlMut_SelectedIndexChanged(object sender, EventArgs e)
    {
        if(ddlMut.SelectedIndex>0)
        {
            string deal = obj.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_deal ", "distinct deal_text", "ccode = '" + Convert.ToString(Session["ccode"]) + "' and mut_no="+ddlMut.SelectedValue+" limit 1", "");
            txtDeal.Text = deal;
            btnSave.Enabled = true;
        }
        else
        {
            btnSave.Enabled = false;
        }
    }
}