using System;
using System.Collections.Generic;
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

public partial class WadiDurustiForm7 : System.Web.UI.Page
{
    clscommonfun objclscommonfun ;
    DataSet dsdup = new DataSet();
    string page_name = "template_WadiDurusti.aspx";


    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();
        objclscommonfun = new clscommonfun((clsUser)Session["User"]);

    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Convert.ToString(Session["ccode"]) == null)
            {
                string popupScriptw = "<script language='javascript'>alert('Please select the Village ....!!!');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScriptw);
                return;
            }
            
        }
    }

    protected void btnchange_Click(object sender, EventArgs e)
    {
        try
        {
            string ccode_old = objclscommonfun.funReturnSingleValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "distinct ccode_new", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + txtmutno.Text + "' and village='OLD'", "");
            Session["ccode_old"] = ccode_old;


            //select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8 from mhrorxxx_yyy.survey_no_assign where ccode='272500010302060000' and ccode_new='272500010302820001' and (newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8) in (
            //select newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8 from mhrorxxx_yyy.survey_no_assign where ccode='272500010302060000' and ccode_new='272500010302820001' group by newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8 having count(*) > 1) order by newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8
            if (ccode_old != "")
            {
                //dsdup = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], "(select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8 from  " + (string)Session["SchemaName"] + ".survey_no_assign where mut_no='" + txtmutno.Text + "' and ccode='" + Convert.ToString(Session["ccode"]) + "' and village='OLD'  and (newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8) not in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from   " + (string)Session["SchemaName"] + ".survey_no_assign where mut_no='" + txtmutno.Text + "' and ccode='" + Convert.ToString(Session["ccode"]) + "' and village='NEW' )) as temp", "*", "(newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8)  in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + (string)Session["SchemaName"] + ".form7 where ccode='" + Convert.ToString(Session["ccode"]) + "')", "newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8");

                //dsdup = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], "select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8 from (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8,mut_no from  " + (string)Session["SchemaName"] + ".survey_no_assign where mut_no='" + txtmutno.Text + "' and ccode='" + Convert.ToString(Session["ccode"]) + "' and village='OLD'  and (newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8) not in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from   " + (string)Session["SchemaName"] + ".survey_no_assign where mut_no='" + txtmutno.Text + "' and ccode='" + Convert.ToString(Session["ccode"]) + "'  )) as temp where (mut_no) in (select mut_no from " + (string)Session["SchemaName"] + ".mutregister where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + txtmutno.Text + " and mut_status_code=1 ) and  (newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8)  in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + (string)Session["SchemaName"] + ".form7 where ccode='" + Convert.ToString(Session["ccode"]) + "') order by newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8 ");
                //new change on 10-03-2025 added and village='OLD'  in subquery
                dsdup = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], "select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8 from (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8,mut_no from  " + (string)Session["SchemaName"] + ".survey_no_assign where mut_no='" + txtmutno.Text + "' and ccode='" + Convert.ToString(Session["ccode"]) + "' and village='OLD'  and (newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8) not in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from   " + (string)Session["SchemaName"] + ".survey_no_assign where mut_no='" + txtmutno.Text + "' and ccode='" + Convert.ToString(Session["ccode"]) + "' and village='OLD'  )) as temp where (mut_no) in (select mut_no from " + (string)Session["SchemaName"] + ".mutregister where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + txtmutno.Text + " and mut_status_code=1 ) and  (newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8)  in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + (string)Session["SchemaName"] + ".form7 where ccode='" + Convert.ToString(Session["ccode"]) + "') order by newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8 ");

            }

           
            if (dsdup != null && dsdup.Tables.Count >0 && dsdup.Tables[0].Rows.Count > 0)
            {
                grdnewpin.DataSource = dsdup;
                grdnewpin.DataBind();
                btnnvsave.Enabled = true;
            }
            else
            {
                grdnewpin.DataSource = null;
                grdnewpin.DataBind();

                string popupScriptw = "<script language='javascript'>alert('No existing Survey is found  in old village ....!!!');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScriptw);
            }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["UserName"] != null)
                Session["Error"] = excpt.Setex(ex, page_name, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                Session["Error"] = excpt.Setex(ex, page_name, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);

        }

    }
    //protected void ddlolmutno_SelectedIndexChanged(object sender, System.EventArgs e)
    //{
    //    txtmutno.Text = ddlolmutno.SelectedItem.Text;
    //}
    protected void btnchangenew_Click(object sender, System.EventArgs e)
    {
        try
        {
            string ccode_new = objclscommonfun.funReturnSingleValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "distinct ccode_new", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and village='NEW'", "");
            Session["ccode_new"] = ccode_new;
            if (ccode_new != "")
            {
                dsdup = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8", "ccode='" + Convert.ToString(Session["ccode"]) + "' and ccode_new='" + Convert.ToString(Session["ccode_new"]) + "' and mut_no='" + txtmutno.Text + "' and (newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8) in (select newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8 from " + (string)Session["SchemaName"] + ".survey_no_assign where ccode='" + Convert.ToString(Session["ccode"]) + "' and ccode_new='" + Convert.ToString(Session["ccode_new"]) + "'and  mut_no='" + txtmutno.Text + "'  group by newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8 having count(*) > 1) ", "newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8");
            }
            if (dsdup != null && dsdup.Tables.Count >0 && dsdup.Tables[0].Rows.Count > 0)
            {
                grdnewpin.DataSource = dsdup;
                grdnewpin.DataBind();
                btnnvsave.Enabled = true;
            }
            else
            {
                grdnewpin.DataSource = null;
                grdnewpin.DataBind();

                string popupScriptw = "<script language='javascript'>alert('No Duplicate Survey exist in new village ....!!!');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScriptw);
            }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["UserName"] != null)
                Session["Error"] = excpt.Setex(ex, page_name, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                Session["Error"] = excpt.Setex(ex, page_name, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);

        }
    }
    protected void btnnvsave_Click(object sender, System.EventArgs e)
    {
        try
        {

            string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val);;
            int tempint = 0;
            //string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val);;
            using (DbConnection connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                DbTransaction dbTransaction;
                using (dbTransaction = connection.BeginTransaction())
                {
                    DbCommand dbCommand;
                    using (dbCommand = connection.CreateCommand())
                    {
                        dbCommand.Transaction = dbTransaction;
                        dbCommand.CommandType = CommandType.StoredProcedure;
                        //-----


                        for (int i = 0; i < grdnewpin.Rows.Count; i++)
                        {
                            //new change --check for new survey number should not be blank
                            if (((TextBox)grdnewpin.Rows[i].FindControl("nvnewpin")).Text != "")
                            {
                                tempint = objclscommonfun.funUpdateValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "newpin='" + ((TextBox)grdnewpin.Rows[i].FindControl("nvnewpin")).Text + "', newpin1='" + ((TextBox)grdnewpin.Rows[i].FindControl("nvnewpin1")).Text + "', newpin2='" + ((TextBox)grdnewpin.Rows[i].FindControl("nvnewpin2")).Text + "', newpin3='" + ((TextBox)grdnewpin.Rows[i].FindControl("nvnewpin3")).Text + "', newpin4='" + ((TextBox)grdnewpin.Rows[i].FindControl("nvnewpin4")).Text + "', newpin5='" + ((TextBox)grdnewpin.Rows[i].FindControl("nvnewpin5")).Text + "', newpin6='" + ((TextBox)grdnewpin.Rows[i].FindControl("nvnewpin6")).Text + "', newpin7='" + ((TextBox)grdnewpin.Rows[i].FindControl("nvnewpin7")).Text + "', newpin8='" + ((TextBox)grdnewpin.Rows[i].FindControl("nvnewpin8")).Text + "'", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + txtmutno.Text + "' and pin='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin")).Text + "' and pin1='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin1")).Text + "' and pin2='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin2")).Text + "' and pin3='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin3")).Text + "' and pin4='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin4")).Text + "' and pin5='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin5")).Text + "' and pin6='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin6")).Text + "' and pin7='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin7")).Text + "' and pin8='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin8")).Text + "'", ref dbCommand);
                            }
                        }
                        dbTransaction.Commit();
                        btnnvsave.Enabled = false;
                        string popupScriptw = "<script language='javascript'>alert('Survey numbers are updated ....!!!');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScriptw);
                    }
                }
                connection.Close();
            }
        }
        catch(Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["UserName"] != null)
                Session["Error"] = excpt.Setex(ex, page_name, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                Session["Error"] = excpt.Setex(ex, page_name, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);

        }
    }
}