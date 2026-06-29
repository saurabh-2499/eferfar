using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using NIC.WebLMISLibrary;
using System.Text.RegularExpressions;
using System.Drawing;
using System.Data.Common;
using Npgsql;
using System.Web.Caching;

public partial class pgNameMissmatchDoc : System.Web.UI.Page
{
    string usertype, login_id, pincase1 = "";
    clsCommonFunction objcls ;
    clscommonfunedit objclsedit ;
    clsLREntry objLrEntry;
    DataSet dssroName = null;
    DataSet dssrocode = null;
    DataTable dtNameDetail = new DataTable();

    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

        objLrEntry = new clsLREntry((clsUser)Session["User"]);
         objcls = new clsCommonFunction((clsUser)Session["User"]);
         objclsedit = new clscommonfunedit((clsUser)Session["User"]);
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!Page.IsPostBack)
            {
                usertype = Session["user_type"].ToString();
                login_id = Session["UserName"].ToString();
                hfDistrictCode.Value = Convert.ToString(Session["DistCode"]);
                hfDatabaseName.Value = Convert.ToString(Session["DataBaseName"]);
                hfTalukaCode.Value = Convert.ToString(Session["TalukaCode"]).Trim();
                hfschemaname.Value = Convert.ToString(Session["SchemaName"]);               
                Cache[Page.Request.FilePath+"page_heading"] = "फेरफार संबंधी माहिती";

                DisplayGrid();
                btnSave.Attributes.Add("onclick", "javascript:return DeleteConfirm()");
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

    protected void FillAllGrid(DataTable tbl, GridView grd)
    {
        try
        {
            if (tbl != null && tbl.Rows.Count > 0)
            {
                grd.Visible = true;
                //pnl.Visible = true;

                grd.DataSource = tbl;
                grd.DataBind();
            }
            else
            {
                if (tbl != null)
                {
                    grd.Visible = true;
                    //pnl.Visible = true;
                    tbl.Rows.Add(tbl.NewRow());
                    grd.DataSource = tbl;
                    grd.DataBind();
                    int TotalColumns = grd.Rows[0].Cells.Count;
                    grd.Rows[0].Cells.Clear();
                    grd.Rows[0].Cells.Add(new TableCell());
                    grd.Rows[0].Cells[0].ColumnSpan = TotalColumns;
                    grd.Rows[0].Cells[0].Text = "डाटा उपलब्ध नाही.";
                    if (tbl.Rows.Count == 1)
                    {
                        tbl.Rows.RemoveAt(0);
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

    protected void DisplayGrid()
    {
        try
        {
            pincase1 = "rtrim(((CASE WHEN f7k.pin<>'' THEN cast(f7k.pin as text)|| '/' WHEN f7k.pin='' THEN '' END)  ||";
            pincase1 += "(CASE WHEN f7k.pin1<>'' THEN cast(f7k.pin1 as text)|| '/' WHEN f7k.pin1='' THEN '' END)  ||";
            pincase1 += "(CASE WHEN f7k.pin2<>'' THEN cast(f7k.pin2 as text)|| '/' WHEN f7k.pin2='' THEN '' END)  ||";
            pincase1 += "(CASE WHEN f7k.pin3<>'' THEN cast(f7k.pin3 as text)|| '/' WHEN f7k.pin3='' THEN '' END)  ||";
            pincase1 += "(CASE WHEN f7k.pin4<>'' THEN cast(f7k.pin4 as text)|| '/' WHEN f7k.pin4='' THEN '' END)  ||";
            pincase1 += "(CASE WHEN f7k.pin5<>'' THEN cast(f7k.pin5 as text)|| '/' WHEN f7k.pin5='' THEN '' END)  ||";
            pincase1 += "(CASE WHEN f7k.pin6<>'' THEN cast(f7k.pin6 as text)|| '/' WHEN f7k.pin6='' THEN '' END)  ||";
            pincase1 += "(CASE WHEN f7k.pin7<>'' THEN cast(f7k.pin7 as text)|| '/' WHEN f7k.pin7='' THEN '' END)  ||";
            pincase1 += "(CASE WHEN f7k.pin8<>'' THEN cast(f7k.pin8 as text)|| '/' WHEN f7k.pin8='' THEN '' END)),'/')";
            ViewState["pincase1"] = pincase1;

            this.setSROName();
            DataSet dsReg = objcls.funReturnDataSet(hfDatabaseName.Value, hfschemaname.Value + ".tblinputentry", "censuscode,documentnumber,docyear,surveyno,loginid,'' as sroname,uniquedocnumber,loginid", "village_code='R' and censuscode='" + Convert.ToString(Session["ccode"]) + "'", "documentnumber");

            for (int i = 0; i < dsReg.Tables[0].Rows.Count; i++)
            {
                foreach (DataRow dr in dtNameDetail.Select("srocode='" + Convert.ToString(dsReg.Tables[0].Rows[i]["loginid"]) + "'"))
                {
                    dsReg.Tables[0].Rows[i]["sroname"] = Convert.ToString(dr["sromname"]);
                    //dsReg.AcceptChanges();
                }
                dsReg.AcceptChanges();
            }
            this.FillAllGrid(dsReg.Tables[0], gvDocument);

            //DataSet ds712 = objcls.funReturnDataSet(hfDatabaseName.Value, hfschemaname.Value + ".tblinputentry as t1 join " + hfschemaname.Value + ".tblpartydetails as t2 on t1.documentnumber=t2.documentnumber and t1.docyear=t2.docyear join " + hfschemaname.Value + ".form7_khata as f7k on t1.censuscode=f7k.ccode and t2.khata_no=f7k.khata_no and t2.pins=" + pincase1, "distinct f7k.khata_no,f7k.fname, f7k.mname, f7k.lname,f7k.topan_name,f7k.ccode", "f7k.ccode='" + hfvillageccode.Value + "' and t1.village_code='t' and f7k.marked<>'Y' and f7k.mut_no<" + Convert.ToInt64(Session["imaginary_mutno"]) + "", "");
            //this.FillAllGrid(ds712.Tables[0], gv712, Panel2);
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

    protected void btnSave_Click(object sender, EventArgs e)
    {
        bool cnt = false;
        string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val);;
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
                    try
                    {
                        foreach (GridViewRow grow in gvDocument.Rows)
                        {
                            CheckBox chkdoc = (CheckBox)grow.FindControl("chkdoc");
                            if (chkdoc.Checked)
                            {

                                string uniquedocnumber = ((Label)grow.FindControl("lblUniqueDocNo")).Text;

                                string  year = ((Label)grow.FindControl("lbldocyrs")).Text;
                                string docno = ((Label)grow.FindControl("lbldoc")).Text;
                                string srocode = ((Label)grow.FindControl("lblSroCode")).Text;

                                string articleCode = objcls.funReturnSingleValue(hfDatabaseName.Value, hfschemaname.Value + ".tblinputentry", "articlecode", "uniquedocnumber='" + uniquedocnumber+"' ", "");

                                //if (articleCode == "52")
                                //{
                                //    objcls.funDeleteRecordSevarthID(hfDatabaseName.Value, hfschemaname.Value + ".tblsrodocno_mutno", "uniquedocnumber='" + srocode + "-" + docno + "-" + year + "' ", Convert.ToString(Session["UserName"]), ref dbCommand);
                                //}

                                objcls.funDeleteRecordSevarthID(hfDatabaseName.Value, hfschemaname.Value + ".tblinputentry", "uniquedocnumber='" + uniquedocnumber + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                objcls.funDeleteRecordSevarthID(hfDatabaseName.Value, hfschemaname.Value + ".tblpartydetails", "uniquedocnumber='" + uniquedocnumber + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                objcls.funDeleteRecordSevarthID(hfDatabaseName.Value, hfschemaname.Value + ".tblpropertydetails", "uniquedocnumber='" + uniquedocnumber + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                objcls.funDeleteRecordSevarthID(hfDatabaseName.Value, hfschemaname.Value + ".tblrordetails", "uniquedocnumber='" + uniquedocnumber + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                cnt = true;
                            }
                        }
                        if (cnt == true)
                        {
                            dbTransaction.Commit();
                            lblmsg.Visible = true;
                            lblmsg.Text = "माहिती साठवली";

                            DataSet ds1 = objLrEntry.GetDocTotalPendancyCount(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["UserName"]));
                            Cache.Add(Convert.ToString(Session["UserName"]) + "DOCPendancy", ds1, null, DateTime.Now.AddHours(1), Cache.NoSlidingExpiration, CacheItemPriority.Normal, null);

                        }
                        else
                        {                           
                            string popupScript = "<script language='javascript'>alert('योग्य पर्याय निवडा');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        }
                    }
                    catch (Exception ex)
                    {
                        dbTransaction.Rollback();
                        string popupScript1 = "alert('Kharedi : " + ex.Message.Replace("'", " ") + " ')";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript1);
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
            connection.Close();
        }
        DisplayGrid();
    }
    protected void chkdoc_CheckedChanged(object sender, EventArgs e)
    {
        //btnSave.Enabled = true;
    }

    public DataTable createNewTable(DataTable TableName, string colName, int Number_cols)
    {
        string[] strArray = colName.Split(new char[] { ',' });
        TableName.Columns.Clear();
        for (int i = 0; i < Number_cols; i++)
        {
            TableName.Columns.Add(strArray[i]);
        }
        TableName.AcceptChanges();
        return TableName;
    }

    public void setSROName()
    {
        this.createNewTable(dtNameDetail, "sromname,srocode", 2);
        dssrocode = objcls.funReturnDataSet(hfDatabaseName.Value, hfschemaname.Value + ".tblinputentry", "distinct loginid", "", "");

        if (dssrocode != null && dssrocode.Tables[0].Rows.Count > 0)
        {
            foreach (DataRow dr in dssrocode.Tables[0].Rows)
            {
                dssroName = objcls.funReturnDataSet("rcis_uni.sromaster", "sromname,srocode", "srocode='" + Convert.ToString(dr["loginid"]) + "'", "");
                DataRow drNew = dtNameDetail.NewRow();
                drNew["sromname"] = dssroName.Tables[0].Rows[0]["sromname"];
                drNew["srocode"] = dssroName.Tables[0].Rows[0]["srocode"];
                dtNameDetail.Rows.Add(drNew);
                //dtNameDetail.AcceptChanges();
            }
            dtNameDetail.AcceptChanges();
        }
    }
}