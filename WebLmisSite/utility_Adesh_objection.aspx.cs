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
using Npgsql;
using NpgsqlTypes;
using System.Data.Common;

public partial class utility_Adesh_objection : System.Web.UI.Page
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
            DataSet ds = obj.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mutregister ", "distinct mut_no", "ccode = '" + Convert.ToString(Session["ccode"]) + "' and mut_type in (6,29,30,53,54,57,58,60,63,74) and mut_status_code=1", "mut_no");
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
        if (ddlMut.SelectedIndex != 0 || txtRemark.Text != "")
        {
             string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val); ;
       
            using (DbConnection connection = new NpgsqlConnection(_connectionString))
            {

                connection.Open();
                using (DbTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        DbCommand dbCmd4;
                        using (dbCmd4 = connection.CreateCommand())
                        {
                            dbCmd4.Transaction = transaction;
                            dbCmd4.CommandType = CommandType.Text;
                            obj.funUpdateValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mutregister ", "isobjection=true", "ccode = '" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + ddlMut.SelectedValue, ref dbCmd4);

                            obj.funInserSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".objection_details ", "ccode,mut_no,objection_remark,objection_date", "'" + Convert.ToString(Session["ccode"]) + "' , " + ddlMut.SelectedValue + ",'" + txtRemark.Text + "',now()", ref dbCmd4);
                            transaction.Commit();
                            txtRemark.Text = "";
                            txtRemark.Enabled = false;
                            chkObjection.Enabled = false;
                            ddlMut.Enabled = false;
                            ddlMut.SelectedIndex = 0;
                        }
                    }

                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        string popupScript = "alert('updateRecord : " + ex.Message.Replace("'", " ") + " ');";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
           
                       
                    }
                }
            }
            string popupScript1 = "<script language='javascript'>alert('माहिती साठवली');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript1);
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
            //string deal = obj.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_deal ", "distinct deal_text", "ccode = '" + Convert.ToString(Session["ccode"]) + "' and mut_no="+ddlMut.SelectedValue+" limit 1", "");
            //txtRemark.Text = deal;
            chkObjection.Enabled = true;
        }
        else
        {
            chkObjection.Enabled = false;
        }
    }
    protected void chkObjection_CheckedChanged(object sender, EventArgs e)
    {
        if(chkObjection.Checked)
        {
            btnSave.Enabled = true;
        }
        else
        {
            btnSave.Enabled = false;
        }
    }
}