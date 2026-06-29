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

public partial class sec155_orderMutationsDeclaration : System.Web.UI.Page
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
        try
        {
            if (!Page.IsPostBack)
            {
                Cache[Page.Request.FilePath + "page_heading"] = "आदेश फेरफारातील सर्व सर्व्हे क्रमांक साठवल्याची घोषणा करणे";
            }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["UserName"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('" + Convert.ToString(Session["Error"]) + "');", true);
        }
    }
    protected void rdlOptions_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            lblSurveyNo.Text = string.Empty;
            ddlMutNo.DataSource = null;
            ddlMutNo.DataBind();
            DataTable dt = new DataTable();
            if (rdlOptions.SelectedValue == "1")
            {
                dt = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi m ," + Convert.ToString(Session["SchemaName"]) + ".mutregister  r, " + Convert.ToString(Session["SchemaName"]) + ".m_village_census v ", "distinct m.mut_no", "m.ccode= '" + Convert.ToString(Session["ccode"]) + "' and m.ccode=r.ccode  and m.ccode=v.ccode and m.mut_no=r.mut_no and m.mut_no > v.pending_mut_no_cnt and or_code4=0 and mut_status_code=1  and or_code3=63  and mut_type <> 118 and m.mut_no not in (select mut_no from " + Convert.ToString(Session["SchemaName"]) + ".tbl_155_order_mutattions where  ccode='" + Convert.ToString(Session["ccode"]) + "')", "mut_no");
                if (dt != null && dt.Rows.Count > 0)
                {
                    ddlMutNo.DataSource = dt.DefaultView;
                    ddlMutNo.DataValueField = dt.Columns["mut_no"].ToString();
                    ddlMutNo.DataTextField = dt.Columns["mut_no"].ToString();
                    ddlMutNo.DataBind();
                    ddlMutNo.Items.Insert(0, "---निवडा---");
                    ddlMutNo.Enabled = true;

                    Session["option"] = 1;
                }
                else
                {
                    dt = null;
                    ddlMutNo.DataSource = null;
                    ddlMutNo.DataBind();
                    ddlMutNo.Enabled = false;
                  
                    string popupScript = "<script language='javascript'>alert('७/१२ बंद करणे फेरफार, फेरफारातील सर्व सर्व्हे क्रमांक साठवल्याची घोषणा करण्यासाठी माहिती उपलब्ध नाही.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;
                }
            }
            if (rdlOptions.SelectedValue == "2")
            {
                dt = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi m ," + Convert.ToString(Session["SchemaName"]) + ".mutregister  r, " + Convert.ToString(Session["SchemaName"]) + ".m_village_census v ", "distinct m.mut_no", "m.ccode= '" + Convert.ToString(Session["ccode"]) + "' and m.ccode=r.ccode  and m.ccode=v.ccode and m.mut_no=r.mut_no and m.mut_no > v.pending_mut_no_cnt and or_code4=0 and mut_status_code=1  and or_code3=166 and m.mut_no  not in (select mut_no from " + Convert.ToString(Session["SchemaName"]) + ".tbl_155_order_mutattions where  ccode='" + Convert.ToString(Session["ccode"]) + "')", "mut_no");
                if (dt != null && dt.Rows.Count > 0)
                {
                    ddlMutNo.DataSource = dt.DefaultView;
                    ddlMutNo.DataValueField = dt.Columns["mut_no"].ToString();
                    ddlMutNo.DataTextField = dt.Columns["mut_no"].ToString();
                    ddlMutNo.DataBind();
                    ddlMutNo.Items.Insert(0, "---निवडा---");
                    ddlMutNo.Enabled = true;

                    Session["option"] = 2;
                }
                else
                {
                    dt = null;
                    ddlMutNo.DataSource = null;
                    ddlMutNo.DataBind();
                    ddlMutNo.Enabled = false;
                    string popupScript = "<script language='javascript'>alert('सर्व्हे क्र बदलणे,फेरफारातील सर्व सर्व्हे क्रमांक साठवल्याची घोषणा करण्यासाठी माहिती उपलब्ध नाही.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;
                }

            }
            if (rdlOptions.SelectedValue == "3")
            {
                dt = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi_seller", "distinct mut_no", " ccode= '" + Convert.ToString(Session["ccode"]) + "' and seller_usrno=52 and mut_no in (select m.mut_no from " + Convert.ToString(Session["SchemaName"]) + ".mut_kharedi m , " + Convert.ToString(Session["SchemaName"]) + ".mutregister  r," + Convert.ToString(Session["SchemaName"]) + ".m_village_census v where m.ccode= '" + Convert.ToString(Session["ccode"]) + "' and m.ccode=r.ccode  and m.ccode=v.ccode and m.mut_no=r.mut_no and m.mut_no > v.pending_mut_no_cnt and or_code4=0 and mut_status_code=1) and  mut_no not in (select mut_no from " + Convert.ToString(Session["SchemaName"]) + ".tbl_155_order_mutattions where  ccode='" + Convert.ToString(Session["ccode"]) + "')", "mut_no");
                if (dt != null && dt.Rows.Count > 0)
                {
                   

                    ddlMutNo.DataSource = dt.DefaultView;
                    ddlMutNo.DataValueField = dt.Columns["mut_no"].ToString();
                    ddlMutNo.DataTextField = dt.Columns["mut_no"].ToString();
                    ddlMutNo.DataBind();
                    ddlMutNo.Items.Insert(0, "---निवडा---");
                    ddlMutNo.Enabled = true;

                    Session["option"] = 3;
                }
                else
                {
                    dt = null;
                    ddlMutNo.DataSource = null;
                    ddlMutNo.DataBind();
                    ddlMutNo.Enabled = false;
                    string popupScript = "<script language='javascript'>alert('भुधारणा प्रकारात बदल फेरफार,फेरफारातील सर्व सर्व्हे क्रमांक साठवल्याची घोषणा करण्यासाठी माहिती उपलब्ध नाही.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;
                }

            }
            if (rdlOptions.SelectedValue == "4")
            {
                //dt = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi m ," + Convert.ToString(Session["SchemaName"]) + ".mutregister  r, " + Convert.ToString(Session["SchemaName"]) + ".m_village_census v ", "distinct m.mut_no", "m.ccode= '" + Convert.ToString(Session["ccode"]) + "' and m.ccode=r.ccode  and m.ccode=v.ccode and m.mut_no=r.mut_no and m.mut_no > v.pending_mut_no_cnt and or_code4=0 and mut_status_code=1  and or_code1=2 and or_code3=53  and mut_name='बिनशेती  आदेश ( NA)' and m.mut_no not in (select mut_no from " + Convert.ToString(Session["SchemaName"]) + ".tbl_155_order_mutattions where  ccode='" + Convert.ToString(Session["ccode"]) + "')", "mut_no");
                dt = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi m ," + Convert.ToString(Session["SchemaName"]) + ".mutregister  r, " + Convert.ToString(Session["SchemaName"]) + ".m_village_census v ", "distinct m.mut_no", "m.ccode= '" + Convert.ToString(Session["ccode"]) + "' and m.ccode=r.ccode  and m.ccode=v.ccode and m.mut_no=r.mut_no and m.mut_no > v.pending_mut_no_cnt and or_code4=0 and mut_status_code=1   and mut_name='बिनशेती  आदेश ( NA)' and m.mut_no not in (select mut_no from " + Convert.ToString(Session["SchemaName"]) + ".tbl_155_order_mutattions where  ccode='" + Convert.ToString(Session["ccode"]) + "')", "mut_no");
                if (dt != null && dt.Rows.Count > 0)
                {
                    ddlMutNo.DataSource = dt.DefaultView;
                    ddlMutNo.DataValueField = dt.Columns["mut_no"].ToString();
                    ddlMutNo.DataTextField = dt.Columns["mut_no"].ToString();
                    ddlMutNo.DataBind();
                    ddlMutNo.Items.Insert(0, "---निवडा---");
                    ddlMutNo.Enabled = true;

                    Session["option"] = 4;
                }
                else
                {
                    dt = null;
                    ddlMutNo.DataSource = null;
                    ddlMutNo.DataBind();
                    ddlMutNo.Enabled = false;
                    string popupScript = "<script language='javascript'>alert('बिनशेती आदेश फेरफार,फेरफारातील सर्व सर्व्हे क्रमांक साठवल्याची घोषणा करण्यासाठी माहिती उपलब्ध नाही.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;
                }
            }
            if (rdlOptions.SelectedValue == "5")
            {

                dt = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi m ," + Convert.ToString(Session["SchemaName"]) + ".mutregister  r, " + Convert.ToString(Session["SchemaName"]) + ".m_village_census v ", "distinct m.mut_no", "m.ccode= '" + Convert.ToString(Session["ccode"]) + "' and m.ccode=r.ccode  and m.ccode=v.ccode and m.mut_no=r.mut_no and m.mut_no > v.pending_mut_no_cnt and or_code4=0 and mut_status_code=1  and or_code3=75  and mut_name='बंद ७/१२ आदेशाने सुरु करणे' and mut_type=51 and m.mut_no not in (select mut_no from " + Convert.ToString(Session["SchemaName"]) + ".tbl_155_order_mutattions where  ccode='" + Convert.ToString(Session["ccode"]) + "')", "mut_no");
                if (dt != null && dt.Rows.Count > 0)
                {
                    ddlMutNo.DataSource = dt.DefaultView;
                    ddlMutNo.DataValueField = dt.Columns["mut_no"].ToString();
                    ddlMutNo.DataTextField = dt.Columns["mut_no"].ToString();
                    ddlMutNo.DataBind();
                    ddlMutNo.Items.Insert(0, "---निवडा---");
                    ddlMutNo.Enabled = true;

                    Session["option"] = 5;
                }
                else
                {

                    dt = null;
                    ddlMutNo.DataSource = null;
                    ddlMutNo.DataBind();
                    ddlMutNo.Enabled = false;
                    string popupScript = "<script language='javascript'>alert('बंद ७/१२ आदेशाने सुरु करणे फेरफार,फेरफारातील सर्व सर्व्हे क्रमांक साठवल्याची घोषणा करण्यासाठी माहिती उपलब्ध नाही.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;
                }


            }
            if (rdlOptions.SelectedValue == "6")
            {

                dt = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi m ," + Convert.ToString(Session["SchemaName"]) + ".mutregister  r, " + Convert.ToString(Session["SchemaName"]) + ".m_village_census v ", "distinct m.mut_no", "m.ccode= '" + Convert.ToString(Session["ccode"]) + "' and m.ccode=r.ccode  and m.ccode=v.ccode and m.mut_no=r.mut_no and m.mut_no > v.pending_mut_no_cnt and or_code4<>2 and mut_status_code<>0    and trim(mut_name)='आदेशाने भूधारणा बदलणे, अनुषंगिक भोगवटा आणि इतर अधिकारात दुरुस्ती करणे' and mut_type=74 and m.mut_no not in (select mut_no from " + Convert.ToString(Session["SchemaName"]) + ".tbl_155_order_mutattions where  ccode='" + Convert.ToString(Session["ccode"]) + "')", "mut_no");
                if (dt != null && dt.Rows.Count > 0)
                {
                    ddlMutNo.DataSource = dt.DefaultView;
                    ddlMutNo.DataValueField = dt.Columns["mut_no"].ToString();
                    ddlMutNo.DataTextField = dt.Columns["mut_no"].ToString();
                    ddlMutNo.DataBind();
                    ddlMutNo.Items.Insert(0, "---निवडा---");
                    ddlMutNo.Enabled = true;

                    Session["option"] = 6;
                }
                else
                {

                    dt = null;
                    ddlMutNo.DataSource = null;
                    ddlMutNo.DataBind();
                    ddlMutNo.Enabled = false;
                    string popupScript = "<script language='javascript'>alert('आदेशाने भूधारणा बदलणे, अनुषंगिक भोगवटा आणि इतर अधिकारात दुरुस्ती करणे फेरफारातील सर्व सर्व्हे क्रमांक साठवल्याची घोषणा करण्यासाठी माहिती उपलब्ध नाही.');</script>";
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
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('" + Convert.ToString(Session["Error"]) + "');", true);
        }

    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (Request.Form["confirm_value"] != "notOk")
        {
            if(ddlMutNo.SelectedIndex == 0)
            {
                btnSave.Enabled = false;
                string popupScript = "<script language='javascript'>alert('फेरफार क्रमांक निवडा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }
            string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val);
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
                        dbCommand.CommandType = CommandType.Text;
                        try
                        {
                            int status = 0;
                            int tenure_code = 0;
                            DataTable dt = new DataTable();
                            DataTable dt_details = new DataTable();




                            int chkGOvLand = obj.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_tah_permission", "Count(*)", " ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + ddlMutNo.SelectedItem.Text.ToString() + "'", "");
                            if (chkGOvLand > 0)
                            {
                                string order_no = obj.funReturnSingleValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_tah_permission", "order_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + ddlMutNo.SelectedItem.Text.ToString() + "'", "");
                                int mut_no_order_no = obj.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_tah_permission", "count(*)", "ccode = '" + (string)Session["ccode"] + "' and  order_no='" + order_no + "'  and  mut_no = 0", "");
                                if (mut_no_order_no > 0)
                                {
                                    string popupScript = "alert('संबंधित ग्राम महसूल अधिकारी यांनी सरकार अथवा सरकारी पट्टेदार जमिनीसाठी आदेशाचा फेरफाराची एन्ट्री आदेशातील सर्व सर्व्हे क्रमांकासाठी करणे आवश्यक आहे याची नोंद घ्यावी. यासाठी मेनू मधिल फेरफाराची माहिती भरणे -> नोंदणीकृत व अ-नोंदणीकृत फेरफार -> अ-नोंदणीकृत फेरफार -> भूधारणा सरकार/सरकारी पट्टेदार असलेल्या सर्व्हे क्रमांकावर फेरफार घेण्याचा आदेश बघणे या पर्यायात  आदेश क्रमांक : " + order_no + " ची  माहिती  पहावी.');";
                                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                                    return;
                                }
                            }



                            string mut_name_type = obj.funReturnSingleValue(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".mutregister", "distinct mut_name||'#'||mut_type", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + ddlMutNo.SelectedItem.Text.ToString() + "'", "");
                            if (Convert.ToString(Session["option"]) != string.Empty && Convert.ToInt32(Session["option"]) == 1)
                            {
                                DataTable dt_survey = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,string_agg(rtrim(pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6||'/'||pin7||'/'||pin8,'/'),',')survey", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + ddlMutNo.SelectedItem.Text.ToString() + "' group by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                                if (dt_survey != null && dt_survey.Rows.Count > 0)
                                {
                                    for (int i = 0; i < dt_survey.Rows.Count; i++)
                                    {
                                        tenure_code = obj.funReturnSingleValueInt(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7", "tenure_code", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin='" + Convert.ToString(dt_survey.Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dt_survey.Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dt_survey.Rows[i]["pin2"]) + "' and  pin3='" + Convert.ToString(dt_survey.Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dt_survey.Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dt_survey.Rows[i]["pin5"]) + "' and  pin6='" + Convert.ToString(dt_survey.Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dt_survey.Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dt_survey.Rows[i]["pin8"]) + "'", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                                        if (tenure_code == 2)
                                        {
                                            dt_details = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7 f," + Convert.ToString(Session["SchemaName"]) + ".m_tenure_restriction s ", "f.tenure_code,f.tenure_sub_code, f.tenure_sub_code1,'भोगवटादार वर्ग - 2' as tenure_name,tenure_sub_name,'' as tenure_sub_name1, Case when khand_no='2' then 'आर. चौ.मी.' else'हे.आर. चौ.मी.' end  as unit, khand_no as unit_code ", "f.ccode = '" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(dt_survey.Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dt_survey.Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dt_survey.Rows[i]["pin2"]) + "' and  pin3='" + Convert.ToString(dt_survey.Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dt_survey.Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dt_survey.Rows[i]["pin5"]) + "' and  pin6='" + Convert.ToString(dt_survey.Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dt_survey.Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dt_survey.Rows[i]["pin8"]) + "' and   f.tenure_code=2 and s.tenure_code=2 and  f.tenure_sub_code=s.code_no  ", "");
                                        }
                                        else
                                        {
                                            dt_details = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7 f ," + Convert.ToString(Session["SchemaName"]) + ".m_tenure m ," + Convert.ToString(Session["SchemaName"]) + ".m_tenure_sub s ," + Convert.ToString(Session["SchemaName"]) + ".m_tenure_sub1 s1", "f.tenure_code,f.tenure_sub_code, f.tenure_sub_code1,tenure_name,tenure_sub_name,tenure_sub_name1, Case when khand_no='2' then 'आर. चौ.मी.' else 'हे.आर. चौ.मी.' end  as unit, khand_no as unit_code ", "f.ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin='" + Convert.ToString(dt_survey.Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dt_survey.Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dt_survey.Rows[i]["pin2"]) + "' and  pin3='" + Convert.ToString(dt_survey.Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dt_survey.Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dt_survey.Rows[i]["pin5"]) + "' and  pin6='" + Convert.ToString(dt_survey.Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dt_survey.Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dt_survey.Rows[i]["pin8"]) + "' and   f.tenure_code=m.tenure_code and f.tenure_code=s.tenure_code and f.tenure_code=s1.tenure_code and f.tenure_sub_code=s.tenure_sub_code  and f.tenure_sub_code=s1.tenure_sub_code and f.tenure_sub_code1=s1.tenure_sub_code1", "");
                                        }
                                        DataTable dt_area = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7_area", "distinct net_culti_area_h,potkharaba_a_h,potkharaba_b_h, na_area_h, total_area_h", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin='" + Convert.ToString(dt_survey.Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dt_survey.Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dt_survey.Rows[i]["pin2"]) + "' and  pin3='" + Convert.ToString(dt_survey.Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dt_survey.Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dt_survey.Rows[i]["pin5"]) + "' and  pin6='" + Convert.ToString(dt_survey.Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dt_survey.Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dt_survey.Rows[i]["pin8"]) + "'", "");

                                        if (dt_details != null && dt_details.Rows.Count > 0 && dt_area != null && dt_area.Rows.Count > 0)
                                        {
                                            obj.funInserSingleValueSevarthID(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_155_order_mutattions", "ccode,oldpin,oldpin1,oldpin2,oldpin3,oldpin4,oldpin5,oldpin6,oldpin7,oldpin8,oldsurvey,old_tenure_code,old_tenure_sub_code,old_tenure_sub_code1,old_tenure_name, old_tenure_sub_name, old_tenure_sub1_name, oldunit_code, oldunit,net_culti_area_h_old, potkharaba_a_h_old, potkharaba_b_h_old,na_area_h_old,total_area_h_old,section,mut_no,mut_type, mut_name, talathi_sevarthid,status, save_date", "'" + Convert.ToString(Session["ccode"]) + "' ,'" + Convert.ToString(dt_survey.Rows[i]["pin"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin1"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin2"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin3"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin4"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin5"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin6"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin7"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin8"]) + "','" + Convert.ToString(dt_survey.Rows[i]["survey"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_code"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_sub_code"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_sub_code1"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_name"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_sub_name"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_sub_name1"]) + "','" + Convert.ToString(dt_details.Rows[0]["unit_code"]) + "','" + Convert.ToString(dt_details.Rows[0]["unit"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["net_culti_area_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["potkharaba_a_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["potkharaba_b_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["na_area_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["total_area_h"]) + "',1,'" + ddlMutNo.SelectedItem.Text.ToString() + "','" + Convert.ToString(mut_name_type.Split('#')[1]) + "','" + Convert.ToString(mut_name_type.Split('#')[0]) + "','" + (string)Session["UserName"] + "','Declared',now()", (string)Session["UserName"], ref dbCommand);
                                        }
                                        else
                                        {
                                            DataTable dt_tenure_unit = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7 f" , "distinct f.tenure_code,f.tenure_sub_code, f.tenure_sub_code1, Case when khand_no='2' then 'आर. चौ.मी.' else'हे.आर. चौ.मी.' end  as unit, khand_no as unit_code ", "f.ccode = '" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(dt_survey.Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dt_survey.Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dt_survey.Rows[i]["pin2"]) + "' and  pin3='" + Convert.ToString(dt_survey.Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dt_survey.Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dt_survey.Rows[i]["pin5"]) + "' and  pin6='" + Convert.ToString(dt_survey.Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dt_survey.Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dt_survey.Rows[i]["pin8"]) + "'", "");
                                            if (dt_tenure_unit != null && dt_tenure_unit.Rows.Count > 0)
                                            {
                                                string tenure_name = string.Empty;
                                                string tenure_sub_name = string.Empty;
                                                string tenure_sub_name1 = string.Empty;

                                                tenure_name = obj.funReturnSingleValue(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_tenure", "distinct tenure_name", "tenure_code='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) + "'", "");
                                                if (Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) == "2")
                                                {
                                                    tenure_sub_name = obj.funReturnSingleValue(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_tenure_restriction", "distinct tenure_sub_name", "tenure_code='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) + "' and code_no='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code"]) + "'", "");
                                                }
                                                else
                                                {
                                                    tenure_sub_name = obj.funReturnSingleValue(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_tenure_sub", "distinct tenure_sub_name", "tenure_code='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) + "' and tenure_sub_code='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code"]) + "'", "");
                                                }
                                                tenure_sub_name1 = obj.funReturnSingleValue(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_tenure_sub1", "distinct tenure_sub_name1", "tenure_code='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) + "' and tenure_sub_code='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code"]) + "' and tenure_sub_code1='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code1"]) + "'", "");
                                                if (dt_area != null && dt_area.Rows.Count == 0)
                                                {
                                                    decimal net_culti_area_h = 0, potkharaba_a_h = 0, potkharaba_b_h = 0, na_area_h = 0, total_area_h = 0;
                                                    obj.funInserSingleValueSevarthID(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_155_order_mutattions", "ccode,oldpin,oldpin1,oldpin2,oldpin3,oldpin4,oldpin5,oldpin6,oldpin7,oldpin8,oldsurvey,old_tenure_code,old_tenure_sub_code,old_tenure_sub_code1,old_tenure_name, old_tenure_sub_name, old_tenure_sub1_name, oldunit_code, oldunit,net_culti_area_h_old, potkharaba_a_h_old, potkharaba_b_h_old,na_area_h_old,total_area_h_old,section,mut_no,mut_type, mut_name, talathi_sevarthid,status, save_date", "'" + Convert.ToString(Session["ccode"]) + "' ,'" + Convert.ToString(dt_survey.Rows[i]["pin"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin1"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin2"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin3"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin4"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin5"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin6"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin7"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin8"]) + "','" + Convert.ToString(dt_survey.Rows[i]["survey"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code1"]) + "','" + Convert.ToString(tenure_name) + "','" + Convert.ToString(tenure_sub_name) + "','" + Convert.ToString(tenure_sub_name1) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["unit_code"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["unit"]) + "','" + Convert.ToDecimal(net_culti_area_h) + "','" + Convert.ToDecimal(potkharaba_a_h) + "','" + Convert.ToDecimal(potkharaba_b_h) + "','" + Convert.ToDecimal(na_area_h) + "','" + Convert.ToDecimal(total_area_h) + "',1,'" + ddlMutNo.SelectedItem.Text.ToString() + "','" + Convert.ToString(mut_name_type.Split('#')[1]) + "','" + Convert.ToString(mut_name_type.Split('#')[0]) + "','" + (string)Session["UserName"] + "','Declared',now()", (string)Session["UserName"], ref dbCommand);
                                                }
                                                else
                                                {
                                                    obj.funInserSingleValueSevarthID(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_155_order_mutattions", "ccode,oldpin,oldpin1,oldpin2,oldpin3,oldpin4,oldpin5,oldpin6,oldpin7,oldpin8,oldsurvey,old_tenure_code,old_tenure_sub_code,old_tenure_sub_code1,old_tenure_name, old_tenure_sub_name, old_tenure_sub1_name, oldunit_code, oldunit,net_culti_area_h_old, potkharaba_a_h_old, potkharaba_b_h_old,na_area_h_old,total_area_h_old,section,mut_no,mut_type, mut_name, talathi_sevarthid,status, save_date", "'" + Convert.ToString(Session["ccode"]) + "' ,'" + Convert.ToString(dt_survey.Rows[i]["pin"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin1"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin2"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin3"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin4"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin5"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin6"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin7"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin8"]) + "','" + Convert.ToString(dt_survey.Rows[i]["survey"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code1"]) + "','" + Convert.ToString(tenure_name) + "','" + Convert.ToString(tenure_sub_name) + "','" + Convert.ToString(tenure_sub_name1) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["unit_code"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["unit"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["net_culti_area_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["potkharaba_a_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["potkharaba_b_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["na_area_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["total_area_h"]) + "',1,'" + ddlMutNo.SelectedItem.Text.ToString() + "','" + Convert.ToString(mut_name_type.Split('#')[1]) + "','" + Convert.ToString(mut_name_type.Split('#')[0]) + "','" + (string)Session["UserName"] + "','Declared',now()", (string)Session["UserName"], ref dbCommand);
                                                }
                                            }
                                        }
                                        status = 1;
                                    }
                                }

                            }

                            if (Convert.ToString(Session["option"]) != string.Empty && Convert.ToInt32(Session["option"]) == 2)
                            {
                                DataTable dt_mks = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi_seller", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,string_agg(rtrim(pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6||'/'||pin7||'/'||pin8,'/'),',')survey,usrno", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + ddlMutNo.SelectedItem.Text.ToString() + "' group by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,usrno", "usrno");
                                DataTable dt_mkb = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi_buyer", " distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,string_agg(rtrim(pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6||'/'||pin7||'/'||pin8,'/'),',')survey,usrno", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + ddlMutNo.SelectedItem.Text.ToString() + "' group by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,usrno", "usrno");
                                if (dt_mks != null && dt_mks.Rows.Count > 0)
                                {
                                    for (int i = 0; i < dt_mks.Rows.Count; i++)
                                    {
                                        tenure_code = obj.funReturnSingleValueInt(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7", "tenure_code", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin='" + Convert.ToString(dt_mks.Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dt_mks.Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dt_mks.Rows[i]["pin2"]) + "' and  pin3='" + Convert.ToString(dt_mks.Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dt_mks.Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dt_mks.Rows[i]["pin5"]) + "' and  pin6='" + Convert.ToString(dt_mks.Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dt_mks.Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dt_mks.Rows[i]["pin8"]) + "'", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                                        if (tenure_code == 2)
                                        {
                                            dt_details = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7 f," + Convert.ToString(Session["SchemaName"]) + ".m_tenure_restriction s ", "f.tenure_code,f.tenure_sub_code, f.tenure_sub_code1,'भोगवटादार वर्ग - 2' as tenure_name,tenure_sub_name,'' as tenure_sub_name1, Case when khand_no='2' then 'आर. चौ.मी.' else'हे.आर. चौ.मी.' end  as unit, khand_no as unit_code ", "f.ccode = '" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(dt_mks.Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dt_mks.Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dt_mks.Rows[i]["pin2"]) + "' and  pin3='" + Convert.ToString(dt_mks.Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dt_mks.Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dt_mks.Rows[i]["pin5"]) + "' and  pin6='" + Convert.ToString(dt_mks.Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dt_mks.Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dt_mks.Rows[i]["pin8"]) + "' and   f.tenure_code=2 and s.tenure_code=2 and  f.tenure_sub_code=s.code_no  ", "");
                                        }
                                        else
                                        {
                                            dt_details = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7 f ," + Convert.ToString(Session["SchemaName"]) + ".m_tenure m ," + Convert.ToString(Session["SchemaName"]) + ".m_tenure_sub s ," + Convert.ToString(Session["SchemaName"]) + ".m_tenure_sub1 s1", "f.tenure_code,f.tenure_sub_code, f.tenure_sub_code1,tenure_name,tenure_sub_name,tenure_sub_name1, Case when khand_no='2' then 'आर. चौ.मी.' else 'हे.आर. चौ.मी.' end  as unit, khand_no as unit_code ", "f.ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin='" + Convert.ToString(dt_mks.Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dt_mks.Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dt_mks.Rows[i]["pin2"]) + "' and  pin3='" + Convert.ToString(dt_mks.Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dt_mks.Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dt_mks.Rows[i]["pin5"]) + "' and  pin6='" + Convert.ToString(dt_mks.Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dt_mks.Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dt_mks.Rows[i]["pin8"]) + "' and   f.tenure_code=m.tenure_code and f.tenure_code=s.tenure_code and f.tenure_code=s1.tenure_code and f.tenure_sub_code=s.tenure_sub_code  and f.tenure_sub_code=s1.tenure_sub_code and f.tenure_sub_code1=s1.tenure_sub_code1", "");
                                        }
                                        DataTable dt_area = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7_area", "distinct net_culti_area_h,potkharaba_a_h,potkharaba_b_h, na_area_h, total_area_h", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin='" + Convert.ToString(dt_mks.Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dt_mks.Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dt_mks.Rows[i]["pin2"]) + "' and  pin3='" + Convert.ToString(dt_mks.Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dt_mks.Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dt_mks.Rows[i]["pin5"]) + "' and  pin6='" + Convert.ToString(dt_mks.Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dt_mks.Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dt_mks.Rows[i]["pin8"]) + "'", "");
                                        if (dt_details != null && dt_details.Rows.Count > 0 && dt_area != null && dt_area.Rows.Count > 0)
                                        {
                                            obj.funInserSingleValueSevarthID(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_155_order_mutattions", "ccode,oldpin,oldpin1,oldpin2,oldpin3,oldpin4,oldpin5,oldpin6,oldpin7,oldpin8,oldsurvey,newpin, newpin1, newpin2, newpin3, newpin4, newpin5, newpin6, newpin7, newpin8, newsurvey,old_tenure_code,old_tenure_sub_code,old_tenure_sub_code1,old_tenure_name, old_tenure_sub_name, old_tenure_sub1_name, oldunit_code, oldunit,net_culti_area_h_old, potkharaba_a_h_old, potkharaba_b_h_old,na_area_h_old,total_area_h_old,section,mut_no,mut_type, mut_name, talathi_sevarthid,status, save_date", "'" + Convert.ToString(Session["ccode"]) + "' ,'" + Convert.ToString(dt_mks.Rows[i]["pin"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin1"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin2"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin3"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin4"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin5"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin6"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin7"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin8"]) + "','" + Convert.ToString(dt_mks.Rows[i]["survey"]) + "','" + Convert.ToString(dt_mkb.Rows[i]["pin"]) + "','" + Convert.ToString(dt_mkb.Rows[i]["pin1"]) + "','" + Convert.ToString(dt_mkb.Rows[i]["pin2"]) + "','" + Convert.ToString(dt_mkb.Rows[i]["pin3"]) + "','" + Convert.ToString(dt_mkb.Rows[i]["pin4"]) + "','" + Convert.ToString(dt_mkb.Rows[i]["pin5"]) + "','" + Convert.ToString(dt_mkb.Rows[i]["pin6"]) + "','" + Convert.ToString(dt_mkb.Rows[i]["pin7"]) + "','" + Convert.ToString(dt_mkb.Rows[i]["pin8"]) + "','" + Convert.ToString(dt_mkb.Rows[i]["survey"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_code"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_sub_code"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_sub_code1"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_name"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_sub_name"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_sub_name1"]) + "','" + Convert.ToString(dt_details.Rows[0]["unit_code"]) + "','" + Convert.ToString(dt_details.Rows[0]["unit"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["net_culti_area_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["potkharaba_a_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["potkharaba_b_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["na_area_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["total_area_h"]) + "',2,'" + ddlMutNo.SelectedItem.Text.ToString() + "','" + Convert.ToString(mut_name_type.Split('#')[1]) + "','" + Convert.ToString(mut_name_type.Split('#')[0]) + "','" + (string)Session["UserName"] + "','Declared',now()", (string)Session["UserName"], ref dbCommand);
                                        }
                                        else
                                        {
                                            DataTable dt_tenure_unit = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7 f" , "distinct f.tenure_code,f.tenure_sub_code, f.tenure_sub_code1, Case when khand_no='2' then 'आर. चौ.मी.' else'हे.आर. चौ.मी.' end  as unit, khand_no as unit_code ", "f.ccode = '" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(dt_mks.Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dt_mks.Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dt_mks.Rows[i]["pin2"]) + "' and  pin3='" + Convert.ToString(dt_mks.Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dt_mks.Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dt_mks.Rows[i]["pin5"]) + "' and  pin6='" + Convert.ToString(dt_mks.Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dt_mks.Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dt_mks.Rows[i]["pin8"]) + "'", "");
                                            if(dt_tenure_unit != null && dt_tenure_unit.Rows.Count>0)
                                            {
                                                string tenure_name = string.Empty;
                                                string tenure_sub_name = string.Empty;
                                                string tenure_sub_name1 = string.Empty;

                                                tenure_name = obj.funReturnSingleValue(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_tenure", "distinct tenure_name", "tenure_code='"+Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"])+"'", "");

                                                if (Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) == "2")
                                                {
                                                    tenure_sub_name = obj.funReturnSingleValue(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_tenure_restriction", "distinct tenure_sub_name", "tenure_code='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) + "' and code_no='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code"]) + "'", "");

                                                }
                                                else
                                                {

                                                    tenure_sub_name = obj.funReturnSingleValue(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_tenure_sub", "distinct tenure_sub_name", "tenure_code='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) + "' and tenure_sub_code='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code"]) + "'", "");
                                                }

                                                tenure_sub_name1 = obj.funReturnSingleValue(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_tenure_sub1", "distinct tenure_sub_name1", "tenure_code='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) + "' and tenure_sub_code='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code"]) + "' and tenure_sub_code1='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code1"]) + "'", "");

                                                if(dt_area != null && dt_area.Rows.Count==0)
                                                {
                                                    decimal net_culti_area_h = 0, potkharaba_a_h = 0, potkharaba_b_h = 0, na_area_h = 0, total_area_h = 0;
                                                  //  decimal net_culti_area_h , potkharaba_a_h , potkharaba_b_h  , na_area_h  , total_area_h = 0;
                                                    obj.funInserSingleValueSevarthID(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_155_order_mutattions", "ccode,oldpin,oldpin1,oldpin2,oldpin3,oldpin4,oldpin5,oldpin6,oldpin7,oldpin8,oldsurvey,newpin, newpin1, newpin2, newpin3, newpin4, newpin5, newpin6, newpin7, newpin8, newsurvey,old_tenure_code,old_tenure_sub_code,old_tenure_sub_code1,old_tenure_name, old_tenure_sub_name, old_tenure_sub1_name, oldunit_code, oldunit,net_culti_area_h_old, potkharaba_a_h_old, potkharaba_b_h_old,na_area_h_old,total_area_h_old,section,mut_no,mut_type, mut_name, talathi_sevarthid,status, save_date", "'" + Convert.ToString(Session["ccode"]) + "' ,'" + Convert.ToString(dt_mks.Rows[i]["pin"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin1"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin2"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin3"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin4"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin5"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin6"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin7"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin8"]) + "','" + Convert.ToString(dt_mks.Rows[i]["survey"]) + "','" + Convert.ToString(dt_mkb.Rows[i]["pin"]) + "','" + Convert.ToString(dt_mkb.Rows[i]["pin1"]) + "','" + Convert.ToString(dt_mkb.Rows[i]["pin2"]) + "','" + Convert.ToString(dt_mkb.Rows[i]["pin3"]) + "','" + Convert.ToString(dt_mkb.Rows[i]["pin4"]) + "','" + Convert.ToString(dt_mkb.Rows[i]["pin5"]) + "','" + Convert.ToString(dt_mkb.Rows[i]["pin6"]) + "','" + Convert.ToString(dt_mkb.Rows[i]["pin7"]) + "','" + Convert.ToString(dt_mkb.Rows[i]["pin8"]) + "','" + Convert.ToString(dt_mkb.Rows[i]["survey"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code1"]) + "','" + Convert.ToString(tenure_name) + "','" + Convert.ToString(tenure_sub_name) + "','" + Convert.ToString(tenure_sub_name1) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["unit_code"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["unit"]) + "','" + Convert.ToDecimal(net_culti_area_h) + "','" + Convert.ToDecimal(potkharaba_a_h) + "','" + Convert.ToDecimal(potkharaba_b_h) + "','" + Convert.ToDecimal(na_area_h) + "','" + Convert.ToDecimal(total_area_h) + "',2,'" + ddlMutNo.SelectedItem.Text.ToString() + "','" + Convert.ToString(mut_name_type.Split('#')[1]) + "','" + Convert.ToString(mut_name_type.Split('#')[0]) + "','" + (string)Session["UserName"] + "','Declared',now()", (string)Session["UserName"], ref dbCommand);
                                                }
                                                else
                                                {
                                                    obj.funInserSingleValueSevarthID(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_155_order_mutattions", "ccode,oldpin,oldpin1,oldpin2,oldpin3,oldpin4,oldpin5,oldpin6,oldpin7,oldpin8,oldsurvey,newpin, newpin1, newpin2, newpin3, newpin4, newpin5, newpin6, newpin7, newpin8, newsurvey,old_tenure_code,old_tenure_sub_code,old_tenure_sub_code1,old_tenure_name, old_tenure_sub_name, old_tenure_sub1_name, oldunit_code, oldunit,net_culti_area_h_old, potkharaba_a_h_old, potkharaba_b_h_old,na_area_h_old,total_area_h_old,section,mut_no,mut_type, mut_name, talathi_sevarthid,status, save_date", "'" + Convert.ToString(Session["ccode"]) + "' ,'" + Convert.ToString(dt_mks.Rows[i]["pin"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin1"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin2"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin3"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin4"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin5"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin6"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin7"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin8"]) + "','" + Convert.ToString(dt_mks.Rows[i]["survey"]) + "','" + Convert.ToString(dt_mkb.Rows[i]["pin"]) + "','" + Convert.ToString(dt_mkb.Rows[i]["pin1"]) + "','" + Convert.ToString(dt_mkb.Rows[i]["pin2"]) + "','" + Convert.ToString(dt_mkb.Rows[i]["pin3"]) + "','" + Convert.ToString(dt_mkb.Rows[i]["pin4"]) + "','" + Convert.ToString(dt_mkb.Rows[i]["pin5"]) + "','" + Convert.ToString(dt_mkb.Rows[i]["pin6"]) + "','" + Convert.ToString(dt_mkb.Rows[i]["pin7"]) + "','" + Convert.ToString(dt_mkb.Rows[i]["pin8"]) + "','" + Convert.ToString(dt_mkb.Rows[i]["survey"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code1"]) + "','" + Convert.ToString(tenure_name) + "','" + Convert.ToString(tenure_sub_name) + "','" + Convert.ToString(tenure_sub_name1) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["unit_code"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["unit"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["net_culti_area_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["potkharaba_a_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["potkharaba_b_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["na_area_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["total_area_h"]) + "',2,'" + ddlMutNo.SelectedItem.Text.ToString() + "','" + Convert.ToString(mut_name_type.Split('#')[1]) + "','" + Convert.ToString(mut_name_type.Split('#')[0]) + "','" + (string)Session["UserName"] + "','Declared',now()", (string)Session["UserName"], ref dbCommand);
                                                }
                                            }
                                        }
                                    }
                                    status = 1;
                                }
                            }






                            if (Convert.ToString(Session["option"]) != string.Empty && Convert.ToInt32(Session["option"]) == 3)
                            {
                                DataTable dt_mks = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi_seller", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,string_agg(rtrim(pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6||'/'||pin7||'/'||pin8,'/'),',')survey,tenure_code,tenure_sub_code,tenure_sub_code1", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + ddlMutNo.SelectedItem.Text.ToString() + "' and  seller_usrno= 52 group by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,tenure_code,tenure_sub_code,tenure_sub_code1", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                                DataTable dt_mkb = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi_buyer", " distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,string_agg(rtrim(pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6||'/'||pin7||'/'||pin8,'/'),',')survey,tenure_code,tenure_sub_code,tenure_sub_code1", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + ddlMutNo.SelectedItem.Text.ToString() + "' and buyer_doc_type1= 52 group by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,tenure_code,tenure_sub_code,tenure_sub_code1", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                                if (dt_mks != null && dt_mks.Rows.Count > 0)
                                {
                                    DataTable dt_details_mkb = new DataTable();
                                    for (int i = 0; i < dt_mks.Rows.Count; i++)
                                    {
                                        tenure_code = obj.funReturnSingleValueInt(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7", "tenure_code", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin='" + Convert.ToString(dt_mks.Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dt_mks.Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dt_mks.Rows[i]["pin2"]) + "' and  pin3='" + Convert.ToString(dt_mks.Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dt_mks.Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dt_mks.Rows[i]["pin5"]) + "' and  pin6='" + Convert.ToString(dt_mks.Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dt_mks.Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dt_mks.Rows[i]["pin8"]) + "'", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                                        if (Convert.ToInt32(dt_mks.Rows[i]["tenure_code"]) == 2)
                                        {
                                            dt_details = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7 f," + Convert.ToString(Session["SchemaName"]) + ".m_tenure_restriction s ", "f.tenure_code,f.tenure_sub_code, f.tenure_sub_code1,'भोगवटादार वर्ग - 2' as tenure_name,tenure_sub_name,'' as tenure_sub_name1, Case when khand_no='2' then 'आर. चौ.मी.' else'हे.आर. चौ.मी.' end  as unit, khand_no as unit_code ", "f.ccode = '" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(dt_mks.Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dt_mks.Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dt_mks.Rows[i]["pin2"]) + "' and  pin3='" + Convert.ToString(dt_mks.Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dt_mks.Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dt_mks.Rows[i]["pin5"]) + "' and  pin6='" + Convert.ToString(dt_mks.Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dt_mks.Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dt_mks.Rows[i]["pin8"]) + "' and   f.tenure_code=2 and s.tenure_code=2 and  f.tenure_sub_code=s.code_no  ", "");
                                        }
                                        else
                                        {
                                            dt_details = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7 f ," + Convert.ToString(Session["SchemaName"]) + ".m_tenure m ," + Convert.ToString(Session["SchemaName"]) + ".m_tenure_sub s ," + Convert.ToString(Session["SchemaName"]) + ".m_tenure_sub1 s1", "f.tenure_code,f.tenure_sub_code, f.tenure_sub_code1,tenure_name,tenure_sub_name,tenure_sub_name1, Case when khand_no='2' then 'आर. चौ.मी.' else 'हे.आर. चौ.मी.' end  as unit, khand_no as unit_code ", "f.ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin='" + Convert.ToString(dt_mks.Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dt_mks.Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dt_mks.Rows[i]["pin2"]) + "' and  pin3='" + Convert.ToString(dt_mks.Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dt_mks.Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dt_mks.Rows[i]["pin5"]) + "' and  pin6='" + Convert.ToString(dt_mks.Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dt_mks.Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dt_mks.Rows[i]["pin8"]) + "' and   f.tenure_code=m.tenure_code and f.tenure_code=s.tenure_code and f.tenure_code=s1.tenure_code and f.tenure_sub_code=s.tenure_sub_code  and f.tenure_sub_code=s1.tenure_sub_code and f.tenure_sub_code1=s1.tenure_sub_code1", "");
                                        }



                                        string tenure_name_buyer = string.Empty;
                                        string tenure_sub_name_buyer = string.Empty;
                                        string tenure_sub_name1_buyer = string.Empty;

                                        tenure_name_buyer = obj.funReturnSingleValue(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_tenure", "distinct tenure_name", "tenure_code='" + Convert.ToString(dt_mkb.Rows[0]["tenure_code"]) + "'", "");

                                        if (Convert.ToString(dt_mkb.Rows[0]["tenure_code"]) == "2")
                                        {
                                            tenure_sub_name_buyer = obj.funReturnSingleValue(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_tenure_restriction", "distinct tenure_sub_name", "tenure_code='" + Convert.ToString(dt_mkb.Rows[0]["tenure_code"]) + "' and code_no='" + Convert.ToString(dt_mkb.Rows[0]["tenure_sub_code"]) + "'", "");
                                        }
                                        else
                                        {
                                            tenure_sub_name_buyer = obj.funReturnSingleValue(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_tenure_sub", "distinct tenure_sub_name", "tenure_code='" + Convert.ToString(dt_mkb.Rows[0]["tenure_code"]) + "' and tenure_sub_code='" + Convert.ToString(dt_mkb.Rows[0]["tenure_sub_code"]) + "'", "");
                                        }

                                        tenure_sub_name1_buyer = obj.funReturnSingleValue(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_tenure_sub1", "distinct tenure_sub_name1", "tenure_code='" + Convert.ToString(dt_mkb.Rows[0]["tenure_code"]) + "' and tenure_sub_code='" + Convert.ToString(dt_mkb.Rows[0]["tenure_sub_code"]) + "' and tenure_sub_code1='" + Convert.ToString(dt_mkb.Rows[0]["tenure_sub_code1"]) + "'", "");






                                        //////if (Convert.ToInt32(dt_mkb.Rows[i]["tenure_code"]) == 2)
                                        //////{
                                        //////    dt_details_mkb = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi_buyer f," + Convert.ToString(Session["SchemaName"]) + ".m_tenure_restriction s ", "f.tenure_code,f.tenure_sub_code, f.tenure_sub_code1,'भोगवटादार वर्ग - 2' as tenure_name,tenure_sub_name,'' as tenure_sub_name1 ", "f.ccode = '" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(dt_mks.Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dt_mks.Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dt_mks.Rows[i]["pin2"]) + "' and  pin3='" + Convert.ToString(dt_mks.Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dt_mks.Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dt_mks.Rows[i]["pin5"]) + "' and  pin6='" + Convert.ToString(dt_mks.Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dt_mks.Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dt_mks.Rows[i]["pin8"]) + "' and   f.tenure_code=2 and s.tenure_code=2 and  f.tenure_sub_code=s.code_no  ", "");
                                        //////}
                                        //////else
                                        //////{
                                        //////    if (Convert.ToInt32(dt_mkb.Rows[i]["tenure_code"]) == 1)
                                        //////    {
                                        //////        if (Convert.ToInt32(dt_mkb.Rows[i]["tenure_sub_code"]) == 0)
                                        //////        {
                                        //////            dt_details_mkb = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi_buyer f ," + Convert.ToString(Session["SchemaName"]) + ".m_tenure m ," + Convert.ToString(Session["SchemaName"]) + ".m_tenure_sub s ," + Convert.ToString(Session["SchemaName"]) + ".m_tenure_sub1 s1", "distinct f.tenure_code,f.tenure_sub_code, f.tenure_sub_code1,tenure_name,tenure_sub_name1 ", "f.ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin='" + Convert.ToString(dt_mks.Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dt_mks.Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dt_mks.Rows[i]["pin2"]) + "' and  pin3='" + Convert.ToString(dt_mks.Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dt_mks.Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dt_mks.Rows[i]["pin5"]) + "' and  pin6='" + Convert.ToString(dt_mks.Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dt_mks.Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dt_mks.Rows[i]["pin8"]) + "' and mut_no='" + ddlMutNo.SelectedItem.Text.ToString() + "' and   f.tenure_code=m.tenure_code ", "");
                                        //////        }
                                        //////        else
                                        //////        {
                                        //////            dt_details_mkb = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi_buyer f ," + Convert.ToString(Session["SchemaName"]) + ".m_tenure m ," + Convert.ToString(Session["SchemaName"]) + ".m_tenure_sub s ," + Convert.ToString(Session["SchemaName"]) + ".m_tenure_sub1 s1", "distinct f.tenure_code,f.tenure_sub_code, f.tenure_sub_code1,tenure_name,tenure_sub_name,tenure_sub_name1 ", "f.ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin='" + Convert.ToString(dt_mks.Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dt_mks.Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dt_mks.Rows[i]["pin2"]) + "' and  pin3='" + Convert.ToString(dt_mks.Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dt_mks.Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dt_mks.Rows[i]["pin5"]) + "' and  pin6='" + Convert.ToString(dt_mks.Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dt_mks.Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dt_mks.Rows[i]["pin8"]) + "' and mut_no='" + ddlMutNo.SelectedItem.Text.ToString() + "' and   f.tenure_code=m.tenure_code and f.tenure_code=s.tenure_code and f.tenure_code=s1.tenure_code and f.tenure_sub_code=s.tenure_sub_code", "");
                                        //////        }


                                        //////    }
                                        //////    else
                                        //////    {
                                        //////        dt_details_mkb = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi_buyer f ," + Convert.ToString(Session["SchemaName"]) + ".m_tenure m ," + Convert.ToString(Session["SchemaName"]) + ".m_tenure_sub s ," + Convert.ToString(Session["SchemaName"]) + ".m_tenure_sub1 s1", "f.tenure_code,f.tenure_sub_code, f.tenure_sub_code1,tenure_name,tenure_sub_name,tenure_sub_name1 ", "f.ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin='" + Convert.ToString(dt_mks.Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dt_mks.Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dt_mks.Rows[i]["pin2"]) + "' and  pin3='" + Convert.ToString(dt_mks.Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dt_mks.Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dt_mks.Rows[i]["pin5"]) + "' and  pin6='" + Convert.ToString(dt_mks.Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dt_mks.Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dt_mks.Rows[i]["pin8"]) + "' and   f.tenure_code=m.tenure_code and f.tenure_code=s.tenure_code and f.tenure_code=s1.tenure_code and f.tenure_sub_code=s.tenure_sub_code  and f.tenure_sub_code=s1.tenure_sub_code and f.tenure_sub_code1=s1.tenure_sub_code1", "");
                                        //////    }
                                        //////}


                                        DataTable dt_area = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7_area", "distinct net_culti_area_h,potkharaba_a_h,potkharaba_b_h, na_area_h, total_area_h", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin='" + Convert.ToString(dt_mks.Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dt_mks.Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dt_mks.Rows[i]["pin2"]) + "' and  pin3='" + Convert.ToString(dt_mks.Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dt_mks.Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dt_mks.Rows[i]["pin5"]) + "' and  pin6='" + Convert.ToString(dt_mks.Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dt_mks.Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dt_mks.Rows[i]["pin8"]) + "'", "");

                                        if (dt_details != null && dt_details.Rows.Count > 0 && dt_area != null && dt_area.Rows.Count > 0)
                                        {
                                            obj.funInserSingleValueSevarthID(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_155_order_mutattions", "ccode,oldpin,oldpin1,oldpin2,oldpin3,oldpin4,oldpin5,oldpin6,oldpin7,oldpin8,oldsurvey,old_tenure_code,old_tenure_sub_code,old_tenure_sub_code1,old_tenure_name, old_tenure_sub_name, old_tenure_sub1_name,new_tenure_code, new_tenure_sub_code, new_tenure_sub_code1,new_tenure_name, new_tenure_sub_name, new_tenure_sub1_name, oldunit_code, oldunit,net_culti_area_h_old, potkharaba_a_h_old, potkharaba_b_h_old,na_area_h_old,total_area_h_old,section,mut_no,mut_type, mut_name, talathi_sevarthid,status, save_date", "'" + Convert.ToString(Session["ccode"]) + "' ,'" + Convert.ToString(dt_mks.Rows[i]["pin"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin1"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin2"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin3"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin4"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin5"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin6"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin7"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin8"]) + "','" + Convert.ToString(dt_mks.Rows[i]["survey"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_code"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_sub_code"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_sub_code1"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_name"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_sub_name"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_sub_name1"]) + "','" + Convert.ToString(dt_mkb.Rows[0]["tenure_code"]) + "','" + Convert.ToString(dt_mkb.Rows[0]["tenure_sub_code"]) + "','" + Convert.ToString(dt_mkb.Rows[0]["tenure_sub_code1"]) + "','" + Convert.ToString(tenure_name_buyer) + "','" + Convert.ToString(tenure_sub_name_buyer) + "','" + Convert.ToString(tenure_sub_name1_buyer) + "','" + Convert.ToString(dt_details.Rows[0]["unit_code"]) + "','" + Convert.ToString(dt_details.Rows[0]["unit"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["net_culti_area_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["potkharaba_a_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["potkharaba_b_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["na_area_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["total_area_h"]) + "',3,'" + ddlMutNo.SelectedItem.Text.ToString() + "','" + Convert.ToString(mut_name_type.Split('#')[1]) + "','" + Convert.ToString(mut_name_type.Split('#')[0]) + "','" + (string)Session["UserName"] + "','Declared',now()", (string)Session["UserName"], ref dbCommand);
                                        }
                                        else
                                        {
                                            DataTable dt_tenure_unit = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7 f" , "distinct f.tenure_code,f.tenure_sub_code, f.tenure_sub_code1, Case when khand_no='2' then 'आर. चौ.मी.' else'हे.आर. चौ.मी.' end  as unit, khand_no as unit_code ", "f.ccode = '" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(dt_mks.Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dt_mks.Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dt_mks.Rows[i]["pin2"]) + "' and  pin3='" + Convert.ToString(dt_mks.Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dt_mks.Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dt_mks.Rows[i]["pin5"]) + "' and  pin6='" + Convert.ToString(dt_mks.Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dt_mks.Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dt_mks.Rows[i]["pin8"]) + "'", "");
                                            if (dt_tenure_unit != null && dt_tenure_unit.Rows.Count > 0)
                                            {
                                                string tenure_name = string.Empty;
                                                string tenure_sub_name = string.Empty;
                                                string tenure_sub_name1 = string.Empty;

                                                tenure_name = obj.funReturnSingleValue(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_tenure", "distinct tenure_name", "tenure_code='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) + "'", "");

                                                if (Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) == "2")
                                                {
                                                    tenure_sub_name = obj.funReturnSingleValue(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_tenure_restriction", "distinct tenure_sub_name", "tenure_code='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) + "' and code_no='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code"]) + "'", "");
                                                }
                                                else
                                                {
                                                    tenure_sub_name = obj.funReturnSingleValue(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_tenure_sub", "distinct tenure_sub_name", "tenure_code='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) + "' and tenure_sub_code='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code"]) + "'", "");
                                                }

                                                tenure_sub_name1 = obj.funReturnSingleValue(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_tenure_sub1", "distinct tenure_sub_name1", "tenure_code='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) + "' and tenure_sub_code='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code"]) + "' and tenure_sub_code1='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code1"]) + "'", "");




                                                if (dt_area != null && dt_area.Rows.Count == 0)
                                                {
                                                    decimal net_culti_area_h = 0, potkharaba_a_h = 0, potkharaba_b_h = 0, na_area_h = 0, total_area_h = 0;
                                                    //  decimal net_culti_area_h , potkharaba_a_h , potkharaba_b_h  , na_area_h  , total_area_h = 0;
                                                    //  obj.funInserSingleValueSevarthID(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_155_order_mutattions", "ccode,oldpin,oldpin1,oldpin2,oldpin3,oldpin4,oldpin5,oldpin6,oldpin7,oldpin8,oldsurvey,old_tenure_code,old_tenure_sub_code,old_tenure_sub_code1,old_tenure_name, old_tenure_sub_name, old_tenure_sub1_name, oldunit_code, oldunit,net_culti_area_h_old, potkharaba_a_h_old, potkharaba_b_h_old,na_area_h_old,total_area_h_old,section,mut_no,mut_type, mut_name, talathi_sevarthid,status, save_date", "'" + Convert.ToString(Session["ccode"]) + "' ,'" + Convert.ToString(dt_survey.Rows[i]["pin"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin1"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin2"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin3"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin4"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin5"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin6"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin7"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin8"]) + "','" + Convert.ToString(dt_survey.Rows[i]["survey"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code1"]) + "','" + Convert.ToString(tenure_name) + "','" + Convert.ToString(tenure_sub_name) + "','" + Convert.ToString(tenure_sub_name1) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["unit_code"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["unit"]) + "','" + Convert.ToDecimal(net_culti_area_h) + "','" + Convert.ToDecimal(potkharaba_a_h) + "','" + Convert.ToDecimal(potkharaba_b_h) + "','" + Convert.ToDecimal(na_area_h) + "','" + Convert.ToDecimal(total_area_h) + "',5,'" + ddlMutNo.SelectedItem.Text.ToString() + "','" + Convert.ToString(mut_name_type.Split('#')[1]) + "','" + Convert.ToString(mut_name_type.Split('#')[0]) + "','" + (string)Session["UserName"] + "','Declared',now()", (string)Session["UserName"], ref dbCommand);
                                                    obj.funInserSingleValueSevarthID(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_155_order_mutattions", "ccode,oldpin,oldpin1,oldpin2,oldpin3,oldpin4,oldpin5,oldpin6,oldpin7,oldpin8,oldsurvey,old_tenure_code,old_tenure_sub_code,old_tenure_sub_code1,old_tenure_name, old_tenure_sub_name, old_tenure_sub1_name,new_tenure_code, new_tenure_sub_code, new_tenure_sub_code1,new_tenure_name, new_tenure_sub_name, new_tenure_sub1_name, oldunit_code, oldunit,net_culti_area_h_old, potkharaba_a_h_old, potkharaba_b_h_old,na_area_h_old,total_area_h_old,section,mut_no,mut_type, mut_name, talathi_sevarthid,status, save_date", "'" + Convert.ToString(Session["ccode"]) + "' ,'" + Convert.ToString(dt_mks.Rows[i]["pin"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin1"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin2"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin3"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin4"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin5"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin6"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin7"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin8"]) + "','" + Convert.ToString(dt_mks.Rows[i]["survey"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code1"]) + "','" + Convert.ToString(tenure_name) + "','" + Convert.ToString(tenure_sub_name) + "','" + Convert.ToString(tenure_sub_name1) + "','" + Convert.ToString(dt_mkb.Rows[0]["tenure_code"]) + "','" + Convert.ToString(dt_mkb.Rows[0]["tenure_sub_code"]) + "','" + Convert.ToString(dt_mkb.Rows[0]["tenure_sub_code1"]) + "','" + Convert.ToString(tenure_name_buyer) + "','" + Convert.ToString(tenure_sub_name_buyer) + "','" + Convert.ToString(tenure_sub_name1_buyer) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["unit_code"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["unit"]) + "','" + Convert.ToDecimal(net_culti_area_h) + "','" + Convert.ToDecimal(potkharaba_a_h) + "','" + Convert.ToDecimal(potkharaba_b_h) + "','" + Convert.ToDecimal(na_area_h) + "','" + Convert.ToDecimal(total_area_h) + "',3,'" + ddlMutNo.SelectedItem.Text.ToString() + "','" + Convert.ToString(mut_name_type.Split('#')[1]) + "','" + Convert.ToString(mut_name_type.Split('#')[0]) + "','" + (string)Session["UserName"] + "','Declared',now()", (string)Session["UserName"], ref dbCommand);
                                                }
                                                else
                                                {
                                                    //   obj.funInserSingleValueSevarthID(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_155_order_mutattions", "ccode,oldpin,oldpin1,oldpin2,oldpin3,oldpin4,oldpin5,oldpin6,oldpin7,oldpin8,oldsurvey,old_tenure_code,old_tenure_sub_code,old_tenure_sub_code1,old_tenure_name, old_tenure_sub_name, old_tenure_sub1_name, oldunit_code, oldunit,net_culti_area_h_old, potkharaba_a_h_old, potkharaba_b_h_old,na_area_h_old,total_area_h_old,section,mut_no,mut_type, mut_name, talathi_sevarthid,status, save_date", "'" + Convert.ToString(Session["ccode"]) + "' ,'" + Convert.ToString(dt_survey.Rows[i]["pin"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin1"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin2"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin3"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin4"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin5"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin6"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin7"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin8"]) + "','" + Convert.ToString(dt_survey.Rows[i]["survey"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code1"]) + "','" + Convert.ToString(tenure_name) + "','" + Convert.ToString(tenure_sub_name) + "','" + Convert.ToString(tenure_sub_name1) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["unit_code"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["unit"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["net_culti_area_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["potkharaba_a_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["potkharaba_b_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["na_area_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["total_area_h"]) + "',5,'" + ddlMutNo.SelectedItem.Text.ToString() + "','" + Convert.ToString(mut_name_type.Split('#')[1]) + "','" + Convert.ToString(mut_name_type.Split('#')[0]) + "','" + (string)Session["UserName"] + "','Declared',now()", (string)Session["UserName"], ref dbCommand);
                                                    obj.funInserSingleValueSevarthID(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_155_order_mutattions", "ccode,oldpin,oldpin1,oldpin2,oldpin3,oldpin4,oldpin5,oldpin6,oldpin7,oldpin8,oldsurvey,old_tenure_code,old_tenure_sub_code,old_tenure_sub_code1,old_tenure_name, old_tenure_sub_name, old_tenure_sub1_name,new_tenure_code, new_tenure_sub_code, new_tenure_sub_code1,new_tenure_name, new_tenure_sub_name, new_tenure_sub1_name, oldunit_code, oldunit,net_culti_area_h_old, potkharaba_a_h_old, potkharaba_b_h_old,na_area_h_old,total_area_h_old,section,mut_no,mut_type, mut_name, talathi_sevarthid,status, save_date", "'" + Convert.ToString(Session["ccode"]) + "' ,'" + Convert.ToString(dt_mks.Rows[i]["pin"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin1"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin2"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin3"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin4"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin5"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin6"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin7"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin8"]) + "','" + Convert.ToString(dt_mks.Rows[i]["survey"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code1"]) + "','" + Convert.ToString(tenure_name) + "','" + Convert.ToString(tenure_sub_name) + "','" + Convert.ToString(tenure_sub_name1) + "','" + Convert.ToString(dt_mkb.Rows[0]["tenure_code"]) + "','" + Convert.ToString(dt_mkb.Rows[0]["tenure_sub_code"]) + "','" + Convert.ToString(dt_mkb.Rows[0]["tenure_sub_code1"]) + "','" + Convert.ToString(tenure_name_buyer) + "','" + Convert.ToString(tenure_sub_name_buyer) + "','" + Convert.ToString(tenure_sub_name1_buyer) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["unit_code"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["unit"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["net_culti_area_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["potkharaba_a_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["potkharaba_b_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["na_area_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["total_area_h"]) + "',3,'" + ddlMutNo.SelectedItem.Text.ToString() + "','" + Convert.ToString(mut_name_type.Split('#')[1]) + "','" + Convert.ToString(mut_name_type.Split('#')[0]) + "','" + (string)Session["UserName"] + "','Declared',now()", (string)Session["UserName"], ref dbCommand);
                                                }



                                            }

                                        }
                                        status = 1;
                                    }
                                }
                            }

                            if (Convert.ToString(Session["option"]) != string.Empty && Convert.ToInt32(Session["option"]) == 4)
                            {
                                DataTable dt_mks = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi_seller", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,string_agg(rtrim(pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6||'/'||pin7||'/'||pin8,'/'),',')survey", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + ddlMutNo.SelectedItem.Text.ToString() + "' and  seller_usrno= 51 group by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                                DataTable dt_mkb = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi_buyer", " distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,string_agg(rtrim(pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6||'/'||pin7||'/'||pin8,'/'),',')survey,na_area_h,na_assessment", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + ddlMutNo.SelectedItem.Text.ToString() + "' and buyer_doc_type1= 51  group by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,na_area_h,na_assessment", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");

                                if (dt_mks != null && dt_mks.Rows.Count > 0)
                                {
                                    DataTable dt_details_mkb = new DataTable();
                                    for (int i = 0; i < dt_mks.Rows.Count; i++)
                                    {
                                        tenure_code = obj.funReturnSingleValueInt(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7", "tenure_code", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin='" + Convert.ToString(dt_mks.Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dt_mks.Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dt_mks.Rows[i]["pin2"]) + "' and  pin3='" + Convert.ToString(dt_mks.Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dt_mks.Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dt_mks.Rows[i]["pin5"]) + "' and  pin6='" + Convert.ToString(dt_mks.Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dt_mks.Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dt_mks.Rows[i]["pin8"]) + "'", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                                        if (Convert.ToInt32(tenure_code) == 2)
                                        {
                                            dt_details = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7 f," + Convert.ToString(Session["SchemaName"]) + ".m_tenure_restriction s ", "f.tenure_code,f.tenure_sub_code, f.tenure_sub_code1,'भोगवटादार वर्ग - 2' as tenure_name,tenure_sub_name,'' as tenure_sub_name1, Case when khand_no='2' then 'आर. चौ.मी.' else'हे.आर. चौ.मी.' end  as unit, khand_no as unit_code ", "f.ccode = '" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(dt_mks.Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dt_mks.Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dt_mks.Rows[i]["pin2"]) + "' and  pin3='" + Convert.ToString(dt_mks.Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dt_mks.Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dt_mks.Rows[i]["pin5"]) + "' and  pin6='" + Convert.ToString(dt_mks.Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dt_mks.Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dt_mks.Rows[i]["pin8"]) + "' and   f.tenure_code=2 and s.tenure_code=2 and  f.tenure_sub_code=s.code_no  ", "");
                                        }
                                        else
                                        {
                                            dt_details = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7 f ," + Convert.ToString(Session["SchemaName"]) + ".m_tenure m ," + Convert.ToString(Session["SchemaName"]) + ".m_tenure_sub s ," + Convert.ToString(Session["SchemaName"]) + ".m_tenure_sub1 s1", "f.tenure_code,f.tenure_sub_code, f.tenure_sub_code1,tenure_name,tenure_sub_name,tenure_sub_name1, Case when khand_no='2' then 'आर. चौ.मी.' else 'हे.आर. चौ.मी.' end  as unit, khand_no as unit_code ", "f.ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin='" + Convert.ToString(dt_mks.Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dt_mks.Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dt_mks.Rows[i]["pin2"]) + "' and  pin3='" + Convert.ToString(dt_mks.Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dt_mks.Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dt_mks.Rows[i]["pin5"]) + "' and  pin6='" + Convert.ToString(dt_mks.Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dt_mks.Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dt_mks.Rows[i]["pin8"]) + "' and   f.tenure_code=m.tenure_code and f.tenure_code=s.tenure_code and f.tenure_code=s1.tenure_code and f.tenure_sub_code=s.tenure_sub_code  and f.tenure_sub_code=s1.tenure_sub_code and f.tenure_sub_code1=s1.tenure_sub_code1", "");
                                        }
                                        DataTable dt_area = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7_area", "distinct net_culti_area_h,potkharaba_a_h,potkharaba_b_h, na_area_h, total_area_h", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin='" + Convert.ToString(dt_mks.Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dt_mks.Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dt_mks.Rows[i]["pin2"]) + "' and  pin3='" + Convert.ToString(dt_mks.Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dt_mks.Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dt_mks.Rows[i]["pin5"]) + "' and  pin6='" + Convert.ToString(dt_mks.Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dt_mks.Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dt_mks.Rows[i]["pin8"]) + "'", "");

                                        if (dt_details != null && dt_details.Rows.Count > 0 && dt_area != null && dt_area.Rows.Count > 0)
                                        {
                                            obj.funInserSingleValueSevarthID(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_155_order_mutattions", "ccode,oldpin,oldpin1,oldpin2,oldpin3,oldpin4,oldpin5,oldpin6,oldpin7,oldpin8,oldsurvey,old_tenure_code,old_tenure_sub_code,old_tenure_sub_code1,old_tenure_name, old_tenure_sub_name, old_tenure_sub1_name, oldunit_code, oldunit,net_culti_area_h_old, potkharaba_a_h_old, potkharaba_b_h_old,total_area_h_old,na_area_h_new, na_assessment_new,section,mut_no,mut_type, mut_name, talathi_sevarthid,status, save_date", "'" + Convert.ToString(Session["ccode"]) + "' ,'" + Convert.ToString(dt_mks.Rows[i]["pin"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin1"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin2"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin3"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin4"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin5"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin6"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin7"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin8"]) + "','" + Convert.ToString(dt_mks.Rows[i]["survey"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_code"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_sub_code"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_sub_code1"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_name"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_sub_name"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_sub_name1"]) + "','" + Convert.ToString(dt_details.Rows[0]["unit_code"]) + "','" + Convert.ToString(dt_details.Rows[0]["unit"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["net_culti_area_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["potkharaba_a_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["potkharaba_b_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["total_area_h"]) + "', '" + Convert.ToDecimal(dt_mkb.Rows[0]["na_area_h"]) + "','" + Convert.ToDecimal(dt_mkb.Rows[0]["na_assessment"]) + "', 4,'" + ddlMutNo.SelectedItem.Text.ToString() + "','" + Convert.ToString(mut_name_type.Split('#')[1]) + "','" + Convert.ToString(mut_name_type.Split('#')[0]) + "','" + (string)Session["UserName"] + "','Declared',now()", (string)Session["UserName"], ref dbCommand);
                                        }

                                        else
                                        {
                                            DataTable dt_tenure_unit = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7 f" , "distinct f.tenure_code,f.tenure_sub_code, f.tenure_sub_code1, Case when khand_no='2' then 'आर. चौ.मी.' else'हे.आर. चौ.मी.' end  as unit, khand_no as unit_code ", "f.ccode = '" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(dt_mks.Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dt_mks.Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dt_mks.Rows[i]["pin2"]) + "' and  pin3='" + Convert.ToString(dt_mks.Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dt_mks.Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dt_mks.Rows[i]["pin5"]) + "' and  pin6='" + Convert.ToString(dt_mks.Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dt_mks.Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dt_mks.Rows[i]["pin8"]) + "'", "");
                                            if (dt_tenure_unit != null && dt_tenure_unit.Rows.Count > 0)
                                            {
                                                string tenure_name = string.Empty;
                                                string tenure_sub_name = string.Empty;
                                                string tenure_sub_name1 = string.Empty;

                                                tenure_name = obj.funReturnSingleValue(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_tenure", "distinct tenure_name", "tenure_code='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) + "'", "");

                                                if (Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) == "2")
                                                {
                                                    tenure_sub_name = obj.funReturnSingleValue(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_tenure_restriction", "distinct tenure_sub_name", "tenure_code='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) + "' and code_no='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code"]) + "'", "");

                                                }
                                                else
                                                {

                                                    tenure_sub_name = obj.funReturnSingleValue(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_tenure_sub", "distinct tenure_sub_name", "tenure_code='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) + "' and tenure_sub_code='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code"]) + "'", "");
                                                }

                                                tenure_sub_name1 = obj.funReturnSingleValue(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_tenure_sub1", "distinct tenure_sub_name1", "tenure_code='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) + "' and tenure_sub_code='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code"]) + "' and tenure_sub_code1='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code1"]) + "'", "");

                                                if (dt_area != null && dt_area.Rows.Count == 0)
                                                {
                                                    // decimal net_culti_area_h = 0, potkharaba_a_h = 0, potkharaba_b_h = 0, na_area_h = 0, total_area_h = 0;
                                                    obj.funInserSingleValueSevarthID(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_155_order_mutattions", "ccode,oldpin,oldpin1,oldpin2,oldpin3,oldpin4,oldpin5,oldpin6,oldpin7,oldpin8,oldsurvey,old_tenure_code,old_tenure_sub_code,old_tenure_sub_code1,old_tenure_name, old_tenure_sub_name, old_tenure_sub1_name, oldunit_code, oldunit,net_culti_area_h_old, potkharaba_a_h_old, potkharaba_b_h_old,total_area_h_old,na_area_h_new, na_assessment_new,section,mut_no,mut_type, mut_name, talathi_sevarthid,status, save_date", "'" + Convert.ToString(Session["ccode"]) + "' ,'" + Convert.ToString(dt_mks.Rows[i]["pin"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin1"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin2"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin3"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin4"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin5"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin6"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin7"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin8"]) + "','" + Convert.ToString(dt_mks.Rows[i]["survey"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code1"]) + "','" + Convert.ToString(tenure_name) + "','" + Convert.ToString(tenure_sub_name) + "','" + Convert.ToString(tenure_sub_name1) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["unit_code"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["unit"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["net_culti_area_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["potkharaba_a_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["potkharaba_b_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["total_area_h"]) + "', '" + Convert.ToDecimal(dt_mkb.Rows[0]["na_area_h"]) + "','" + Convert.ToDecimal(dt_mkb.Rows[0]["na_assessment"]) + "',4,'" + ddlMutNo.SelectedItem.Text.ToString() + "','" + Convert.ToString(mut_name_type.Split('#')[1]) + "','" + Convert.ToString(mut_name_type.Split('#')[0]) + "','" + (string)Session["UserName"] + "','Declared',now()", (string)Session["UserName"], ref dbCommand);

                                                }
                                                else
                                                {
                                                    obj.funInserSingleValueSevarthID(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_155_order_mutattions", "ccode,oldpin,oldpin1,oldpin2,oldpin3,oldpin4,oldpin5,oldpin6,oldpin7,oldpin8,oldsurvey,old_tenure_code,old_tenure_sub_code,old_tenure_sub_code1,old_tenure_name, old_tenure_sub_name, old_tenure_sub1_name, oldunit_code, oldunit,net_culti_area_h_old, potkharaba_a_h_old, potkharaba_b_h_old,total_area_h_old,na_area_h_new, na_assessment_new,section,mut_no,mut_type, mut_name, talathi_sevarthid,status, save_date", "'" + Convert.ToString(Session["ccode"]) + "' ,'" + Convert.ToString(dt_mks.Rows[i]["pin"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin1"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin2"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin3"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin4"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin5"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin6"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin7"]) + "','" + Convert.ToString(dt_mks.Rows[i]["pin8"]) + "','" + Convert.ToString(dt_mks.Rows[i]["survey"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code1"]) + "','" + Convert.ToString(tenure_name) + "','" + Convert.ToString(tenure_sub_name) + "','" + Convert.ToString(tenure_sub_name1) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["unit_code"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["unit"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["net_culti_area_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["potkharaba_a_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["potkharaba_b_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["total_area_h"]) + "', '" + Convert.ToDecimal(dt_mkb.Rows[0]["na_area_h"]) + "','" + Convert.ToDecimal(dt_mkb.Rows[0]["na_assessment"]) + "', 4,'" + ddlMutNo.SelectedItem.Text.ToString() + "','" + Convert.ToString(mut_name_type.Split('#')[1]) + "','" + Convert.ToString(mut_name_type.Split('#')[0]) + "','" + (string)Session["UserName"] + "','Declared',now()", (string)Session["UserName"], ref dbCommand);
                                                }
                                            }
                                        }
                                        status = 1;
                                    }
                                }
                            }

                            if (Convert.ToString(Session["option"]) != string.Empty && Convert.ToInt32(Session["option"]) == 5)
                            {
                                DataTable dt_survey = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,string_agg(rtrim(pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6||'/'||pin7||'/'||pin8,'/'),',')survey", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + ddlMutNo.SelectedItem.Text.ToString() + "' group by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                                if (dt_survey != null && dt_survey.Rows.Count > 0)
                                {
                                    for (int i = 0; i < dt_survey.Rows.Count; i++)
                                    {
                                        tenure_code = obj.funReturnSingleValueInt(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7", "tenure_code", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin='" + Convert.ToString(dt_survey.Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dt_survey.Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dt_survey.Rows[i]["pin2"]) + "' and  pin3='" + Convert.ToString(dt_survey.Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dt_survey.Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dt_survey.Rows[i]["pin5"]) + "' and  pin6='" + Convert.ToString(dt_survey.Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dt_survey.Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dt_survey.Rows[i]["pin8"]) + "'", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                                        if (tenure_code == 2)
                                        {
                                            dt_details = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7 f," + Convert.ToString(Session["SchemaName"]) + ".m_tenure_restriction s ", "f.tenure_code,f.tenure_sub_code, f.tenure_sub_code1,'भोगवटादार वर्ग - 2' as tenure_name,tenure_sub_name,'' as tenure_sub_name1, Case when khand_no='2' then 'आर. चौ.मी.' else'हे.आर. चौ.मी.' end  as unit, khand_no as unit_code ", "f.ccode = '" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(dt_survey.Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dt_survey.Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dt_survey.Rows[i]["pin2"]) + "' and  pin3='" + Convert.ToString(dt_survey.Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dt_survey.Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dt_survey.Rows[i]["pin5"]) + "' and  pin6='" + Convert.ToString(dt_survey.Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dt_survey.Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dt_survey.Rows[i]["pin8"]) + "' and   f.tenure_code=2 and s.tenure_code=2 and  f.tenure_sub_code=s.code_no  ", "");
                                        }
                                        else
                                        {
                                            dt_details = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7 f ," + Convert.ToString(Session["SchemaName"]) + ".m_tenure m ," + Convert.ToString(Session["SchemaName"]) + ".m_tenure_sub s ," + Convert.ToString(Session["SchemaName"]) + ".m_tenure_sub1 s1", "f.tenure_code,f.tenure_sub_code, f.tenure_sub_code1,tenure_name,tenure_sub_name,tenure_sub_name1, Case when khand_no='2' then 'आर. चौ.मी.' else 'हे.आर. चौ.मी.' end  as unit, khand_no as unit_code ", "f.ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin='" + Convert.ToString(dt_survey.Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dt_survey.Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dt_survey.Rows[i]["pin2"]) + "' and  pin3='" + Convert.ToString(dt_survey.Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dt_survey.Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dt_survey.Rows[i]["pin5"]) + "' and  pin6='" + Convert.ToString(dt_survey.Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dt_survey.Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dt_survey.Rows[i]["pin8"]) + "' and   f.tenure_code=m.tenure_code and f.tenure_code=s.tenure_code and f.tenure_code=s1.tenure_code and f.tenure_sub_code=s.tenure_sub_code  and f.tenure_sub_code=s1.tenure_sub_code and f.tenure_sub_code1=s1.tenure_sub_code1", "");
                                        }
                                        DataTable dt_area = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7_area", "distinct net_culti_area_h,potkharaba_a_h,potkharaba_b_h, na_area_h, total_area_h", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin='" + Convert.ToString(dt_survey.Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dt_survey.Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dt_survey.Rows[i]["pin2"]) + "' and  pin3='" + Convert.ToString(dt_survey.Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dt_survey.Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dt_survey.Rows[i]["pin5"]) + "' and  pin6='" + Convert.ToString(dt_survey.Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dt_survey.Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dt_survey.Rows[i]["pin8"]) + "'", "");
                                        if (dt_details != null && dt_details.Rows.Count > 0 && dt_area != null && dt_area.Rows.Count > 0)
                                        {
                                            obj.funInserSingleValueSevarthID(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_155_order_mutattions", "ccode,oldpin,oldpin1,oldpin2,oldpin3,oldpin4,oldpin5,oldpin6,oldpin7,oldpin8,oldsurvey,old_tenure_code,old_tenure_sub_code,old_tenure_sub_code1,old_tenure_name, old_tenure_sub_name, old_tenure_sub1_name, oldunit_code, oldunit,net_culti_area_h_old, potkharaba_a_h_old, potkharaba_b_h_old,na_area_h_old,total_area_h_old,section,mut_no,mut_type, mut_name, talathi_sevarthid,status, save_date", "'" + Convert.ToString(Session["ccode"]) + "' ,'" + Convert.ToString(dt_survey.Rows[i]["pin"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin1"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin2"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin3"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin4"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin5"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin6"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin7"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin8"]) + "','" + Convert.ToString(dt_survey.Rows[i]["survey"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_code"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_sub_code"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_sub_code1"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_name"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_sub_name"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_sub_name1"]) + "','" + Convert.ToString(dt_details.Rows[0]["unit_code"]) + "','" + Convert.ToString(dt_details.Rows[0]["unit"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["net_culti_area_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["potkharaba_a_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["potkharaba_b_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["na_area_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["total_area_h"]) + "',5,'" + ddlMutNo.SelectedItem.Text.ToString() + "','" + Convert.ToString(mut_name_type.Split('#')[1]) + "','" + Convert.ToString(mut_name_type.Split('#')[0]) + "','" + (string)Session["UserName"] + "','Declared',now()", (string)Session["UserName"], ref dbCommand);
                                        }
                                        else
                                        {
                                            DataTable dt_tenure_unit = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7 f" , "distinct f.tenure_code,f.tenure_sub_code, f.tenure_sub_code1, Case when khand_no='2' then 'आर. चौ.मी.' else'हे.आर. चौ.मी.' end  as unit, khand_no as unit_code ", "f.ccode = '" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(dt_survey.Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dt_survey.Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dt_survey.Rows[i]["pin2"]) + "' and  pin3='" + Convert.ToString(dt_survey.Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dt_survey.Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dt_survey.Rows[i]["pin5"]) + "' and  pin6='" + Convert.ToString(dt_survey.Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dt_survey.Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dt_survey.Rows[i]["pin8"]) + "'", "");
                                            if (dt_tenure_unit != null && dt_tenure_unit.Rows.Count > 0)
                                            {
                                                string tenure_name = string.Empty;
                                                string tenure_sub_name = string.Empty;
                                                string tenure_sub_name1 = string.Empty;
                                                tenure_name = obj.funReturnSingleValue(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_tenure", "distinct tenure_name", "tenure_code='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) + "'", "");
                                                if (Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) == "2")
                                                {
                                                    tenure_sub_name = obj.funReturnSingleValue(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_tenure_restriction", "distinct tenure_sub_name", "tenure_code='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) + "' and code_no='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code"]) + "'", "");
                                                }
                                                else
                                                {
                                                    tenure_sub_name = obj.funReturnSingleValue(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_tenure_sub", "distinct tenure_sub_name", "tenure_code='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) + "' and tenure_sub_code='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code"]) + "'", "");
                                                }
                                                tenure_sub_name1 = obj.funReturnSingleValue(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_tenure_sub1", "distinct tenure_sub_name1", "tenure_code='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) + "' and tenure_sub_code='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code"]) + "' and tenure_sub_code1='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code1"]) + "'", "");
                                                if (dt_area != null && dt_area.Rows.Count == 0)
                                                {
                                                    decimal net_culti_area_h = 0, potkharaba_a_h = 0, potkharaba_b_h = 0, na_area_h = 0, total_area_h = 0;
                                                    //  decimal net_culti_area_h , potkharaba_a_h , potkharaba_b_h  , na_area_h  , total_area_h = 0;
                                                    obj.funInserSingleValueSevarthID(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_155_order_mutattions", "ccode,oldpin,oldpin1,oldpin2,oldpin3,oldpin4,oldpin5,oldpin6,oldpin7,oldpin8,oldsurvey,old_tenure_code,old_tenure_sub_code,old_tenure_sub_code1,old_tenure_name, old_tenure_sub_name, old_tenure_sub1_name, oldunit_code, oldunit,net_culti_area_h_old, potkharaba_a_h_old, potkharaba_b_h_old,na_area_h_old,total_area_h_old,section,mut_no,mut_type, mut_name, talathi_sevarthid,status, save_date", "'" + Convert.ToString(Session["ccode"]) + "' ,'" + Convert.ToString(dt_survey.Rows[i]["pin"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin1"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin2"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin3"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin4"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin5"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin6"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin7"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin8"]) + "','" + Convert.ToString(dt_survey.Rows[i]["survey"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code1"]) + "','" + Convert.ToString(tenure_name) + "','" + Convert.ToString(tenure_sub_name) + "','" + Convert.ToString(tenure_sub_name1) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["unit_code"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["unit"]) + "','" + Convert.ToDecimal(net_culti_area_h) + "','" + Convert.ToDecimal(potkharaba_a_h) + "','" + Convert.ToDecimal(potkharaba_b_h) + "','" + Convert.ToDecimal(na_area_h) + "','" + Convert.ToDecimal(total_area_h) + "',5,'" + ddlMutNo.SelectedItem.Text.ToString() + "','" + Convert.ToString(mut_name_type.Split('#')[1]) + "','" + Convert.ToString(mut_name_type.Split('#')[0]) + "','" + (string)Session["UserName"] + "','Declared',now()", (string)Session["UserName"], ref dbCommand);
                                                }
                                                else
                                                {
                                                    obj.funInserSingleValueSevarthID(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_155_order_mutattions", "ccode,oldpin,oldpin1,oldpin2,oldpin3,oldpin4,oldpin5,oldpin6,oldpin7,oldpin8,oldsurvey,old_tenure_code,old_tenure_sub_code,old_tenure_sub_code1,old_tenure_name, old_tenure_sub_name, old_tenure_sub1_name, oldunit_code, oldunit,net_culti_area_h_old, potkharaba_a_h_old, potkharaba_b_h_old,na_area_h_old,total_area_h_old,section,mut_no,mut_type, mut_name, talathi_sevarthid,status, save_date", "'" + Convert.ToString(Session["ccode"]) + "' ,'" + Convert.ToString(dt_survey.Rows[i]["pin"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin1"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin2"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin3"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin4"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin5"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin6"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin7"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin8"]) + "','" + Convert.ToString(dt_survey.Rows[i]["survey"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code1"]) + "','" + Convert.ToString(tenure_name) + "','" + Convert.ToString(tenure_sub_name) + "','" + Convert.ToString(tenure_sub_name1) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["unit_code"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["unit"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["net_culti_area_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["potkharaba_a_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["potkharaba_b_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["na_area_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["total_area_h"]) + "',5,'" + ddlMutNo.SelectedItem.Text.ToString() + "','" + Convert.ToString(mut_name_type.Split('#')[1]) + "','" + Convert.ToString(mut_name_type.Split('#')[0]) + "','" + (string)Session["UserName"] + "','Declared',now()", (string)Session["UserName"], ref dbCommand);
                                                }
                                            }
                                            else
                                            {
                                                obj.funInserSingleValueSevarthID(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_155_order_mutattions", "ccode,oldpin,oldpin1,oldpin2,oldpin3,oldpin4,oldpin5,oldpin6,oldpin7,oldpin8,oldsurvey,old_tenure_code,old_tenure_sub_code,old_tenure_sub_code1,old_tenure_name, old_tenure_sub_name, old_tenure_sub1_name, oldunit_code, oldunit,net_culti_area_h_old, potkharaba_a_h_old, potkharaba_b_h_old,na_area_h_old,total_area_h_old,section,mut_no,mut_type, mut_name, talathi_sevarthid,status, save_date", "'" + Convert.ToString(Session["ccode"]) + "' ,'" + Convert.ToString(dt_survey.Rows[i]["pin"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin1"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin2"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin3"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin4"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin5"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin6"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin7"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin8"]) + "','" + Convert.ToString(dt_survey.Rows[i]["survey"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_code"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_sub_code"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_sub_code1"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_name"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_sub_name"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_sub_name1"]) + "','" + Convert.ToString(dt_details.Rows[0]["unit_code"]) + "','" + Convert.ToString(dt_details.Rows[0]["unit"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["net_culti_area_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["potkharaba_a_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["potkharaba_b_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["na_area_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["total_area_h"]) + "',5,'" + ddlMutNo.SelectedItem.Text.ToString() + "','" + Convert.ToString(mut_name_type.Split('#')[1]) + "','" + Convert.ToString(mut_name_type.Split('#')[0]) + "','" + (string)Session["UserName"] + "','Declared',now()", (string)Session["UserName"], ref dbCommand);
                                            }
                                        }
                                    }
                                    status = 1;
                                }
                            }

                            if (Convert.ToString(Session["option"]) != string.Empty && Convert.ToInt32(Session["option"]) == 6)
                            {
                                //22-04-2025 pin<>'' added
                                //DataTable dt_survey = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,string_agg(rtrim(pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6||'/'||pin7||'/'||pin8,'/'),',')survey", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + ddlMutNo.SelectedItem.Text.ToString() + "' group by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                                DataTable dt_survey = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,string_agg(rtrim(pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6||'/'||pin7||'/'||pin8,'/'),',')survey", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + ddlMutNo.SelectedItem.Text.ToString() + "' and pin<>'' group by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");

                                if (dt_survey != null && dt_survey.Rows.Count > 0)
                                {
                                    for (int i = 0; i < dt_survey.Rows.Count; i++)
                                    {
                                        tenure_code = obj.funReturnSingleValueInt(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7", "tenure_code", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin='" + Convert.ToString(dt_survey.Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dt_survey.Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dt_survey.Rows[i]["pin2"]) + "' and  pin3='" + Convert.ToString(dt_survey.Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dt_survey.Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dt_survey.Rows[i]["pin5"]) + "' and  pin6='" + Convert.ToString(dt_survey.Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dt_survey.Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dt_survey.Rows[i]["pin8"]) + "'", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                                        if (tenure_code == 2)
                                        {
                                            dt_details = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7 f," + Convert.ToString(Session["SchemaName"]) + ".m_tenure_restriction s ", "f.tenure_code,f.tenure_sub_code, f.tenure_sub_code1,'भोगवटादार वर्ग - 2' as tenure_name,tenure_sub_name,'' as tenure_sub_name1, Case when khand_no='2' then 'आर. चौ.मी.' else'हे.आर. चौ.मी.' end  as unit, khand_no as unit_code ", "f.ccode = '" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(dt_survey.Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dt_survey.Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dt_survey.Rows[i]["pin2"]) + "' and  pin3='" + Convert.ToString(dt_survey.Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dt_survey.Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dt_survey.Rows[i]["pin5"]) + "' and  pin6='" + Convert.ToString(dt_survey.Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dt_survey.Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dt_survey.Rows[i]["pin8"]) + "' and   f.tenure_code=2 and s.tenure_code=2 and  f.tenure_sub_code=s.code_no  ", "");
                                        }
                                        else
                                        {
                                            dt_details = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7 f ," + Convert.ToString(Session["SchemaName"]) + ".m_tenure m ," + Convert.ToString(Session["SchemaName"]) + ".m_tenure_sub s ," + Convert.ToString(Session["SchemaName"]) + ".m_tenure_sub1 s1", "f.tenure_code,f.tenure_sub_code, f.tenure_sub_code1,tenure_name,tenure_sub_name,tenure_sub_name1, Case when khand_no='2' then 'आर. चौ.मी.' else 'हे.आर. चौ.मी.' end  as unit, khand_no as unit_code ", "f.ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin='" + Convert.ToString(dt_survey.Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dt_survey.Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dt_survey.Rows[i]["pin2"]) + "' and  pin3='" + Convert.ToString(dt_survey.Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dt_survey.Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dt_survey.Rows[i]["pin5"]) + "' and  pin6='" + Convert.ToString(dt_survey.Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dt_survey.Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dt_survey.Rows[i]["pin8"]) + "' and   f.tenure_code=m.tenure_code and f.tenure_code=s.tenure_code and f.tenure_code=s1.tenure_code and f.tenure_sub_code=s.tenure_sub_code  and f.tenure_sub_code=s1.tenure_sub_code and f.tenure_sub_code1=s1.tenure_sub_code1", "");
                                        }
                                        DataTable dt_area = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7_area", "distinct net_culti_area_h,potkharaba_a_h,potkharaba_b_h, na_area_h, total_area_h", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin='" + Convert.ToString(dt_survey.Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dt_survey.Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dt_survey.Rows[i]["pin2"]) + "' and  pin3='" + Convert.ToString(dt_survey.Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dt_survey.Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dt_survey.Rows[i]["pin5"]) + "' and  pin6='" + Convert.ToString(dt_survey.Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dt_survey.Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dt_survey.Rows[i]["pin8"]) + "'", "");
                                        if (dt_details != null && dt_details.Rows.Count > 0 && dt_area != null && dt_area.Rows.Count > 0)
                                        {
                                            obj.funInserSingleValueSevarthID(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_155_order_mutattions", "ccode,oldpin,oldpin1,oldpin2,oldpin3,oldpin4,oldpin5,oldpin6,oldpin7,oldpin8,oldsurvey,old_tenure_code,old_tenure_sub_code,old_tenure_sub_code1,old_tenure_name, old_tenure_sub_name, old_tenure_sub1_name, oldunit_code, oldunit,net_culti_area_h_old, potkharaba_a_h_old, potkharaba_b_h_old,na_area_h_old,total_area_h_old,section,mut_no,mut_type, mut_name, talathi_sevarthid,status, save_date", "'" + Convert.ToString(Session["ccode"]) + "' ,'" + Convert.ToString(dt_survey.Rows[i]["pin"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin1"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin2"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin3"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin4"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin5"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin6"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin7"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin8"]) + "','" + Convert.ToString(dt_survey.Rows[i]["survey"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_code"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_sub_code"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_sub_code1"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_name"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_sub_name"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_sub_name1"]) + "','" + Convert.ToString(dt_details.Rows[0]["unit_code"]) + "','" + Convert.ToString(dt_details.Rows[0]["unit"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["net_culti_area_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["potkharaba_a_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["potkharaba_b_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["na_area_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["total_area_h"]) + "',6,'" + ddlMutNo.SelectedItem.Text.ToString() + "','" + Convert.ToString(mut_name_type.Split('#')[1]) + "','" + Convert.ToString(mut_name_type.Split('#')[0]) + "','" + (string)Session["UserName"] + "','Declared',now()", (string)Session["UserName"], ref dbCommand);
                                        }
                                        else
                                        {
                                            DataTable dt_tenure_unit = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7 f", "distinct f.tenure_code,f.tenure_sub_code, f.tenure_sub_code1, Case when khand_no='2' then 'आर. चौ.मी.' else'हे.आर. चौ.मी.' end  as unit, khand_no as unit_code ", "f.ccode = '" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(dt_survey.Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dt_survey.Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dt_survey.Rows[i]["pin2"]) + "' and  pin3='" + Convert.ToString(dt_survey.Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dt_survey.Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dt_survey.Rows[i]["pin5"]) + "' and  pin6='" + Convert.ToString(dt_survey.Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dt_survey.Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dt_survey.Rows[i]["pin8"]) + "'", "");
                                            if (dt_tenure_unit != null && dt_tenure_unit.Rows.Count > 0)
                                            {
                                                string tenure_name = string.Empty;
                                                string tenure_sub_name = string.Empty;
                                                string tenure_sub_name1 = string.Empty;
                                                tenure_name = obj.funReturnSingleValue(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_tenure", "distinct tenure_name", "tenure_code='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) + "'", "");
                                                if (Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) == "2")
                                                {
                                                    tenure_sub_name = obj.funReturnSingleValue(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_tenure_restriction", "distinct tenure_sub_name", "tenure_code='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) + "' and code_no='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code"]) + "'", "");
                                                }
                                                else
                                                {
                                                    tenure_sub_name = obj.funReturnSingleValue(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_tenure_sub", "distinct tenure_sub_name", "tenure_code='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) + "' and tenure_sub_code='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code"]) + "'", "");
                                                }
                                                tenure_sub_name1 = obj.funReturnSingleValue(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_tenure_sub1", "distinct tenure_sub_name1", "tenure_code='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) + "' and tenure_sub_code='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code"]) + "' and tenure_sub_code1='" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code1"]) + "'", "");
                                                if (dt_area != null && dt_area.Rows.Count == 0)
                                                {
                                                    decimal net_culti_area_h = 0, potkharaba_a_h = 0, potkharaba_b_h = 0, na_area_h = 0, total_area_h = 0;
                                                    //  decimal net_culti_area_h , potkharaba_a_h , potkharaba_b_h  , na_area_h  , total_area_h = 0;
                                                    obj.funInserSingleValueSevarthID(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_155_order_mutattions", "ccode,oldpin,oldpin1,oldpin2,oldpin3,oldpin4,oldpin5,oldpin6,oldpin7,oldpin8,oldsurvey,old_tenure_code,old_tenure_sub_code,old_tenure_sub_code1,old_tenure_name, old_tenure_sub_name, old_tenure_sub1_name, oldunit_code, oldunit,net_culti_area_h_old, potkharaba_a_h_old, potkharaba_b_h_old,na_area_h_old,total_area_h_old,section,mut_no,mut_type, mut_name, talathi_sevarthid,status, save_date", "'" + Convert.ToString(Session["ccode"]) + "' ,'" + Convert.ToString(dt_survey.Rows[i]["pin"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin1"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin2"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin3"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin4"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin5"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin6"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin7"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin8"]) + "','" + Convert.ToString(dt_survey.Rows[i]["survey"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code1"]) + "','" + Convert.ToString(tenure_name) + "','" + Convert.ToString(tenure_sub_name) + "','" + Convert.ToString(tenure_sub_name1) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["unit_code"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["unit"]) + "','" + Convert.ToDecimal(net_culti_area_h) + "','" + Convert.ToDecimal(potkharaba_a_h) + "','" + Convert.ToDecimal(potkharaba_b_h) + "','" + Convert.ToDecimal(na_area_h) + "','" + Convert.ToDecimal(total_area_h) + "',6,'" + ddlMutNo.SelectedItem.Text.ToString() + "','" + Convert.ToString(mut_name_type.Split('#')[1]) + "','" + Convert.ToString(mut_name_type.Split('#')[0]) + "','" + (string)Session["UserName"] + "','Declared',now()", (string)Session["UserName"], ref dbCommand);
                                                }
                                                else
                                                {
                                                    obj.funInserSingleValueSevarthID(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_155_order_mutattions", "ccode,oldpin,oldpin1,oldpin2,oldpin3,oldpin4,oldpin5,oldpin6,oldpin7,oldpin8,oldsurvey,old_tenure_code,old_tenure_sub_code,old_tenure_sub_code1,old_tenure_name, old_tenure_sub_name, old_tenure_sub1_name, oldunit_code, oldunit,net_culti_area_h_old, potkharaba_a_h_old, potkharaba_b_h_old,na_area_h_old,total_area_h_old,section,mut_no,mut_type, mut_name, talathi_sevarthid,status, save_date", "'" + Convert.ToString(Session["ccode"]) + "' ,'" + Convert.ToString(dt_survey.Rows[i]["pin"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin1"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin2"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin3"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin4"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin5"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin6"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin7"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin8"]) + "','" + Convert.ToString(dt_survey.Rows[i]["survey"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_code"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["tenure_sub_code1"]) + "','" + Convert.ToString(tenure_name) + "','" + Convert.ToString(tenure_sub_name) + "','" + Convert.ToString(tenure_sub_name1) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["unit_code"]) + "','" + Convert.ToString(dt_tenure_unit.Rows[0]["unit"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["net_culti_area_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["potkharaba_a_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["potkharaba_b_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["na_area_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["total_area_h"]) + "',6,'" + ddlMutNo.SelectedItem.Text.ToString() + "','" + Convert.ToString(mut_name_type.Split('#')[1]) + "','" + Convert.ToString(mut_name_type.Split('#')[0]) + "','" + (string)Session["UserName"] + "','Declared',now()", (string)Session["UserName"], ref dbCommand);
                                                }
                                            }
                                            else
                                            {
                                                obj.funInserSingleValueSevarthID(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_155_order_mutattions", "ccode,oldpin,oldpin1,oldpin2,oldpin3,oldpin4,oldpin5,oldpin6,oldpin7,oldpin8,oldsurvey,old_tenure_code,old_tenure_sub_code,old_tenure_sub_code1,old_tenure_name, old_tenure_sub_name, old_tenure_sub1_name, oldunit_code, oldunit,net_culti_area_h_old, potkharaba_a_h_old, potkharaba_b_h_old,na_area_h_old,total_area_h_old,section,mut_no,mut_type, mut_name, talathi_sevarthid,status, save_date", "'" + Convert.ToString(Session["ccode"]) + "' ,'" + Convert.ToString(dt_survey.Rows[i]["pin"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin1"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin2"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin3"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin4"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin5"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin6"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin7"]) + "','" + Convert.ToString(dt_survey.Rows[i]["pin8"]) + "','" + Convert.ToString(dt_survey.Rows[i]["survey"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_code"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_sub_code"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_sub_code1"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_name"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_sub_name"]) + "','" + Convert.ToString(dt_details.Rows[0]["tenure_sub_name1"]) + "','" + Convert.ToString(dt_details.Rows[0]["unit_code"]) + "','" + Convert.ToString(dt_details.Rows[0]["unit"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["net_culti_area_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["potkharaba_a_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["potkharaba_b_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["na_area_h"]) + "','" + Convert.ToDecimal(dt_area.Rows[0]["total_area_h"]) + "',6,'" + ddlMutNo.SelectedItem.Text.ToString() + "','" + Convert.ToString(mut_name_type.Split('#')[1]) + "','" + Convert.ToString(mut_name_type.Split('#')[0]) + "','" + (string)Session["UserName"] + "','Declared',now()", (string)Session["UserName"], ref dbCommand);
                                            }
                                        }
                                    }
                                    status = 1;
                                }
                            }




                            dbTransaction.Commit();
                            if (status == 1)
                            {
                                string popupScript = "<script language='javascript'>alert('माहिती साठवली');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            }
                            btnSave.Enabled = false;
                            Session["option"] = string.Empty;
                            rdlOptions.ClearSelection();
                            lblSurveyNo.Text = string.Empty;
                            ddlMutNo.SelectedIndex = 0;
                            ddlMutNo.Enabled = false;
                        }
                        catch (Exception ex)
                        {
                            dbTransaction.Rollback();
                            ExceptionHandling excpt = new ExceptionHandling();
                            if (Session["LoginID"] != null)
                                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["LoginID"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), string.Empty, Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
                            else
                                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), string.Empty, Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
                            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        }
                    }
                }
            }
        }
        else
        {
            string popupScript = "<script language='javascript'>alert('कृपया, सदर फेरफारातील सर्व सर्व्हे क्रमांक साठवा करुन घोषणा करा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }
    }
    
    protected void btnBack_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("utility_pgVillageSelection.aspx", false);
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["UserName"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('" + Convert.ToString(Session["Error"]) + "');", true);
        }
    }
    protected void ddlMutNo_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddlMutNo.SelectedIndex > 0)
            {

                            if (rdlOptions.SelectedValue == "3")
                            {

                                int cnt_tenure_only = obj.funReturnSingleValueInt(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi_seller", "distinct Count(seller_usrno)", " ccode= '" + Convert.ToString(Session["ccode"]) + "' and seller_usrno<>52 and mut_no='" + Convert.ToString(ddlMutNo.SelectedItem.Text) + "' ", "");
                                if(cnt_tenure_only > 0)
                                {
                                    btnSave.Enabled = false;
                                    string popupScript = "<script language='javascript'>alert(' फक्त भुधारणा प्रकारात बदल करणे आवश्यक आहे याची नोंद घ्यावी .');</script>";
                                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                    return;
                                }
                            }

                int docCnt = obj.funReturnSingleValueInt(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_casefiles", " distinct Count(*)", "ccode= '" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + Convert.ToString(ddlMutNo.SelectedItem.Text) + "'", "");

                if (docCnt == 0)
                {
                    btnSave.Enabled = false;
                    string popupScript = "<script language='javascript'>alert('सदर फेरफार क्रमांकासाठी फेरफारा संबंधी दस्तऐवज अपलोड करणे आवश्यक आहे याची नोंद घ्यावी. त्यासाठी आपाण नोटीस, हरकत व संवाद या मेनू पर्यायातील फेरफारा संबंधी दस्तऐवज अपलोड करणे या पर्यायाचा उपयोग करावा.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;
                }
                btnSave.Enabled = true;
                string survey = obj.funReturnSingleValue(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi", " distinct string_agg( distinct rtrim(pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6||'/'||pin7||'/'||pin8,'/'),',')survey", "ccode= '" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + Convert.ToString(ddlMutNo.SelectedItem.Text) + "'", "");
                lblSurveyNo.Text = survey.ToString();

            }
            else
            {
                btnSave.Enabled = false;
                string popupScript = "<script language='javascript'>alert('फेरफार क्रमांक निवडा.');</script>";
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
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('" + Convert.ToString(Session["Error"]) + "');", true);
        }
    }
}