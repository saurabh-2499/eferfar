using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NIC.WebLMISLibrary;
using System.Data;
using System.ComponentModel;
using System.Reflection;

public partial class pgNAAreaUnitConversion : System.Web.UI.Page
{
    clsCommonFunction objCommonFunction;

    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

        objCommonFunction = new clsCommonFunction((clsUser)Session["User"]);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                Session["pageid"] = Guid.NewGuid(); ViewState[Convert.ToString(Session["pageid"])] = Convert.ToString(Session["pageid"]);
            }
            else
            {
                if (Convert.ToString(Session["pageid"]) != Convert.ToString(ViewState[Convert.ToString(Session["pageid"])]))
                {
                    try
                    {
                        Session["ccode"] = "";
                        Response.Redirect("utility_pgVillageSelection.aspx", true);
                    }
                    catch (Exception ex) { }
                    return;
                }
            }
            Cache[Page.Request.FilePath + "page_heading"] = "";
            if (!IsPostBack)
            {

                DataSet ds = objCommonFunction.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_village_census as mv join " + Convert.ToString(Session["SchemaName"]) + ".m_officermast as mo on mv.ccode=mo.ccode ", "distinct mv.ccode,village_name", "username='" + Convert.ToString(Session["UserName"]) + "'", "village_name");
                ddlVillage.DataSource = ds.Tables[0].DefaultView;
                ddlVillage.DataValueField = ds.Tables[0].Columns[0].ColumnName;
                ddlVillage.DataTextField = ds.Tables[0].Columns[1].ColumnName;
                ddlVillage.DataBind();
                ddlVillage.Items.Insert(0, "--निवडा--");
                ds.Dispose();

            }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "alert('" + error + "');";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
        }
    }

    protected void btnConvert_Click(object sender, EventArgs e)
    {
        try
        {
            if (ddlVillage.SelectedIndex != 0)
            {
                objCommonFunction.funUpdateValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7", "khand_no='2'", "ccode='" + ddlVillage.SelectedValue + "' and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in (select a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8 from " + Convert.ToString(Session["SchemaName"]) + ".form7_area as a join " + Convert.ToString(Session["SchemaName"]) + ".form7 as b on a.ccode=b.ccode and a.pin=b.pin  and a.pin1=b.pin1  and a.pin2=b.pin2  and a.pin3=b.pin3  and a.pin4=b.pin4  and a.pin5=b.pin5  and a.pin6=b.pin6  and a.pin7=b.pin7  and a.pin8=b.pin8    where a.ccode='" + ddlVillage.SelectedValue + "' and na_area_h>0 and khand_no<>'2')", Convert.ToString(Session["UserName"]));

                string popupScript = "alert('सदर गावातील सर्व NA ७/१२ आर.चौ.मी. एकक मध्ये समाविष्ठ झाले आहेत.');";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
            }
            else
            {
                string popupScript = "alert('कृपया, गाव निवडा.');";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
            }

        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "alert('" + error + "');";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
        }
    }
}