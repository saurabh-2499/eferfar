using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NIC.WebLMISLibrary;

public partial class pgPassword_activation : System.Web.UI.Page
{
    clscommonfunedit fun;
    clsCommonFunction obj;
    clsForms objForms;

    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

        fun = new clscommonfunedit((clsUser)Session["User"]);
        obj = new clsCommonFunction((clsUser)Session["User"]);
        objForms = new clsForms((clsUser)Session["User"]);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {
            BindGrid();
        }
    }
    protected void Button3_Click(object sender, EventArgs e)
    {

        try
        {
            int rno = 0;
         
            int rowcount = grdActivatePassword.Rows.Count;
          
            while (rowcount > 0)
            {

                string pass = obj.funReturnSingleValue("rcis_uni.fpusers1", "security_password_role", "servarthid='" + ((Label)grdActivatePassword.Rows[rno].FindControl("lblsevarth_id")).Text + "' limit 1","");

                string query_dt1 = "ALTER USER \"" + ((Label)grdActivatePassword.Rows[rno].FindControl("lblsevarth_id")).Text + "\"	PASSWORD '"+objForms.DecryptString(pass)+"';";

                obj.funExecuteQuery(Convert.ToString(Session["dbName"]), query_dt1);

                int flag = fun.funUpdateValue1SevarthID_LNK("rcis_uni.fpusers1", "update_role=true", "servarthid='" + ((Label)grdActivatePassword.Rows[rno].FindControl("lblsevarth_id")).Text + "'", Convert.ToString(Session["UserName"]).Trim());
                                  
                rno++;
                rowcount--;
              
            }


            BindGrid();
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }

    private void BindGrid()
    {
        grdActivatePassword.DataSource = obj.funReturnDataTable("select servarthid ,marathiname from  rcis_uni.fpusers1 where district_code='" + Session["DistCode"].ToString() + "' and taluka_code='" + Session["TalukaCode"].ToString() + "' and update_role=false and security_password_role is not null and user_status='L' order by marathiname;");
        grdActivatePassword.DataBind();
    }
}