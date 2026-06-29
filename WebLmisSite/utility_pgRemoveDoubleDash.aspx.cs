using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NIC.WebLMISLibrary;
using System.Data.Common;
using Npgsql;
using System.ComponentModel;
using System.Reflection;
using System.Data;

public partial class pgRemoveDoubleDash : System.Web.UI.Page
{
    clscommonfun con;
    clsCommonFunc func;
    clsCommonFunction obj;
    ExceptionHandling excpt = new ExceptionHandling(); string error = "";

    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

        con = new clscommonfun((clsUser)Session["User"]);
        func = new clsCommonFunc((clsUser)Session["User"]);
        obj = new clsCommonFunction((clsUser)Session["User"]);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {
            Cache[Page.Request.FilePath + "page_heading"] = "नावांमधील अथवा इतर अधिकार मधील \"--\" असलेल्या नोंदी दुरुस्त करणे.";
            BindGrid();
        }
    }

    void BindGrid()
    {
        try
        {
            // 25-02-2026 Deepa
            //DataSet ds = obj.funReturnDataSet((string)Session["DatabaseName"], "SELECT ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,  tenant_name as old, Replace(tenant_name,'-','_') as new, 'इतर अधिकार' as _type FROM " + (string)Session["SchemaName"] + ".form7_orights where ccode='" + Convert.ToString(Session["ccode"]) + "' and tenant_name like '%--%' union  SELECT ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, fname||' '||mname||' '||lname||' '||topan_name as old, Replace(fname||' '||mname||' '||lname||' '||topan_name,'-','_') as new, 'भोगवटादार' as _type  FROM " + (string)Session["SchemaName"] + ".form7_khata where ccode='" + Convert.ToString(Session["ccode"]) + "' and  (fname like '%--%' or mname like '%--%' or lname like '%--%' or lname like '%--%' or topan_name like '%--%')");
            DataSet ds = obj.funReturnDataSet((string)Session["DatabaseName"], "SELECT ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,  tenant_name as old, Replace(tenant_name,'--','_') as new, 'इतर अधिकार' as _type FROM " + (string)Session["SchemaName"] + ".form7_orights where ccode='" + Convert.ToString(Session["ccode"]) + "' and tenant_name like '%--%' union  SELECT ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, fname||' '||mname||' '||lname||' '||topan_name as old, Replace(fname||' '||mname||' '||lname||' '||topan_name,'--','_') as new, 'भोगवटादार' as _type  FROM " + (string)Session["SchemaName"] + ".form7_khata where ccode='" + Convert.ToString(Session["ccode"]) + "' and  (fname like '%--%' or mname like '%--%' or lname like '%--%' or lname like '%--%' or topan_name like '%--%')");

            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                gdvSurveySearch.DataSource = ds;
                gdvSurveySearch.DataBind();
            }
            else
            {
                string popupScript = "alert('माहिती उपलब्ध नाही.');";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                btnSave.Enabled = false;

                gdvSurveySearch.DataSource = null;
                gdvSurveySearch.DataBind();
            }
        }         
        catch (Exception ex)
        {

            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "alert('" + error + "');";

            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        try { 
        DataSet ds =new DataSet();
        string  pin = "", pin1 = "", pin2 = "", pin3 = "", pin4 = "", pin5 = "", pin6 = "", pin7 = "", pin8 = "", _type = "",_old="",_new="";
          
        string pincase="rtrim(((CASE WHEN a.pin<>'' THEN cast(a.pin as text)|| '/' WHEN a.pin='' THEN '' END)||(CASE WHEN a.pin1<>'' THEN cast(a.pin1 as text)|| '/' WHEN a.pin1='' THEN '' END)  ||(CASE WHEN a.pin2<>'' THEN cast(a.pin2 as text)|| '/' WHEN a.pin2='' THEN '' END)  ||(CASE WHEN a.pin3<>'' THEN cast(a.pin3 as text)|| '/' WHEN a.pin3='' THEN '' END)  ||(CASE WHEN a.pin4<>'' THEN cast(a.pin4 as text)|| '/' WHEN a.pin4='' THEN '' END)  ||(CASE WHEN a.pin5<>'' THEN cast(a.pin5 as text)|| '/' WHEN a.pin5='' THEN '' END)  ||(CASE WHEN a.pin6<>'' THEN cast(a.pin6 as text)|| '/' WHEN a.pin6='' THEN '' END)  ||(CASE WHEN a.pin7<>'' THEN cast(a.pin7 as text)|| '/' WHEN a.pin7='' THEN '' END)  ||(CASE WHEN a.pin8<>'' THEN cast(a.pin8 as text)|| '/' WHEN a.pin8='' THEN '' END)),'/')AS pincase";
            for (int i = 0; i < gdvSurveySearch.Rows.Count; i++)
            {
                CheckBox chk = (CheckBox)gdvSurveySearch.Rows[i].FindControl("chkselect");
                if (chk.Checked == true)
                {
                    pin = ""; pin1 = ""; pin2 = ""; pin3 = ""; pin4 = ""; pin5 = ""; pin6 = ""; pin7 = ""; pin8 = ""; _type = ""; _old = ""; _new = "";

                    pin = ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn")).Text;
                    pin1 = ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn1")).Text;
                    pin2 = ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn2")).Text;
                    pin3 = ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn3")).Text;
                    pin4 = ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn4")).Text;
                    pin5 = ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn5")).Text;
                    pin6 = ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn6")).Text;
                    pin7 = ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn7")).Text;
                    pin8 = ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn8")).Text;

                    _old = ((Label)gdvSurveySearch.Rows[i].FindControl("lblold")).Text;
                    _new = ((Label)gdvSurveySearch.Rows[i].FindControl("lblnew")).Text;
                    _type = ((Label)gdvSurveySearch.Rows[i].FindControl("lbltype")).Text;

                    ds = obj.funReturnDataSet((string)Session["DatabaseName"], "SELECT " + pincase + ",b.mut_no,b.mut_name  FROM " + (string)Session["SchemaName"] + ".mut_kharedi as a join " + (string)Session["SchemaName"] + ".mutregister as b on a.ccode=b.ccode and a.mut_no=b.mut_no  join " + (string)Session["SchemaName"] + ".m_village_census as c on a.ccode=c.ccode   where b.ccode='" + Convert.ToString(Session["ccode"]) + "' and a.pin='" + pin + "' and a.pin1='" + pin1 + "' and a.pin2='" + pin2 + "' and a.pin3='" + pin3 + "' and a.pin4='" + pin4 + "' and a.pin5='" + pin5 + "' and a.pin6='" + pin6 + "' and a.pin7='" + pin7 + "' and a.pin8='" + pin8 + "'  and a.mut_no>c.pending_mut_no_cnt and a.or_code4 in (0,1) and b.mut_status_code=1");
                    //commented on 22/10/2019 as per disscussion with chowsalkar sir
                    //if(ds!=null && ds.Tables[0].Rows.Count>0)
                    //{
                    //    string popupScript = "alert(' "+Convert.ToString(ds.Tables[0].Rows[0]["pincase"])+" या सर्वे क्रमांकावर  "+Convert.ToString(ds.Tables[0].Rows[0]["mut_no"])+" ("+ Convert.ToString(ds.Tables[0].Rows[0]["mut_name"])+ ") फेरफार क्रमांक प्रलंबित असल्यामुळे सदर दुरुस्ती या सर्वे क्रमांकावर पूर्ण होऊ शकणार नाही. ');";
                    //     ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                    //}
                    //else
                    //{
                        if (_type == "इतर अधिकार")
                        {
                            //25-02-2026
                            //obj.funUpdateTable((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7_orights", "tenant_name=Replace(tenant_name,'-','_')", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "' and tenant_name like '%--%'");
                            obj.funUpdateTable((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7_orights", "tenant_name=Replace(tenant_name,'--','_')", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "' and tenant_name like '%--%'");
                        }
                        else
                        {
                            //25-02-2026
                           // obj.funUpdateTable((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7_khata", "fname=Replace(fname,'-','_'),mname=Replace(mname,'-','_'),lname=Replace(lname,'-','_'),topan_name=Replace(topan_name,'-','_')", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "' and (fname like '%--%' or mname like '%--%' or lname like '%--%' or lname like '%--%' or topan_name like '%--%')");
                            obj.funUpdateTable((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7_khata", "fname=Replace(fname,'--','_'),mname=Replace(mname,'--','_'),lname=Replace(lname,'--','_'),topan_name=Replace(topan_name,'--','_')", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "' and (fname like '%--%' or mname like '%--%' or lname like '%--%' or lname like '%--%' or topan_name like '%--%')");

                        }

                        obj.funDeleteRecord((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".ror_sign_tables", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "' ");
                        obj.funDeleteRecord((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".ror_bulk_sign_data", "census_code='" + Convert.ToString(Session["ccode"]) + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "' ");
                      
                    //}

                }
            }
            BindGrid();
        }
        catch (Exception ex)
        {

            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "alert('" + error + "');";

            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
        }
    }
}