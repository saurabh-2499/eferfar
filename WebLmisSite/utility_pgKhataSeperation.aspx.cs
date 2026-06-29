using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NIC.WebLMISLibrary;
using System.Data.Common;
using System.Data;

public partial class pgKhataSeperation : System.Web.UI.Page
{
    clsCommonFunction objclscommonfun;
    clscommonfunedit objclscommonfunedit;
    clsKhataSeperation objKhataSeperation;
    ExceptionHandling excpt = new ExceptionHandling();
    string error = "";
    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

        objclscommonfun = new clsCommonFunction((clsUser)Session["User"]);
        objclscommonfunedit = new clscommonfunedit((clsUser)Session["User"]);
        objKhataSeperation = new clsKhataSeperation((clsUser)Session["User"]);        
      
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {
            bindGrid();
            Cache[Page.Request.FilePath + "page_heading"] = "फेरफारामुळे होणारे खाते विभाजन";
            Page.Title = "फेरफारामुळे होणारे खाते विभाजन";
        }
    }

    protected void bindGrid()
    {
        try
        {
            //DataSet ds1 = objclscommonfun.funReturnDataSet(Convert.ToString(Session["DistCode"]), "  select khata_no from (select ccode,khata_no::int,count(*) from (select distinct ccode,khata_no,_name from  " +
            //                    "(select ccode,khata_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8," +
            //                    "string_agg(fname||mname||lname||topan_name,',' order by fname,mname,lname,topan_name) as _name  " +
            //                    "from  " + Convert.ToString(Session["SchemaName"]) + ".form7_khata  where ccode='" + Convert.ToString(Session["ccode"]) + "' and marked<>'Y' and (khata_no,true) " +
            //                    "in (select khata_no,count(khata_no)>1 from " + Convert.ToString(Session["SchemaName"]) + ".holder_detail where ccode='" + Convert.ToString(Session["ccode"]) + "' " +
            //                    " and khata_type in ('2','3') group by khata_no)  group by ccode,khata_no,pin,pin1,pin2,pin3,pin4,pin5, " +
            //                    "pin6,pin7,pin8 ) as tmp ) as tmp1 group by ccode,khata_no having count(*)>1 order by khata_no::int) abc union " +
            //                    "select khata_no from ( select distinct * from (select distinct ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no::int,count(*) from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata " +
            //                    "where ccode='" + Convert.ToString(Session["ccode"]) + "' and marked<>'Y' and (khata_no,true) in " +
            //                    "(select khata_no,count(khata_no)>1 from " + Convert.ToString(Session["SchemaName"]) + ".holder_detail where ccode='" + Convert.ToString(Session["ccode"]) + "' " +
            //                    " and khata_type in ('2','3') group by khata_no)  group by ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no having count(*)=1 " +
            //                    "order by khata_no::int) as t2 order by khata_no) xyz");

            //20-06-2025
            DataSet ds1 = objclscommonfun.funReturnDataSet(Convert.ToString(Session["DistCode"]), "  select khata_no from (select ccode,khata_no::int,count(*) from (select distinct ccode,khata_no,_name from  " +
                                "(select ccode,khata_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8," +
                                "string_agg(fname||mname||lname||topan_name,',' order by fname,mname,lname,topan_name) as _name  " +
                                "from  " + Convert.ToString(Session["SchemaName"]) + ".form7_khata  where ccode='" + Convert.ToString(Session["ccode"]) + "' and marked<>'Y' and (khata_no,true) " +
                                "in (select khata_no,count(khata_no)>1 from " + Convert.ToString(Session["SchemaName"]) + ".holder_detail where ccode='" + Convert.ToString(Session["ccode"]) + "' " +
                                " and khata_type in ('2','3') group by khata_no)  group by ccode,khata_no,pin,pin1,pin2,pin3,pin4,pin5, " +
                                "pin6,pin7,pin8 ) as tmp ) as tmp1 group by ccode,khata_no having count(*)>1 order by khata_no::int) abc union " +
                                "select khata_no from ( select distinct * from (select distinct ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no::int,count(*) from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata " +
                                "where ccode='" + Convert.ToString(Session["ccode"]) + "' and marked<>'Y' and (khata_no,true) in " +
                                "(select khata_no,count(khata_no)>1 from " + Convert.ToString(Session["SchemaName"]) + ".holder_detail where ccode='" + Convert.ToString(Session["ccode"]) + "' " +
                                " and khata_type in ('2','3') group by khata_no) and (ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8) not in (select ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata " +
                                " where ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_no='500001' ) group by ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no having count(*)=1 " +
                                "order by khata_no::int) as t2 order by khata_no) xyz");





            if (ds1 == null || ds1.Tables[0].Rows.Count == 0)
            {
                Button1.Enabled = false;
                Button2.Enabled = false;
                string popupScript = "alert('सदर गावाचे खातेविभाजन पूर्ण झाले आहे.');";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
            }
            {
                gdvSurveySearch.DataSource = ds1;
                gdvSurveySearch.DataBind();
            }
        }
        catch(Exception ex)
        {
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "alert('" + error + "');";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        try{
        string khata_no = "";
        for (int i = 0; i < gdvSurveySearch.Rows.Count; i++)
        {
            CheckBox chk = (CheckBox)gdvSurveySearch.Rows[i].FindControl("chkselect");
            if (chk.Checked == true)
            {
                khata_no = ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumnkhata")).Text;
            }
        }
        if (khata_no == "")
        {
            string popupScript = "alert('कृपया खाता क्रमांक निवडा.');";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
        }
        else
        {
          string msg=  objKhataSeperation.check_khata(Convert.ToString(Session["ccode"]), Convert.ToString(Session["SchemaName"]), khata_no);
          if (msg == "")
          {
              objKhataSeperation.khata_seperation(Convert.ToString(Session["ccode"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["UserName"]), khata_no);
              string popupScript = "alert('सदर खात्याचे खातेविभाजन पूर्ण झाले आहे.');";
              ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
          
          }
          else
          {
              string popupScript = "alert('" + msg + "');";
              ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
          }
        }
        bindGrid();

        }
        catch(Exception ex)
        {
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "alert('" + error + "');";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
        }
    }
    protected void Button2_Click(object sender, EventArgs e)
    {
        try{
        objKhataSeperation.khata_seperation(Convert.ToString(Session["ccode"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["UserName"]),"");
        bindGrid();
        }
        catch(Exception ex)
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