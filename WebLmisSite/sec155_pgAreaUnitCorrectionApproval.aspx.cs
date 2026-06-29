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

public partial class pgAreaUnitCorrectionApproval : System.Web.UI.Page
{
    clscommonfunedit objcomedit;
    clsCommonFunction obj;
    clscommonfun con;

    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

        objcomedit = new clscommonfunedit((clsUser)Session["User"]);
        obj = new clsCommonFunction((clsUser)Session["User"]);
        con = new clscommonfun((clsUser)Session["User"]);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!Page.IsPostBack)
            {

                lblMutNoDisp.Text = Convert.ToString(Session["MutationDetail"]).Split('#')[0];
                //  Session["ccode"] = ddlvillage.SelectedItem.Value;
                //  lblVilage_name.Text = ddlvillage.SelectedItem.Text;
                // btnRevertD3.Enabled = true;
                // txtRemark.Enabled = true;
                string pincase = "rtrim((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  ||";
                pincase += "(CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  ||";
                pincase += "(CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  ||";
                pincase += "(CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  ||";
                pincase += "(CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  ||";
                pincase += "(CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  ||";
                pincase += "(CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  ||";
                pincase += "(CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  ||";
                pincase += "(CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END),'/')AS pins";
                //and tahsildar_remark='Approve'
                DataSet ds = obj.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_unitchange", "distinct  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, old_unit_text,new_unit_text, ''  is_khata_selected ,total_area," + pincase, "ccode='" + Convert.ToString(Session["ccode"]) + "'  and approval_flag=true  and mut_no=0", "pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8");
                // DataSet ds = objcomedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select  count(*) as survey_number_count ,y.khata_no ::int , ''  is_khata_selected    from (select distinct  rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  ||(CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END) ||(CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  ||(CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)||(CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  ||(CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END) ||(CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  ||(CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END) ||(CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/') AS survey_number ,  khata_no   from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata  where ccode  ='" + Convert.ToString(Session["ccode"]) + "'  and  (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)  not in (select distinct   pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  from  " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where ccode ='" + Convert.ToString(Session["ccode"]) + "'  and  khata_no ='500001' ) order by   khata_no ) as y group by y.khata_no  order by   y.khata_no::int");
                if (ds != null && ds.Tables.Count > 0)
                {
                    this.BindGrid(ds, dgvOwnerMutNoCorrectionApproval, 0);
                    Session["ds"] = ds;
                    //Label4.Visible = true;
                    //Label3.Visible = true;
                    //txtRemark.Visible = true;
                }
                else
                {
                    string popupScript = "<script language='javascript'>alert(' Not found...!!!!!');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                }
            }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["LoginID"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["LoginID"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), string.Empty, Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), string.Empty, Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void txtOrderNo_TextChanged(object sender, EventArgs e)
    {

    }
    protected void dgvOwnerMutNoCorrectionApproval_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            foreach (GridViewRow gvr in dgvOwnerMutNoCorrectionApproval.Rows)
            {
                CheckBox chkSelect = (CheckBox)gvr.FindControl("chkSelect");
                Label lblSurvey_no = (Label)gvr.FindControl("lblSurvey_no");
                if (chkSelect.Checked == true)
                {
                    DataRow[] dr = ((DataSet)Session["ds"]).Tables[0].Select("pins = '" + Convert.ToString(lblSurvey_no.Text) + "'");
                    foreach (DataRow drnew in dr)
                    {
                        drnew["is_khata_selected"] = "Y";
                    }

                }
                else
                {
                    DataRow[] dr = ((DataSet)Session["ds"]).Tables[0].Select("pins = '" + Convert.ToString(lblSurvey_no.Text) + "'");
                    foreach (DataRow drnew in dr)
                    {
                        drnew["is_khata_selected"] = "";
                    }
                }
                ((DataSet)Session["ds"]).Tables[0].AcceptChanges();
            }

            dgvOwnerMutNoCorrectionApproval.PageIndex = e.NewPageIndex;
            //dgvVillageSelection.DataSource = ((DataSet)Session["ds"]).Tables[0];
            // dgvVillageSelection.DataBind();
            this.BindGrid(((DataSet)Session["ds"]), dgvOwnerMutNoCorrectionApproval, e.NewPageIndex);


        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["LoginID"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["LoginID"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), string.Empty, Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), string.Empty, Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void dgvOwnerMutNoCorrectionApproval_RowCommand(object sender, GridViewCommandEventArgs e)
    {

    }
    protected void chkSelect_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox chkselect = (CheckBox)sender;
        if (chkselect.Checked == true)
        {
            btnSave.Enabled = true;
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            //
            if (txtOrderNo.Text.Trim() == string.Empty)
            {
                string popupScript = "<script language='javascript'>alert('कृपया आदेश क्रमांक भरा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }

            if (txtOrderdate.Text.Trim() == string.Empty)
            {
                string popupScript = "<script language='javascript'>alert('कृपया आदेश दिनांक भरा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }


            ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_chklOtherRightsMutNo').style.display = 'block';", true);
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
                        //-----
                        try
                        {
                            foreach (GridViewRow gvr in dgvOwnerMutNoCorrectionApproval.Rows)
                            {
                                CheckBox chkSelect = (CheckBox)gvr.FindControl("chkSelect");
                                Label lblSurvey_no = (Label)gvr.FindControl("lblSurvey_no");
                                //Label lblkhata_no = (Label)gvr.FindControl("lblkhata_no");
                                //Label lblName = (Label)gvr.FindControl("lblName");
                                Label lblOldMutNo = (Label)gvr.FindControl("lblOldMutNo");
                                Label lblNewMutNo = (Label)gvr.FindControl("lblNewMutNo");
                                if (chkSelect.Checked == true)
                                {
                                    DataRow[] dr = ((DataSet)Session["ds"]).Tables[0].Select("pins='" + Convert.ToString(lblSurvey_no.Text) + "'  and old_unit_text='" + Convert.ToString(lblOldMutNo.Text) + "' and new_unit_text='" + Convert.ToString(lblNewMutNo.Text) + "'");
                                    foreach (DataRow drnew in dr)
                                    {
                                        drnew["is_khata_selected"] = "Y";
                                    }
                                }
                                else
                                {
                                    DataRow[] dr = ((DataSet)Session["ds"]).Tables[0].Select("pins='" + Convert.ToString(lblSurvey_no.Text) + "'   and old_unit_text='" + Convert.ToString(lblOldMutNo.Text) + "' and new_unit_text='" + Convert.ToString(lblNewMutNo.Text) + "'");
                                    foreach (DataRow drnew in dr)
                                    {
                                        drnew["is_khata_selected"] = "";
                                    }
                                }
                                ((DataSet)Session["ds"]).Tables[0].AcceptChanges();
                            }
                            DataSet ds = (DataSet)Session["ds"];
                            DataTable dt = new DataTable();
                            dt = ds.Tables[0].Clone();
                            foreach (DataRow dr in ds.Tables[0].Select("is_khata_selected = 'Y'"))
                            {//" + System.DateTime.Today.Date.ToString("MM/dd/yyyy") + "
                                // and tahsildar_remark='Approve'
                                obj.funUpdateMutTables(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_unitchange", " descripancy_status ='OK' , mut_no='" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + "'", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(dr["pin"]) + "'  and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "'  and old_unit_text='" + Convert.ToString(dr["old_unit_text"]) + "' and new_unit_text='" + Convert.ToString(dr["new_unit_text"]) + "' and  approval_flag=True  and mut_no=0  ", ref dbCommand, (string)Session["UserName"]);
                                int mkcnt = con.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi", "count(*)", "ccode='" + (string)Session["ccode"] + "' and mut_no='" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + "' and pin= '" + Convert.ToString(dr["pin"]) + "' and pin1= '" + Convert.ToString(dr["pin1"]) + "' and pin2= '" + Convert.ToString(dr["pin2"]) + "'  and pin3= '" + Convert.ToString(dr["pin3"]) + "'  and pin4= '" + Convert.ToString(dr["pin4"]) + "'  and pin5= '" + Convert.ToString(dr["pin5"]) + "'  and pin6= '" + Convert.ToString(dr["pin6"]) + "'  and pin7= '" + Convert.ToString(dr["pin7"]) + "'  and pin8= '" + Convert.ToString(dr["pin8"]) + "'", "");
                                if (mkcnt == 0)
                                {
                                    dt.ImportRow(dr);
                                    obj.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi", "ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,mut_no,or_code4", "'" + (string)Session["ccode"] + "','" + Convert.ToString(dr["pin"]) + "', '" + Convert.ToString(dr["pin1"]) + "','" + Convert.ToString(dr["pin2"]) + "' ,'" + Convert.ToString(dr["pin3"]) + "' ,'" + Convert.ToString(dr["pin4"]) + "' ,'" + Convert.ToString(dr["pin5"]) + "' ,'" + Convert.ToString(dr["pin6"]) + "' ,'" + Convert.ToString(dr["pin7"]) + "','" + Convert.ToString(dr["pin8"]) + "','" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + "', 1 ", Convert.ToString(Session["UserName"]), ref dbCommand);
                                    obj.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_deal", "ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,mut_no,deal_text_original_old", "'" + (string)Session["ccode"] + "','" + Convert.ToString(dr["pin"]) + "', '" + Convert.ToString(dr["pin1"]) + "','" + Convert.ToString(dr["pin2"]) + "' ,'" + Convert.ToString(dr["pin3"]) + "' ,'" + Convert.ToString(dr["pin4"]) + "' ,'" + Convert.ToString(dr["pin5"]) + "' ,'" + Convert.ToString(dr["pin6"]) + "' ,'" + Convert.ToString(dr["pin7"]) + "','" + Convert.ToString(dr["pin8"]) + "','" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + "','" + txtOrderNo.Text.Trim().ToString() + "#" + txtOrderdate.Text.ToString() + "' ", Convert.ToString(Session["UserName"]), ref dbCommand);
                                }
                            }
                            string mutDate = System.DateTime.Now.ToString("dd/MM/yyyy");
                            mutDate = con.ConvertDateToddMMyyyyFormat(mutDate);
                            int cnt = con.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mutregister", "count(*)", "ccode='" + (string)Session["ccode"] + "' and mut_no='" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + "'", "");
                            if (cnt == 0)
                            {
                                obj.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mutregister", "ccode,mut_no,mut_date,mut_name,mut_type,mut_status_code,talathi_id,sdo_remark", "'" + (string)Session["ccode"] + "','" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + "','" + mutDate + "','" + Convert.ToString(Session["sub_mut_name"]) + "','114','1','" + Convert.ToString(Session["UserName"]) + "','" + Convert.ToString(Session["fullname"]).Trim() + "# '", Convert.ToString(Session["UserName"]), ref dbCommand);
                            }
                            obj.funUpdateMutTables(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_village_census", "mut_no='" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + "'", "ccode = '" + Session["ccode"].ToString() + "'", ref dbCommand, Convert.ToString(Session["UserName"]));
                            //delete html712
                            clsFileHandling.deleteHtmlFile(Convert.ToString(Session["DistCode"]).Trim(), Convert.ToString(Session["TalukaCode"]), Convert.ToString(Session["ccode"]), dt);
                            dbTransaction.Commit();
                            string popupScript = "<script language='javascript'>alert(' फेरफार क्रमांक " + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + "  ची  माहिती साठवली आहे.');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            dgvOwnerMutNoCorrectionApproval.DataSource = null;
                            dgvOwnerMutNoCorrectionApproval.DataBind();
                            Session["ds"] = null;
                            // ddlvillage.SelectedIndex = 0;
                            btnSave.Enabled = false;


                        }
                        catch (Exception ex)
                        {
                            ExceptionHandling excpt = new ExceptionHandling();
                            if (Session["UserName"] != null)
                                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                            else
                                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                            // string popupScript = "<script language='javascript'>alert('योग्य नविन फेरफार क्रमांक टाका. [ " + Convert.ToString(Session["Error"]) + " ] ');</script>";
                            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        }
                    }
                }
                connection.Close();
            }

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
                        try
                        {
                            #region[--Deal Formation --]
                            string pincase = "rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  ||";
                            pincase += "(CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  ||";
                            pincase += "(CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  ||";
                            pincase += "(CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  ||";
                            pincase += "(CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  ||";
                            pincase += "(CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  ||";
                            pincase += "(CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  ||";
                            pincase += "(CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  ||";
                            pincase += "(CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/')AS pins";
                            DataSet tbl_newsurvey_details = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_unitchange", "* , " + pincase, "ccode = '" + (string)Session["ccode"] + "' and  mut_no=" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + " ", "");
                            
                            //// DataSet tbl_mutdeal = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_deal", "*", "ccode = '" + (string)Session["ccode"] + "' and  mut_no=" + Convert.ToString(Session["MutationDetail"]).Split('#')[0], "");
                            string aadeshkarmank = string.Empty;
                            string aadeshdate = string.Empty;
                            //// string aadeshdetails = string.Empty;
                            //// aadeshdetails = tbl_mutdeal.Tables[0].Rows[0]["deal_text_original_old"].ToString();

                            ////if (Convert.ToString(aadeshdetails) != string.Empty)
                            ////{
                            ////    string[] tokens = aadeshdetails.Split('#');
                            ////    aadeshkarmank = tokens[0].ToString();
                            ////    aadeshdate = tokens[1].ToString();
                            ////}

                            aadeshkarmank = txtOrderNo.Text.Trim();
                            aadeshdate = txtOrderdate.Text.Trim();

                            string tashiladar_name = string.Empty;
                            if (tbl_newsurvey_details.Tables[0].Rows.Count > 0)
                            {
                                tashiladar_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "marathiname", "servarthid='" + tbl_newsurvey_details.Tables[0].Rows[0]["tahsildar_sevarthid"] + "'", "");
                            }
                            string Deal_VI = string.Empty;
                            Deal_VI = "नोंदीचा प्रकार : " + Convert.ToString(Session["sub_mut_name"]).Trim() + "\n &nbsp;" + "फेरफाराचा दिनांक : " + Convert.ToString(Session["MutationDetail"]).Split('#')[3] + "\n &nbsp; माहिती मिळालेचा दिनांक : " + Convert.ToString(Session["MutationDetail"]).Split('#')[4] + "\n\n";
                            Deal_VI += "अचूक संगणकीकृत ७/१२ व खाते तयार करण्यासाठी तहसीलदार" + Convert.ToString(Session["TalukaName"]) + " यांनी महाराष्ट्र जमीन महसुल अधिनियम १९६६ च्या कलम १५५ प्रमाणे दिलेल्या आदेश क्रमांक : कलम १५५ दुरुस्ती/ " + aadeshkarmank + "/" + System.DateTime.Now.Year + " दिनांक : " + aadeshdate + " प्रमाणे या गावातील खाली नमूद केलेल्या  स.क्र. / ग.क्र. च्या सातबारा मध्ये चुकलेले क्षेत्राचे एकक दुरुस्त करण्यासाठी हा फेरफार घेतला आहे.  \n";

                            if (tbl_newsurvey_details.Tables[0].Rows.Count > 0)
                            {
                                for (int i = 0; i < tbl_newsurvey_details.Tables[0].Rows.Count; i++)
                                {
                                    Deal_VI += "स.क्र./ग.क्र. : " + tbl_newsurvey_details.Tables[0].Rows[i]["pins"] + " , एकूण क्षेत्र :" + tbl_newsurvey_details.Tables[0].Rows[i]["total_area"] + " , चुकलेले एकक  :" + tbl_newsurvey_details.Tables[0].Rows[i]["old_unit_text"] + " ,  दुरुस्त केलेले एकक  : " + tbl_newsurvey_details.Tables[0].Rows[i]["new_unit_text"] + " \n";
                                }
                            }
                            
                            Deal_VI += " या प्रमाणे दुरुस्ती करणे बाबत चा आदेश पाहून दुरुस्तीची नोंद घेतली .\n";
                            #endregion[--End Deal Formation--]

                            obj.funUpdateMutTables(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_deal", "deal_text='" + Deal_VI + "'", " ccode='" + (string)Session["ccode"] + "'  and mut_no='" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + "'", ref dbCommand, Convert.ToString(Session["UserName"]));

                            dbTransaction.Commit();
                            txtOrderdate.Text = string.Empty;
                            txtOrderNo.Text = string.Empty;
                            lblMutNoDisp.Text = string.Empty;

                        }
                        catch (Exception ex)
                        {
                            ExceptionHandling excpt = new ExceptionHandling();
                            if (Session["UserName"] != null)
                                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                            else
                                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                            // string popupScript = "<script language='javascript'>alert('योग्य नविन फेरफार क्रमांक टाका. [ " + Convert.ToString(Session["Error"]) + " ] ');</script>";
                            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        }
                    }
                }
                connection.Close();
            }


        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["UserName"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            // string popupScript = "<script language='javascript'>alert('योग्य नविन फेरफार क्रमांक टाका. [ " + Convert.ToString(Session["Error"]) + " ] ');</script>";
            string popupScript = "<script language='javascript'>alert('योग्य नविन फेरफार क्रमांक टाका. ');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void btnBack_Click(object sender, EventArgs e)
    {
        Response.Redirect("utility_pgselectMutation.aspx", false);
    }
    protected void RowDataBound(object sender, GridViewRowEventArgs e)
    {

    }

    private void BindGrid(DataSet ds, GridView dgvOwnerMutNoCorrectionApproval, int pageindex)
    {
        try
        {
            if (ds.Tables[0].Rows.Count > 0)
            {
                int pagesize = dgvOwnerMutNoCorrectionApproval.PageSize;
                pageindex = pageindex + 1;
                dgvOwnerMutNoCorrectionApproval.DataSource = ds.Tables[0];
                dgvOwnerMutNoCorrectionApproval.DataBind();




                int i = 0;
                int j = 0;
                if (pageindex == 1)
                {
                    i = 0;
                    j = pagesize - 1;

                }
                else
                {
                    i = (pageindex - 1) * 20;
                    j = (pagesize * pageindex) - 1;
                }

                for (int k = i; k <= j; k++)
                {

                    if (k < ds.Tables[0].Rows.Count)
                    {
                        if (Convert.ToString(ds.Tables[0].Rows[k]["is_khata_selected"]).Trim() != string.Empty)
                        {
                            // CheckBox CheckBox1 = (CheckBox)dgvKhataCorrectionApproval.Rows[(i % 10)].FindControl("chkSelect");

                            CheckBox CheckBox1 = (CheckBox)dgvOwnerMutNoCorrectionApproval.Rows[(k % 20)].FindControl("chkSelect");
                            if (CheckBox1 != null)
                            {
                                if (Convert.ToString(ds.Tables[0].Rows[k]["is_khata_selected"]) == "Y")
                                    CheckBox1.Checked = true;
                                else
                                    CheckBox1.Checked = false;
                            }
                        }
                    }
                }


                ////int i = 0;
                ////foreach (DataRow dr in ds.Tables[0].Rows)
                ////{
                ////    if ((pageindex == 1 && i < pagesize) || (i > pagesize * (pageindex - 1) && i <= (pageindex) * pagesize))
                ////    {
                ////        if (Convert.ToString(dr["is_khata_selected"]).Trim() != string.Empty)
                ////        {
                ////            CheckBox chkSelect = (CheckBox)dgvOwnerMutNoCorrectionApproval.Rows[(i % 20)].FindControl("chkSelect");
                ////            //Label is_khata_selected = (Label)dgvVillageSelection.Rows[i].FindControl("is_khata_selected");
                ////            if (Convert.ToString(dr["is_khata_selected"]) == "Y")
                ////                chkSelect.Checked = true;
                ////            else
                ////                chkSelect.Checked = false;
                ////        }
                ////    }
                ////    i++;
                ////}
                dgvOwnerMutNoCorrectionApproval.Visible = true;
                Session["ds"] = ds;
            }
        }
        catch (Exception ex)
        {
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