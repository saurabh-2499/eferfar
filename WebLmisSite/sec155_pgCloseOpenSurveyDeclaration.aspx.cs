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
public partial class pgCloseOpenSurveyDeclaration : System.Web.UI.Page
{
    clscommonfun con;
    clsCommonFunction obj;

    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();


        con = new clscommonfun((clsUser)Session["User"]);
        obj = new clsCommonFunction((clsUser)Session["User"]);

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!Page.IsPostBack)
            {
                Cache[Page.Request.FilePath + "page_heading"] = "आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करणे फेरफाराची घोषणा";
                DataTable dtTokan = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey ", "distinct trans_no ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and close_decl=true and open_decl=true and approval_flag=true and descripancy_status =''", "trans_no");
                if (dtTokan != null && dtTokan.Rows.Count > 0)
                {
                    drpParshishtNo.Visible = true;
                    drpParshishtNo.DataSource = dtTokan.DefaultView;
                    drpParshishtNo.DataTextField = dtTokan.Columns[0].ColumnName;
                    drpParshishtNo.DataValueField = dtTokan.Columns[0].ColumnName;
                    drpParshishtNo.DataBind();
                    drpParshishtNo.Items.Insert(0, "---निवडा---");
                }
                else
                {
                    drpParshishtNo.Enabled = false;
                    string popupScript = "<script language='javascript'>alert('आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करणे फेरफाराची घोषणा करण्यासाठी माहिती उपलब्ध नाही.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["UserName"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void drpParshishtNo_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (drpParshishtNo.SelectedIndex != 0)
            {
                lblParshistSelectedDisp.Visible = true;
                lblParshistSelected.Visible = true;
                lblParshistSelected.Text = drpParshishtNo.SelectedItem.Text;
                btnDeclOpen.Enabled = true;
            }
            else
            {
                lblParshistSelectedDisp.Visible = false;
                lblParshistSelected.Visible = false;
                btnDeclOpen.Enabled = false;
                string popupScript = "<script language='javascript'>alert('परिशिष्ट क्रमांक निवडा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["UserName"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void btnDeclOpen_Click(object sender, EventArgs e)
    {
        try
        {
            if (drpParshishtNo.SelectedIndex != 0)
            {
                DataTable dtnewSurveyEntry = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey ", "distinct newsurvey,mut_no ", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and newsurvey <> '' and close_decl=true and open_decl=true and approval_flag=true and trans_no='" + Convert.ToString(lblParshistSelected.Text) + "'", "newsurvey");
                //DataTable dtnewSurveyMutationEntry = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey ", "distinct newsurvey,mut_no ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and newsurvey <> ''  and close_decl=true and open_decl=true and approval_flag=true and trans_no='" + Convert.ToString(lblParshistSelected.Text) + "' and mut_no <>0 ", "");
                //04-06-2024
                // DataTable dtnewSurveyMutationEntry = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey ", "distinct newsurvey,mut_no ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and newsurvey <> ''  and close_decl=true and open_decl=true and approval_flag=true and trans_no='" + Convert.ToString(lblParshistSelected.Text) + "'  and (newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8) in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".mut_kharedi_buyer where ccode='" + Convert.ToString(Session["ccode"]) + "') ", "");

                DataTable dt_sn = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey t ," + (string)Session["SchemaName"] + ".mutregister m", "distinct t.mut_no ", "t.ccode='" + Convert.ToString(Session["ccode"]) + "' and m.ccode=t.ccode   and m.mut_type=118 and mut_status_code =1 and t.mut_no =m.mut_no and newsurvey <> ''  and close_decl=true and open_decl=true and approval_flag=true and trans_no='" + Convert.ToString(lblParshistSelected.Text) + "'  and t.mut_no<>0  ", "t.mut_no");

                if (dt_sn != null && dt_sn.Rows.Count == 1)
                {

                    DataTable dtnewSurveyMutationEntry = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey  ", "distinct newsurvey,mut_no ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and newsurvey <> ''  and close_decl=true and open_decl=true and approval_flag=true and trans_no='" + Convert.ToString(lblParshistSelected.Text) + "'  and mut_no<>0 and (newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8,mut_no) in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,mut_no from " + (string)Session["SchemaName"] + ".mut_kharedi_buyer where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + Convert.ToString(dt_sn.Rows[0]["mut_no"]) + "') ", "");
                    DataTable dtnewSurveyEntry_wmutno = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey ", "distinct newsurvey ", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and newsurvey <> '' and close_decl=true and open_decl=true and approval_flag=true and trans_no='" + Convert.ToString(lblParshistSelected.Text) + "' and (newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8) in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".mut_kharedi_buyer where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + Convert.ToString(dt_sn.Rows[0]["mut_no"]) + "') ", "");
                    if (dtnewSurveyEntry != null && dtnewSurveyEntry.Rows.Count > 0)
                    {
                        if (dtnewSurveyMutationEntry != null && dtnewSurveyMutationEntry.Rows.Count > 0)
                        {
                            if ((dtnewSurveyEntry.Rows.Count == dtnewSurveyMutationEntry.Rows.Count) || (dtnewSurveyEntry.Rows.Count == dtnewSurveyEntry_wmutno.Rows.Count))
                            {
                                string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val); ;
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
                                                //   con.funUpdateValueSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey", "descripancy_status='OK' ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and newsurvey <> ''  and close_decl=true and open_decl=true and approval_flag=true and trans_no='" + Convert.ToString(lblParshistSelected.Text) + "' and mut_no <>0", Convert.ToString(Session["UserName"]), ref dbCommand);

                                                con.funUpdateValueSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey", "descripancy_status='OK',mut_no=" + Convert.ToInt32(dtnewSurveyMutationEntry.Rows[0]["mut_no"]) + " ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and newsurvey <> ''  and close_decl=true and open_decl=true and approval_flag=true and trans_no='" + Convert.ToString(lblParshistSelected.Text) + "' ", Convert.ToString(Session["UserName"]), ref dbCommand);
                                                DataTable dtCloseSurveyMutationEntry = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey ", "distinct ccode, " + Convert.ToInt32(dtnewSurveyMutationEntry.Rows[0]["mut_no"]) + " as mut_no,oldpin, oldpin1, oldpin2, oldpin3,oldpin4, oldpin5, oldpin6, oldpin7, oldpin8", "ccode='" + Convert.ToString(Session["ccode"]) + "' and oldsurvey <> ''  and close_decl=true and open_decl=true and approval_flag=true and trans_no='" + Convert.ToString(lblParshistSelected.Text) + "' and mut_no=0", "");
                                                DataTable dtCloseSurveyMutationEntry_pin = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey ", "distinct ccode, " + Convert.ToInt32(dtnewSurveyMutationEntry.Rows[0]["mut_no"]) + " as mut_no,oldpin as pin , oldpin1 as pin1, oldpin2 as pin2, oldpin3 as pin3,oldpin4 as pin4, oldpin5 as pin5, oldpin6 as pin6, oldpin7 as pin7, oldpin8 as pin8", "ccode='" + Convert.ToString(Session["ccode"]) + "' and oldsurvey <> ''  and close_decl=true and open_decl=true and approval_flag=true and trans_no='" + Convert.ToString(lblParshistSelected.Text) + "' and mut_no=0", "");
                                                if (dtCloseSurveyMutationEntry != null && dtCloseSurveyMutationEntry.Rows.Count > 0)
                                                {

                                                    //select distinct deal_text from mhrorpun_bar.mut_deal  WHERE ccode='272500130317520000' and mut_no= 7893     --  16.8800
                                                    string deal_text = con.funReturnSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".mut_deal", "deal_text", "ccode='" + Session["ccode"] + "'  and mut_no =" + Convert.ToInt32(dtnewSurveyMutationEntry.Rows[0]["mut_no"]) + " ", "");
                                                    foreach (DataRow dr in dtCloseSurveyMutationEntry.Rows)
                                                    {
                                                        con.funInserSingleValueSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".mut_kharedi", "ccode,mut_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,or_code3,or_code4", "'" + Session["ccode"] + "'," + dr["mut_no"] + ",'" + dr["oldpin"] + "', '" + dr["oldpin1"] + "','" + dr["oldpin2"] + "' ,'" + dr["oldpin3"] + "' ,'" + dr["oldpin4"] + "' ,'" + dr["oldpin5"] + "' ,'" + dr["oldpin6"] + "' ,'" + dr["oldpin7"] + "','" + dr["oldpin8"] + "',63,1", Convert.ToString(Session["UserName"]), ref dbCommand);
                                                        con.funInserSingleValueSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".mut_deal", "ccode,mut_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,deal_text", "'" + Session["ccode"] + "'," + Convert.ToInt32(dtnewSurveyMutationEntry.Rows[0]["mut_no"]) + ",'" + dr["oldpin"] + "', '" + dr["oldpin1"] + "','" + dr["oldpin2"] + "' ,'" + dr["oldpin3"] + "' ,'" + dr["oldpin4"] + "' ,'" + dr["oldpin5"] + "' ,'" + dr["oldpin6"] + "' ,'" + dr["oldpin7"] + "','" + dr["oldpin8"] + "','" + deal_text + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                                    }
                                                    con.funUpdateValueSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey", "descripancy_status='OK', mut_no=" + Convert.ToInt32(dtnewSurveyMutationEntry.Rows[0]["mut_no"]) + " ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and oldsurvey <> ''  and close_decl=true and open_decl=true and approval_flag=true and trans_no='" + Convert.ToString(lblParshistSelected.Text) + "' and mut_no = 0  and descripancy_status<>'OK'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                                    // delete html712
                                                    clsFileHandling.deleteHtmlFile(Convert.ToString(Session["DistCode"]).Trim(), Convert.ToString(Session["TalukaCode"]), Convert.ToString(Session["ccode"]), dtCloseSurveyMutationEntry_pin);
                                                    dbTransaction.Commit();
                                                }

                                                btnDeclOpen.Enabled = false;
                                                drpParshishtNo.SelectedIndex = 0;
                                                drpParshishtNo.Enabled = false;
                                                lblParshistSelectedDisp.Visible = false;
                                                lblParshistSelected.Visible = false;
                                                lblParshistSelected.Text = string.Empty;
                                                string popupScript = "<script language='javascript'>alert('आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करण्यासाठी फेरफार साठविल्याची घोषणा साठविण्यात आली आहे.');</script>";
                                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                                return;

                                            }
                                            catch (Exception ex)
                                            {
                                                ExceptionHandling excpt = new ExceptionHandling();
                                                if (Session["UserName"] != null)
                                                    Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                                                else
                                                    Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                                                string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
                                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                            }
                                        }
                                    }
                                    connection.Close();
                                }
                            }
                            else
                            {
                                //DataTable dtnewSurveyEntry = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey ", "distinct newsurvey ", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and newsurvey <> '' and close_decl=true and open_decl=true and approval_flag=true and trans_no='" + Convert.ToString(lblParshistSelected.Text) + "' and (newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8) in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".mut_kharedi_buyer where ccode='" + Convert.ToString(Session["ccode"]) + "') ", "");
                                string survey = string.Empty;
                                foreach (DataRow dr in dtnewSurveyEntry.Select("mut_no=0"))
                                {
                                    survey += dr["newsurvey"] + " ,";
                                   
                                }

                                survey = survey.Trim(',');
                                btnDeclOpen.Enabled = false;
                                string popupScript = "<script language='javascript'>alert('आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करण्यासाठी  सर्व्हे क्रमांक " + survey + " साठी फेरफार साठविलेला नाही. सामान्य फेरफारातील, अपूर्ण फेरफाराची माहिती भरा या पर्यायातुन फेरफार क्रमांक " + dtnewSurveyMutationEntry.Rows[0]["mut_no"] + "  निवडुन  फेरफार साठवा करुन आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करणे फेरफार साठविल्याची घोषणा करावी.');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                return;
                            }
                        }
                        else
                        {
                            btnDeclOpen.Enabled = false;
                            lblParshistSelectedDisp.Visible = false;
                            lblParshistSelected.Text = string.Empty;
                            lblParshistSelected.Visible = false;

                            drpParshishtNo.SelectedIndex = 0;
                            string popupScript = "<script language='javascript'>alert('आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करण्यासाठी एका ही सर्व्हे क्रमांकासाठी फेरफार साठविलेला नाही. फेरफार साठवा करुन आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करणे फेरफार साठविल्याची घोषणा करावी.');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            return;
                        }
                    }
                    else
                    {
                        btnDeclOpen.Enabled = false;
                        lblParshistSelectedDisp.Visible = false;
                        lblParshistSelected.Text = string.Empty;
                        lblParshistSelected.Visible = false;
                        drpParshishtNo.SelectedIndex = 0;
                        string popupScript = "<script language='javascript'>alert('आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करणे फेरफाराची घोषणा करण्यासाठी माहिती उपलब्ध नाही.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        return;
                    }

                }
                else
                {
                    btnDeclOpen.Enabled = false;
                    lblParshistSelectedDisp.Visible = false;
                    lblParshistSelected.Text = string.Empty;
                    lblParshistSelected.Visible = false;
                    drpParshishtNo.SelectedIndex = 0;
                    string popupScript = "<script language='javascript'>alert('आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करणे फेरफाराची घोषणा करण्यासाठी फेरफार क्रमांकाची योग्य माहिती उपलब्ध नाही.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;
                }
            }
            else
            {
                btnDeclOpen.Enabled = false;
                lblParshistSelectedDisp.Visible = false;
                lblParshistSelected.Visible = false;
                btnDeclOpen.Enabled = false;
                string popupScript = "<script language='javascript'>alert('परिशिष्ट क्रमांक निवडा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["UserName"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
}