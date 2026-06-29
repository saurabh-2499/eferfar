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

public partial class pg712CloseOpen : System.Web.UI.Page
{
    clscommonfun con ;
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
                Session["DatabaseName"] = (string)Session["DataBaseName"];
                Session["SchemaName"] = (string)Session["SchemaName"];
                ViewState["UserName"] = (string)Session["UserName"];
                Session["cnt"] = "0";
                lblFerfar.Text = Session["MutationDetail"].ToString().Split('#')[0];
                Session["mut_type"] = Session["MutationDetail"].ToString().Split('#')[1];
                Session["mut_name"] = Session["MutationDetail"].ToString().Split('#')[2];
                Cache[Page.Request.FilePath+"page_heading"] = "बंद ७/१२ आदेशाने सुरु करणे";
                Session["prev_mutno"] = "";
                Session["Prev"] = "";
                txtAdeshName.Focus();
                Session["ccode"] = Convert.ToString(Session["ccode"]);
            }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();  string error="";
            if (Session["UserName"] != null)
                 error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                  error = excpt.Setex(ex, Page.Request.FilePath, "Unknown",  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";

            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void btnSearchSurveyNo_Click(object sender, EventArgs e)
    {
      DataSet   ds = con.funSetGridList((string)Session["DatabaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode ='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + txtsurvey.Text + "'", "");
      Session["ds"] = ds;
      gdvBhogvatdar.DataSource = null;
      gdvBhogvatdar.DataBind();
      lblsurvey.Text = "";
      btn_prev.Visible = false;
      lblsurveydisp.Visible = false;
    }


    protected void Button2_Click(object sender, EventArgs e)
    {
        DataSet ds_text = con.funSetGridList((string)Session["DatabaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7", "distinct numeric_pin,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode ='" + Convert.ToString(Session["ccode"]) + "' and  (pin  like '%" + txtsurvey.Text + "%' or (numeric_pin > 0 and numeric_pin::text != pin)) ", "numeric_pin,pin");
    }
    
    protected void gdvSurveySearch_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
    {
        ViewState["pin"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn")).Text;
        ViewState["pin1"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn1")).Text;
        ViewState["pin2"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn2")).Text;
        ViewState["pin3"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn3")).Text;
        ViewState["pin4"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn4")).Text;
        ViewState["pin5"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn5")).Text;
        ViewState["pin6"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn6")).Text;
        ViewState["pin7"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn7")).Text;
        ViewState["pin8"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn8")).Text;

        Session["pin"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn")).Text;
        Session["pin1"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn1")).Text;
        Session["pin2"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn2")).Text;
        Session["pin3"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn3")).Text;
        Session["pin4"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn4")).Text;
        Session["pin5"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn5")).Text;
        Session["pin6"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn6")).Text;
        Session["pin7"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn7")).Text;
        Session["pin8"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn8")).Text;


        int mr_pending = con.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi", "count(*)", "ccode ='" + Convert.ToString(Session["ccode"]) + "' and  pin='" + Convert.ToString(ViewState["pin"]) + "' and  pin1='" + Convert.ToString(ViewState["pin1"]) + "'  and  pin2='" + Convert.ToString(ViewState["pin2"]) + "' and  pin3='" + Convert.ToString(ViewState["pin3"]) + "' and  pin4='" + Convert.ToString(ViewState["pin4"]) + "' and  pin5='" + Convert.ToString(ViewState["pin5"]) + "' and  pin6='" + Convert.ToString(ViewState["pin6"]) + "'and  pin7='" + Convert.ToString(ViewState["pin7"]) + "'  and  pin8='" + Convert.ToString(ViewState["pin8"]) + "' and  or_code4 <>2", "");
        
        if(mr_pending > 0  )

        {     //19-09-2025 
             mr_pending = con.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi_copy", "count(*)", "ccode ='" + Convert.ToString(Session["ccode"]) + "' and  pin='" + Convert.ToString(ViewState["pin"]) + "' and  pin1='" + Convert.ToString(ViewState["pin1"]) + "'  and  pin2='" + Convert.ToString(ViewState["pin2"]) + "' and  pin3='" + Convert.ToString(ViewState["pin3"]) + "' and  pin4='" + Convert.ToString(ViewState["pin4"]) + "' and  pin5='" + Convert.ToString(ViewState["pin5"]) + "' and  pin6='" + Convert.ToString(ViewState["pin6"]) + "'and  pin7='" + Convert.ToString(ViewState["pin7"]) + "'  and  pin8='" + Convert.ToString(ViewState["pin8"]) + "' and  wrong_effects=true ", "");
             if (mr_pending > 0)
             {
                 string popupScript = "<script language='javascript'>alert(' सदर सर्व्हे क्रमांक / गट क्रमांकवर  बंद ७/१२ आदेशाने सुरु करणे या फेरफाराची  यापूर्वीच नोंद घेतली आहे . ');</script>";
                 ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                 lblsurveydisp.Visible = false;
                 return;
             }
        }


        btn712.Enabled = true;
        int f7count = con.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7", "count(*)", "ccode ='" + Convert.ToString(Session["ccode"]) + "' and  pin='" + Convert.ToString(ViewState["pin"]) + "' and  pin1='" + Convert.ToString(ViewState["pin1"]) + "'  and  pin2='" + Convert.ToString(ViewState["pin2"]) + "' and  pin3='" + Convert.ToString(ViewState["pin3"]) + "' and  pin4='" + Convert.ToString(ViewState["pin4"]) + "' and  pin5='" + Convert.ToString(ViewState["pin5"]) + "' and  pin6='" + Convert.ToString(ViewState["pin6"]) + "'and  pin7='" + Convert.ToString(ViewState["pin7"]) + "'  and  pin8='" + Convert.ToString(ViewState["pin8"]) + "' and marked ='Y'", "");
        int f7kcount = con.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7_khata", "count(*)", "ccode ='" + Convert.ToString(Session["ccode"]) + "' and  pin='" + Convert.ToString(ViewState["pin"]) + "' and  pin1='" + Convert.ToString(ViewState["pin1"]) + "'  and  pin2='" + Convert.ToString(ViewState["pin2"]) + "' and  pin3='" + Convert.ToString(ViewState["pin3"]) + "' and  pin4='" + Convert.ToString(ViewState["pin4"]) + "' and  pin5='" + Convert.ToString(ViewState["pin5"]) + "' and  pin6='" + Convert.ToString(ViewState["pin6"]) + "'and  pin7='" + Convert.ToString(ViewState["pin7"]) + "'  and  pin8='" + Convert.ToString(ViewState["pin8"]) + "' and khata_no ='500001'", "");
        string pincase = " " + Convert.ToString(ViewState["pin"]) + "/" + Convert.ToString(ViewState["pin1"]) + "/" + Convert.ToString(ViewState["pin2"]) + "/" + Convert.ToString(ViewState["pin3"]) + "/" + Convert.ToString(ViewState["pin4"]) + "/" + Convert.ToString(ViewState["pin5"]) + "/" + Convert.ToString(ViewState["pin6"]) + "/" + Convert.ToString(ViewState["pin7"]) + "/" + Convert.ToString(ViewState["pin8"]) + "";
        pincase = pincase.Trim('/');
        Session["pincase"] = pincase;
        if (f7count > 0 || f7kcount > 0)
        {
            lblsurveydisp.Visible = true;

            lblsurvey.Text = pincase;
            DataSet ds_names = con.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7_khata", "*", "ccode ='" + Convert.ToString(Session["ccode"]) + "' and  pin='" + Convert.ToString(ViewState["pin"]) + "' and  pin1='" + Convert.ToString(ViewState["pin1"]) + "'  and  pin2='" + Convert.ToString(ViewState["pin2"]) + "' and  pin3='" + Convert.ToString(ViewState["pin3"]) + "' and  pin4='" + Convert.ToString(ViewState["pin4"]) + "' and  pin5='" + Convert.ToString(ViewState["pin5"]) + "' and  pin6='" + Convert.ToString(ViewState["pin6"]) + "'and  pin7='" + Convert.ToString(ViewState["pin7"]) + "'  and  pin8='" + Convert.ToString(ViewState["pin8"]) + "' and khata_no <>'500001'", "");
            DataSet ds_names_brackted_with_close712 = con.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7_khata", "*", "ccode ='" + Convert.ToString(Session["ccode"]) + "' and  pin='" + Convert.ToString(ViewState["pin"]) + "' and  pin1='" + Convert.ToString(ViewState["pin1"]) + "'  and  pin2='" + Convert.ToString(ViewState["pin2"]) + "' and  pin3='" + Convert.ToString(ViewState["pin3"]) + "' and  pin4='" + Convert.ToString(ViewState["pin4"]) + "' and  pin5='" + Convert.ToString(ViewState["pin5"]) + "' and  pin6='" + Convert.ToString(ViewState["pin6"]) + "'and  pin7='" + Convert.ToString(ViewState["pin7"]) + "'  and  pin8='" + Convert.ToString(ViewState["pin8"]) + "'  and khata_no<>'500001' and mut_no in ( select mut_no from "+(string)Session["SchemaName"] + ".form7_khata where ccode ='" + Convert.ToString(Session["ccode"]) + "' and  pin='" + Convert.ToString(ViewState["pin"]) + "' and  pin1='" + Convert.ToString(ViewState["pin1"]) + "'  and  pin2='" + Convert.ToString(ViewState["pin2"]) + "' and  pin3='" + Convert.ToString(ViewState["pin3"]) + "' and  pin4='" + Convert.ToString(ViewState["pin4"]) + "' and  pin5='" + Convert.ToString(ViewState["pin5"]) + "' and  pin6='" + Convert.ToString(ViewState["pin6"]) + "'and  pin7='" + Convert.ToString(ViewState["pin7"]) + "'  and  pin8='" + Convert.ToString(ViewState["pin8"]) + "'  and khata_no ='500001')", "");

            if (ds_names_brackted_with_close712 != null && ds_names_brackted_with_close712.Tables.Count > 0 && ds_names_brackted_with_close712.Tables[0].Rows.Count > 0)
            {
                gdvBhogvatdar.DataSource = ds_names_brackted_with_close712.Tables[0].DefaultView;
                gdvBhogvatdar.DataBind();
                gdvSurveySearch.DataSource = null;
                gdvSurveySearch.DataBind();
                gdvBhogvatdar.Enabled = false;
            }
            else
            {




                if (ds_names != null && ds_names.Tables.Count > 0 && ds_names.Tables[0].Rows.Count > 0)
                {
                    gdvBhogvatdar.DataSource = ds_names.Tables[0].DefaultView;
                    gdvBhogvatdar.DataBind();
                    gdvSurveySearch.DataSource = null;
                    gdvSurveySearch.DataBind();
                    gdvBhogvatdar.Enabled = true;


                }
            }
        }
        else
        {
            string popupScript = "<script language='javascript'>alert(' सर्व्हे क्रमांक / गट क्रमांक : " + pincase + "   हा ७/१२ बंद नाही ');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            lblsurveydisp.Visible = false;
        }
        btn_prev.Visible = true;
    }


    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (Request.Form["confirm_value"] != "notOk")
        {

            if (txtAdeshNo.Text.Trim() != null && txtAdeshNo.Text.Trim() != "" && txtDate.Text.Trim() != null && txtDate.Text != "" && txtAdeshName.Text != null && txtAdeshName.Text != "")
            {
                string date = con.ConvertToMDY(txtDate.Text);
                string mutdate = con.ConvertToMDY(Convert.ToString(Session["MutationDetail"]).Split('#')[3]);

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
                            dbCommand.CommandType = CommandType.Text;
                            try
                            {
                                DataTable names = new DataTable();
                                names.Columns.Add("khata_no");
                                names.Columns.Add("fname");
                                names.Columns.Add("mname");
                                names.Columns.Add("lname");
                                names.Columns.Add("topan_name");
                                names.AcceptChanges();

                                Session["deal"] = "नोंदीचा प्रकार :- बंद ७/१२ आदेशाने सुरु करणे " + "\n" + "फेरफाराचा दिनांक :- " + Convert.ToString(Session["MutationDetail"]).Split('#')[3] + "\nमाहिती मिळालेचा दिनांक :- " + Convert.ToString(Session["MutationDetail"]).Split('#')[4] + "\n" + " मा." + txtAdeshName.Text.Trim() + " यांचे कडील आदेश क्रमांक " + txtAdeshNo.Text.Trim() + "  व दिनांक " + txtDate.Text.Trim() + " अन्वये बाजुस दाखल केलेले सर्व्हे क्रमांक / गट क्रमांक चे उतारे यापूर्वी बंद केलेले ७/१२ पुन्हा चालू करण्याचे आदेश झाले असल्याने सदर चे ७/१२ पुन्हा चालू करण्यात येत आहेत.";
                                Session["deal_hash"] = txtAdeshName.Text.Trim() + "#" + txtAdeshNo.Text.Trim() + "#" + txtDate.Text.Trim();
                                for (int i = 0; i < gdvBhogvatdar.Rows.Count; i++)
                                {
                                    CheckBox chkbrk = (CheckBox)gdvBhogvatdar.Rows[i].FindControl("chkbrk");
                                    if (chkbrk.Checked == true)
                                    {
                                        DataRow dr = names.NewRow();
                                        dr["khata_no"] = ((TextBox)gdvBhogvatdar.Rows[i].FindControl("grd2text1")).Text;
                                        dr["fname"] = ((TextBox)gdvBhogvatdar.Rows[i].FindControl("grd2text2")).Text;
                                        dr["mname"] = ((TextBox)gdvBhogvatdar.Rows[i].FindControl("grd2text3")).Text;
                                        dr["lname"] = ((TextBox)gdvBhogvatdar.Rows[i].FindControl("grd2text4")).Text;
                                        dr["topan_name"] = ((TextBox)gdvBhogvatdar.Rows[i].FindControl("grd2text5")).Text;
                                        names.Rows.Add(dr);
                                    }
                                }

                                if (gdvBhogvatdar.Rows.Count ==0 || (names != null && names.Rows.Count > 0))
                                {
                                    //Set lock
                                    obj.funReturnstring_forUpdate(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_village_census_check", Convert.ToString(Session["ccode"]), ref dbCommand);

                                    if (Convert.ToString(Session["prev_mutno"]) != "Yes")
                                    {
                                        int mut_no = obj.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_village_census", "mut_no+1", "ccode='" + Convert.ToString(Session["ccode"]) + "'", "");
                                        lblFerfar.Text = mut_no.ToString();
                                    }



                                    obj.funDeleteRecordSevarthID((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi", "mut_no=" + lblFerfar.Text + " and ccode = '" + (string)Session["ccode"] + "'and pin='" + Convert.ToString(ViewState["pin"]) + "' and pin1='" + Convert.ToString(ViewState["pin1"]) + "' and pin2='" + Convert.ToString(ViewState["pin2"]) + "' and pin3='" + Convert.ToString(ViewState["pin3"]) + "' and pin4='" + Convert.ToString(ViewState["pin4"]) + "' and pin5='" + Convert.ToString(ViewState["pin5"]) + "' and pin6='" + Convert.ToString(ViewState["pin6"]) + "'  and pin7='" + Convert.ToString(ViewState["pin7"]) + "' and pin8 ='" + Convert.ToString(ViewState["pin8"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                    obj.funDeleteRecordSevarthID((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi_buyer", "mut_no=" + lblFerfar.Text + " and ccode = '" + (string)Session["ccode"] + "'and pin='" + Convert.ToString(ViewState["pin"]) + "' and pin1='" + Convert.ToString(ViewState["pin1"]) + "' and pin2='" + Convert.ToString(ViewState["pin2"]) + "' and pin3='" + Convert.ToString(ViewState["pin3"]) + "' and pin4='" + Convert.ToString(ViewState["pin4"]) + "' and pin5='" + Convert.ToString(ViewState["pin5"]) + "' and pin6='" + Convert.ToString(ViewState["pin6"]) + "'  and pin7='" + Convert.ToString(ViewState["pin7"]) + "' and pin8 ='" + Convert.ToString(ViewState["pin8"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                    obj.funDeleteRecordSevarthID((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_deal", "mut_no=" + lblFerfar.Text + " and ccode = '" + (string)Session["ccode"] + "'and pin='" + Convert.ToString(ViewState["pin"]) + "' and pin1='" + Convert.ToString(ViewState["pin1"]) + "' and pin2='" + Convert.ToString(ViewState["pin2"]) + "' and pin3='" + Convert.ToString(ViewState["pin3"]) + "' and pin4='" + Convert.ToString(ViewState["pin4"]) + "' and pin5='" + Convert.ToString(ViewState["pin5"]) + "' and pin6='" + Convert.ToString(ViewState["pin6"]) + "'  and pin7='" + Convert.ToString(ViewState["pin7"]) + "' and pin8 ='" + Convert.ToString(ViewState["pin8"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);

                                    for (int i = 0; i < names.Rows.Count; i++)
                                    {
                                        obj.funInserSingleValueSevarthID((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi_buyer", "ccode, mut_no, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 ,fname,mname, lname, topan_name, khata_no,buyer_doc_type1", "'" + (string)Session["ccode"] + "'," + lblFerfar.Text + ",'" + Convert.ToString(ViewState["pin"]) + "', '" + Convert.ToString(ViewState["pin1"]) + "','" + Convert.ToString(ViewState["pin2"]) + "' ,'" + Convert.ToString(ViewState["pin3"]) + "' ,'" + Convert.ToString(ViewState["pin4"]) + "' ,'" + Convert.ToString(ViewState["pin5"]) + "' ,'" + Convert.ToString(ViewState["pin6"]) + "' ,'" + Convert.ToString(ViewState["pin7"]) + "','" + Convert.ToString(ViewState["pin8"]) + "','" + names.Rows[i]["fname"].ToString() + "','" + names.Rows[i]["mname"].ToString() + "','" + names.Rows[i]["lname"].ToString() + "','" + names.Rows[i]["topan_name"].ToString() + "','" + names.Rows[i]["khata_no"].ToString() + "',75", Convert.ToString(Session["UserName"]), ref dbCommand);
                                    }
                                    int tempcount = obj.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mutregister", "count(*)", "mut_no=" + lblFerfar.Text + " and ccode = '" + (string)Session["ccode"] + "'", "");
                                    if (tempcount != 0)
                                    {
                                      //  obj.funUpdateMutTables((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mutregister", "mut_date='" + date + "', mut_name='" + Session["MutationDetail"].ToString().Split('#')[2] + "',mut_type='" + Session["mutype"].ToString() + "',mut_status_code='1',talathi_id='" + (string)ViewState["UserName"] + "',sdo_remark='" + Convert.ToString(Session["fullname"]).Trim() + "# '", "mut_no=" + lblFerfar.Text + " and ccode = '" + (string)Session["ccode"] + "'", ref dbCommand, Convert.ToString(Session["UserName"]));
                                       //18-12-2025
                                        // obj.funUpdateMutTables((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mutregister", "mut_date='" + Convert.ToString(Session["MutationDetail"]).Split('#')[3] + "', mut_name='" + Session["MutationDetail"].ToString().Split('#')[2] + "',mut_type='" + Session["mutype"].ToString() + "',mut_status_code='1',talathi_id='" + (string)ViewState["UserName"] + "',sdo_remark='" + Convert.ToString(Session["fullname"]).Trim() + "# '", "mut_no=" + lblFerfar.Text + " and ccode = '" + (string)Session["ccode"] + "'", ref dbCommand, Convert.ToString(Session["UserName"]));
                                        //obj.funUpdateMutTables((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mutregister", "mut_date='" + mutdate + "', mut_name='" + Session["MutationDetail"].ToString().Split('#')[2] + "',mut_type='" + Session["mutype"].ToString() + "',mut_status_code='1',talathi_id='" + (string)ViewState["UserName"] + "',sdo_remark='" + Convert.ToString(Session["fullname"]).Trim() + "# '", "mut_no=" + lblFerfar.Text + " and ccode = '" + (string)Session["ccode"] + "'", ref dbCommand, Convert.ToString(Session["UserName"]));
                                        obj.funUpdateMutTables((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mutregister", " mut_status_code='1',talathi_id='" + (string)ViewState["UserName"] + "',sdo_remark='" + Convert.ToString(Session["fullname"]).Trim() + "# '", "mut_no=" + lblFerfar.Text + " and ccode = '" + (string)Session["ccode"] + "'", ref dbCommand, Convert.ToString(Session["UserName"]));

                                        
                                    }
                                    else
                                    {
                                        //obj.funInserSingleValueSevarthID((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mutregister", "ccode,mut_no,mut_date,mut_name,mut_type,mut_status_code,talathi_id,sdo_remark", "'" + (string)Session["ccode"] + "'," + lblFerfar.Text + ",'" + date + "','" + Session["MutationDetail"].ToString().Split('#')[2] + "','" + Session["mutype"].ToString() + "','1','" + (string)ViewState["UserName"] + "','" + Convert.ToString(Session["fullname"]).Trim() + "# '", Convert.ToString(Session["UserName"]), ref dbCommand);
                                        ////obj.funInserSingleValueSevarthID((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mutregister", "ccode,mut_no,mut_date,mut_name,mut_type,mut_status_code,talathi_id,sdo_remark", "'" + (string)Session["ccode"] + "'," + lblFerfar.Text + ",'" + Convert.ToString(Session["MutationDetail"]).Split('#')[3] + "','" + Session["MutationDetail"].ToString().Split('#')[2] + "','" + Session["mutype"].ToString() + "','1','" + (string)ViewState["UserName"] + "','" + Convert.ToString(Session["fullname"]).Trim() + "# '", Convert.ToString(Session["UserName"]), ref dbCommand);
                                        obj.funInserSingleValueSevarthID((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mutregister", "ccode,mut_no,mut_date,mut_name,mut_type,mut_status_code,talathi_id,sdo_remark", "'" + (string)Session["ccode"] + "'," + lblFerfar.Text + ",'" + mutdate + "','" + Session["MutationDetail"].ToString().Split('#')[2] + "','" + Session["mutype"].ToString() + "','1','" + (string)ViewState["UserName"] + "','" + Convert.ToString(Session["fullname"]).Trim() + "# '", Convert.ToString(Session["UserName"]), ref dbCommand);
                                    }
                                    obj.funInserSingleValueSevarthID((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi", "ccode,mut_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,or_code3,or_code4", "'" + Session["ccode"] + "'," + lblFerfar.Text + ",'" + Convert.ToString(ViewState["pin"]) + "', '" + Convert.ToString(ViewState["pin1"]) + "','" + Convert.ToString(ViewState["pin2"]) + "' ,'" + Convert.ToString(ViewState["pin3"]) + "' ,'" + Convert.ToString(ViewState["pin4"]) + "' ,'" + Convert.ToString(ViewState["pin5"]) + "' ,'" + Convert.ToString(ViewState["pin6"]) + "' ,'" + Convert.ToString(ViewState["pin7"]) + "','" + Convert.ToString(ViewState["pin8"]) + "',75,0", Convert.ToString(Session["UserName"]), ref dbCommand);
                                    obj.funInserSingleValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".preview_comments", "ccode,mut_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,entry_verify", "'" + Session["ccode"] + "'," + lblFerfar.Text + ",'" + Convert.ToString(ViewState["pin"]) + "', '" + Convert.ToString(ViewState["pin1"]) + "','" + Convert.ToString(ViewState["pin2"]) + "' ,'" + Convert.ToString(ViewState["pin3"]) + "' ,'" + Convert.ToString(ViewState["pin4"]) + "' ,'" + Convert.ToString(ViewState["pin5"]) + "' ,'" + Convert.ToString(ViewState["pin6"]) + "' ,'" + Convert.ToString(ViewState["pin7"]) + "','" + Convert.ToString(ViewState["pin8"]) + "','Yes'", ref dbCommand);
                                    obj.funInserSingleValueSevarthID((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_deal", "ccode,mut_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,deal_text,deal_text_original", "'" + Session["ccode"] + "'," + lblFerfar.Text + ",'" + Convert.ToString(ViewState["pin"]) + "', '" + Convert.ToString(ViewState["pin1"]) + "','" + Convert.ToString(ViewState["pin2"]) + "' ,'" + Convert.ToString(ViewState["pin3"]) + "' ,'" + Convert.ToString(ViewState["pin4"]) + "' ,'" + Convert.ToString(ViewState["pin5"]) + "' ,'" + Convert.ToString(ViewState["pin6"]) + "' ,'" + Convert.ToString(ViewState["pin7"]) + "','" + Convert.ToString(ViewState["pin8"]) + "','" + Session["deal"].ToString() + "','" + Session["deal_hash"].ToString() + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                    obj.funInserSingleValueSevarthID((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tblrordetails", "ccode,mutationno,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,pending_mut_flag", "'" + Session["ccode"] + "'," + lblFerfar.Text + ",'" + Convert.ToString(ViewState["pin"]) + "', '" + Convert.ToString(ViewState["pin1"]) + "','" + Convert.ToString(ViewState["pin2"]) + "' ,'" + Convert.ToString(ViewState["pin3"]) + "' ,'" + Convert.ToString(ViewState["pin4"]) + "' ,'" + Convert.ToString(ViewState["pin5"]) + "' ,'" + Convert.ToString(ViewState["pin6"]) + "' ,'" + Convert.ToString(ViewState["pin7"]) + "','" + Convert.ToString(ViewState["pin8"]) + "','T'", Convert.ToString(Session["UserName"]), ref dbCommand);

                                    if (Convert.ToString(Session["prev_mutno"]) != "Yes")
                                    {
                                        obj.funUpdateMutTables((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".m_village_census", "mut_no='" + lblFerfar.Text + "'", "ccode = '" + Convert.ToString(Session["ccode"]) + "'", ref dbCommand, Convert.ToString(Session["UserName"]));
                                    }
                                    
                                    gdvBhogvatdar.DataSource = null;
                                    gdvBhogvatdar.DataBind();
                                    lblsurvey.Text = "";
                                    txtsurvey.Text = "";
                                    lblsurveydisp.Visible = false;
                                    btnSave.Visible = false;
                                    btn_prev.Visible = false;
                                    Session["prev_mutno"] = "";
                                    Session["Prev"] = "";
                                    string popupScript = "<script language='javascript'>alert('माहिती साठवली आहे.');</script>";
                                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);

                                    //Release lock and set mut_no_flag to 1
                                    obj.setMutationFlag(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["ccode"]), "T", ref dbCommand);
                                    dbTransaction.Commit();
                                }
                                else
                                {
                                    string popupScript = "<script language='javascript'>alert('कंस काढण्यासाठी एक हि नाव निवडलेले नाही.');</script>";
                                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                }

                            }
                            catch (NpgsqlException x)
                            {
                                if (x.Code == "55P03")
                                {
                                    string popupScript = "<script language='javascript'>alert('* सदर गावामध्ये अन्य वापरकर्त्याकडून काम सुरू आहे.');</script>";
                                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                }
                                else
                                {                                   
                                    string popupScript = "<script language='javascript'>alert('" + x.Message.Replace("'", " ") + "');</script>";
                                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                }

                                dbTransaction.Rollback();
                                ExceptionHandling excpt = new ExceptionHandling(); string error = "";
                                if (Session["UserName"] != null)
                                    error = excpt.Setex(x, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + x.TargetSite.Name + "#" + x.StackTrace.Substring(x.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["MutationDetail"]).Split('#')[0]);
                                else
                                    error = excpt.Setex(x, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + x.TargetSite.Name + "#" + x.StackTrace.Substring(x.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["MutationDetail"]).Split('#')[0]);
                            }
                            catch (Exception ex)
                            {
                                dbTransaction.Rollback();
                                ExceptionHandling excpt = new ExceptionHandling();  string error="";
                                if (Session["UserName"] != null)
                                     error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                                else
                                      error = excpt.Setex(ex, Page.Request.FilePath, "Unknown",  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                                string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            }
                        }
                    }
                    connection.Close();
                }
            }
            else
            {
                string popupScript = "<script language='javascript'>alert('कृपया आदेश देणाऱ्यांचे नाव / आदेश क्रमांक / आदेश दिनांक भरा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }
        }
        else
        {
            string popupScript = "<script language='javascript'>alert('कृपया, फेरफाराची माहिती योग्यरित्या भरुन पुर्वावलोकन करा..!');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);

        }

    }
    protected void chkbrk_CheckedChanged(object sender, EventArgs e)
    {
        if (txtAdeshNo.Text.Trim() != null && txtAdeshNo.Text.Trim() != "" && txtDate.Text.Trim() != null && txtDate.Text != "" && txtAdeshName.Text != null && txtAdeshName.Text != "")
        {
            string date = con.ConvertToMDY(txtDate.Text);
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
                        dbCommand.CommandType = CommandType.Text;
                        try
                        {
                            DataTable names = new DataTable();
                            names.Columns.Add("khata_no");
                            names.Columns.Add("fname");
                            names.Columns.Add("mname");
                            names.Columns.Add("lname");
                            names.Columns.Add("topan_name");
                            names.AcceptChanges();
                            for (int i = 0; i < gdvBhogvatdar.Rows.Count; i++)
                            {
                                CheckBox chkbrk = (CheckBox)gdvBhogvatdar.Rows[i].FindControl("chkbrk");
                                if (chkbrk.Checked == true)
                                {
                                    DataRow dr = names.NewRow();
                                    dr["khata_no"] = ((TextBox)gdvBhogvatdar.Rows[i].FindControl("grd2text1")).Text;
                                    dr["fname"] = ((TextBox)gdvBhogvatdar.Rows[i].FindControl("grd2text2")).Text;
                                    dr["mname"] = ((TextBox)gdvBhogvatdar.Rows[i].FindControl("grd2text3")).Text;
                                    dr["lname"] = ((TextBox)gdvBhogvatdar.Rows[i].FindControl("grd2text4")).Text;
                                    dr["topan_name"] = ((TextBox)gdvBhogvatdar.Rows[i].FindControl("grd2text5")).Text;
                                    names.Rows.Add(dr);
                                }
                            }

                            if (names == null )
                            {
                                string popupScript = "<script language='javascript'>alert('कंस काढण्यासाठी एक हि नाव निवडलेले नाही.');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            }
                            dbTransaction.Commit();
                           

                        }
                        catch (Exception ex)
                        {
                            ExceptionHandling excpt = new ExceptionHandling();  string error="";
                            if (Session["UserName"] != null)
                                 error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                            else
                                  error = excpt.Setex(ex, Page.Request.FilePath, "Unknown",  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        }
                    }
                }
                connection.Close();
            }
        }
        else
        {
            string popupScript = "<script language='javascript'>alert('कृपया आदेश देणाऱ्यांचे नाव / आदेश क्रमांक / आदेश दिनांक भरा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }
    }
    protected void ckhbracket_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox ckhbracket = (CheckBox)sender;
        if (ckhbracket.Checked == true)
        {
            for (int i = 0; i < gdvBhogvatdar.Rows.Count; i++)
                ((CheckBox)gdvBhogvatdar.Rows[i].FindControl("chkbrk")).Checked = true;
        }
        else
        {
            for (int i = 0; i < gdvBhogvatdar.Rows.Count; i++)
                ((CheckBox)gdvBhogvatdar.Rows[i].FindControl("chkbrk")).Checked = false;
        }
    }
    protected void drpmutNo_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblFerfar.Text = drpmutNo.SelectedItem.Text;
        Session["MutationDetail"] = lblFerfar.Text + "#" + Session["MutationDetail"].ToString().Split('#')[1] + "#" + Session["MutationDetail"].ToString().Split('#')[2] + "#" + Session["MutationDetail"].ToString().Split('#')[3] + "#" + Session["MutationDetail"].ToString().Split('#')[4];
        string deal = obj.funReturnSingleValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_deal", "deal_text_original", "mut_no=" + lblFerfar.Text + " and ccode = '" + (string)Session["ccode"] + "'", "");
        if (deal != "")
        {
            txtAdeshName.Text = deal.Split('#')[0].ToString();
            txtAdeshNo.Text = deal.Split('#')[1].ToString();
            txtDate.Text = deal.Split('#')[2].ToString();  
        }

        Session["prev_mutno"] = "Yes";
    }
    protected void preMutNO_Click(object sender, EventArgs e)
    {
        con.funSetDropDownList((string)Session["DatabaseName"], ref drpmutNo, (string)Session["SchemaName"] + ".mut_kharedi", "distinct mut_no,mut_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and or_code3='75' and or_code4=0   and mut_no not in (select distinct mut_no from  " + (string)Session["SchemaName"] + ".tbl_155_order_mutattions  where  ccode='" + Convert.ToString(Session["ccode"]) + "')", "mut_no");
        drpmutNo.Visible = true;
        
    }
    
    protected void btn_prev_Click(object sender, EventArgs e)
    {

     

        string date = con.ConvertToMDY(txtDate.Text);
        string mutdate = con.ConvertToMDY(Convert.ToString(Session["MutationDetail"]).Split('#')[3]);
        Session["Prev"] = "Yes";
        if (txtAdeshNo.Text.Trim() != null && txtAdeshNo.Text.Trim() != "" && txtDate.Text.Trim() != null && txtDate.Text != "" && txtAdeshName.Text != null && txtAdeshName.Text != "")
        {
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
                        dbCommand.CommandType = CommandType.Text;
                        try
                        {
                            DataTable names = new DataTable();
                            names.Columns.Add("khata_no");
                            names.Columns.Add("fname");
                            names.Columns.Add("mname");
                            names.Columns.Add("lname");
                            names.Columns.Add("topan_name");
                            names.AcceptChanges();
                            Session["deal"] = "नोंदीचा प्रकार :- बंद ७/१२ आदेशाने सुरु करणे " + "\n" + "फेरफाराचा दिनांक :- " + Convert.ToString(Session["MutationDetail"]).Split('#')[3] + "\nमाहिती मिळालेचा दिनांक :- " + Convert.ToString(Session["MutationDetail"]).Split('#')[4] + "\n" + " मा." + txtAdeshName.Text.Trim() + " यांचे कडील आदेश क्रमांक " + txtAdeshNo.Text.Trim() + "  व दिनांक " + txtDate.Text.Trim() + " अन्वये बाजुस दाखल केलेले सर्व्हे क्रमांक / गट क्रमांक चे उतारे यापूर्वी बंद केलेले ७/१२ पुन्हा चालू करण्याचे आदेश झाले असल्याने सदर चे ७/१२ पुन्हा चालू करण्यात येत आहेत.";
                            Session["deal_hash"] = txtAdeshName.Text.Trim() + "#" + txtAdeshNo.Text.Trim() + "#" + txtDate.Text.Trim();
                            for (int i = 0; i < gdvBhogvatdar.Rows.Count; i++)
                            {
                                CheckBox chkbrk = (CheckBox)gdvBhogvatdar.Rows[i].FindControl("chkbrk");
                                if (chkbrk.Checked == true)
                                {
                                    DataRow dr = names.NewRow();
                                    dr["khata_no"] = ((TextBox)gdvBhogvatdar.Rows[i].FindControl("grd2text1")).Text;
                                    dr["fname"] = ((TextBox)gdvBhogvatdar.Rows[i].FindControl("grd2text2")).Text;
                                    dr["mname"] = ((TextBox)gdvBhogvatdar.Rows[i].FindControl("grd2text3")).Text;
                                    dr["lname"] = ((TextBox)gdvBhogvatdar.Rows[i].FindControl("grd2text4")).Text;
                                    dr["topan_name"] = ((TextBox)gdvBhogvatdar.Rows[i].FindControl("grd2text5")).Text;
                                    names.Rows.Add(dr);
                                }
                            }

                            if (gdvBhogvatdar.Rows.Count==0 || (names != null && names.Rows.Count > 0))
                            {
                                btnSave.Visible = true;
                                obj.funDeleteRecord((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".verify_mut_kharedi", "mut_no=" + lblFerfar.Text + " and ccode = '" + (string)Session["ccode"] + "'and pin='" + Convert.ToString(ViewState["pin"]) + "' and pin1='" + Convert.ToString(ViewState["pin1"]) + "' and pin2='" + Convert.ToString(ViewState["pin2"]) + "' and pin3='" + Convert.ToString(ViewState["pin3"]) + "' and pin4='" + Convert.ToString(ViewState["pin4"]) + "' and pin5='" + Convert.ToString(ViewState["pin5"]) + "' and pin6='" + Convert.ToString(ViewState["pin6"]) + "'  and pin7='" + Convert.ToString(ViewState["pin7"]) + "' and pin8 ='" + Convert.ToString(ViewState["pin8"]) + "'", ref dbCommand);
                                obj.funDeleteRecord((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".verify_mut_kharedi_seller", "mut_no=" + lblFerfar.Text + " and ccode = '" + (string)Session["ccode"] + "'and pin='" + Convert.ToString(ViewState["pin"]) + "' and pin1='" + Convert.ToString(ViewState["pin1"]) + "' and pin2='" + Convert.ToString(ViewState["pin2"]) + "' and pin3='" + Convert.ToString(ViewState["pin3"]) + "' and pin4='" + Convert.ToString(ViewState["pin4"]) + "' and pin5='" + Convert.ToString(ViewState["pin5"]) + "' and pin6='" + Convert.ToString(ViewState["pin6"]) + "'  and pin7='" + Convert.ToString(ViewState["pin7"]) + "' and pin8 ='" + Convert.ToString(ViewState["pin8"]) + "'", ref dbCommand);
                                obj.funDeleteRecord((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".verify_mut_kharedi_buyer", "mut_no=" + lblFerfar.Text + " and ccode = '" + (string)Session["ccode"] + "'and pin='" + Convert.ToString(ViewState["pin"]) + "' and pin1='" + Convert.ToString(ViewState["pin1"]) + "' and pin2='" + Convert.ToString(ViewState["pin2"]) + "' and pin3='" + Convert.ToString(ViewState["pin3"]) + "' and pin4='" + Convert.ToString(ViewState["pin4"]) + "' and pin5='" + Convert.ToString(ViewState["pin5"]) + "' and pin6='" + Convert.ToString(ViewState["pin6"]) + "'  and pin7='" + Convert.ToString(ViewState["pin7"]) + "' and pin8 ='" + Convert.ToString(ViewState["pin8"]) + "'", ref dbCommand);
                                obj.funDeleteRecord((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".verify_mut_deal", "mut_no=" + lblFerfar.Text + " and ccode = '" + (string)Session["ccode"] + "'and pin='" + Convert.ToString(ViewState["pin"]) + "' and pin1='" + Convert.ToString(ViewState["pin1"]) + "' and pin2='" + Convert.ToString(ViewState["pin2"]) + "' and pin3='" + Convert.ToString(ViewState["pin3"]) + "' and pin4='" + Convert.ToString(ViewState["pin4"]) + "' and pin5='" + Convert.ToString(ViewState["pin5"]) + "' and pin6='" + Convert.ToString(ViewState["pin6"]) + "'  and pin7='" + Convert.ToString(ViewState["pin7"]) + "' and pin8 ='" + Convert.ToString(ViewState["pin8"]) + "'", ref dbCommand);


                                for (int i = 0; i < names.Rows.Count; i++)
                                {
                                    obj.funInserSingleValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".verify_mut_kharedi_buyer", "ccode, mut_no, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 ,fname,mname, lname, topan_name, khata_no,buyer_doc_type1", "'" + (string)Session["ccode"] + "'," + lblFerfar.Text + ",'" + Convert.ToString(ViewState["pin"]) + "', '" + Convert.ToString(ViewState["pin1"]) + "','" + Convert.ToString(ViewState["pin2"]) + "' ,'" + Convert.ToString(ViewState["pin3"]) + "' ,'" + Convert.ToString(ViewState["pin4"]) + "' ,'" + Convert.ToString(ViewState["pin5"]) + "' ,'" + Convert.ToString(ViewState["pin6"]) + "' ,'" + Convert.ToString(ViewState["pin7"]) + "','" + Convert.ToString(ViewState["pin8"]) + "','" + names.Rows[i]["fname"].ToString() + "','" + names.Rows[i]["mname"].ToString() + "','" + names.Rows[i]["lname"].ToString() + "','" + names.Rows[i]["topan_name"].ToString() + "','" + names.Rows[i]["khata_no"].ToString() + "',75", ref dbCommand);
                                }
                                int tempcount = obj.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".verify_mutregister", "count(*)", "mut_no=" + lblFerfar.Text + " and ccode = '" + (string)Session["ccode"] + "'", "");
                                if (tempcount != 0)
                                {
                                    obj.funUpdate((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".verify_mutregister", "mut_date='" + mutdate + "', mut_name='" + Session["MutationDetail"].ToString().Split('#')[2] + "',mut_type='" + Session["mutype"].ToString() + "',mut_status_code='1',talathi_id='" + (string)ViewState["UserName"] + "',sdo_remark='" + Convert.ToString(Session["fullname"]).Trim() + "# '", "mut_no=" + lblFerfar.Text + " and ccode = '" + (string)Session["ccode"] + "'");
                                }
                                else
                                {
                                   // obj.funInserSingleValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".verify_mutregister", "ccode,mut_no,mut_date,mut_name,mut_type,mut_status_code,talathi_id,sdo_remark", "'" + (string)Session["ccode"] + "'," + lblFerfar.Text + ", '" + date + "' ,'" + Session["MutationDetail"].ToString().Split('#')[2] + "','" + Session["mutype"].ToString() + "','1','" + (string)ViewState["UserName"] + "','" + Convert.ToString(Session["fullname"]).Trim() + "# '", ref dbCommand);
                                    obj.funInserSingleValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".verify_mutregister", "ccode,mut_no,mut_date,mut_name,mut_type,mut_status_code,talathi_id,sdo_remark", "'" + (string)Session["ccode"] + "'," + lblFerfar.Text + ", '" + mutdate + "' ,'" + Session["MutationDetail"].ToString().Split('#')[2] + "','" + Session["mutype"].ToString() + "','1','" + (string)ViewState["UserName"] + "','" + Convert.ToString(Session["fullname"]).Trim() + "# '", ref dbCommand);
                                    
                                }
                                obj.funInserSingleValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".verify_mut_kharedi", "ccode,mut_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,or_code3,or_code4", "'" + Session["ccode"] + "'," + lblFerfar.Text + ",'" + Convert.ToString(ViewState["pin"]) + "', '" + Convert.ToString(ViewState["pin1"]) + "','" + Convert.ToString(ViewState["pin2"]) + "' ,'" + Convert.ToString(ViewState["pin3"]) + "' ,'" + Convert.ToString(ViewState["pin4"]) + "' ,'" + Convert.ToString(ViewState["pin5"]) + "' ,'" + Convert.ToString(ViewState["pin6"]) + "' ,'" + Convert.ToString(ViewState["pin7"]) + "','" + Convert.ToString(ViewState["pin8"]) + "',75,0", ref dbCommand);
                                obj.funInserSingleValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".verify_mut_deal", "ccode,mut_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,deal_text", "'" + Session["ccode"] + "'," + lblFerfar.Text + ",'" + Convert.ToString(ViewState["pin"]) + "', '" + Convert.ToString(ViewState["pin1"]) + "','" + Convert.ToString(ViewState["pin2"]) + "' ,'" + Convert.ToString(ViewState["pin3"]) + "' ,'" + Convert.ToString(ViewState["pin4"]) + "' ,'" + Convert.ToString(ViewState["pin5"]) + "' ,'" + Convert.ToString(ViewState["pin6"]) + "' ,'" + Convert.ToString(ViewState["pin7"]) + "','" + Convert.ToString(ViewState["pin8"]) + "','" + Session["deal"].ToString() + "'", ref dbCommand);
                                dbTransaction.Commit();
                                Session["vname"] = Convert.ToString(Session["villagename"]);
                                ClientScript.RegisterStartupScript(this.GetType(), "newWindow", String.Format("<script>window.open('utility_talathi_preview.aspx');</script>"));
                             
                            }
                            else
                            {
                                string popupScript = "<script language='javascript'>alert('कंस काढण्यासाठी एक हि नाव निवडलेले नाही.');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            }
                           

                        }
                        catch (Exception ex)
                        {
                            ExceptionHandling excpt = new ExceptionHandling();  string error="";
                            if (Session["UserName"] != null)
                                 error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                            else
                                  error = excpt.Setex(ex, Page.Request.FilePath, "Unknown",  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        }
                    }
                }
                connection.Close();
            }
           
        }
        else
        {
            string popupScript = "<script language='javascript'>alert('कृपया आदेश देणाऱ्यांचे नाव / आदेश क्रमांक / आदेश दिनांक भरा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }
    }
    protected void btnBack_Click(object sender, EventArgs e)
    {
        Response.Redirect("utility_pgselectMutation.aspx", false);
    }
    protected void btn712_Click(object sender, EventArgs e)
    {
        try
        {

            Session["ccode"]  = Session["ccode"];
            Session["ccode"]  = Session["ccode"];
            Session["vname"] = Convert.ToString(Session["villagename"]);
            Session["DataBaseName"] = (string)Session["DatabaseName"];
            Session["SchemaName"] = (string)Session["SchemaName"];
            if (txtsurvey.Text != "")
            {
                Session["reportType"] = "HTML";
                ClientScript.RegisterStartupScript(this.GetType(), "७/१२ पाहणे", String.Format("<script>window.open('{0}');</script>", "repo_pg712_view.aspx"));
            }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();  string error="";
            if (Session["UserName"] != null)
                 error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                  error = excpt.Setex(ex, Page.Request.FilePath, "Unknown",  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";


            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
}