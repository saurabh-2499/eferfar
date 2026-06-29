using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NIC.WebLMISLibrary;
using System.Data;

public partial class pgRemoveLock : System.Web.UI.Page
{
    clsCommonFunction objCommonFunction ;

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
                    Response.Redirect("DbaDeatils.aspx", true);
                }
                catch (Exception ex) { }
                return;
            }
        }
        if (!IsPostBack)
        {
            BindGrid();
        }
    }
    protected void btnRemove_Click(object sender, EventArgs e)
    {
        try
        {
            int rno = 0;
            int r1 = 0;
            int rowcount = grdVillageList.Rows.Count;
            CheckBox chk;
            while (rowcount > 0)
            {
                chk = (CheckBox)grdVillageList.Rows[rno].FindControl("CheckBox1");

                if (chk.Checked == true)
                {
                    string ccode = ((Label)grdVillageList.Rows[rno].FindControl("lblccode")).Text;

                    //Reset mut_no_flag 
                    objCommonFunction.funUpdate(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_village_census_check", "mut_no_flag=0,user_type=''", "ccode='" + ccode + "'");


                }
                rno++;
                rowcount--;
                chk = null;
            }


            BindGrid();
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();  string error="";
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
        try
        {
            DataSet ds = objCommonFunction.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_village_census_check as vc join  " + Convert.ToString(Session["SchemaName"]) + ".m_village_census as v on vc.ccode=v.ccode", "v.village_name,v.ccode", "vc.mut_no_flag=1", "");

            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                grdVillageList.Visible = true;
                grdVillageList.DataSource = ds;
                grdVillageList.DataBind();
            }
            else
            {
                if (ds != null)
                {
                    grdVillageList.Visible = true;
                    ds.Tables[0].Rows.Add(ds.Tables[0].NewRow());
                    grdVillageList.DataSource = ds.Tables[0];
                    grdVillageList.DataBind();
                    int TotalColumns = grdVillageList.Rows[0].Cells.Count;
                    grdVillageList.Rows[0].Cells.Clear();
                    grdVillageList.Rows[0].Cells.Add(new TableCell());
                    grdVillageList.Rows[0].Cells[0].ColumnSpan = TotalColumns;
                    grdVillageList.Rows[0].Cells[0].Text = "डाटा उपलब्ध नाही.";
                    if (ds.Tables[0].Rows.Count == 1)
                    {
                        ds.Tables[0].Rows.RemoveAt(0);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();  string error="";
            if (Session["UserName"] != null)
                 error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                 error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
}