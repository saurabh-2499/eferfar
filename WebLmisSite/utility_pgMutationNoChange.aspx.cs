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

public partial class pgMutationNoChange : System.Web.UI.Page
{
  
    clscommonfun con ;
    clsCommonFunc conc ;
    clsCommonFunction cls ;

    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

         con = new clscommonfun((clsUser)Session["User"]);
         conc = new clsCommonFunc((clsUser)Session["User"]);
         cls = new clsCommonFunction((clsUser)Session["User"]);
    }
    
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            try
            {
                lblTahsil.Text = Session["TalukaName"].ToString().Trim();
                DataSet ds = cls.funReturnDataSet("rcis_uni.tbl_otp", "*", "ccode = '" + Convert.ToString(Session["ccode"]) + "' and notice_genflag=TRUE", "");
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    Session["old_mut_no"] = ds.Tables[0].Rows[0]["old_mut_no"].ToString();
                    Session["new_last_mut_no"] = ds.Tables[0].Rows[0]["mut_no"].ToString()+1;
                    DataSet ds_mutno = new DataSet();
                    Session["ccode"] = ds.Tables[0].Rows[0]["ccode"].ToString();
                    Session["district_code"] = ds.Tables[0].Rows[0]["district_code"].ToString();
                    Session["taluka_code"] = ds.Tables[0].Rows[0]["taluka_code"].ToString();
                    Session["village_name"] = ds.Tables[0].Rows[0]["village_name"].ToString();
                    Session["talathi_sevarth_id"] = ds.Tables[0].Rows[0]["talathi_sevarth_id"].ToString();
                    lblVillage.Text = ds.Tables[0].Rows[0]["village_name"].ToString();
                    int current_mutno = Convert.ToInt32(ds.Tables[0].Rows[0]["mut_no"] ) + 2 ;
                    Label lblheading_pg = (Label)Master.FindControl("lblheading_pg");
                    lblheading_pg.Visible = true;
                    lblheading_pg.Text = "ई-फेरफार आज्ञावली मध्ये नमुद चुकिचे संगणकीकृत फेरफार क्रमांक बदलणे";
                    int mutMappCnt = con.funReturnSingleValueInt("rcis_uni.tbl_mutmapping", "Count(*)", "ccode = '" + Session["ccode"] + "' and district_code ='" + Session["district_code"].ToString() + "' and taluka_code= '" + Session["taluka_code"].ToString() + "'", "");
                    if (mutMappCnt == 0)
                       {
                          // ds_mutno = cls.funReturnDataSet(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mutregister m ," + Session["SchemaName"].ToString() + ".mutregister_audit  a ", " distinct m.mut_no,'' as new_mut_no,'' as sr_no  ", "m.ccode='" + ds.Tables[0].Rows[0]["ccode"].ToString() + "'  and m.mut_no >= " + ds.Tables[0].Rows[0]["old_mut_no"] + " and m.ccode=a.ccode  and a.mut_no=m.mut_no  and a.app_name='eMutation' and  a.operation='I' ", "m.mut_no");
                           ds_mutno = cls.funReturnDataSet(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mutregister m ," + Session["SchemaName"].ToString() + ".mutregister_audit  a ", " distinct m.mut_no,'' as new_mut_no,'' as sr_no  ", "m.ccode='" + ds.Tables[0].Rows[0]["ccode"].ToString() + "'  and m.mut_no >= " + ds.Tables[0].Rows[0]["old_mut_no"] + " and m.ccode=a.ccode  and a.mut_no=m.mut_no  and a.app_name in ('eMutation','edit','reEdit') and  a.operation in ('I','OLD') ", "m.mut_no");
                           if (ds_mutno != null && ds_mutno.Tables.Count > 0 && ds_mutno.Tables[0].Rows.Count > 0)
                           {
                               for (int i = 0; i < ds_mutno.Tables[0].Rows.Count; i++)
                               {
                                   ds_mutno.Tables[0].Rows[i]["sr_no"] = i + 1;
                                   ds_mutno.Tables[0].Rows[i]["new_mut_no"] = current_mutno;
                                   current_mutno++;
                               }
                           }
                       }
                       else
                       {
                           ds_mutno = con.funReturnds("rcis_uni.tbl_mutmapping", "distinct old_mut_no as mut_no, new_mut_no,'' as sr_no ", "ccode = '" + Session["ccode"] + "' and district_code ='" + Session["district_code"].ToString() + "' and taluka_code= '" + Session["taluka_code"].ToString() + "'", "old_mut_no,new_mut_no");
                           for (int i = 0; i < ds_mutno.Tables[0].Rows.Count; i++)
                           {
                               ds_mutno.Tables[0].Rows[i]["sr_no"] = i + 1;
                           }
                       }
                        gdvMutNo.DataSource = ds_mutno.Tables[0].DefaultView;
                        gdvMutNo.DataBind();
                        Session["ds_mutno"] = ds_mutno;
                        lblMutNo.Text = con.funReturnSingleValue(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".m_village_census", "mut_no + 1 ", "ccode='" + Session["ccode"] + "'", "mut_no");
                        string popupScript = "<script language='javascript'>alert('डी.डी.ई. यांनी सदर गाव, ई-फेरफार आज्ञावली मध्ये नमुद चुकिचे संगणकीकृत फेरफार क्रमांक बदलणे हा फेरफार प्रकार तहसिलदार यांच्या आदेशाने घेण्यासाठी निवडले आहे याची नोंद घ्यावी. या करिता फेरफार क्रमांक दुरुस्तीचा आदेशचा हा फेरफार प्रकार उपलब्ध करुन देण्यात आला आहे. हे काम पुर्ण होई पर्यंत इतर फेरफार साठवता अथवा प्रमाणित करता येणार नाहीत याची नोंद घ्यावी. ');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                }
            }
            catch (Exception ex)
            {
                ExceptionHandling excpt = new ExceptionHandling();  string error="";
                if (Session["UserName"] != null)
                     error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), ((String.IsNullOrEmpty(Convert.ToString(Session["DataBaseName"]))) ? "" : Convert.ToString(Session["DataBaseName"]).Substring(5, Convert.ToString(Session["DataBaseName"]).IndexOf(';')-5)), Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                else
                      error = excpt.Setex(ex, Page.Request.FilePath, "Unknown",  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), ((String.IsNullOrEmpty(Convert.ToString(Session["DataBaseName"]))) ? "" : Convert.ToString(Session["DataBaseName"]).Substring(5, Convert.ToString(Session["DataBaseName"]).IndexOf(';')-5)), Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                string popupScript = "<script language='javascript'>alert('" + error + "');</script>";

                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            }
        }
    }

    protected void btnMutNoCorrect_Click(object sender, EventArgs e)
    {
        if (txtAdeshNo.Text.Trim() != null && txtAdeshNo.Text.Trim() != "" && txtDate.Text.Trim() != null && txtDate.Text != "" && txtTahsildar.Text != null && txtTahsildar.Text != "")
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
                            Session["deal"] = "फेरफार  प्रकार : फेरफार क्रमांक दुरुस्तीचा आदेश " + "\n" +  "तहसिलदार " + txtTahsildar.Text.Trim() + " यांचे कडील म. ज. म. १९६६ चे कलम १९९५ खालील आदेश क्रमांक " + txtAdeshNo.Text.Trim() + "  व दिनांक " + txtDate.Text.Trim() + " प्रमाणे मौजे " + lblVillage.Text + "  तालुका  " + lblTahsil.Text + " या गावातील ई-फेरफार आज्ञावली सुरु करताना शेवटचा फेरफार क्रमांक चुकीचा नमुद केलेले आहेत . त्याच  क्रमांकाचे जुने फेरफार हस्त्लिखित गा. नं. नं. ६ मध्ये यापूर्वी नोंदविलेले असलेने या फेरफारां चे  क्रमांक  दुरुस्त करण्यात येत आहेत.";
                            int mutMappCnt = con.funReturnSingleValueInt("rcis_uni.tbl_mutmapping", "Count(*)", "ccode = '" + Session["ccode"] + "' and district_code ='" + Session["district_code"].ToString() + "' and taluka_code= '" + Session["taluka_code"].ToString() + "'", "");
                                if ((DataSet)Session["ds_mutno"] != null && ((DataSet)Session["ds_mutno"]).Tables.Count > 0 && ((DataSet)Session["ds_mutno"]).Tables[0].Rows.Count > 0)
                                {
                                    DataSet ds_mutnoupdate = (DataSet)Session["ds_mutno"];
                                    if (ds_mutnoupdate.Tables[0].Rows[0]["mut_no"].ToString() != ds_mutnoupdate.Tables[0].Rows[0]["new_mut_no"].ToString())
                                    {
                                        if (mutMappCnt == 0)
                                        {
                                            if (Session["ds_mutno"].ToString() != null)
                                            {
                                                DataSet ds_noticeGen = (DataSet)Session["ds_mutno"];
                                                if (ds_noticeGen != null && ds_noticeGen.Tables.Count > 0 && ds_noticeGen.Tables[0].Rows.Count > 0)
                                                {
                                                    for (int i = 0; i < ds_noticeGen.Tables[0].Rows.Count; i++)
                                                    {
                                                        con.funInserSingleRecord("rcis_uni.tbl_mutmapping", "district_code, taluka_code, ccode, village_name,talathi_sevarth_id,old_mut_no,new_mut_no,order_no,order_date", "'" + Session["district_code"].ToString() + "','" + Session["taluka_code"].ToString() + "','" + Session["ccode"].ToString() + "' ,'" + Session["village_name"].ToString() + "' ,'" + Session["talathi_sevarth_id"].ToString() + "','" + ds_noticeGen.Tables[0].Rows[i]["mut_no"].ToString() + "', '" + ds_noticeGen.Tables[0].Rows[i]["new_mut_no"].ToString() + "','" + txtAdeshNo.Text.Trim() + "', '" + date + "'");
                                                    }
                                                }
                                            }
                                        }
                                        else
                                        {
                                            for (int i = 0; i < gdvMutNo.Rows.Count; i++)
                                            {
                                                Button btn = (Button)gdvMutNo.Rows[i].FindControl("btnVI");
                                                btn.Enabled = true;
                                            }
                                            btnMutNoCorrect.Enabled = false;
                                        }

                                        for (int i = 0; i < ds_mutnoupdate.Tables[0].Rows.Count; i++)
                                        {
                                            #region[--Inserts in history--]
                                            
                                            con.funInserSingleValue(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + "_his.mutregister", "", "Select * from " + Session["SchemaName"].ToString() + ".mutregister where ccode = '" + Session["ccode"] + "' and mut_no= " + ds_mutnoupdate.Tables[0].Rows[i]["mut_no"] + "", ref dbCommand);
                                            con.funInserSingleValue(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + "_his.mut_kharedi", "", "Select * from " + Session["SchemaName"].ToString() + ".mut_kharedi where ccode = '" + Session["ccode"] + "' and mut_no= " + ds_mutnoupdate.Tables[0].Rows[i]["mut_no"] + "", ref dbCommand);
                                            con.funInserSingleValue(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + "_his.mut_kharedi_seller", "", "Select * from " + Session["SchemaName"].ToString() + ".mut_kharedi_seller where ccode = '" + Session["ccode"] + "' and mut_no= " + ds_mutnoupdate.Tables[0].Rows[i]["mut_no"] + "", ref dbCommand);
                                            con.funInserSingleValue(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + "_his.mut_kharedi_seller_khata", "", "Select * from " + Session["SchemaName"].ToString() + ".mut_kharedi_seller_khata where ccode = '" + Session["ccode"] + "' and mut_no= " + ds_mutnoupdate.Tables[0].Rows[i]["mut_no"] + "", ref dbCommand);
                                            con.funInserSingleValue(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + "_his.mut_kharedi_buyer", "", "Select * from " + Session["SchemaName"].ToString() + ".mut_kharedi_buyer where ccode = '" + Session["ccode"] + "' and mut_no= " + ds_mutnoupdate.Tables[0].Rows[i]["mut_no"] + "", ref dbCommand);
                                            con.funInserSingleValue(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + "_his.mut_kharedi_buyer_khata", "", "Select * from " + Session["SchemaName"].ToString() + ".mut_kharedi_buyer_khata where ccode = '" + Session["ccode"] + "' and mut_no= " + ds_mutnoupdate.Tables[0].Rows[i]["mut_no"] + "", ref dbCommand);
                                            con.funInserSingleValue(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + "_his.mut_deal", "", "Select * from " + Session["SchemaName"].ToString() + ".mut_deal where ccode = '" + Session["ccode"] + "' and mut_no= " + ds_mutnoupdate.Tables[0].Rows[i]["mut_no"] + "", ref dbCommand);
                                            #endregion[--Inserts in history--]


                                            int mkCnt = con.funReturnSingleValueInt(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mut_kharedi", "Count(*)", "ccode = '" + Session["ccode"] + "' and mut_no =" + lblMutNo.Text + "", "");
                                            if (mkCnt == 0)
                                            {

                                                con.funInserSingleValue(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mut_kharedi", "", "Select ccode," + lblMutNo.Text + ", ref_no1, ref_date1, ref_no2, ref_date2, amount,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, table_name,or_code1, or_code2, or_code3, or_code4,remark,other_rights from " + Session["SchemaName"].ToString() + ".mut_kharedi where ccode = '" + Session["ccode"] + "' and mut_no= " + ds_mutnoupdate.Tables[0].Rows[i]["mut_no"] + "", ref dbCommand);
                                                con.funInserSingleValue(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mut_deal", "", "Select  ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8," + lblMutNo.Text + ", deal_text, deal_text_old, deal_text_new, deal_text_original, deal_text_original_old,deal_text_original_new from " + Session["SchemaName"].ToString() + ".mut_deal where ccode = '" + Session["ccode"] + "' and mut_no= " + ds_mutnoupdate.Tables[0].Rows[i]["mut_no"] + "", ref dbCommand);

                                                #region[--Update Mutation number--]

                                                cls.funUpdateMutTables(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mutregister", "mut_no=" + ds_mutnoupdate.Tables[0].Rows[i]["new_mut_no"] + "", " ccode = '" + Session["ccode"] + "' and mut_no= " + ds_mutnoupdate.Tables[0].Rows[i]["mut_no"] + "", ref dbCommand, Convert.ToString(Session["UserName"]));
                                                cls.funUpdateMutTables(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mut_kharedi", "mut_no=" + ds_mutnoupdate.Tables[0].Rows[i]["new_mut_no"] + "", " ccode = '" + Session["ccode"] + "' and mut_no= " + ds_mutnoupdate.Tables[0].Rows[i]["mut_no"] + "", ref dbCommand, Convert.ToString(Session["UserName"]));
                                                cls.funUpdateMutTables(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mut_kharedi_seller", "mut_no=" + ds_mutnoupdate.Tables[0].Rows[i]["new_mut_no"] + "", " ccode = '" + Session["ccode"] + "' and mut_no= " + ds_mutnoupdate.Tables[0].Rows[i]["mut_no"] + "", ref dbCommand, Convert.ToString(Session["UserName"]));
                                                cls.funUpdateMutTables(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mut_kharedi_seller_khata", "mut_no=" + ds_mutnoupdate.Tables[0].Rows[i]["new_mut_no"] + "", " ccode = '" + Session["ccode"] + "' and mut_no= " + ds_mutnoupdate.Tables[0].Rows[i]["mut_no"] + "", ref dbCommand, Convert.ToString(Session["UserName"]));
                                                cls.funUpdateMutTables(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mut_kharedi_buyer", "mut_no=" + ds_mutnoupdate.Tables[0].Rows[i]["new_mut_no"] + "", " ccode = '" + Session["ccode"] + "' and mut_no= " + ds_mutnoupdate.Tables[0].Rows[i]["mut_no"] + "", ref dbCommand, Convert.ToString(Session["UserName"]));
                                                cls.funUpdateMutTables(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mut_kharedi_buyer_khata", "mut_no=" + ds_mutnoupdate.Tables[0].Rows[i]["new_mut_no"] + "", " ccode = '" + Session["ccode"] + "' and mut_no= " + ds_mutnoupdate.Tables[0].Rows[i]["mut_no"] + "", ref dbCommand, Convert.ToString(Session["UserName"]));
                                                cls.funUpdateMutTables(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mut_deal", "mut_no=" + ds_mutnoupdate.Tables[0].Rows[i]["new_mut_no"] + ",deal_text= deal_text || '\n मुळ फेरफार हा,  फेरफार क्रमांक ' || " + ds_mutnoupdate.Tables[0].Rows[i]["mut_no"] + " ||' चा आहे . तथापी , फेरफार क्रमांक  बदलून  तहसिलदार '|| '" + txtTahsildar.Text.Trim() + "'  || ' यांचे कडील म. ज. म. १९६६ चे कलम १९९५ खालील आदेश क्रमांक ' || '" + txtAdeshNo.Text.Trim() + " ' || ' व दिनांक ' || '" + txtDate.Text.Trim() + "' || ' नुसार बदलून ' || '" + ds_mutnoupdate.Tables[0].Rows[i]["new_mut_no"] + "' || ' हा फेरफार क्रमांक करण्यात आला आहे.' ", " ccode = '" + Session["ccode"] + "' and mut_no= " + ds_mutnoupdate.Tables[0].Rows[i]["mut_no"] + "", ref dbCommand, Convert.ToString(Session["UserName"]));

                                                cls.funUpdateValue(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mutregister_audit", "mut_no=" + ds_mutnoupdate.Tables[0].Rows[i]["new_mut_no"] + "", " ccode = '" + Session["ccode"] + "' and mut_no= " + ds_mutnoupdate.Tables[0].Rows[i]["mut_no"] + "", ref dbCommand);
                                                cls.funUpdateValue(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mut_kharedi_audit", "mut_no=" + ds_mutnoupdate.Tables[0].Rows[i]["new_mut_no"] + "", " ccode = '" + Session["ccode"] + "' and mut_no= " + ds_mutnoupdate.Tables[0].Rows[i]["mut_no"] + "", ref dbCommand);
                                                cls.funUpdateValue(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mut_kharedi_seller_audit", "mut_no=" + ds_mutnoupdate.Tables[0].Rows[i]["new_mut_no"] + "", " ccode = '" + Session["ccode"] + "' and mut_no= " + ds_mutnoupdate.Tables[0].Rows[i]["mut_no"] + "", ref dbCommand);
                                                cls.funUpdateValue(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mut_kharedi_seller_khata_audit", "mut_no=" + ds_mutnoupdate.Tables[0].Rows[i]["new_mut_no"] + "", " ccode = '" + Session["ccode"] + "' and mut_no= " + ds_mutnoupdate.Tables[0].Rows[i]["mut_no"] + "", ref dbCommand);
                                                cls.funUpdateValue(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mut_kharedi_buyer_audit", "mut_no=" + ds_mutnoupdate.Tables[0].Rows[i]["new_mut_no"] + "", " ccode = '" + Session["ccode"] + "' and mut_no= " + ds_mutnoupdate.Tables[0].Rows[i]["mut_no"] + "", ref dbCommand);
                                                cls.funUpdateValue(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mut_kharedi_buyer_khata_audit", "mut_no=" + ds_mutnoupdate.Tables[0].Rows[i]["new_mut_no"] + "", " ccode = '" + Session["ccode"] + "' and mut_no= " + ds_mutnoupdate.Tables[0].Rows[i]["mut_no"] + "", ref dbCommand);
                                                cls.funUpdateValue(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mut_deal_audit", "mut_no=" + ds_mutnoupdate.Tables[0].Rows[i]["new_mut_no"] + ",deal_text= deal_text || '\n मुळ फेरफार हा,  फेरफार क्रमांक ' || " + ds_mutnoupdate.Tables[0].Rows[i]["mut_no"] + " ||' चा आहे . तथापी , फेरफार क्रमांक  बदलून  तहसिलदार '|| '" + txtTahsildar.Text.Trim() + "'  || ' यांचे कडील म. ज. म. १९६६ चे कलम १९९५ खालील आदेश क्रमांक ' || '" + txtAdeshNo.Text.Trim() + " ' || ' व दिनांक ' || '" + txtDate.Text.Trim() + "' || ' नुसार बदलून ' || '" + ds_mutnoupdate.Tables[0].Rows[i]["new_mut_no"] + "' || ' हा फेरफार क्रमांक करण्यात आला आहे.' ", " ccode = '" + Session["ccode"] + "' and mut_no= " + ds_mutnoupdate.Tables[0].Rows[i]["mut_no"] + "", ref dbCommand);

                                                cls.funUpdateMutTables(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".new_notice_names", "mut_no=" + ds_mutnoupdate.Tables[0].Rows[i]["new_mut_no"] + " ", " ccode = '" + Session["ccode"] + "' and mut_no= " + ds_mutnoupdate.Tables[0].Rows[i]["mut_no"] + "", ref dbCommand, Convert.ToString(Session["UserName"]));
                                                cls.funUpdateMutTables(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".notice_names", "mut_no=" + ds_mutnoupdate.Tables[0].Rows[i]["new_mut_no"] + " ", " ccode = '" + Session["ccode"] + "' and mut_no= " + ds_mutnoupdate.Tables[0].Rows[i]["mut_no"] + "", ref dbCommand, Convert.ToString(Session["UserName"]));
                                                #endregion[--Update Mutation number--]
                                                Session["deal"] = Session["deal"] + "\n" + "फेरफार क्रमांक " + ds_mutnoupdate.Tables[0].Rows[i]["mut_no"] + " बदलून " + ds_mutnoupdate.Tables[0].Rows[i]["new_mut_no"] + " हा फेरफार क्रमांक करण्यात आला आहे.  ";
                                            }
                                        }
                                    }
                                    else
                                    {
                                        DataSet dsMutMapp = con.funReturnds("rcis_uni.tbl_mutmapping", "distinct old_mut_no, new_mut_no", "ccode = '" + Session["ccode"] + "' and district_code ='" + Session["district_code"].ToString() + "' and taluka_code= '" + Session["taluka_code"].ToString() + "'", "old_mut_no,new_mut_no");
                                        for (int i = 0; i < dsMutMapp.Tables[0].Rows.Count; i++)
                                        {
                                            Session["deal"] = Session["deal"] + "\n" + "फेरफार क्रमांक " + dsMutMapp.Tables[0].Rows[i]["old_mut_no"] + " बदलून " + dsMutMapp.Tables[0].Rows[i]["new_mut_no"] + " हा फेरफार क्रमांक करण्यात आला आहे.  ";
                                        }
                                    }
                                    Session["first"] = false;
                                    btnMutNoCorrect.Enabled = false;
                                    dbTransaction.Commit();
                                }
                                string popupScript = "<script language='javascript'>alert('कृपया सर्व फेरफार रजिस्टर उतारांवर डिजिटल स्वाक्षरी करा');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                for (int i = 0; i < gdvMutNo.Rows.Count; i++)
                                {
                                    Button btn = (Button)gdvMutNo.Rows[i].FindControl("btnVI");
                                    btn.Enabled = true;
                                }
                                btnMutNoCorrect.Enabled = false;
                                return;
                           // }
                            //else
                            //{
                            //    DataSet dsMutMapp = con.funReturnds("rcis_uni.tbl_mutmapping", "distinct old_mut_no, new_mut_no", "ccode = '" + Session["ccode"] + "' and district_code ='" + Session["district_code"].ToString() + "' and taluka_code= '" + Session["taluka_code"].ToString() + "'", "old_mut_no,new_mut_no");
                            //    for (int i = 0; i < dsMutMapp.Tables[0].Rows.Count; i++)
                            //    {
                            //        Session["deal"] = Session["deal"] + "\n" + "फेरफार क्रमांक " + dsMutMapp.Tables[0].Rows[i]["old_mut_no"] + " बदलून " + dsMutMapp.Tables[0].Rows[i]["new_mut_no"] + " हा फेरफार क्रमांक करण्यात आला आहे.  ";
                            //    }
                            //    for (int i = 0; i < gdvMutNo.Rows.Count; i++)
                            //    {
                            //        Button btn = (Button)gdvMutNo.Rows[i].FindControl("btnVI");
                            //        btn.Enabled = true;
                            //    }
                            //    btnMutNoCorrect.Enabled = false;
                            //}
                        }
                        catch (Exception ex)
                        {
                            dbTransaction.Rollback();
                            ExceptionHandling excpt = new ExceptionHandling();  string error="";
                            if (Session["UserName"] != null)
                                 error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), ((String.IsNullOrEmpty(Convert.ToString(Session["DataBaseName"]))) ? "" : Convert.ToString(Session["DataBaseName"]).Substring(5, Convert.ToString(Session["DataBaseName"]).IndexOf(';')-5)), Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                            else
                                  error = excpt.Setex(ex, Page.Request.FilePath, "Unknown",  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), ((String.IsNullOrEmpty(Convert.ToString(Session["DataBaseName"]))) ? "" : Convert.ToString(Session["DataBaseName"]).Substring(5, Convert.ToString(Session["DataBaseName"]).IndexOf(';')-5)), Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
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
            string popupScript = "<script language='javascript'>alert('कृपया तहसिलदार नाव / आदेश क्रमांक / आदेश दिनांक भरा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }
    }
   
    protected void btnVI_Click(object sender, EventArgs e)
    {
        btnSave.Enabled = true;
        Button btnVI = (Button)sender;
        GridViewRow obj = (GridViewRow)btnVI.NamingContainer;
        Label l1 = (Label)obj.FindControl("lblColumn2");

        int cnt = cls.funReturnSingleValueInt(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mut_deal", "count(*)", " ccode='" + (string)Session["ccode"] + "' and mut_no='" + l1.Text + "'", "");
        if (cnt ==0)
        {
            string popupScript = "<script language='javascript'>alert('फेरफार क्रमांकाची माहिती उपलब्ध नाही . या पुढील फेरफार रजिस्टर उतारा पहा व डिजिटल स्वाक्षरी करा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }
         cnt = cls.funReturnSingleValueInt(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mut_kharedi", "count(*)", " ccode='" + (string)Session["ccode"] + "' and mut_no='" + l1.Text + "'", "");
         if (cnt==0)
         {
             string popupScript = "<script language='javascript'>alert('फेरफार क्रमांकाची माहिती उपलब्ध नाही . या पुढील फेरफार रजिस्टर उतारा पहा व डिजिटल स्वाक्षरी करा. ');</script>";
             ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
             return;
         }

        ClientScript.RegisterStartupScript(this.GetType(), "फेरफार व्यवहाराचा माहिती उतारा", String.Format("<script>window.open('{0}');</script>", "repo_Report_6D.aspx"));
        Session["MutationDetail"] = l1.Text;
        //Session["VillageDetail"] = Session["ccode"].ToString() + "#" + Session["village_name"].ToString();
    }
    
    protected void btnSave_Click(object sender, EventArgs e)
    {

        // DataSet ds_signmut = cls.funReturnDataSet(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mutregister m ," + Session["SchemaName"].ToString() + ".new_notice_names n", "distinct m.mut_no", "m.ccode='" + Session["ccode"].ToString() + "' and m.ccode=n.ccode and m.mut_no <> n.mut_no and m.mut_no >  " + Session["old_mut_no"] + " and trim(m.mut_name)<>'आदेश व दस्तावेज'  and m.mut_no not in ( select mut_no from " + Session["SchemaName"].ToString() + ".mr_sign_data where ccode='" + Session["ccode"].ToString() + "' )  ", "m.mut_no");
        //select  distinct m.mut_no from mhrorsol_kar.mutregister m ,mhrorsol_kar.new_notice_names n ,mhrorsol_kar.mut_deal d ,mhrorsol_kar.mut_kharedi k WHERE m.ccode='273000010366180000' and m.ccode=n.ccode and m.ccode=d.ccode and   m.ccode=k.ccode and m.mut_no <> n.mut_no and d.mut_no <>n.mut_no  and k.mut_no <>n.mut_no and  m.mut_no=d.mut_no  and  m.mut_no=k.mut_no and  d.mut_no=k.mut_no and m.mut_no >  460 and trim(m.mut_name)<>'आदेश व दस्तावेज'  and m.mut_no not in ( select mut_no from mhrorsol_kar.mr_sign_data where ccode='273000010366180000' )   Order by m.mut_no
        DataSet ds_signmut = cls.funReturnDataSet(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mutregister m ," + Session["SchemaName"].ToString() + ".new_notice_names n," + Session["SchemaName"].ToString() + ".mut_deal d," + Session["SchemaName"].ToString() + ".mut_kharedi k", "distinct m.mut_no", "m.ccode='" + Session["ccode"].ToString() + "' and m.ccode=n.ccode and m.ccode=d.ccode and   m.ccode=k.ccode and m.mut_no <> n.mut_no and d.mut_no <>n.mut_no  and k.mut_no <>n.mut_no and  m.mut_no=d.mut_no  and  m.mut_no=k.mut_no and  d.mut_no=k.mut_no and m.mut_no >  " + Session["new_last_mut_no"] + " and (trim(m.mut_name)<>'आदेश व दस्तावेज' or trim(m.mut_name)<>('दुरुस्ती चा आदेश' ))  and m.mut_no not in ( select mut_no from " + Session["SchemaName"].ToString() + ".mr_sign_data where ccode='" + Session["ccode"].ToString() + "' )  ", "m.mut_no");
        if (ds_signmut != null && ds_signmut.Tables.Count > 0 && ds_signmut.Tables[0].Rows.Count > 0)
        {
            btnSave.Enabled = true;
            string popupScript = "<script language='javascript'>alert('कृपया सर्व फेरफार रजिस्टर उतारांवर डिजिटल स्वाक्षरी करा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }
        else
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
                            con.funUpdateValue("rcis_uni.tbl_otp", "notice_genflag=false", "  ccode = '" + Session["ccode"] + "' and district_code ='" + Session["district_code"].ToString() + "' and taluka_code= '" + Session["taluka_code"].ToString() + "'");
                            cls.funInserSingleValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mutregister", "ccode,mut_no,mut_date,mut_name,mut_type,mut_status_code,talathi_id,sdo_remark", "'" + (string)Session["ccode"] + "'," + lblMutNo.Text + ",now(),'फेरफार क्रमांक दुरुस्तीचा आदेश','50','0','" + (string)Session["talathi_sevarth_id"] + "','हरकत प्राप्त झाली नाही.'", Convert.ToString(Session["UserName"]), ref dbCommand);
                            cls.funUpdateMutTables(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mut_kharedi", "or_code4=2 ", " ccode='" + (string)Session["ccode"] + "' and mut_no='" + lblMutNo.Text + "'", ref dbCommand, Convert.ToString(Session["UserName"]));
                            int maxNewMutNo = con.funReturnSingleValueInt("rcis_uni.tbl_mutmapping", " max(new_mut_no)", "ccode = '" + Session["ccode"] + "' and district_code ='" + Session["district_code"].ToString() + "' and taluka_code= '" + Session["taluka_code"].ToString() + "'", "");
                            cls.funUpdateMutTables(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".m_village_census", "mut_no =" + maxNewMutNo + " ", " ccode='" + (string)Session["ccode"] + "'", ref dbCommand, Convert.ToString(Session["UserName"]));
                            int cntMutDeal = cls.funReturnSingleValueInt(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mut_deal", "count(*)", " ccode='" + (string)Session["ccode"] + "' and mut_no='" + lblMutNo.Text + "'", "");
                            if (cntMutDeal > 0)
                            {
                                cls.funUpdateMutTables(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mut_deal", "deal_text ='" + Session["deal"].ToString().Trim() + "' ", " ccode='" + (string)Session["ccode"] + "' and mut_no='" + lblMutNo.Text + "'", ref dbCommand, Convert.ToString(Session["UserName"]));
                            }
                            else
                            {
                                cls.funInserSingleValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mut_deal", "ccode,mut_no,deal_text", "'" + (string)Session["ccode"] + "','" + lblMutNo.Text + "','" + Session["deal"].ToString().Trim() + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                            }
                            Session["first"] = "";
                            btnSave.Enabled = false;
                            dbTransaction.Commit();
                            string popupScript = "<script language='javascript'>alert('फेरफार क्रमांकाची दुरुस्ती आदेशाने केली.');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            return;
                        }
                        catch (Exception ex)
                        {
                            dbTransaction.Rollback();
                            ExceptionHandling excpt = new ExceptionHandling();  string error="";
                            if (Session["UserName"] != null)
                                 error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), ((String.IsNullOrEmpty(Convert.ToString(Session["DataBaseName"]))) ? "" : Convert.ToString(Session["DataBaseName"]).Substring(5, Convert.ToString(Session["DataBaseName"]).IndexOf(';')-5)), Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                            else
                                  error = excpt.Setex(ex, Page.Request.FilePath, "Unknown",  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), ((String.IsNullOrEmpty(Convert.ToString(Session["DataBaseName"]))) ? "" : Convert.ToString(Session["DataBaseName"]).Substring(5, Convert.ToString(Session["DataBaseName"]).IndexOf(';')-5)), Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        }
                    }
                }
                connection.Close();
            }

        }
    }
}
