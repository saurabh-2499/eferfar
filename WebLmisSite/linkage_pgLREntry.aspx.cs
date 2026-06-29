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
using Npgsql;
using System.IO;
using System.Net;
using System.Data.Common;

/*Check regarding missmatch data
 1.Pins column contain '-' character
 2.Names from iSarita are different,not match with 712 names
   Above both checks code implement in funReturnAllChecks function.
 3.If current dcoument is in define share case then it is also goes to delete option implemented in grvPropertyDetails_SelectedIndexChanging
 4.Two village One document Check implemented in gvTransaction_SelectedIndexChanging event*/

public partial class pgLREntry : System.Web.UI.Page
{
    #region "[    Local Variable    ]"

    DataTable NewRORParty = new DataTable("tblRORParty");
    DataTable NewpropertyTable = new DataTable("tblPropery");

    clsLREntry objclsLREntry;
    clsInputEntry objclsInputEntry;

    clsCommonFunction obj;
    clscommonfunedit objclsedit;
    clscommonfun objclscf;
    DataRow Drow;
    string cross, usertype, login_id;
    static string checksinglemultipleflag;
    DataSet dssroName = null;
    DataSet dssrocode = null;
    DataTable dtNameDetail = new DataTable();


    #endregion
    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        objclsLREntry = new clsLREntry((clsUser)Session["User"]);
        objclsInputEntry = new clsInputEntry((clsUser)Session["User"]);

        obj = new clsCommonFunction((clsUser)Session["User"]);
        objclsedit = new clscommonfunedit((clsUser)Session["User"]);
        objclscf = new clscommonfun((clsUser)Session["User"]);
    }

    #region "[    Page Load Event   ]"
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            lblMessage.Text = "";
            if (!Page.IsPostBack)
            {
                //if (Convert.ToString(Session["IsSigned"]) == "")
                //{
                //    pnl1.Visible = true;
                //}

                if (Convert.ToString(Session["user_type"]) == "MCI")
                {
                    string popupScript = "<script language='javascript'>alert('१) डीजीटल स्वाक्षरी ड्राईवर (SC-SCD) कार्यान्वित करणे.\\n २) ActiveX Component install करणे.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                }

                usertype = Session["user_type"].ToString();
                login_id = Session["UserName"].ToString();
                hfDistrictCode.Value = Convert.ToString(Session["DistCode"]);
                hfDatabaseName.Value = Convert.ToString(Session["DataBaseName"]);
                hfTalukaCode.Value = Convert.ToString(Session["TalukaCode"]).Trim();
                hfschemaname.Value = Convert.ToString(Session["SchemaName"]);
                Cache[Page.Request.FilePath + "page_heading"] = "फेरफार संबंधी माहिती";

                pnlPindown.Visible = true;

                if (hfschemaname.Value != "") // For SRO as LR Entry Allowed
                    this.funSetTransactionGrid();
            }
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

    #endregion

    #region "[ gvTransaction Event  ]"
    protected void gvTransaction_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
    {
        try
        {
            int cnt = 0;
            hfvillageccode.Value = ((Label)gvTransaction.Rows[e.NewSelectedIndex].FindControl("lblvillagecode")).Text;
            cnt = obj.funReturnSingleValueInteger("rcis_uni.tbl_otp", "count(*)", "district_code='" + Session["DistCode"].ToString() + "' and taluka_code ='" + Session["TalukaCode"].ToString() + "' and    ccode  ='" + hfvillageccode.Value + "' and notice_genflag=true", "");
            if (cnt > 0)
            {
                string popupScript = "<script language='javascript'>alert('डी.डी.ई. यांनी सदर गाव, ई-फेरफार आज्ञावली मध्ये नमुद चुकिचे संगणकीकृत फेरफार क्रमांक बदलणे हा फेरफार प्रकार तहसिलदार यांच्या आदेशाने घेण्यासाठी निवडले आहे याची नोंद घ्यावी. या करिता फेरफार क्रमांक दुरुस्तीचा आदेशचा हा फेरफार प्रकार उपलब्ध करुन देण्यात आला आहे. तथापि ग्राम महसूल अधिकारी स्तरावर हे काम पुर्ण होई पर्यंत इतर फेरफार साठवता अथवा प्रमाणित करता येणार नाहीत याची नोंद घ्यावी. ');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }
            else
            {
                clscommonfun objCommon = new clscommonfun((clsUser)Session["User"]);

                string pending_mut_flag = objCommon.funReturnSingleValue(hfDatabaseName.Value, hfschemaname.Value + ".m_village_census", "last_mut_no_flag", "ccode='" + hfvillageccode.Value + "'", "");
                if (pending_mut_flag == "True")
                {

                    //=================3rd May 2013======================
                    pnlSelectRegDoc.Visible = false;
                    pnlShowSelectedDoc.Visible = true;
                    btnBack.Visible = true;
                    //===================================================
                    checksinglemultipleflag = "";
                    gvPartyDetails.DataSource = null;
                    string strDocYear = ((Label)gvTransaction.Rows[e.NewSelectedIndex].FindControl("lbldocnoyear")).Text;
                    txtdocnumber.Text = strDocYear.Split('-')[0];
                    txtdocyear.Text = strDocYear.Split('-')[1];
                    lblVillage.Text = ((Label)gvTransaction.Rows[e.NewSelectedIndex].FindControl("lblvillagename")).Text;
                    txtSurveyNoSRO.Text = ((Label)gvTransaction.Rows[e.NewSelectedIndex].FindControl("lblsurveyno")).Text;
                    txtSurveyNoROR.Text = ((Label)gvTransaction.Rows[e.NewSelectedIndex].FindControl("lblsurveynoror")).Text;
                    txtArea.Text = ((Label)gvTransaction.Rows[e.NewSelectedIndex].FindControl("lblarea")).Text;
                    hfUniqueDocNumber.Value = ((Label)gvTransaction.Rows[e.NewSelectedIndex].FindControl("lblUniqueDocNumber")).Text;


                    Session["vcode"] = hfvillageccode.Value;
                    Session["vname"] = lblVillage.Text;

                    lblpin1_10.Text = ((Label)gvTransaction.Rows[e.NewSelectedIndex].FindControl("lblsurveypin")).Text;

                    hfPropertytype.Value = ((Label)gvTransaction.Rows[e.NewSelectedIndex].FindControl("lblProperttype")).Text;
                    int articlecode = Convert.ToInt16(((Label)gvTransaction.Rows[e.NewSelectedIndex].FindControl("lblarticlecode")).Text);
                    DataSet ds_party_details = objclsLREntry.FillPartyDetailsOnRISS(Convert.ToString(hfDatabaseName.Value), Convert.ToString(hfschemaname.Value), Convert.ToInt32(txtdocnumber.Text), Convert.ToInt32(txtdocyear.Text), GridView1, hfUniqueDocNumber.Value, hfvillageccode.Value);
                    ViewState["ds_party_details"] = ds_party_details.Tables[0];

                    int muttypeforarticle = objclsedit.funReturnSingleValueInt(hfDatabaseName.Value, "rcis_uni.tblarticlemaster", "mut_type", "article_code=" + articlecode + "", "mut_type");
                    Session["muttypeforarticle"] = muttypeforarticle;

                    int cnt1 = obj.funReturnSingleValueInt(hfDatabaseName.Value, hfschemaname.Value + ".tblpartydetails", "count(*)", "uniquedocnumber='" + hfUniqueDocNumber.Value + "' and censuscode='" + hfvillageccode.Value + "'", "");

                    if (cnt1 == 0)
                    {
                        objclsedit.funUpdateValueSevarthID(hfDatabaseName.Value, hfschemaname.Value + ".tblinputentry", "village_code='R'", "uniquedocnumber='" + hfUniqueDocNumber.Value + "'  and censuscode='" + hfvillageccode.Value + "'", Convert.ToString(Session["UserName"]));
                        string popupScript = "<script language='javascript'>alert('माहिती उपलब्ध नाही.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        return;
                    }
                    else
                    {
                        cnt1 = obj.funReturnSingleValueInt(hfDatabaseName.Value, hfschemaname.Value + ".tblpropertydetails", "count(*)", "uniquedocnumber='" + hfUniqueDocNumber.Value + "'  and censuscode='" + hfvillageccode.Value + "'", "");

                        if (cnt1 == 0)
                        {
                            objclsedit.funUpdateValueSevarthID(hfDatabaseName.Value, hfschemaname.Value + ".tblinputentry", "village_code='R'", "uniquedocnumber='" + hfUniqueDocNumber.Value + "'  and censuscode='" + hfvillageccode.Value + "'", Convert.ToString(Session["UserName"]));
                            string popupScript = "<script language='javascript'>alert('माहिती उपलब्ध नाही.');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            return;
                        }
                    }


                    #region[--Two village One document Check--]
                    //DataSet dsrejccode = objCommon.funReturnDataSet(hfDatabaseName.Value, hfschemaname.Value + ".tblinputentry", "distinct censuscode", "documentnumber=" + Convert.ToInt32(txtdocnumber.Text) + " and docyear=" + Convert.ToInt32(txtdocyear.Text) + " and uniquedocnumber='" + hfUniqueDocNumber.Value + "'", "censuscode");
                    //if (dsrejccode.Tables[0].Rows.Count > 1)
                    //{
                    //    string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val);;
                    //    using (DbConnection connection = new NpgsqlConnection(_connectionString))
                    //    {
                    //        connection.Open();
                    //        DbTransaction dbTransaction;
                    //        using (dbTransaction = connection.BeginTransaction())
                    //        {
                    //            DbCommand dbCommand;
                    //            using (dbCommand = connection.CreateCommand())
                    //            {
                    //                dbCommand.Transaction = dbTransaction;
                    //                dbCommand.CommandType = CommandType.Text;
                    //                try
                    //                {
                    //                    objclsedit.funUpdateValueSevarthID(hfDatabaseName.Value, hfschemaname.Value + ".tblinputentry", "village_code='R'", "censuscode='" + hfvillageccode.Value + "' and documentnumber=" + Convert.ToInt32(txtdocnumber.Text.Trim()) + " and docyear=" + Convert.ToInt32(txtdocyear.Text) + " and uniquedocnumber='" + hfUniqueDocNumber.Value + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                    //                    //New Code  For  Delete Incomplete SRO Documents
                    //                    objclsedit.funDeleteRecord(hfDatabaseName.Value, hfschemaname.Value + ".tbldeletesrodoc_summary", "ccode='" + hfvillageccode.Value + "' and documentnumber=" + Convert.ToInt32(txtdocnumber.Text.Trim()) + " and docyear=" + Convert.ToInt32(txtdocyear.Text), ref dbCommand);
                    //                    objclscf.funDeleteRecord("rcis_uni.tbldeletesrodoc_summary", "ccode='" + hfvillageccode.Value + "' and documentnumber=" + Convert.ToInt32(txtdocnumber.Text.Trim()) + " and docyear=" + Convert.ToInt32(txtdocyear.Text));

                    //                    objclsedit.funInserSingleValue(hfDatabaseName.Value, hfschemaname.Value + ".tbldeletesrodoc_summary", "documentnumber, docyear, mut_type, ccode, case_id, mci", "" + Convert.ToInt32(txtdocnumber.Text.Trim()) + ", " + Convert.ToInt32(txtdocyear.Text) + "," + Convert.ToString(muttypeforarticle) + ",'" + hfvillageccode.Value.ToString() + "',6,'" + Convert.ToString(Session["UserName"]) + "'", ref  dbCommand);
                    //                    objclsedit.funInserSingleRecord("rcis_uni.tbldeletesrodoc_summary", "district_code, taluka_code,documentnumber, docyear, mut_type, ccode, case_id, mci", "'" + Session["DistCode"].ToString() + "','" + Session["TalukaCode"].ToString() + "'," + Convert.ToInt32(txtdocnumber.Text.Trim()) + ", " + Convert.ToInt32(txtdocyear.Text) + "," + Convert.ToString(muttypeforarticle) + ",'" + hfvillageccode.Value.ToString() + "',6,'" + Convert.ToString(Session["UserName"]) + "'");
                    //                    //End New Code  For  Delete Incomplete SRO Documents
                    //                    dbTransaction.Commit();
                    //                    connection.Close();
                    //                    string popupScript = "<script language='javascript'>alert('सदर दस्त हा दोन गावांमधील असल्यामुळे या दस्ताची माहिती पुढे ग्राम महसूल अधिकारी /मंडळ अधिकारी स्तरावर  प्रमाणित होणार नाही तथापि हा दस्त रद्द करणे उपयुक्त ठरेल. टीप :-हा दस्त सहदुय्यम निबंधकाकडून चुकीची माहिती आलेले दस्त नष्ट करणे पर्याय मधून नष्ट करता येईल.');</script>";
                    //                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    //                    return;
                    //                }
                    //                catch (Exception ex)
                    //                {
                    //                    dbTransaction.Rollback();
                    //                    connection.Close();
                    //                    ExceptionHandling excpt = new ExceptionHandling(); string error = "";
                    //                    if (Session["UserName"] != null)
                    //                        error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                    //                    else
                    //                        error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                    //                    string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
                    //                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    //                }
                    //            }
                    //        }
                    //        connection.Close();
                    //    }
                    //}
                    #endregion

                    DataSet dsart;
                    dsart = objclsInputEntry.funReturnDataSet(hfDatabaseName.Value, "select m_article_name,mut_type,mut_name from  rcis_uni.tblarticlemaster where article_code=" + articlecode + "");
                    //lblarticlename.Text = dsart.Tables[0].Rows[0]["m_article_name"].ToString();
                    //DataSet dsart;
                    //dsart =  objclsLREntry.funshowarticlename("rcis_uni", articlecode);
                    //lblarticlename.Text = dsart.Tables[0].Rows[0]["m_article_name"].ToString();

                    if (dsart != null && dsart.Tables[0].Rows.Count > 0)
                    {
                        lblarticlename.Text = dsart.Tables[0].Rows[0]["m_article_name"].ToString();
                        lblMutType.Text = dsart.Tables[0].Rows[0]["mut_name"].ToString();
                        ViewState["lblMutTypevalue"] = dsart.Tables[0].Rows[0]["mut_type"].ToString();
                    }
                    else
                    {
                        try
                        {
                            objclsedit.funUpdateValueSevarthID(hfDatabaseName.Value, hfschemaname.Value + ".tblinputentry", "village_code='R'", "censuscode='" + hfvillageccode.Value + "' and documentnumber=" + Convert.ToInt32(txtdocnumber.Text.Trim()) + " and docyear=" + Convert.ToInt32(txtdocyear.Text) + " and uniquedocnumber='" + hfUniqueDocNumber.Value + "'", Convert.ToString(Session["UserName"]));
                            string popupScript = "<script language='javascript'>alert('या दस्तावर दस्त प्रकारासंबंधी माहिती उपलब्ध नसल्यामुळे  हा दस्त नष्ट करून अनोंदणीकृत फेफाराद्वारे या दस्ताची नोंद घेणे उचित ठरेल.टीप :-हा दस्त सहदुय्यम निबंधकाकडून चुकीची माहिती आलेले दस्त नष्ट करणे पर्याय मधून नष्ट करता येईल.');</script>";

                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);

                            btnSave.Enabled = false;
                            return;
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
                    //lblarticlename.Text = objclsLREntry.funshowarticlename("rcis_uni", articlecode);

                    this.funClearGridView();

                    DataSet dstemp = new DataSet();
                    if (hfPropertytype.Value == "S")
                        dstemp = objclsLREntry.FillPartyDetailsOnROR(Convert.ToString(hfDatabaseName.Value), Convert.ToString(hfschemaname.Value), Convert.ToInt32(txtdocnumber.Text), Convert.ToInt32(txtdocyear.Text), gvPartyDetails, hfUniqueDocNumber.Value, Convert.ToString(Session["ccode"]));
                    else if (hfPropertytype.Value == "M")
                        dstemp = objclsLREntry.FillPartyDetailsOnRORWithPin(Convert.ToString(hfDatabaseName.Value), Convert.ToString(hfschemaname.Value), Convert.ToInt32(txtdocnumber.Text), Convert.ToInt32(txtdocyear.Text), gvPartyDetails, hfUniqueDocNumber.Value, Convert.ToString(Session["ccode"]));

                    #region [---Sub divisions of pin logic---]
                    //Commented by Rutika 27-03-2014
                    //if (hfPropertytype.Value == "S" && lblpin1_10.Text != "")
                    //{
                    //    objclsLREntry.FillSurveyNoByCensesCode(Convert.ToString(hfDatabaseName.Value), Convert.ToString(hfschemaname.Value), hfvillageccode.Value, lblpin1_10.Text, gvAllPin);
                    //    ViewState["lblMutTypevalue"] = ((Label)gvTransaction.Rows[e.NewSelectedIndex].FindControl("lblmutype")).Text;
                    //    txtOtherInfo.Text = ((Label)gvTransaction.Rows[e.NewSelectedIndex].FindControl("lblotherinfo")).Text;
                    //    btnUpload.Enabled = true;
                    //    txtSurveyNoSRO.Enabled = true;
                    //    txtSurveyNoROR.Enabled = true;
                    //    imgPins.Enabled = true;
                    //}
                    //else if (hfPropertytype.Value == "S" && txtSurveyNoROR.Text != "")
                    //{
                    //    objclsLREntry.FillSurveyNoByCensesCode(Convert.ToString(hfDatabaseName.Value), Convert.ToString(hfschemaname.Value), hfvillageccode.Value, txtSurveyNoROR.Text, gvAllPin);
                    //    txtSurveyNoSRO.Enabled = true;
                    //    txtSurveyNoROR.Enabled = true;
                    //    imgPins.Enabled = true;
                    //    btnUpload.Enabled = false;
                    //}
                    #endregion

                    if (hfPropertytype.Value == "M" && lblpin1_10.Text != "")
                    {
                        ViewState["grdCount"] = objclsLREntry.FillPropertyDocumentInfo(Convert.ToString(hfDatabaseName.Value), Convert.ToString(hfschemaname.Value), Convert.ToInt32(txtdocyear.Text), Convert.ToInt32(txtdocnumber.Text.Trim()), grvPropertyDetails, hfUniqueDocNumber.Value, Convert.ToString(Session["ccode"]));

                        //**** new method added here 6/8
                        //03-04-2014 start
                        //////DataSet dspin = new DataSet();
                        //////dspin = objclsLREntry.FillPropertyDocumentInfonew(Convert.ToString(hfDatabaseName.Value), Convert.ToString(hfschemaname.Value), Convert.ToInt32(txtdocyear.Text), Convert.ToInt32(txtdocnumber.Text.Trim()));
                        //////// Session["tblPropery"] = (DataTable)dspin.Tables[0];
                        //////ViewState["tblPropery"] = (DataTable)dspin.Tables[0];
                        //03-04-2014 end
                        //**********

                        ViewState["lblMutTypevalue"] = ((Label)gvTransaction.Rows[e.NewSelectedIndex].FindControl("lblmutype")).Text;
                        txtOtherInfo.Text = ((Label)gvTransaction.Rows[e.NewSelectedIndex].FindControl("lblotherinfo")).Text;
                        //btnUpload.Enabled = true;
                        txtSurveyNoROR.Enabled = false;
                        txtSurveyNoSRO.Enabled = false;
                        imgPins.Enabled = false;
                    }
                    else if (hfPropertytype.Value == "M")
                    {
                        txtSurveyNoSRO.Enabled = false;
                        txtSurveyNoROR.Enabled = false;
                        imgPins.Enabled = false;
                        ViewState["grdCount"] = objclsLREntry.FillPropertyDocumentInfo(Convert.ToString(hfDatabaseName.Value), Convert.ToString(hfschemaname.Value), Convert.ToInt32(txtdocyear.Text), Convert.ToInt32(txtdocnumber.Text.Trim()), grvPropertyDetails, hfUniqueDocNumber.Value, Convert.ToString(Session["ccode"]));

                        //**** new method added here 6/8
                        //03-04-2014 start
                        //////DataSet dspin = new DataSet();
                        //////dspin = objclsLREntry.FillPropertyDocumentInfonew(Convert.ToString(hfDatabaseName.Value), Convert.ToString(hfschemaname.Value), Convert.ToInt32(txtdocyear.Text), Convert.ToInt32(txtdocnumber.Text.Trim()));
                        ////////Session["tblPropery"] = (DataTable)dspin.Tables[0];
                        //////ViewState["tblPropery"] = (DataTable)dspin.Tables[0];
                        //03-04-2014 end
                        //**********
                    }
                    if (gvPartyDetails.Rows.Count == 0)
                    {
                        if (hfPropertytype.Value == "M")
                        {
                            this.CreateTable();
                            this.FilPartyDetails();
                        }
                        else
                        {
                            this.CreateSingleTable();
                            this.FilPartyDetails();
                        }
                    }
                    else
                    {
                        NewRORParty.Merge(dstemp.Tables[0]);
                        //  Session["tblRORParty"] = NewRORParty;
                        ViewState["tblRORParty"] = NewRORParty;

                    }
                    pnlPindown.Visible = true;
                    btnSave.Enabled = true;
                    ////To show preview
                    checksinglemultipleflag = objclsInputEntry.GettypeSingleormultiple(hfDatabaseName.Value, hfschemaname.Value, Convert.ToInt32(txtdocyear.Text), Convert.ToInt32(txtdocnumber.Text.Trim()), hfUniqueDocNumber.Value, Convert.ToString(Session["ccode"]));

                    DataSet dsPartiespurchaser;
                    dsPartiespurchaser = objclsInputEntry.FillPartiesDocumentInfo(hfDatabaseName.Value, hfschemaname.Value, Convert.ToString(Session["UserName"]), Convert.ToInt32(txtdocyear.Text), Convert.ToInt32(txtdocnumber.Text.Trim()), 'P', hfUniqueDocNumber.Value, Convert.ToString(Session["ccode"]));

                    DataSet dspartiesSeller;
                    dspartiesSeller = objclsInputEntry.FillPartiesDocumentInfo(hfDatabaseName.Value, hfschemaname.Value, Convert.ToString(Session["UserName"]), Convert.ToInt32(txtdocyear.Text), Convert.ToInt32(txtdocnumber.Text.Trim()), 'S', hfUniqueDocNumber.Value, Convert.ToString(Session["ccode"]));

                    DataSet dspartiesEter;
                    dspartiesEter = objclsInputEntry.FillPartiesDocumentInfo(hfDatabaseName.Value, hfschemaname.Value, Convert.ToString(Session["UserName"]), Convert.ToInt32(txtdocyear.Text), Convert.ToInt32(txtdocnumber.Text.Trim()), 'E', hfUniqueDocNumber.Value, Convert.ToString(Session["ccode"]));


                    //Session["tblPurchaser"] = (DataTable)dsPartiespurchaser.Tables [0];
                    //Session["tblSeller"] = (DataTable)dspartiesSeller.Tables [0];
                    //Session["tblOther"] = (DataTable)dspartiesEter.Tables [0];
                    ViewState["tblPurchaser"] = (DataTable)dsPartiespurchaser.Tables[0];
                    ViewState["tblSeller"] = (DataTable)dspartiesSeller.Tables[0];
                    ViewState["tblOther"] = (DataTable)dspartiesEter.Tables[0];

                    if (lblpin1_10.Text != "")
                    {
                        btn712.Visible = false;
                        lblpin1_9.Visible = true;
                        lblpin1_8.Visible = false;
                    }
                    else
                    {
                        btn712.Visible = false;
                        lblpin1_9.Visible = false;
                        lblpin1_8.Visible = true;
                    }
                }
                else
                {
                    string popupScript = "<script language='javascript'>alert('कृपया सदर गावातील ग्राम महसूल अधिकारी यांनी सदर गावाचा चालू फेरफार क्रमांक भरावा व त्यानंतर फेरफार कक्षाचे काम करावे.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                }
            }
        }
        catch (FormatException ex)
        {
            lblMessage.Text = "सर्व्हे क्र उपलब्ध नाही" + ex.Message;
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


    protected void grvPropertyDetails_RowEditing(object sender, GridViewEditEventArgs e)
    {

        // DataTable dt = (DataTable)Session["Property_details"];//Copy the Session data of new buyers into a tamp datatable
        grvPropertyDetails.EditIndex = e.NewEditIndex;//Set the edit index of the gridview
        ViewState["grdCount"] = objclsLREntry.FillPropertyDocumentInfo(Convert.ToString(hfDatabaseName.Value), Convert.ToString(hfschemaname.Value), Convert.ToInt32(txtdocyear.Text), Convert.ToInt32(txtdocnumber.Text.Trim()), grvPropertyDetails, hfUniqueDocNumber.Value, Convert.ToString(Session["ccode"]));//Bind data to the gridview

    }

    protected void grvPropertyDetails_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        //Here we get the access of all the textboxes present in the gridview so that their values can be accessed further
        string survey = ((Label)grvPropertyDetails.Rows[e.RowIndex].FindControl("lblSROAttributeValue1")).Text;
        string txtOther = ((TextBox)grvPropertyDetails.Rows[e.RowIndex].FindControl("txtOther")).Text;

        obj.funUpdateValueSevarthID(Convert.ToString(hfDatabaseName.Value), hfschemaname.Value + ".tblpropertydetails", "other_rights='" + txtOther + "'", "censuscode='" + Convert.ToString(Session["ccode"]) + "' and uniquedocnumber='" + hfUniqueDocNumber.Value + "' and sro_attributevalue1='" + survey + "'", Convert.ToString(Session["UserName"]));
        grvPropertyDetails.EditIndex = -1;
        ViewState["grdCount"] = objclsLREntry.FillPropertyDocumentInfo(Convert.ToString(hfDatabaseName.Value), Convert.ToString(hfschemaname.Value), Convert.ToInt32(txtdocyear.Text), Convert.ToInt32(txtdocnumber.Text.Trim()), grvPropertyDetails, hfUniqueDocNumber.Value, Convert.ToString(Session["ccode"]));//Bind data to the gridview
        //Bind data to the gridview

    }
    private void FilBuyerDetails(GridView grd, DataTable dt)
    {
        if (dt != null && dt.Rows.Count > 0)
        {
            grd.Visible = true;
            grd.DataSource = dt;
            grd.DataBind();
        }
        else
        {
            grd.Visible = false;
            dt.Rows.Add(dt.NewRow());
            grd.DataSource = dt;
            grd.DataBind();

            if (dt.Rows.Count == 1) dt.Rows.RemoveAt(0);
            //string popupScript = "alert('माहिती सापडली नाही')"; //Response.Redirect("Logout.aspx", false);
            // ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);

        }
    }
    protected void gvTransaction_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            this.setSROName();
            gvTransaction.PageIndex = e.NewPageIndex;
            objclsLREntry.FillMutationGridByTahsilCode(hfDatabaseName.Value, hfschemaname.Value, Convert.ToString(Session["ccode"]), gvTransaction, dtNameDetail);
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

    #endregion

    #region "[ gvMultiproperty Event]"
    protected void grvPropertyDetails_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
    {
        try
        {
            btnSave.Enabled = true;
            txtSurveyNoROR.Enabled = true;
            grvPropertyDetails.Rows[e.NewSelectedIndex].BackColor = Color.LightPink;
            lblpin1_10.Text = ((Label)grvPropertyDetails.Rows[e.NewSelectedIndex].FindControl("lblLRAttributeValue1")).Text;
            txtSurveyNoSRO.Text = ((Label)grvPropertyDetails.Rows[e.NewSelectedIndex].FindControl("lblSROAttributeValue1")).Text;
            Label lblHector = ((Label)grvPropertyDetails.Rows[e.NewSelectedIndex].FindControl("lblHector"));
            //Label lblArc = ((Label)grvPropertyDetails.Rows[e.NewSelectedIndex].FindControl("lblArc"));
            //Label lblSqMe = ((Label)grvPropertyDetails.Rows[e.NewSelectedIndex].FindControl("lblSqMe"));
            txtSurveyNoROR.Text = lblpin1_10.Text;


            string pinConcat = obj.funReturnSingleValue(hfDatabaseName.Value, hfschemaname.Value + ".form7", "pin||'#'||pin1||'#'||pin2||'#'||pin3||'#'||pin4||'#'||pin5||'#'||pin6||'#'||pin7||'#'||pin8", "ccode='" + hfvillageccode.Value + "' and rtrim(pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6||'/'||pin7||'/'||pin8,'/')='" + txtSurveyNoSRO.Text + "'", "");

            if (pinConcat == "")
            {
                objclsedit.funUpdateValueSevarthID(hfDatabaseName.Value, hfschemaname.Value + ".tblinputentry", "village_code='R'", "censuscode='" + hfvillageccode.Value + "' and documentnumber=" + Convert.ToInt32(txtdocnumber.Text.Trim()) + " and docyear=" + Convert.ToInt32(txtdocyear.Text) + " and uniquedocnumber='" + hfUniqueDocNumber.Value + "'", Convert.ToString(Session["UserName"]));
                string popupScript = "<script language='javascript'>alert('माहिती उपलब्ध नाही.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }
            string[] arr = pinConcat.Split('#');
            for (int i = 0; i < 8; i++)
            {
                if (i > 0)
                {
                    Session["pin" + i] = arr[i];
                }
                else
                {
                    Session["pin"] = arr[0];
                }
            }

            //for (int i = arr.Length; i < 9; i++)
            //{
            //    if (i > 0)
            //    {
            //        Session["pin" + i] = "";
            //    }

            //}

            Session["gaon"] = hfvillageccode.Value;
            Session["vcode"] = hfvillageccode.Value;
            Session["strSurvey"] = lblpin1_10.Text;
            Session["reportType"] = "HTML";

            string[] allpins = pinConcat.Split('#');

            DataTable dtpins = new DataTable();

            dtpins.Columns.Add("pin", typeof(string));
            dtpins.Columns.Add("pin1", typeof(string));
            dtpins.Columns.Add("pin2", typeof(string));
            dtpins.Columns.Add("pin3", typeof(string));
            dtpins.Columns.Add("pin4", typeof(string));
            dtpins.Columns.Add("pin5", typeof(string));
            dtpins.Columns.Add("pin6", typeof(string));
            dtpins.Columns.Add("pin7", typeof(string));
            dtpins.Columns.Add("pin8", typeof(string));

            DataRow dritem = dtpins.NewRow();

            for (int i = 0; i < allpins.Length; i++)
            {
                if (i == 0)
                {
                    dritem["pin"] = allpins[i];
                }
                else
                {
                    dritem["pin" + i] = allpins[i];
                }
            }

            dtpins.Rows.Add(dritem);
            dtpins.AcceptChanges();

            string AllCheck = objclsLREntry.funReturnAllChecks(hfDatabaseName.Value, hfschemaname.Value, dtpins, hfvillageccode.Value, Convert.ToInt32(txtdocnumber.Text.Trim()), Convert.ToInt32(txtdocyear.Text), Convert.ToString(Session["pin"]), Convert.ToString(Session["pin1"]), Convert.ToString(Session["pin2"]), Convert.ToString(Session["pin3"]), Convert.ToString(Session["pin4"]), Convert.ToString(Session["pin5"]), Convert.ToString(Session["pin6"]), Convert.ToString(Session["pin7"]), Convert.ToString(Session["pin8"]), hfUniqueDocNumber.Value);
            if (AllCheck != "0")
            {
                string _connectionString1 = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val); ;
                using (DbConnection connection = new NpgsqlConnection(_connectionString1))
                {
                    connection.Open();
                    DbTransaction dbTransaction;
                    using (dbTransaction = connection.BeginTransaction())
                    {
                        DbCommand dbCommand;
                        using (dbCommand = connection.CreateCommand())
                        {
                            try
                            {
                                objclsedit.funUpdateValueSevarthID(hfDatabaseName.Value, hfschemaname.Value + ".tblinputentry", "village_code='R'", "censuscode='" + hfvillageccode.Value + "' and documentnumber=" + Convert.ToInt32(txtdocnumber.Text.Trim()) + " and docyear=" + Convert.ToInt32(txtdocyear.Text) + " and uniquedocnumber='" + hfUniqueDocNumber.Value + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                string popupScript = "<script language='javascript'>alert('" + AllCheck + "');</script>";

                                objclsedit.funDeleteRecord(hfDatabaseName.Value, hfschemaname.Value + ".tbldeletesrodoc_summary", "ccode='" + hfvillageccode.Value + "' and documentnumber=" + Convert.ToInt32(txtdocnumber.Text.Trim()) + " and docyear=" + Convert.ToInt32(txtdocyear.Text) + " ", ref dbCommand);
                                objclscf.funDeleteRecord("rcis_uni.tbldeletesrodoc_summary", "ccode='" + hfvillageccode.Value + "' and documentnumber=" + Convert.ToInt32(txtdocnumber.Text.Trim()) + " and docyear=" + Convert.ToInt32(txtdocyear.Text) + " ");

                                if ((popupScript.EndsWith("या दस्तावर  सर्वे क्रं /गट क्रं  उपलब्ध नसल्यामुळे  हा दस्त योग्य नसल्यास नष्ट करून अनोंदणीकृत फेफाराद्वारे या दस्ताची नोंद घेणे उचित ठरेल.टीप :-हा दस्त सहदुय्यम निबंधकाकडून चुकीची माहिती आलेले दस्त नष्ट करणे पर्याय मधून नष्ट करता येईल.")))
                                {
                                    objclsedit.funInserSingleValue(hfDatabaseName.Value, hfschemaname.Value + ".tbldeletesrodoc_summary", "documentnumber, docyear, mut_type, ccode, case_id, mci", "" + Convert.ToInt32(txtdocnumber.Text.Trim()) + ", " + Convert.ToInt32(txtdocyear.Text) + "," + Convert.ToString(Session["muttypeforarticle"]) + ",'" + hfvillageccode.Value.ToString() + "',1,'" + Convert.ToString(Session["UserName"]) + "'", ref dbCommand);
                                    objclsedit.funInserSingleRecord("rcis_uni.tbldeletesrodoc_summary", "district_code, taluka_code,documentnumber, docyear, mut_type, ccode, case_id, mci", "'" + Session["DistCode"].ToString() + "','" + Session["TalukaCode"].ToString() + "'," + Convert.ToInt32(txtdocnumber.Text.Trim()) + ", " + Convert.ToInt32(txtdocyear.Text) + "," + Convert.ToString(Session["muttypeforarticle"]) + ",'" + hfvillageccode.Value.ToString() + "',1,'" + Convert.ToString(Session["UserName"]) + "'");


                                }
                                else
                                {
                                    objclsedit.funInserSingleValue(hfDatabaseName.Value, hfschemaname.Value + ".tbldeletesrodoc_summary", "documentnumber, docyear, mut_type, ccode, case_id, mci", "" + Convert.ToInt32(txtdocnumber.Text.Trim()) + ", " + Convert.ToInt32(txtdocyear.Text) + "," + Convert.ToString(Session["muttypeforarticle"]) + ",'" + hfvillageccode.Value.ToString() + "',4,'" + Convert.ToString(Session["UserName"]) + "'", ref dbCommand);
                                    objclsedit.funInserSingleRecord("rcis_uni.tbldeletesrodoc_summary", "district_code, taluka_code,documentnumber, docyear, mut_type, ccode, case_id, mci", "'" + Session["DistCode"].ToString() + "','" + Session["TalukaCode"].ToString() + "'," + Convert.ToInt32(txtdocnumber.Text.Trim()) + ", " + Convert.ToInt32(txtdocyear.Text) + "," + Convert.ToString(Session["muttypeforarticle"]) + ",'" + hfvillageccode.Value.ToString() + "',4,'" + Convert.ToString(Session["UserName"]) + "'");

                                }
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                dbTransaction.Commit();
                                connection.Close();
                                btnSave.Enabled = false;
                                return;
                            }
                            catch (Exception ex)
                            {
                                dbTransaction.Rollback();
                                connection.Close();
                                ExceptionHandling excpt = new ExceptionHandling(); string error = "";
                                if (Session["UserName"] != null)
                                    error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                                else
                                    error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                                string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            }
                        }
                    }
                }
            }
            //string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val);;
            //using (DbConnection connection = new NpgsqlConnection(_connectionString))
            //{
            //    connection.Open();
            //    DbTransaction dbTransaction;
            //    using (dbTransaction = connection.BeginTransaction())
            //    {
            //        DbCommand dbCommand;
            //        using (dbCommand = connection.CreateCommand())
            //        {
            //            dbCommand.Transaction = dbTransaction;
            //            dbCommand.CommandType = CommandType.StoredProcedure;

            //            #region[--Check Defined Share--]
            //            DataSet dssellerdetails = obj.funReturnDataSet(hfDatabaseName.Value, hfschemaname.Value + ".tblinputentry as t1 join  " + hfschemaname.Value + ".tblpartydetails as t2  on t1.documentnumber=t2.documentnumber and t1.docyear=t2.docyear", "distinct t2.firstname,t2.middlename,t2.surname,'' as topan_name,t2.khata_no", "t1.censuscode='" + hfvillageccode.Value + "'   and t2.pins='" + txtSurveyNoROR.Text + "' and t2.partytype='S' and t2.documentnumber=" + Convert.ToInt32(txtdocnumber.Text.Trim()) + " and t2.docyear=" + Convert.ToInt32(txtdocyear.Text) + " and t1.uniquedocnumber='" + hfUniqueDocNumber.Value + "'", "");
            //            foreach (DataRow drkh in dssellerdetails.Tables[0].Rows)
            //            {
            //                //Here we check the current document is in Define Share case
            //                string defsharecnt = objclsLREntry.funReturnDefShare(hfDatabaseName.Value, hfschemaname.Value, hfvillageccode.Value, Convert.ToString(drkh["khata_no"]), Convert.ToInt32(txtdocnumber.Text.Trim()), Convert.ToInt32(txtdocyear.Text), Convert.ToString(Session["pin"]), Convert.ToString(Session["pin1"]), Convert.ToString(Session["pin2"]), Convert.ToString(Session["pin3"]), Convert.ToString(Session["pin4"]), Convert.ToString(Session["pin5"]), Convert.ToString(Session["pin6"]), Convert.ToString(Session["pin7"]), Convert.ToString(Session["pin8"]), txtSurveyNoSRO.Text, hfUniqueDocNumber.Value);
            //                if (defsharecnt == "0")
            //                {
            //                    //Here we check this survey no and khata no is comes to secongd time and if any mutation is pending on this survey no and khata no then we are not allow to current document to procced.
            //                    string pendingMut = objclsLREntry.funReturnDefSharemutNo(hfDatabaseName.Value, hfschemaname.Value, hfvillageccode.Value, Convert.ToString(drkh["khata_no"]), Convert.ToString(Session["pin"]), Convert.ToString(Session["pin1"]), Convert.ToString(Session["pin2"]), Convert.ToString(Session["pin3"]), Convert.ToString(Session["pin4"]), Convert.ToString(Session["pin5"]), Convert.ToString(Session["pin6"]), Convert.ToString(Session["pin7"]), Convert.ToString(Session["pin8"]));
            //                    if (pendingMut != "0")
            //                    {
            //                        objclsedit.funUpdateValueSevarthID(hfDatabaseName.Value, hfschemaname.Value + ".tblinputentry", "village_code='R'", "censuscode='" + hfvillageccode.Value + "' and documentnumber=" + Convert.ToInt32(txtdocnumber.Text.Trim()) + " and docyear=" + Convert.ToInt32(txtdocyear.Text) + " and uniquedocnumber='" + hfUniqueDocNumber.Value + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
            //                        // objclsedit.funUpdateValueSevarthID(hfDatabaseName.Value, hfschemaname.Value + ".tblinputentry", "village_code='R'", "censuscode='" + hfvillageccode.Value + "' and documentnumber=" + Convert.ToInt32(txtdocnumber.Text.Trim()) + " and docyear=" + Convert.ToInt32(txtdocyear.Text), Convert.ToString(Session["UserName"]));

            //                        //New Code  For  Delete Incomplete SRO Documents
            //                        objclsedit.funDeleteRecord(hfDatabaseName.Value, hfschemaname.Value + ".tbldeletesrodoc_summary", "ccode='" + hfvillageccode.Value + "' and documentnumber=" + Convert.ToInt32(txtdocnumber.Text.Trim()) + " and docyear=" + Convert.ToInt32(txtdocyear.Text), ref dbCommand);
            //                        objclscf.funDeleteRecord("rcis_uni.tbldeletesrodoc_summary", "ccode='" + hfvillageccode.Value + "' and documentnumber=" + Convert.ToInt32(txtdocnumber.Text.Trim()) + " and docyear=" + Convert.ToInt32(txtdocyear.Text));

            //                        objclsedit.funInserSingleValue(hfDatabaseName.Value, hfschemaname.Value + ".tbldeletesrodoc_summary", "documentnumber, docyear, mut_type, ccode, case_id, mci", "" + Convert.ToInt32(txtdocnumber.Text.Trim()) + ", " + Convert.ToInt32(txtdocyear.Text) + "," + Convert.ToString(Session["muttypeforarticle"]) + ",'" + hfvillageccode.Value.ToString() + "',7,'" + Convert.ToString(Session["UserName"]) + "'", ref  dbCommand);
            //                        objclsedit.funInserSingleRecord("rcis_uni.tbldeletesrodoc_summary", "district_code, taluka_code,documentnumber, docyear, mut_type, ccode, case_id, mci", "'" + Session["DistCode"].ToString() + "','" + Session["TalukaCode"].ToString() + "'," + Convert.ToInt32(txtdocnumber.Text.Trim()) + ", " + Convert.ToInt32(txtdocyear.Text) + "," + Convert.ToString(Session["muttypeforarticle"]) + ",'" + hfvillageccode.Value.ToString() + "',7,'" + Convert.ToString(Session["UserName"]) + "'");
            //                        //End New Code  For  Delete Incomplete SRO Documents
            //                        dbTransaction.Commit();
            //                        string popupScript = "<script language='javascript'>alert('सदर खाते क्रमांक हा सामाईक खाते प्रकारात असून याची विक्री हिस्सा नमूद होत असल्यामुळे  व " + pendingMut + " प्रलंबित फेरफार असल्यामुळे नवीन नोंद घेता येणार नाही.टीप :-हा दस्त सहदुय्यम निबंधकाकडून चुकीची माहिती आलेले दस्त नष्ट करणे पर्याय मधून नष्ट करता येईल.');</script>";
            //                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            //                        btnSave.Enabled = false;

            //                        return;
            //                    }

            //                    ////Here We check if one kharedi mutation is certified on this survey no and khata no then the khata no of this transation not availble in form7_khata and then we provide the message to user Take this mutation by Non Register.
            //                    //DataSet dssellernames = obj.funReturnDataSet(hfDatabaseName.Value, hfschemaname.Value + ".tblinputentry as t1 join  " + hfschemaname.Value + ".tblpartydetails as t2  on t1.documentnumber=t2.documentnumber and t1.docyear=t2.docyear", "distinct t2.firstname,t2.middlename,t2.surname,'' as topan_name,t2.khata_no", "t1.censuscode='" + hfvillageccode.Value + "'   and t2.pins='" + txtSurveyNoROR.Text + "' and t2.partytype='S' and t2.documentnumber=" + Convert.ToInt32(txtdocnumber.Text.Trim()) + " and t2.docyear=" + Convert.ToInt32(txtdocyear.Text), "");
            //                    //foreach (DataRow drnames in dssellernames.Tables[0].Rows)
            //                    //{
            //                    //    string khNo = "";
            //                    //    khNo = obj.funReturnSingleValue(hfDatabaseName.Value, hfschemaname.Value + ".form7_khata", "distinct khata_no", "ccode='" + hfvillageccode.Value + "' and khata_no='" + Convert.ToString(drnames["khata_no"]) + "' and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "' and fname='" + Convert.ToString(drnames["firstname"]) + "' and mname='" + Convert.ToString(drnames["middlename"]) + "' and lname='" + Convert.ToString(drnames["surname"]) + "' and marked<>'Y' and mut_no<" + Convert.ToInt64(Session["imaginary_mutno"]) + "", "");
            //                    //    if (khNo == "")
            //                    //    {
            //                    //        string popupScript = "<script language='javascript'>alert('सदर खातेदाराचे खात्यावर या अगोदर फेरफार होऊन सदर खातेदाराचे या सामाईक खात्यामधून वेगळे नवीन खाते तयार झाले आहे किंवा सदर खातेदाराचे नाव या खात्या मध्ये उपलब्ध नाही  तथापि हा फेरफार घेण्यासाठी जुन्या खात्यानुसार फेरफार घेत येणार नाही. टीप : अनोंदणीकृत फेफाराद्वारे या दस्ताची नोंद घेणे उचित ठरेल.');</script>";
            //                    //        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            //                    //        btnSave.Enabled = false;
            //                    //        return;
            //                    //    }
            //                    //}
            //                }
            //            }
            //            // dbTransaction.Commit();
            //        }
            //    }
            //    connection.Close();
            //}
            //   #endregion

            #region[--check pralambit ferfar number--]
            /*Dhaval-28-04-2016 Here we check the pending mutation number*/
            string pending_mutations = obj.funCheckMutationOnSurveyReg(hfDatabaseName.Value, hfschemaname.Value, dtpins, hfvillageccode.Value, Convert.ToInt32(txtdocnumber.Text.Trim()), Convert.ToInt32(txtdocyear.Text), hfUniqueDocNumber.Value);
            /*Dhaval-28-04-2016 Here we check therestrict survey number as per requirement*/
            string restricted_types = obj.funCheckSurveyType(hfDatabaseName.Value, hfschemaname.Value, dtpins, hfvillageccode.Value);

            // if (restricted_types == "Bogvatdar2Land")
            // {
            //string popupScript = "alert('सदर सर्वे हा भोगवटदार वर्ग - २ असून सदर सर्वे वर फेरफार घेण्यासाठी जिल्हा अधिकारी किंवा त्यांचे प्रतिनिधी यांची पुर्व परवानगी  असणे आवश्यक आहे याची नोंद घ्यावी.');";
            //ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            // }
            // else if (restricted_types == "1cBlocked")
            // {
            //string popupScript = "alert('सदर सर्वे हा प्रतिबंधित सत्ताप्रकारामधील असून सदर सर्वे क्रमांक/ गट क्रमांक वर फेरफार घेण्यासाठी संबंधित सक्षम अधिकाऱ्यांचा आदेश असणे आवश्यक आहे याची नोंद घ्यावी.');";
            //ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            //}
            // else if (restricted_types == "GovernmentLand")
            if (restricted_types == "GovernmentLand")
            {
                string popupScript = "<script language='javascript'>alert('सदर सर्वे क्रमांक/ गट क्रमांक हा सरकारी असून सदर सर्वे क्रमांक/ गट क्रमांक वर फेरफार घेता येणार नाही.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                objclsedit.funUpdateValueSevarthID(hfDatabaseName.Value, hfschemaname.Value + ".tblinputentry", "village_code='R'", "censuscode='" + hfvillageccode.Value + "' and documentnumber=" + Convert.ToInt32(txtdocnumber.Text.Trim()) + " and docyear=" + Convert.ToInt32(txtdocyear.Text) + " and uniquedocnumber='" + hfUniqueDocNumber.Value + "'", Convert.ToString(Session["UserName"]));

                btnSave.Enabled = false;
                return;
            }
            if (pending_mutations.Contains("X"))
            {
                string mutation_list = "";
                string[] arr1;
                arr1 = new string[pending_mutations.Split('#').Length];
                arr1 = pending_mutations.Split('#');

                for (int i = 0; i < pending_mutations.Split('#').Length - 1; i++)
                {
                    mutation_list += arr1[i];
                }
                mutation_list.TrimEnd(' ');
                mutation_list.TrimEnd(',');

                string popupScript = "<script language='javascript'>alert('सदर सर्वे क्रमांकावर " + mutation_list + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                btnSave.Enabled = false;
                obj.funInsertValueSevarthID(hfDatabaseName.Value, hfschemaname.Value + ".tbl_pending_mut_no_on_document", "loginid, documentnumber, docyear, pending_mut_no, ccode, uniquedocnumber", "'" + hfSroId.Value + "','" + txtdocnumber.Text.Trim() + "','" + txtdocyear.Text + "','" + Regex.Replace(pending_mutations, "[^0-9]+", String.Empty) + "','" + hfvillageccode.Value.ToString() + "','" + hfUniqueDocNumber.Value + "'", Convert.ToString(Session["UserName"]));

                return;
            }

            else if (pending_mutations.Contains("W"))
            {
                string mutation_list = "";
                string[] arr1;
                arr1 = new string[pending_mutations.Split('#').Length];
                arr1 = pending_mutations.Split('#');

                for (int i = 0; i < pending_mutations.Split('#').Length - 1; i++)
                {
                    mutation_list += arr1[i];
                }
                mutation_list.TrimEnd(' ');
                mutation_list.TrimEnd(',');

                string popupScript = "<script language='javascript'>alert('सदर सर्वे क्रमांकावर " + mutation_list + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                btnSave.Enabled = false;
                obj.funInsertValueSevarthID(hfDatabaseName.Value, hfschemaname.Value + ".tbl_pending_mut_no_on_document", "loginid, documentnumber, docyear, pending_mut_no, ccode, uniquedocnumber", "'" + hfSroId.Value + "','" + txtdocnumber.Text.Trim() + "','" + txtdocyear.Text + "','" + Regex.Replace(pending_mutations, "[^0-9]+", String.Empty) + "','" + hfvillageccode.Value.ToString() + "','" + hfUniqueDocNumber.Value + "'", Convert.ToString(Session["UserName"]));

                return;
            }
            // else if (pending_mutations == "T")
            // {
            //     string popupScript = "alert('सदर सर्वे क्रमांकावर प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');";
            //     ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
            //     return;
            //}                

            else if (pending_mutations != "0")
            {
                DataSet dssellerinfo = obj.funReturnDataSet(hfDatabaseName.Value, hfschemaname.Value + ".tblinputentry as t1 join  " + hfschemaname.Value + ".tblpartydetails as t2  on t1.documentnumber=t2.documentnumber and t1.docyear=t2.docyear and t1.uniquedocnumber=t2.uniquedocnumber", "distinct t2.firstname,t2.middlename,t2.surname,'' as topan_name,t2.khata_no", "t1.censuscode='" + hfvillageccode.Value + "'   and t2.pins='" + txtSurveyNoROR.Text + "' and t2.partytype='S' and t1.uniquedocnumber='" + hfUniqueDocNumber.Value + "'", "");

                string pending = "";
                foreach (DataRow drnames in dssellerinfo.Tables[0].Rows)
                {
                    string lbl_khatano1 = "", lbl_fname1 = "", lbl_mname1 = "", lbl_lname1 = "", lbl_topan_name1 = "";

                    lbl_khatano1 = Convert.ToString(drnames["khata_no"]);
                    lbl_fname1 = Convert.ToString(drnames["firstname"]);
                    lbl_mname1 = Convert.ToString(drnames["middlename"]);
                    lbl_lname1 = Convert.ToString(drnames["surname"]);
                    lbl_topan_name1 = Convert.ToString(drnames["topan_name"]);

                    pending = obj.funCheckMutationOnSurveyKharediReg(hfDatabaseName.Value, hfschemaname.Value, hfvillageccode.Value, Convert.ToString(Session["pin"]), Convert.ToString(Session["pin1"]), Convert.ToString(Session["pin2"]), Convert.ToString(Session["pin3"]), Convert.ToString(Session["pin4"]), Convert.ToString(Session["pin5"]), Convert.ToString(Session["pin6"]), Convert.ToString(Session["pin7"]), Convert.ToString(Session["pin8"]), lbl_khatano1, lbl_fname1 + lbl_mname1 + lbl_lname1 + lbl_topan_name1, Convert.ToInt32(txtdocnumber.Text.Trim()), Convert.ToInt32(txtdocyear.Text), hfUniqueDocNumber.Value);
                    if (pending.Contains("Blocked") == true)
                    {
                        break;
                    }
                }

                if (pending != "")
                {
                    if (pending.Contains("Blocked") == true)
                    {
                        string popupScript = "<script language='javascript'>alert('सदर सर्वे क्रमांकावर " + pending.Replace("Blocked", "") + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        btnSave.Enabled = false;
                        obj.funInsertValueSevarthID(hfDatabaseName.Value, hfschemaname.Value + ".tbl_pending_mut_no_on_document", "loginid, documentnumber, docyear, pending_mut_no, ccode, uniquedocnumber", "'" + hfSroId.Value + "','" + txtdocnumber.Text.Trim() + "','" + txtdocyear.Text + "','" + Regex.Replace(pending, "[^0-9]+", String.Empty) + "','" + hfvillageccode.Value.ToString() + "','" + hfUniqueDocNumber.Value + "'", Convert.ToString(Session["UserName"]));

                        return;
                    }
                    else
                    {
                        string popupScript = "<script language='javascript'>alert('सदर सर्वे क्रमांकावर " + pending + " प्रलंबित आहेत.तथापी पुढील प्रक्रिया करू शकतात.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    }
                }
            }
            #endregion

            #region [---29-03-2014---]
            try
            {
                string strCode = "";

                string strPinString = "";//********25/08/2010 New Changes
                string[] pins = pinConcat.Split('#');
                string pin_cond = "pin='" + pins[0].ToString() + "' ";
                strPinString = pins[0].ToString();
                string pin = "", pin1 = "", pin2 = "", pin3 = "", pin4 = "", pin5 = "", pin6 = "", pin7 = "", pin8 = "";
                for (int i = 1; i < pins.Length; i++)
                {
                    pin_cond = pin_cond + " and pin" + i + "='" + pins[i].ToString() + "'";
                    strPinString = strPinString + "," + pins[i].ToString();
                }


                //pin_cond = pin_cond.Replace(" and", "");
                //strPinString = strPinString.Replace(",", "");

                hfAllPinIndex.Value = strPinString;
                //ViewState["tblPropery"] = strPinString;

                string strCondition = "ccode = '" + hfvillageccode.Value + "' AND ";
                strCondition += pin_cond + " AND marked<>'Y'";


                int flagchk = 0;
                if (ViewState["tblPropery"] == null)
                {
                    CreateTable(NewpropertyTable);
                }
                else
                {
                    foreach (DataRow dr in ((DataTable)ViewState["tblPropery"]).Select("lr_newattributevalue ='" + pinConcat + "' and hector=" + lblHector.Text))
                    {
                        flagchk = 1;
                    }
                    NewpropertyTable = (DataTable)ViewState["tblPropery"];
                }

                if (flagchk != 1)
                {
                    if (hfPropertytype.Value == "M")
                    {
                        Label lblselectedvalue = (Label)grvPropertyDetails.Rows[e.NewSelectedIndex].FindControl("lblSelectValue");
                        lblselectedvalue.Text = lblpin1_10.Text;
                        Label lblpropertySrno = (Label)grvPropertyDetails.Rows[e.NewSelectedIndex].FindControl("lblpropertySrno");
                        Drow = NewpropertyTable.NewRow();
                        Drow["propertySrno"] = lblpropertySrno.Text;
                        Drow["lr_newattributevalue"] = pinConcat;
                        Drow["hector"] = lblHector.Text;

                        NewpropertyTable.Rows.Add(Drow);

                        ViewState["tblPropery"] = ((DataTable)NewpropertyTable);
                    }
                }

                if (((DataTable)ViewState["tblRORParty"]) == null)
                    CreateTable();

                NewRORParty = (DataTable)ViewState["tblRORParty"];
                DataSet dsTemp1 = objclsLREntry.FillPartyDetailsOnSelectedPIN(hfDatabaseName.Value, hfschemaname.Value, lblpin1_10.Text, strCondition, gvPartyDetails);
                if (NewRORParty.Rows.Count != 0)
                {
                    DataTable dt = (DataTable)ViewState["ds_party_details"];
                    if (dsTemp1.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            foreach (DataRow dr in dsTemp1.Tables[0].Select("Fname='" + Convert.ToString(dt.Rows[i]["firstname"]) + "' and Mname='" + Convert.ToString(dt.Rows[i]["middlename"]) + "' and Lname='" + Convert.ToString(dt.Rows[i]["surname"]) + "'"))
                            {
                                NewRORParty.ImportRow(dr);
                            }
                        }
                    }

                    //NewRORParty.Merge(dsTemp1.Tables[0]);

                    ViewState["tblRORParty"] = NewRORParty;

                    this.FilPartyDetails();
                }
                else
                {
                    DataTable dt = (DataTable)ViewState["ds_party_details"];
                    if (dsTemp1.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            foreach (DataRow dr in dsTemp1.Tables[0].Select("Fname='" + Convert.ToString(dt.Rows[i]["firstname"]) + "' and Mname='" + Convert.ToString(dt.Rows[i]["middlename"]) + "' and Lname='" + Convert.ToString(dt.Rows[i]["surname"]) + "'"))
                            {
                                dsTemp1.Tables[0].Rows.Remove(dr);
                                //dsTemp1.AcceptChanges();
                            }
                        }
                        dsTemp1.AcceptChanges();
                    }
                    ViewState["tblRORParty"] = (DataTable)dsTemp1.Tables[0];
                    this.FilPartyDetails();
                }
                lblpin1_8.Visible = false;
                lblpin1_9.Visible = true;
                btn712.Visible = false;
                pnlPindown.Visible = false;


                // objclsLREntry.fundeleteRORDetails(hfDatabaseName.Value, hfschemaname.Value, Convert.ToString(Session["UserName"]), Convert.ToInt32(txtdocnumber.Text.Trim()), Convert.ToInt32(txtdocyear.Text), 0, hfAllPinIndex.Value, ref lblMessage, "S");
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
            #endregion

            pnlPindown.Visible = true;
            lblpin1_8.Visible = true;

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

    #endregion

    #region "[   gbAllPin   Event   ]"

    protected void gvAllPin_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            gvAllPin.PageIndex = e.NewPageIndex;
            objclsLREntry.FillSurveyNoByCensesCode(Convert.ToString(hfDatabaseName.Value), Convert.ToString(hfschemaname.Value), hfvillageccode.Value, txtSurveyNoSRO.Text, gvAllPin);
            pnlPindown.Visible = true;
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

    protected void gvAllPin_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
    {
        try
        {
            string strCode = "";
            // string strPinString = txtSurveyNoROR.Text + ","; //old code 
            string strPinString = "";//********25/08/2010 New Changes

            if (((Label)gvAllPin.Rows[e.NewSelectedIndex].FindControl("lblpin")).Text.Trim() != "")
            {
                strPinString += "'" + ((Label)gvAllPin.Rows[e.NewSelectedIndex].FindControl("lblpin")).Text + "'" + ",";
                //strCode += ((Label)gvAllPin.Rows[e.NewSelectedIndex].FindControl("lblpin")).Text + "/";
                strCode += ((Label)gvAllPin.Rows[e.NewSelectedIndex].FindControl("lblpin")).Text;
            }
            else strPinString += "'',";
            if (((Label)gvAllPin.Rows[e.NewSelectedIndex].FindControl("lblpin1")).Text.Trim() != "")
            {
                strPinString += "'" + ((Label)gvAllPin.Rows[e.NewSelectedIndex].FindControl("lblpin1")).Text + "'" + ",";
                // strCode += ((Label)gvAllPin.Rows[e.NewSelectedIndex].FindControl("lblpin1")).Text +"/";
                strCode += "/" + ((Label)gvAllPin.Rows[e.NewSelectedIndex].FindControl("lblpin1")).Text;
            }
            else strPinString += "'',";
            if (((Label)gvAllPin.Rows[e.NewSelectedIndex].FindControl("lblpin2")).Text.Trim() != "")
            {
                strPinString += "'" + ((Label)gvAllPin.Rows[e.NewSelectedIndex].FindControl("lblpin2")).Text + "'" + ",";
                strCode += "/" + ((Label)gvAllPin.Rows[e.NewSelectedIndex].FindControl("lblpin2")).Text;
            }
            else strPinString += "'',";
            if (((Label)gvAllPin.Rows[e.NewSelectedIndex].FindControl("lblpin3")).Text.Trim() != "")
            {
                strPinString += "'" + ((Label)gvAllPin.Rows[e.NewSelectedIndex].FindControl("lblpin3")).Text + "'" + ",";
                strCode += "/" + ((Label)gvAllPin.Rows[e.NewSelectedIndex].FindControl("lblpin3")).Text;
            }
            else strPinString += "'',";
            if (((Label)gvAllPin.Rows[e.NewSelectedIndex].FindControl("lblpin4")).Text.Trim() != "")
            {
                strPinString += "'" + ((Label)gvAllPin.Rows[e.NewSelectedIndex].FindControl("lblpin4")).Text + "'" + ",";
                strCode += "/" + ((Label)gvAllPin.Rows[e.NewSelectedIndex].FindControl("lblpin4")).Text;
            }
            else strPinString += "'',";
            if (((Label)gvAllPin.Rows[e.NewSelectedIndex].FindControl("lblpin5")).Text.Trim() != "")
            {
                strPinString += "'" + ((Label)gvAllPin.Rows[e.NewSelectedIndex].FindControl("lblpin5")).Text + "'" + ",";
                strCode += "/" + ((Label)gvAllPin.Rows[e.NewSelectedIndex].FindControl("lblpin5")).Text;
            }
            else strPinString += "'',";
            if (((Label)gvAllPin.Rows[e.NewSelectedIndex].FindControl("lblpin6")).Text.Trim() != "")
            {
                strPinString += "'" + ((Label)gvAllPin.Rows[e.NewSelectedIndex].FindControl("lblpin6")).Text + "'" + ",";
                strCode += "/" + ((Label)gvAllPin.Rows[e.NewSelectedIndex].FindControl("lblpin6")).Text;
            }
            else strPinString += "'',";
            if (((Label)gvAllPin.Rows[e.NewSelectedIndex].FindControl("lblpin7")).Text.Trim() != "")
            {
                strPinString += "'" + ((Label)gvAllPin.Rows[e.NewSelectedIndex].FindControl("lblpin7")).Text + "'" + ",";
                strCode += "/" + ((Label)gvAllPin.Rows[e.NewSelectedIndex].FindControl("lblpin7")).Text;
            }
            else strPinString += "'',";
            if (((Label)gvAllPin.Rows[e.NewSelectedIndex].FindControl("lblpin8")).Text.Trim() != "")
            {
                strPinString = "'" + ((Label)gvAllPin.Rows[e.NewSelectedIndex].FindControl("lblpin8")).Text + "'";
                strCode += "/" + ((Label)gvAllPin.Rows[e.NewSelectedIndex].FindControl("lblpin8")).Text;
            }
            else strPinString += "''";

            lblpin1_10.Text = strCode;
            hfAllPinIndex.Value = strPinString;

            string strCondition = "ccode = '" + hfvillageccode.Value + "' AND ";
            strCondition += "pin = '" + ((Label)gvAllPin.Rows[e.NewSelectedIndex].FindControl("lblpin")).Text + "' AND ";
            strCondition += "pin1 = '" + ((Label)gvAllPin.Rows[e.NewSelectedIndex].FindControl("lblpin1")).Text + "' AND ";
            strCondition += "pin2 = '" + ((Label)gvAllPin.Rows[e.NewSelectedIndex].FindControl("lblpin2")).Text + "' AND ";
            strCondition += "pin3 = '" + ((Label)gvAllPin.Rows[e.NewSelectedIndex].FindControl("lblpin3")).Text + "' AND ";
            strCondition += "pin4 = '" + ((Label)gvAllPin.Rows[e.NewSelectedIndex].FindControl("lblpin4")).Text + "' AND ";
            strCondition += "pin5 = '" + ((Label)gvAllPin.Rows[e.NewSelectedIndex].FindControl("lblpin5")).Text + "' AND ";
            strCondition += "pin6 = '" + ((Label)gvAllPin.Rows[e.NewSelectedIndex].FindControl("lblpin6")).Text + "' AND ";
            strCondition += "pin7 = '" + ((Label)gvAllPin.Rows[e.NewSelectedIndex].FindControl("lblpin7")).Text + "' AND ";
            strCondition += "pin8 = '" + ((Label)gvAllPin.Rows[e.NewSelectedIndex].FindControl("lblpin8")).Text + "' AND marked<>'Y'";
            //updation
            //if (Session["tblPropery"] == null)
            if (ViewState["tblPropery"] == null)
                CreateTable(NewpropertyTable);
            else

                NewpropertyTable = (DataTable)ViewState["tblPropery"];
            //NewpropertyTable = (DataTable)Session["tblPropery"];
            //**Commented on 29-04-2014//if (hfPropertytype.Value == "M")
            ////{
            Label lblselectedvalue = (Label)grvPropertyDetails.Rows[grvPropertyDetails.SelectedIndex].FindControl("lblSelectValue");
            lblselectedvalue.Text = lblpin1_10.Text;
            Label lblpropertySrno = (Label)grvPropertyDetails.Rows[grvPropertyDetails.SelectedIndex].FindControl("lblpropertySrno");
            Drow = NewpropertyTable.NewRow();
            Drow["propertySrno"] = lblpropertySrno.Text;
            Drow["lr_newattributevalue"] = lblpin1_10.Text;
            NewpropertyTable.Rows.Add(Drow);
            //Session["tblPropery"] = (DataTable)NewpropertyTable;
            ViewState["tblPropery"] = (DataTable)NewpropertyTable;

            ////}
            //if (((DataTable)Session["tblRORParty"]) == null)
            if (((DataTable)ViewState["tblRORParty"]) == null)
                CreateTable();
            // NewRORParty = (DataTable)Session["tblRORParty"];
            NewRORParty = (DataTable)ViewState["tblRORParty"];
            DataSet dsTemp1 = objclsLREntry.FillPartyDetailsOnSelectedPIN(hfDatabaseName.Value, hfschemaname.Value, lblpin1_10.Text, strCondition, gvPartyDetails);
            if (NewRORParty.Rows.Count != 0)
            {

                //for (int dr = 0; dr <= NewRORParty.Rows.Count;dr++ )
                //{
                //    for(int dr1 =0; dr1<=dsTemp1 .Tables [0].Rows .Count ;dr1++)
                //    {
                //        if ((dr1["partytype"] != dr["partytype"]) && (dr1["fname"] != dr["fname"]))
                //        {
                NewRORParty.Merge(dsTemp1.Tables[0]);
                //    }
                //}
                // }
                ViewState["tblRORParty"] = NewRORParty;
                // Session["tblRORParty"] = NewRORParty;
                this.FilPartyDetails();
            }
            else
            {
                ViewState["tblRORParty"] = (DataTable)dsTemp1.Tables[0];
                //Session["tblRORParty"] =(DataTable)dsTemp1.Tables[0];
                this.FilPartyDetails();
            }
            lblpin1_8.Visible = false;
            lblpin1_9.Visible = true;
            btn712.Visible = false;
            pnlPindown.Visible = false;

            //if (NewRORParty.Rows.Count == 0)
            //    //btnSave.Attributes.Add("onclick", "javascript:return " + "confirm('Do you want to save record without ROR party? ')");
            //else
            //    btnSave.Attributes.Remove("onclick");

            string QueryString = "";
            QueryString += "'Show712_1.aspx'";
            Session["vname"] = lblVillage.Text;
            //Session["gaon"] = lblVillage.Text;
            Session["vcode"] = hfvillageccode.Value;
            Session["SchemaName"] = hfschemaname.Value;
            //imgbtn_Show.Attributes.Add("onClick", "window.open('Show712_1.aspx?pin=" + txtsurvey.Text + "&pin1=" + txtpin1.Text + "& pin2 =" + txtpin2.Text + "&pin3 =" + txtpin3.Text + "&pin4 =" + txtpin4.Text + "&pin5 =" + txtpin5.Text + "&pin6 =" + txtpin6.Text + "&pin7=" + txtpin7.Text + " &pin8=" + txtpin8.Text);

            btn712.Attributes.Add("onClick", "window.open(" + QueryString + ");");
            // end 

            // objclsLREntry.fundeleteRORDetails(hfDatabaseName.Value, hfschemaname.Value, Convert.ToString(Session["UserName"]), Convert.ToInt32(txtdocnumber.Text.Trim()), Convert.ToInt32(txtdocyear.Text), 0, hfAllPinIndex.Value, ref lblMessage, "S");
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

    #endregion

    #region "[ gvPartyDetails Event ]"

    protected void gvPartyDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {

                LinkButton lnkbtn = (LinkButton)e.Row.FindControl("lnkDelete");
                //lnkbtn.Attributes.Add("onclick", "javascript:return " + "confirm('माहिती मिटवायची आहे का?')");
            }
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

    protected void gvPartyDetails_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        try
        {
            //  NewRORParty = ((DataTable)Session["tblRORParty"]);
            NewRORParty = ((DataTable)ViewState["tblRORParty"]);
            NewRORParty.Rows.RemoveAt(e.RowIndex);
            //Session["tblRORParty"] = NewRORParty;
            ViewState["tblRORParty"] = NewRORParty;
            FilPartyDetails();
            gvPartyDetails.PageIndex = 0;
            gvPartyDetails.SelectedIndex = -1;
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

    protected void gvPartyDetails_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        try
        {
            gvPartyDetails.EditIndex = -1;
            // Session["gvPartyDetailsindex"] = -1;
            ViewState["gvPartyDetailsindex"] = -1;
            FilPartyDetails();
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

    protected void gvPartyDetails_RowEditing(object sender, GridViewEditEventArgs e)
    {
        try
        {
            string partytype = ((Label)gvPartyDetails.Rows[e.NewEditIndex].FindControl("lblPartyType")).Text;
            if (partytype != "इतर")
            {
                e.Cancel = true;
                gvPartyDetails.EditIndex = -1;
                return;
            }
            gvPartyDetails.EditIndex = e.NewEditIndex;
            FilPartyDetails();
            //Session["gvPartyDetailsindex"] = e.NewEditIndex;
            ViewState["gvPartyDetailsindex"] = e.NewEditIndex;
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

    protected void gvPartyDetails_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        try
        {
            TextBox txtFirstName = (TextBox)gvPartyDetails.Rows[e.RowIndex].FindControl("txtFNameR");
            TextBox txtMiddleName = (TextBox)gvPartyDetails.Rows[e.RowIndex].FindControl("txtMiddleNameR");
            TextBox txtSurName = (TextBox)gvPartyDetails.Rows[e.RowIndex].FindControl("txtSurNameR");
            TextBox txtAddress = (TextBox)gvPartyDetails.Rows[e.RowIndex].FindControl("txtAddressR");
            TextBox txtPinCode = (TextBox)gvPartyDetails.Rows[e.RowIndex].FindControl("txtPinCodeR");
            CheckBox txtPresent = (CheckBox)gvPartyDetails.Rows[e.RowIndex].FindControl("chkPresentR");

            string strtxtFirstName = Regex.IsMatch(txtFirstName.Text, @"^[0-9०-९'.\s]{1,40}$") ? "Error" : txtFirstName.Text.Replace("'", "''");
            string strtxtMiddleName = Regex.IsMatch(txtMiddleName.Text, @"^[0-9०-९'.\s]{1,40}$") ? "Error" : txtMiddleName.Text.Replace("'", "''");
            string strtxtSurName = Regex.IsMatch(txtSurName.Text, @"^[0-9०-९'.\s]{1,40}$") ? "Error" : txtSurName.Text.Replace("'", "''");
            string strtxtAddress = Regex.IsMatch(txtAddress.Text, @"^[`|@#$%^&*{}~:<>?[]]{1,500}$") ? "Error" : txtAddress.Text.Replace("'", "''");
            string strtxtPinCode = Regex.IsMatch(txtPinCode.Text, @"^[0-9०-९,.\s]{1,6}$") ? txtPinCode.Text.Replace("'", "''") : "Error";
            bool strtxtPresent = txtPresent.Checked ? true : false; ;

            if (strtxtFirstName == "Error" || strtxtMiddleName == "Error" || strtxtSurName == "Error" || strtxtAddress == "Error" || strtxtPinCode == "Error")
            {
                lblPurchaserMsg.Text = "माहिती बरोबर भरा.";
                return;
            }

            gvPartyDetails.EditIndex = -1;
            // NewRORParty = ((DataTable)Session["tblRORParty"]);
            NewRORParty = ((DataTable)ViewState["tblRORParty"]);
            //Drow = NewRORParty.Rows[Convert.ToInt16(Session["gvPartyDetailsindex"])];
            Drow = NewRORParty.Rows[Convert.ToInt16(ViewState["gvPartyDetailsindex"])];
            Drow["PartyType"] = "इतर";
            Drow["FName"] = strtxtFirstName;
            Drow["MName"] = strtxtMiddleName;
            Drow["LName"] = strtxtSurName;
            Drow["Address"] = strtxtAddress;
            Drow["PinCode"] = strtxtPinCode;
            Drow["nave_area"] = 0;//nave_area
            Drow["vikri_area"] = 0;//vikri_area
            Drow["khata_no"] = 0;//khata_no
            Drow["IsPresent"] = strtxtPresent;
            Drow["mobilenumber"] = "";
            // Session["tblRORParty"] = (DataTable)NewRORParty;
            ViewState["tblRORParty"] = (DataTable)NewRORParty;
            FilPartyDetails();
            //Session["gvPartyDetailsindex"] = -1;
            ViewState["gvPartyDetailsindex"] = -1;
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

    protected void gvPartyDetails_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName.Equals("नविन"))
            {
                LinkButton btnNew = (LinkButton)gvPartyDetails.FooterRow.FindControl("LinkButton7");

                TextBox txtNewFirstName = (TextBox)gvPartyDetails.FooterRow.FindControl("txtNewFNameR");
                TextBox txtNewMiddleName = (TextBox)gvPartyDetails.FooterRow.FindControl("txtNewMiddleNameR");
                TextBox txtNewSurName = (TextBox)gvPartyDetails.FooterRow.FindControl("txtNewSurNameR");
                TextBox txtNewAddress = (TextBox)gvPartyDetails.FooterRow.FindControl("txtNewAddressR");
                TextBox txtNewPinCode = (TextBox)gvPartyDetails.FooterRow.FindControl("txtNewPinCodeR");
                CheckBox txtNewPresent = (CheckBox)gvPartyDetails.FooterRow.FindControl("chkNewPresentR");

                lblPurchaserMsg.Text = "";

                if (btnNew.Text == "साठवा")
                {
                    if (txtNewFirstName.Text == "" || txtNewMiddleName.Text == "" || txtNewSurName.Text == "" || txtNewAddress.Text == "" || txtNewPinCode.Text == "")
                    {
                        lblPurchaserMsg.Text = "माहिती बरोबर भरा.";
                        return;
                    }

                    string strtxtNewFirstName = Regex.IsMatch(txtNewFirstName.Text, @"^[0-9०-९'.\s]{1,40}$") ? "Error" : txtNewFirstName.Text.Replace("'", "''");
                    string strtxtNewMiddleName = Regex.IsMatch(txtNewMiddleName.Text, @"^[0-9०-९'.\s]{1,40}$") ? "Error" : txtNewMiddleName.Text.Replace("'", "''");
                    string strtxtNewSurName = Regex.IsMatch(txtNewSurName.Text, @"^[0-9०-९'.\s]{1,40}$") ? "Error" : txtNewSurName.Text.Replace("'", "''");
                    string strtxtNewAddress = Regex.IsMatch(txtNewAddress.Text, @"^[`|@#$%^&*{}~:<>?[]]{1,500}$") ? "Error" : txtNewAddress.Text.Replace("'", "''");
                    string strtxtNewPinCode = Regex.IsMatch(txtNewPinCode.Text, @"^[0-9०-९,.\s]{1,6}$") ? txtNewPinCode.Text.Replace("'", "''") : "Error";
                    bool strtxtNewPresent = txtNewPresent.Checked ? true : false;

                    if (strtxtNewFirstName == "Error" || strtxtNewMiddleName == "Error" || strtxtNewSurName == "Error" || strtxtNewAddress == "Error" || strtxtNewPinCode == "Error")
                    {
                        lblPurchaserMsg.Text = "माहिती बरोबर भरा.";
                        return;
                    }


                    //if (((DataTable)Session["tblRORParty"]) == null)
                    if (((DataTable)ViewState["tblRORParty"]) == null)
                        CreateTable();
                    else
                        NewRORParty = ((DataTable)ViewState["tblRORParty"]);
                    //NewRORParty = ((DataTable)Session["tblRORParty"]);

                    Drow = NewRORParty.NewRow();
                    Drow["PartyType"] = "इतर";
                    Drow["FName"] = strtxtNewFirstName;
                    Drow["MName"] = strtxtNewMiddleName;
                    Drow["LName"] = strtxtNewSurName;
                    Drow["Address"] = strtxtNewAddress;
                    Drow["PinCode"] = strtxtNewPinCode;
                    Drow["nave_area"] = 0;//nave_area
                    Drow["vikri_area"] = 0;//vikri_area
                    Drow["khata_no"] = 0;//khata_no
                    Drow["IsPresent"] = strtxtNewPresent;
                    Drow["mobilenumber"] = "";
                    NewRORParty.Rows.Add(Drow);

                    //Session["tblRORParty"] = (DataTable)NewRORParty;
                    ViewState["tblRORParty"] = (DataTable)NewRORParty;
                    FilPartyDetails();


                    txtNewFirstName.Visible = false;
                    txtNewMiddleName.Visible = false;
                    txtNewSurName.Visible = false;
                    txtNewAddress.Visible = false;
                    txtNewPinCode.Visible = false;
                    txtNewPresent.Visible = false;

                    btnNew.Text = "नविन";

                }
                else
                {
                    txtNewFirstName.Visible = true;
                    txtNewMiddleName.Visible = true;
                    txtNewSurName.Visible = true;
                    txtNewAddress.Visible = true;
                    txtNewPinCode.Visible = true;
                    txtNewPresent.Visible = true;

                    RequiredFieldValidator rfvNewFirstName = (RequiredFieldValidator)gvPartyDetails.FooterRow.FindControl("rfvtxtNewFNameR");
                    RequiredFieldValidator rfvNewMiddleName = (RequiredFieldValidator)gvPartyDetails.FooterRow.FindControl("rfvtxtNewMiddleNameR");
                    RequiredFieldValidator rfvNewSurName = (RequiredFieldValidator)gvPartyDetails.FooterRow.FindControl("rfvtxtNewSurNameR");
                    RequiredFieldValidator rfvNewAddress = (RequiredFieldValidator)gvPartyDetails.FooterRow.FindControl("rfvtxtNewAddressR");
                    RequiredFieldValidator rfvNewOfficeName = (RequiredFieldValidator)gvPartyDetails.FooterRow.FindControl("rfvtxtNewPinCodeR");

                    rfvNewFirstName.Enabled = true;
                    rfvNewMiddleName.Enabled = true;
                    rfvNewSurName.Enabled = true;
                    rfvNewAddress.Enabled = true;
                    rfvNewOfficeName.Enabled = true;

                    btnNew.Text = "साठवा";
                }
            }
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

    protected void gvPartyDetails_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            gvPartyDetails.PageIndex = e.NewPageIndex;
            FilPartyDetails();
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

    #endregion

    #region "[  Button Click Event  ]"

    protected void btnSave_Click(object sender, EventArgs e)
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

                        this.setSROName();
                        int flag = 0, grdcnt = 0;
                        if (hfPropertytype.Value == "S" || hfPropertytype.Value == "M")
                        {
                            if (hfPropertytype.Value == "S")
                            {
                                //mut no change 20/09/2010
                                //flag = objclsLREntry.funInsertRORPartyEntry(hfDatabaseName.Value, hfschemaname.Value, Convert.ToString(Session["UserName"]), Convert.ToInt32(txtdocnumber.Text.Trim()), Convert.ToInt32(txtdocyear.Text),Convert.ToInt32(ddlMutType.SelectedValue), lblpin1_10.Text, txtOtherInfo.Text, (DataTable)Session["tblRORParty"], 'A', ref lblMessage);
                                flag = objclsLREntry.funInsertRORPartyEntry(hfDatabaseName.Value, hfschemaname.Value, Convert.ToString(Session["UserName"]), Convert.ToInt32(txtdocnumber.Text.Trim()), Convert.ToInt32(txtdocyear.Text), Convert.ToInt32(ViewState["lblMutTypevalue"]), lblpin1_10.Text, txtOtherInfo.Text, (DataTable)ViewState["tblRORParty"], 'A', ref lblMessage, hfUniqueDocNumber.Value, dbCommand, Convert.ToString(Session["ccode"]));
                            }
                            else if (hfPropertytype.Value == "M")
                            {
                                DataTable TblNewProperty = new DataTable();
                                TblNewProperty = (DataTable)ViewState["tblPropery"];

                                if (ViewState["grdCount"] != null)
                                {
                                    grdcnt = Convert.ToInt32(ViewState["grdCount"]);
                                }

                                if (TblNewProperty != null && TblNewProperty.Rows.Count > 0)
                                {
                                    int i = 0, count = TblNewProperty.Rows.Count;
                                    flag = objclsLREntry.funInsertRORPartyEntryWithPIN(hfDatabaseName.Value, hfschemaname.Value, Convert.ToString(Session["UserName"]), Convert.ToInt32(txtdocnumber.Text.Trim()), Convert.ToInt32(txtdocyear.Text), Convert.ToInt32(ViewState["lblMutTypevalue"]), lblpin1_10.Text, txtOtherInfo.Text, (DataTable)ViewState["tblRORParty"], 'A', ref lblMessage, hfUniqueDocNumber.Value, dbCommand, Convert.ToString(Session["ccode"]));
                                    while (count >= 1)
                                    {
                                        string propertysrno = TblNewProperty.Rows[i][0].ToString();
                                        string NewSelectvalue = TblNewProperty.Rows[i][1].ToString();

                                        objclsLREntry.funUpdatePropertyDetail(hfDatabaseName.Value, hfschemaname.Value, Convert.ToInt32(txtdocnumber.Text.Trim()), Convert.ToInt32(txtdocyear.Text), NewSelectvalue, propertysrno, ref lblMessage, Convert.ToString(Session["UserName"]), hfUniqueDocNumber.Value, dbCommand, Convert.ToString(Session["ccode"]));
                                        i++;
                                        count--;
                                    }

                                    if (ViewState["tblRORParty"] != null)
                                    {
                                        int count1 = ((DataTable)ViewState["tblPropery"]).Rows.Count, j = 0;
                                        while (count1 >= 1)
                                        {
                                            objclsLREntry.funInsertRORDetails(hfDatabaseName.Value, hfschemaname.Value, Convert.ToString(Session["UserName"]), Convert.ToInt32(txtdocnumber.Text.Trim()), Convert.ToInt32(txtdocyear.Text), Convert.ToInt32(0), ((DataTable)ViewState["tblPropery"]).Rows[j][1].ToString(), ref lblMessage, "U", hfUniqueDocNumber.Value, hfvillageccode.Value, dbCommand);
                                            j++;
                                            count1--;
                                        }

                                    }

                                    ViewState["tblRORParty"] = null;
                                    ViewState["grdCount"] = null;
                                }
                                else
                                {
                                    int cnt = obj.funReturnSingleValueInt(hfDatabaseName.Value, hfschemaname.Value + ".tblpropertydetails", "count(*)", "censuscode='" + Convert.ToString(Session["ccode"]) + "' and documentnumber=" + txtdocnumber.Text.Trim() + " and docyear=" + txtdocyear.Text + " and uniquedocnumber='" + hfUniqueDocNumber.Value + "' and  lr_newattributevalue is  null ", "");
                                    if (cnt == 0)
                                    {
                                        dbCommand.Parameters.Clear();
                                        obj.funUpdateValueSevarthID(hfDatabaseName.Value, hfschemaname.Value + ".tblpropertydetails", "lr_newattributevalue=null", "censuscode='" + Convert.ToString(Session["ccode"]) + "' and documentnumber=" + txtdocnumber.Text.Trim() + " and docyear=" + txtdocyear.Text + " and uniquedocnumber='" + hfUniqueDocNumber.Value + "'", Convert.ToString(Session["username"]));
                                        ViewState["tblPropery"] = null;
                                        string popupScript = "<script language='javascript'>alert('सदर दस्त पुन्हा निवडा व दस्तावरील सर्व सर्वे क्रमांक निवडून साठवा करा.');</script>";
                                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                    }
                                    else
                                    {

                                        ViewState["tblPropery"] = null;
                                        string popupScript = "<script language='javascript'>alert('दस्तावरील सर्व सर्वे क्रमांक निवडा आणि साठवा करा.');</script>";
                                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                    }
                                    return;
                                }
                            }
                            if (flag == 1)
                            {



                                btnSave.Enabled = false;

                                //   btnUpload.Enabled = true;
                                #region [---New Code 27-03-2014----]

                                int cnt = obj.funReturnSingleValueIntQuery(hfDatabaseName.Value, "(select distinct lr_attributevalue1 from " + hfschemaname.Value + ".tblpropertydetails", "count(*)", "censuscode='" + Convert.ToString(Session["ccode"]) + "' and documentnumber=" + txtdocnumber.Text.Trim() + " and docyear=" + txtdocyear.Text + " and uniquedocnumber='" + hfUniqueDocNumber.Value + "' and  lr_newattributevalue is  null ) as temp");
                                if (cnt == 0 || ((DataTable)ViewState["tblPropery"]).Rows.Count == cnt)
                                {
                                    dbCommand.Parameters.Clear();
                                    if (objclsLREntry.funInsertRORPartyEntry(hfDatabaseName.Value, hfschemaname.Value, Convert.ToString(Session["UserName"]), Convert.ToInt32(txtdocnumber.Text.Trim()), Convert.ToInt32(txtdocyear.Text), Convert.ToInt32(ViewState["lblMutTypevalue"]), lblpin1_10.Text, txtOtherInfo.Text, (DataTable)ViewState["tblRORParty"], 'M', ref lblMessage, hfUniqueDocNumber.Value, dbCommand, Convert.ToString(Session["ccode"])) == 1)
                                    {
                                        // if (Session["tblRORParty"] != null)
                                        this.funSetInitialValue();
                                        //objclsLREntry.FillMutationGridByTahsilCode(hfDatabaseName.Value, hfschemaname.Value, hfTalukaCode.Value, gvTransaction, dtNameDetail);
                                        // Session["tblRORParty"] = null;
                                        ViewState["tblRORParty"] = null;
                                    }
                                }
                                else
                                {
                                    ViewState["grdCount"] = objclsLREntry.FillPropertyDocumentInfo(Convert.ToString(hfDatabaseName.Value), Convert.ToString(hfschemaname.Value), Convert.ToInt32(txtdocyear.Text), Convert.ToInt32(txtdocnumber.Text.Trim()), grvPropertyDetails, hfUniqueDocNumber.Value, Convert.ToString(Session["ccode"]));

                                }
                                ViewState["tblPropery"] = null;
                                #endregion

                            }
                            else
                            {
                                lblMessage.Text = "माहिती साठवली ";
                            }
                        }
                        else
                            lblMessage.Text = "दस्ताची माहिती निवडा.";
                        dbCommand.Transaction.Commit();


                    }

                    catch (Exception ex)
                    {
                        dbCommand.Transaction.Rollback();
                        ExceptionHandling excpt = new ExceptionHandling(); string error = "";
                        if (Session["UserName"] != null)
                            error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                        else
                            error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                        string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    }
                    connection.Close();
                    if (txtdocyear.Text != "")
                        ViewState["grdCount"] = objclsLREntry.FillPropertyDocumentInfo(Convert.ToString(hfDatabaseName.Value), Convert.ToString(hfschemaname.Value), Convert.ToInt32(txtdocyear.Text), Convert.ToInt32(txtdocnumber.Text.Trim()), grvPropertyDetails, hfUniqueDocNumber.Value, Convert.ToString(Session["ccode"]));

                }


            }
        }

    }


    protected void btnCancel_Click(object sender, EventArgs e)
    {
        try
        {
            this.funSetTransactionGrid();
            this.funSetInitialValue();
            btnSave.Enabled = false;

            pnlSelectRegDoc.Visible = true; pnlShowSelectedDoc.Visible = false;
            btnBack.Visible = false;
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

    protected void btnBack_Click(object sender, EventArgs e)
    {
        string strCross = Request.QueryString["cross"];
        Response.Redirect("pgWelCome.aspx?&cross=" + strCross + "&UserType=" + Request.QueryString["UserType"], false);
    }

    protected void pgLogout_Click(object sender, EventArgs e)
    {
        // Response.Redirect("utility_pgLogout.aspx");
    }

    #endregion

    #region "[ User Define Function ]"

    //Clear the gridview
    private void funClearGridView()
    {
        grvPropertyDetails.DataSource = null;
        grvPropertyDetails.DataBind();
        gvAllPin.DataSource = null;
        gvAllPin.DataBind();
    }

    //Clear the Page Header
    private void funClearValue()
    {
        Response.ClearHeaders();
        Response.AppendHeader("Cache-Control", "no-cache");            //'HTTP 1.1 
        Response.AppendHeader("Cache-Control", "private");            // HTTP 1.1 
        Response.AppendHeader("Cache-Control", "no-store");            // HTTP 1.1 
        Response.AppendHeader("Cache-Control", "must-revalidate");            // HTTP 1.1 
        Response.AppendHeader("Cache-Control", "max-stale=0");            //HTTP 1.1 
        Response.AppendHeader("Cache-Control", "post-check=0");            // HTTP 1.1 
        Response.AppendHeader("Cache-Control", "pre-check=0");            // HTTP 1.1 
        Response.AppendHeader("Pragma", "no-cache");            //HTTP 1.1 
        Response.AppendHeader("Keep-Alive", "timeout=3, max=993");            // HTTP 1.1 
        Response.AppendHeader("Expires", "Mon, 26 Jul 2006 05:00:00 GMT");            // HTTP 1.1 
    }

    //Check Authoticate
    protected void AntiFixationVerify(string loginPage, string cross)
    {
        if (Request.ServerVariables["HTTP_REFERER"] == null || Session["UserName"] == null)
            Response.Redirect(loginPage, false);
        if (cross == null)
            Response.Redirect(loginPage, false); //cross = (string)Session["Cross"];

        string cookie_value;
        cookie_value = Request.Cookies["ASPFIXATION"].Value.ToString();
        string[] cookies_values = cookie_value.Split('=');

        if (cookies_values[1] != cross)
            Response.Redirect(loginPage, false);
        if ((string)Session["Cross"] != cross)
            Response.Redirect(loginPage, false);
    }

    protected void CreateTable()
    {
        NewRORParty.Columns.Add("PartyType");
        NewRORParty.Columns.Add("PartyNo");
        NewRORParty.Columns.Add("FNAME");
        NewRORParty.Columns.Add("MName");
        NewRORParty.Columns.Add("LName");
        NewRORParty.Columns.Add("Address");
        NewRORParty.Columns.Add("PinCode");
        NewRORParty.Columns.Add("nave_area");   //nave area
        NewRORParty.Columns.Add("vikri_area");  //vikri seller area
        NewRORParty.Columns.Add("khata_no");      //khatano
        //NewRORParty.Columns.Add("IsPresent");
        NewRORParty.Columns.Add("IsPresent", typeof(bool));
        NewRORParty.Columns.Add("mobilenumber");

        // Session["tblRORParty"] = NewRORParty;
        ViewState["tblRORParty"] = NewRORParty;
    }
    protected void CreateSingleTable()
    {
        NewRORParty.Columns.Add("PartyType");
        //NewRORParty.Columns.Add("PartyNo");
        NewRORParty.Columns.Add("FNAME");
        NewRORParty.Columns.Add("MName");
        NewRORParty.Columns.Add("LName");
        NewRORParty.Columns.Add("Address");
        NewRORParty.Columns.Add("PinCode");
        NewRORParty.Columns.Add("nave_area");   //nave area
        NewRORParty.Columns.Add("vikri_area");  //vikri seller area
        NewRORParty.Columns.Add("khata_no");      //khatano
        //NewRORParty.Columns.Add("IsPresent");
        NewRORParty.Columns.Add("IsPresent", typeof(bool));
        NewRORParty.Columns.Add("mobilenumber");
        // Session["tblRORParty"] = NewRORParty;
        ViewState["tblRORParty"] = NewRORParty;
    }

    private void funSetTransactionGrid()
    {
        this.setSROName();
        if (dtNameDetail.Rows.Count > 0 && dssrocode != null && dssrocode.Tables[0].Rows.Count > 0)
        {
            objclsLREntry.FillMutationGridByTahsilCode(hfDatabaseName.Value, hfschemaname.Value, Convert.ToString(Session["ccode"]), gvTransaction, dtNameDetail);
        }
    }

    private void FilPartyDetails()
    {

        //  DataTable dtRORParty = (DataTable)Session["tblRORParty"]; 
        DataTable dtRORParty = (DataTable)ViewState["tblRORParty"];
        if (dtRORParty != null && dtRORParty.Rows.Count > 0)
        {
            gvPartyDetails.DataSource = dtRORParty;
            gvPartyDetails.DataBind();
        }
        else if (dtRORParty == null)
        {
            gvPartyDetails.DataSource = null;
            gvPartyDetails.DataBind();
            return;
        }
        else
        {
            dtRORParty.Rows.Add(dtRORParty.NewRow());
            gvPartyDetails.DataSource = dtRORParty;
            gvPartyDetails.DataBind();
            if (dtRORParty.Rows.Count == 1) dtRORParty.Rows.RemoveAt(0);
        }
    }

    void funSetInitialValue()
    {
        txtArea.Text = "";
        txtdocnumber.Text = "";
        txtdocyear.Text = "";
        txtOtherInfo.Text = "";
        txtSurveyNoROR.Text = "";
        txtSurveyNoSRO.Text = "";
        lblpin1_10.Text = "";
        lblVillage.Text = "";

        pnlPindown.Visible = false;
        //ddlMutType.SelectedIndex = -1;
        // Session["tblRORParty"] = null;
        ViewState["tblRORParty"] = null;
        gvAllPin.DataSource = null;
        gvAllPin.DataBind();

        grvPropertyDetails.DataSource = null;
        grvPropertyDetails.DataBind();

        gvPartyDetails.DataSource = null;
        gvPartyDetails.DataBind();

        GridView1.DataSource = null;
        GridView1.DataBind();
    }

    #endregion

    #region "[ Other Control Event  ]"

    protected void imgPins_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            if (txtSurveyNoROR.Text.Trim() == "") return;

            DataSet dstemp = new DataSet();
            if (hfPropertytype.Value == "S" || hfPropertytype.Value == "M")
            {
                if (hfPropertytype.Value == "S")
                    dstemp = objclsLREntry.FillPartyDetailsOnROR(Convert.ToString(hfDatabaseName.Value), Convert.ToString(hfschemaname.Value), Convert.ToInt32(txtdocnumber.Text), Convert.ToInt32(txtdocyear.Text), gvPartyDetails, hfUniqueDocNumber.Value, Convert.ToString(Session["ccode"]));
                else if (hfPropertytype.Value == "M")
                {
                    //((Label)grvPropertyDetails.Rows[e.NewSelectedIndex].FindControl("lblLRAttributeValue1")).Text=lblpin1_10.Text;
                    //((Label)grvPropertyDetails.SelectedIndex.FindControl("lblLRAttributeValue1")).Text = lblpin1_10.Text;
                    dstemp = objclsLREntry.FillPartyDetailsOnRORWithPin(Convert.ToString(hfDatabaseName.Value), Convert.ToString(hfschemaname.Value), Convert.ToInt32(txtdocnumber.Text), Convert.ToInt32(txtdocyear.Text), gvPartyDetails, hfUniqueDocNumber.Value, Convert.ToString(Session["ccode"]));
                }
                objclsLREntry.FillSurveyNoByCensesCode(hfDatabaseName.Value, hfschemaname.Value, hfvillageccode.Value, txtSurveyNoROR.Text.Trim(), gvAllPin);
                pnlPindown.Visible = true;
                lblpin1_8.Visible = true;
                // Session["tblRORParty"] = null;
                ViewState["tblRORParty"] = null;
                this.FilPartyDetails();
                btnSave.Enabled = true;
                btn712.Attributes.Remove("onclick");
            }
            else
                lblMessage.Text = "दस्ताची माहिती निवडा.";

        }
        catch (FormatException ex)
        {
            lblMessage.Text = "सर्व्हे क्रमांकउपलब्ध नाही!";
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
    protected void txtSurveyNoROR_TextChanged(object sender, EventArgs e)
    {
        try
        {
            if (txtSurveyNoROR.Text.Trim() == "") return;

            DataSet dstemp = new DataSet();

            if (hfPropertytype.Value == "S")
                dstemp = objclsLREntry.FillPartyDetailsOnROR(Convert.ToString(hfDatabaseName.Value), Convert.ToString(hfschemaname.Value), Convert.ToInt32(txtdocnumber.Text), Convert.ToInt32(txtdocyear.Text), gvPartyDetails, hfUniqueDocNumber.Value, Convert.ToString(Session["ccode"]));
            else if (hfPropertytype.Value == "M")
            {
                //((Label)grvPropertyDetails.Rows[e.NewSelectedIndex].FindControl("lblLRAttributeValue1")).Text=lblpin1_10.Text;
                dstemp = objclsLREntry.FillPartyDetailsOnRORWithPin(Convert.ToString(hfDatabaseName.Value), Convert.ToString(hfschemaname.Value), Convert.ToInt32(txtdocnumber.Text), Convert.ToInt32(txtdocyear.Text), gvPartyDetails, hfUniqueDocNumber.Value, Convert.ToString(Session["ccode"]));
            }
            objclsLREntry.FillSurveyNoByCensesCode(hfDatabaseName.Value, hfschemaname.Value, hfvillageccode.Value, txtSurveyNoROR.Text.Trim(), gvAllPin);
            pnlPindown.Visible = true;
            lblpin1_8.Visible = true;
            //Session["tblRORParty"] = null;
            this.FilPartyDetails();
            btnSave.Enabled = true;
            btn712.Attributes.Remove("onclick");
        }
        catch (FormatException ex)
        {
            lblMessage.Text = "सर्व्हे क्रमांकउपलब्ध नाही!";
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

    #endregion
    protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            GridView1.PageIndex = e.NewPageIndex;
            objclsLREntry.FillPartyDetailsOnRISS(Convert.ToString(hfDatabaseName.Value), Convert.ToString(hfschemaname.Value), Convert.ToInt32(txtdocnumber.Text), Convert.ToInt32(txtdocyear.Text), GridView1, hfUniqueDocNumber.Value, Convert.ToString(Session["ccode"]));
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

    //protected void lbtnpreview1_Click(object sender, EventArgs e)
    //{
    //    if (txtdocnumber.Text != "" && checksinglemultipleflag == "S")
    //    {
    //        lbtnpreview1.Attributes.Add("onclick", "window.open('pgInputEntryPreview.aspx','List','status=no,toolbar=no,menubar=yes,resizable=yes,scrollbars=yes,width=900,height=600');");
    //        checksinglemultipleflag = "";
    //    }
    //    else if (txtdocnumber.Text != "" && checksinglemultipleflag == "M")
    //    {
    //        lbtnpreview1.Attributes.Add("onclick", "window.open('pgInputEntryPreviewMultiple.aspx','List','status=no,toolbar=no,menubar=yes,resizable=1,manimize:no,scrollbars=yes,width=900,height=600');");
    //        checksinglemultipleflag = "";
    //    }
    //}
    protected void grvPropertyDetails_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            grvPropertyDetails.PageIndex = e.NewPageIndex;
            ViewState["grdCount"] = objclsLREntry.FillPropertyDocumentInfo(Convert.ToString(hfDatabaseName.Value), Convert.ToString(hfschemaname.Value), Convert.ToInt32(txtdocyear.Text), Convert.ToInt32(txtdocnumber.Text.Trim()), grvPropertyDetails, hfUniqueDocNumber.Value, Convert.ToString(Session["ccode"]));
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

    #region " [[[userDefin Funcation]]]"
    protected void CreateTable(DataTable dt)
    {
        dt.Columns.Clear();
        dt.Columns.Add("propertySrno");
        dt.Columns.Add("lr_newattributevalue");
        dt.Columns.Add("hector");
        dt.Columns.Add("aar");
        dt.Columns.Add("sqm");
        ViewState["tblPropery"] = dt;


    }

    #endregion

    //protected void ddlMutType_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    txtOtherInfo.Focus();
    //}

    protected void btnhelp_Click(object sender, EventArgs e)
    {
        Response.Write("<script language='javascript'>window.open('Help/तहसील मेनू.htm'); </Script>");
    }
    protected void btbprt_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            Session["ctrl"] = printPanel;
            ClientScript.RegisterStartupScript(this.GetType(), "onclick", "<script language=javascript>window.open('Print.aspx','PrintMe');</script>");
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
    protected void btnBack_Click1(object sender, EventArgs e)
    {
        pnlSelectRegDoc.Visible = true; pnlShowSelectedDoc.Visible = false;
        btnBack.Visible = false;
    }
    protected void btn712_Click(object sender, EventArgs e)
    {
        string popupwindow = "<script language='javascript'>window.open('repo_pg712_view.aspx'); </Script>";
        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupwindow);
    }
    protected void rbYes_CheckedChanged(object sender, EventArgs e)
    {
        //Session["IsSigned"] = "True";       
        //pnl1.Visible = false;
        //printPanel.Visible = true;

    }
    protected void RadioButton1_CheckedChanged(object sender, EventArgs e)
    {
        //Session["IsSigned"] = "False";
        //pnl1.Visible = false;
        //printPanel.Visible = true;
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

    #region[--User Defined Function--]
    public void setSROName()
    {
        this.createNewTable(dtNameDetail, "sromname,srocode", 2);
        dssrocode = obj.funReturnDataSet(hfDatabaseName.Value, hfschemaname.Value + ".tblinputentry", "distinct loginid", "", "");

        if (dssrocode != null && dssrocode.Tables[0].Rows.Count > 0)
        {
            foreach (DataRow dr in dssrocode.Tables[0].Rows)
            {
                hfSroId.Value = Convert.ToString(dr["loginid"]);
                dssroName = obj.funReturnDataSet("rcis_uni.sromaster", "sromname,srocode", "srocode='" + Convert.ToString(dr["loginid"]) + "'", "");
                if (dssroName != null && dssroName.Tables[0].Rows.Count > 0)
                {
                    DataRow drNew = dtNameDetail.NewRow();
                    drNew["sromname"] = dssroName.Tables[0].Rows[0]["sromname"];
                    drNew["srocode"] = dssroName.Tables[0].Rows[0]["srocode"];
                    dtNameDetail.Rows.Add(drNew);
                }

            }
            dtNameDetail.AcceptChanges();
        }
    }

    #endregion
    protected void btnSelect_Click(object sender, EventArgs e)
    {
        int rno = 0;

        int rowcount = grvPropertyDetails.Rows.Count;

        while (rowcount > 0)
        {
            if (grvPropertyDetails.Rows[rno].RowType == DataControlRowType.DataRow)
            {
                try
                {
                    btnSave.Enabled = true;
                    txtSurveyNoROR.Enabled = true;
                    grvPropertyDetails.Rows[rno].BackColor = Color.LightPink;
                    lblpin1_10.Text = ((Label)grvPropertyDetails.Rows[rno].FindControl("lblLRAttributeValue1")).Text;
                    txtSurveyNoSRO.Text = ((Label)grvPropertyDetails.Rows[rno].FindControl("lblSROAttributeValue1")).Text;
                    Label lblHector = ((Label)grvPropertyDetails.Rows[rno].FindControl("lblHector"));
                    //Label lblArc = ((Label)grvPropertyDetails.Rows[e.NewSelectedIndex].FindControl("lblArc"));
                    //Label lblSqMe = ((Label)grvPropertyDetails.Rows[e.NewSelectedIndex].FindControl("lblSqMe"));
                    txtSurveyNoROR.Text = lblpin1_10.Text;


                    string pinConcat = obj.funReturnSingleValue(hfDatabaseName.Value, hfschemaname.Value + ".form7", "pin||'#'||pin1||'#'||pin2||'#'||pin3||'#'||pin4||'#'||pin5||'#'||pin6||'#'||pin7||'#'||pin8", "ccode='" + hfvillageccode.Value + "' and rtrim(pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6||'/'||pin7||'/'||pin8,'/')='" + txtSurveyNoSRO.Text + "'", "");

                    if (pinConcat == "")
                    {
                        objclsedit.funUpdateValueSevarthID(hfDatabaseName.Value, hfschemaname.Value + ".tblinputentry", "village_code='R'", "censuscode='" + hfvillageccode.Value + "' and documentnumber=" + Convert.ToInt32(txtdocnumber.Text.Trim()) + " and docyear=" + Convert.ToInt32(txtdocyear.Text) + " and uniquedocnumber='" + hfUniqueDocNumber.Value + "'", Convert.ToString(Session["UserName"]));
                        string popupScript = "<script language='javascript'>alert('माहिती उपलब्ध नाही.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        return;
                    }
                    string[] arr = pinConcat.Split('#');
                    for (int i = 0; i < 8; i++)
                    {
                        if (i > 0)
                        {
                            Session["pin" + i] = arr[i];
                        }
                        else
                        {
                            Session["pin"] = arr[0];
                        }
                    }

                    //for (int i = arr.Length; i < 9; i++)
                    //{
                    //    if (i > 0)
                    //    {
                    //        Session["pin" + i] = "";
                    //    }

                    //}

                    Session["gaon"] = hfvillageccode.Value;
                    Session["vcode"] = hfvillageccode.Value;
                    Session["strSurvey"] = lblpin1_10.Text;
                    Session["reportType"] = "HTML";

                    string[] allpins = pinConcat.Split('#');

                    DataTable dtpins = new DataTable();

                    dtpins.Columns.Add("pin", typeof(string));
                    dtpins.Columns.Add("pin1", typeof(string));
                    dtpins.Columns.Add("pin2", typeof(string));
                    dtpins.Columns.Add("pin3", typeof(string));
                    dtpins.Columns.Add("pin4", typeof(string));
                    dtpins.Columns.Add("pin5", typeof(string));
                    dtpins.Columns.Add("pin6", typeof(string));
                    dtpins.Columns.Add("pin7", typeof(string));
                    dtpins.Columns.Add("pin8", typeof(string));

                    DataRow dritem = dtpins.NewRow();

                    for (int i = 0; i < allpins.Length; i++)
                    {
                        if (i == 0)
                        {
                            dritem["pin"] = allpins[i];
                        }
                        else
                        {
                            dritem["pin" + i] = allpins[i];
                        }
                    }

                    dtpins.Rows.Add(dritem);
                    dtpins.AcceptChanges();

                    string AllCheck = objclsLREntry.funReturnAllChecks(hfDatabaseName.Value, hfschemaname.Value, dtpins, hfvillageccode.Value, Convert.ToInt32(txtdocnumber.Text.Trim()), Convert.ToInt32(txtdocyear.Text), Convert.ToString(Session["pin"]), Convert.ToString(Session["pin1"]), Convert.ToString(Session["pin2"]), Convert.ToString(Session["pin3"]), Convert.ToString(Session["pin4"]), Convert.ToString(Session["pin5"]), Convert.ToString(Session["pin6"]), Convert.ToString(Session["pin7"]), Convert.ToString(Session["pin8"]), hfUniqueDocNumber.Value);
                    if (AllCheck != "0")
                    {
                        string _connectionString1 = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val); ;
                        using (DbConnection connection = new NpgsqlConnection(_connectionString1))
                        {
                            connection.Open();
                            DbTransaction dbTransaction;
                            using (dbTransaction = connection.BeginTransaction())
                            {
                                DbCommand dbCommand;
                                using (dbCommand = connection.CreateCommand())
                                {
                                    try
                                    {
                                        objclsedit.funUpdateValueSevarthID(hfDatabaseName.Value, hfschemaname.Value + ".tblinputentry", "village_code='R'", "censuscode='" + hfvillageccode.Value + "' and documentnumber=" + Convert.ToInt32(txtdocnumber.Text.Trim()) + " and docyear=" + Convert.ToInt32(txtdocyear.Text) + " and uniquedocnumber='" + hfUniqueDocNumber.Value + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                        string popupScript = "<script language='javascript'>alert('" + AllCheck + "');</script>";

                                        objclsedit.funDeleteRecord(hfDatabaseName.Value, hfschemaname.Value + ".tbldeletesrodoc_summary", "ccode='" + hfvillageccode.Value + "' and documentnumber=" + Convert.ToInt32(txtdocnumber.Text.Trim()) + " and docyear=" + Convert.ToInt32(txtdocyear.Text) + " ", ref dbCommand);
                                        objclscf.funDeleteRecord("rcis_uni.tbldeletesrodoc_summary", "ccode='" + hfvillageccode.Value + "' and documentnumber=" + Convert.ToInt32(txtdocnumber.Text.Trim()) + " and docyear=" + Convert.ToInt32(txtdocyear.Text) + " ");

                                        if ((popupScript.EndsWith("या दस्तावर  सर्वे क्रं /गट क्रं  उपलब्ध नसल्यामुळे  हा दस्त योग्य नसल्यास नष्ट करून अनोंदणीकृत फेफाराद्वारे या दस्ताची नोंद घेणे उचित ठरेल.टीप :-हा दस्त सहदुय्यम निबंधकाकडून चुकीची माहिती आलेले दस्त नष्ट करणे पर्याय मधून नष्ट करता येईल.")))
                                        {
                                            objclsedit.funInserSingleValue(hfDatabaseName.Value, hfschemaname.Value + ".tbldeletesrodoc_summary", "documentnumber, docyear, mut_type, ccode, case_id, mci", "" + Convert.ToInt32(txtdocnumber.Text.Trim()) + ", " + Convert.ToInt32(txtdocyear.Text) + "," + Convert.ToString(Session["muttypeforarticle"]) + ",'" + hfvillageccode.Value.ToString() + "',1,'" + Convert.ToString(Session["UserName"]) + "'", ref dbCommand);
                                            objclsedit.funInserSingleRecord("rcis_uni.tbldeletesrodoc_summary", "district_code, taluka_code,documentnumber, docyear, mut_type, ccode, case_id, mci", "'" + Session["DistCode"].ToString() + "','" + Session["TalukaCode"].ToString() + "'," + Convert.ToInt32(txtdocnumber.Text.Trim()) + ", " + Convert.ToInt32(txtdocyear.Text) + "," + Convert.ToString(Session["muttypeforarticle"]) + ",'" + hfvillageccode.Value.ToString() + "',1,'" + Convert.ToString(Session["UserName"]) + "'");


                                        }
                                        else
                                        {
                                            objclsedit.funInserSingleValue(hfDatabaseName.Value, hfschemaname.Value + ".tbldeletesrodoc_summary", "documentnumber, docyear, mut_type, ccode, case_id, mci", "" + Convert.ToInt32(txtdocnumber.Text.Trim()) + ", " + Convert.ToInt32(txtdocyear.Text) + "," + Convert.ToString(Session["muttypeforarticle"]) + ",'" + hfvillageccode.Value.ToString() + "',4,'" + Convert.ToString(Session["UserName"]) + "'", ref dbCommand);
                                            objclsedit.funInserSingleRecord("rcis_uni.tbldeletesrodoc_summary", "district_code, taluka_code,documentnumber, docyear, mut_type, ccode, case_id, mci", "'" + Session["DistCode"].ToString() + "','" + Session["TalukaCode"].ToString() + "'," + Convert.ToInt32(txtdocnumber.Text.Trim()) + ", " + Convert.ToInt32(txtdocyear.Text) + "," + Convert.ToString(Session["muttypeforarticle"]) + ",'" + hfvillageccode.Value.ToString() + "',4,'" + Convert.ToString(Session["UserName"]) + "'");

                                        }
                                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                        dbTransaction.Commit();
                                        connection.Close();
                                        btnSave.Enabled = false;
                                        return;
                                    }
                                    catch (Exception ex)
                                    {
                                        dbTransaction.Rollback();
                                        connection.Close();
                                        ExceptionHandling excpt = new ExceptionHandling(); string error = "";
                                        if (Session["UserName"] != null)
                                            error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                                        else
                                            error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                                        string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
                                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                    }
                                }
                            }
                        }
                    }
                    //string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val);;
                    //using (DbConnection connection = new NpgsqlConnection(_connectionString))
                    //{
                    //    connection.Open();
                    //    DbTransaction dbTransaction;
                    //    using (dbTransaction = connection.BeginTransaction())
                    //    {
                    //        DbCommand dbCommand;
                    //        using (dbCommand = connection.CreateCommand())
                    //        {
                    //            dbCommand.Transaction = dbTransaction;
                    //            dbCommand.CommandType = CommandType.StoredProcedure;

                    //            #region[--Check Defined Share--]
                    //            DataSet dssellerdetails = obj.funReturnDataSet(hfDatabaseName.Value, hfschemaname.Value + ".tblinputentry as t1 join  " + hfschemaname.Value + ".tblpartydetails as t2  on t1.documentnumber=t2.documentnumber and t1.docyear=t2.docyear", "distinct t2.firstname,t2.middlename,t2.surname,'' as topan_name,t2.khata_no", "t1.censuscode='" + hfvillageccode.Value + "'   and t2.pins='" + txtSurveyNoROR.Text + "' and t2.partytype='S' and t2.documentnumber=" + Convert.ToInt32(txtdocnumber.Text.Trim()) + " and t2.docyear=" + Convert.ToInt32(txtdocyear.Text) + " and t1.uniquedocnumber='" + hfUniqueDocNumber.Value + "'", "");
                    //            foreach (DataRow drkh in dssellerdetails.Tables[0].Rows)
                    //            {
                    //                //Here we check the current document is in Define Share case
                    //                string defsharecnt = objclsLREntry.funReturnDefShare(hfDatabaseName.Value, hfschemaname.Value, hfvillageccode.Value, Convert.ToString(drkh["khata_no"]), Convert.ToInt32(txtdocnumber.Text.Trim()), Convert.ToInt32(txtdocyear.Text), Convert.ToString(Session["pin"]), Convert.ToString(Session["pin1"]), Convert.ToString(Session["pin2"]), Convert.ToString(Session["pin3"]), Convert.ToString(Session["pin4"]), Convert.ToString(Session["pin5"]), Convert.ToString(Session["pin6"]), Convert.ToString(Session["pin7"]), Convert.ToString(Session["pin8"]), txtSurveyNoSRO.Text, hfUniqueDocNumber.Value);
                    //                if (defsharecnt == "0")
                    //                {
                    //                    //Here we check this survey no and khata no is comes to secongd time and if any mutation is pending on this survey no and khata no then we are not allow to current document to procced.
                    //                    string pendingMut = objclsLREntry.funReturnDefSharemutNo(hfDatabaseName.Value, hfschemaname.Value, hfvillageccode.Value, Convert.ToString(drkh["khata_no"]), Convert.ToString(Session["pin"]), Convert.ToString(Session["pin1"]), Convert.ToString(Session["pin2"]), Convert.ToString(Session["pin3"]), Convert.ToString(Session["pin4"]), Convert.ToString(Session["pin5"]), Convert.ToString(Session["pin6"]), Convert.ToString(Session["pin7"]), Convert.ToString(Session["pin8"]));
                    //                    if (pendingMut != "0")
                    //                    {
                    //                        objclsedit.funUpdateValueSevarthID(hfDatabaseName.Value, hfschemaname.Value + ".tblinputentry", "village_code='R'", "censuscode='" + hfvillageccode.Value + "' and documentnumber=" + Convert.ToInt32(txtdocnumber.Text.Trim()) + " and docyear=" + Convert.ToInt32(txtdocyear.Text) + " and uniquedocnumber='" + hfUniqueDocNumber.Value + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                    //                        // objclsedit.funUpdateValueSevarthID(hfDatabaseName.Value, hfschemaname.Value + ".tblinputentry", "village_code='R'", "censuscode='" + hfvillageccode.Value + "' and documentnumber=" + Convert.ToInt32(txtdocnumber.Text.Trim()) + " and docyear=" + Convert.ToInt32(txtdocyear.Text), Convert.ToString(Session["UserName"]));

                    //                        //New Code  For  Delete Incomplete SRO Documents
                    //                        objclsedit.funDeleteRecord(hfDatabaseName.Value, hfschemaname.Value + ".tbldeletesrodoc_summary", "ccode='" + hfvillageccode.Value + "' and documentnumber=" + Convert.ToInt32(txtdocnumber.Text.Trim()) + " and docyear=" + Convert.ToInt32(txtdocyear.Text), ref dbCommand);
                    //                        objclscf.funDeleteRecord("rcis_uni.tbldeletesrodoc_summary", "ccode='" + hfvillageccode.Value + "' and documentnumber=" + Convert.ToInt32(txtdocnumber.Text.Trim()) + " and docyear=" + Convert.ToInt32(txtdocyear.Text));

                    //                        objclsedit.funInserSingleValue(hfDatabaseName.Value, hfschemaname.Value + ".tbldeletesrodoc_summary", "documentnumber, docyear, mut_type, ccode, case_id, mci", "" + Convert.ToInt32(txtdocnumber.Text.Trim()) + ", " + Convert.ToInt32(txtdocyear.Text) + "," + Convert.ToString(Session["muttypeforarticle"]) + ",'" + hfvillageccode.Value.ToString() + "',7,'" + Convert.ToString(Session["UserName"]) + "'", ref  dbCommand);
                    //                        objclsedit.funInserSingleRecord("rcis_uni.tbldeletesrodoc_summary", "district_code, taluka_code,documentnumber, docyear, mut_type, ccode, case_id, mci", "'" + Session["DistCode"].ToString() + "','" + Session["TalukaCode"].ToString() + "'," + Convert.ToInt32(txtdocnumber.Text.Trim()) + ", " + Convert.ToInt32(txtdocyear.Text) + "," + Convert.ToString(Session["muttypeforarticle"]) + ",'" + hfvillageccode.Value.ToString() + "',7,'" + Convert.ToString(Session["UserName"]) + "'");
                    //                        //End New Code  For  Delete Incomplete SRO Documents
                    //                        dbTransaction.Commit();
                    //                        string popupScript = "<script language='javascript'>alert('सदर खाते क्रमांक हा सामाईक खाते प्रकारात असून याची विक्री हिस्सा नमूद होत असल्यामुळे  व " + pendingMut + " प्रलंबित फेरफार असल्यामुळे नवीन नोंद घेता येणार नाही.टीप :-हा दस्त सहदुय्यम निबंधकाकडून चुकीची माहिती आलेले दस्त नष्ट करणे पर्याय मधून नष्ट करता येईल.');</script>";
                    //                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    //                        btnSave.Enabled = false;

                    //                        return;
                    //                    }

                    //                    ////Here We check if one kharedi mutation is certified on this survey no and khata no then the khata no of this transation not availble in form7_khata and then we provide the message to user Take this mutation by Non Register.
                    //                    //DataSet dssellernames = obj.funReturnDataSet(hfDatabaseName.Value, hfschemaname.Value + ".tblinputentry as t1 join  " + hfschemaname.Value + ".tblpartydetails as t2  on t1.documentnumber=t2.documentnumber and t1.docyear=t2.docyear", "distinct t2.firstname,t2.middlename,t2.surname,'' as topan_name,t2.khata_no", "t1.censuscode='" + hfvillageccode.Value + "'   and t2.pins='" + txtSurveyNoROR.Text + "' and t2.partytype='S' and t2.documentnumber=" + Convert.ToInt32(txtdocnumber.Text.Trim()) + " and t2.docyear=" + Convert.ToInt32(txtdocyear.Text), "");
                    //                    //foreach (DataRow drnames in dssellernames.Tables[0].Rows)
                    //                    //{
                    //                    //    string khNo = "";
                    //                    //    khNo = obj.funReturnSingleValue(hfDatabaseName.Value, hfschemaname.Value + ".form7_khata", "distinct khata_no", "ccode='" + hfvillageccode.Value + "' and khata_no='" + Convert.ToString(drnames["khata_no"]) + "' and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "' and fname='" + Convert.ToString(drnames["firstname"]) + "' and mname='" + Convert.ToString(drnames["middlename"]) + "' and lname='" + Convert.ToString(drnames["surname"]) + "' and marked<>'Y' and mut_no<" + Convert.ToInt64(Session["imaginary_mutno"]) + "", "");
                    //                    //    if (khNo == "")
                    //                    //    {
                    //                    //        string popupScript = "<script language='javascript'>alert('सदर खातेदाराचे खात्यावर या अगोदर फेरफार होऊन सदर खातेदाराचे या सामाईक खात्यामधून वेगळे नवीन खाते तयार झाले आहे किंवा सदर खातेदाराचे नाव या खात्या मध्ये उपलब्ध नाही  तथापि हा फेरफार घेण्यासाठी जुन्या खात्यानुसार फेरफार घेत येणार नाही. टीप : अनोंदणीकृत फेफाराद्वारे या दस्ताची नोंद घेणे उचित ठरेल.');</script>";
                    //                    //        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    //                    //        btnSave.Enabled = false;
                    //                    //        return;
                    //                    //    }
                    //                    //}
                    //                }
                    //            }
                    //            // dbTransaction.Commit();
                    //        }
                    //    }
                    //    connection.Close();
                    //}
                    //   #endregion

                    #region[--check pralambit ferfar number--]
                    /*Dhaval-28-04-2016 Here we check the pending mutation number*/
                    string pending_mutations = obj.funCheckMutationOnSurveyReg(hfDatabaseName.Value, hfschemaname.Value, dtpins, hfvillageccode.Value, Convert.ToInt32(txtdocnumber.Text.Trim()), Convert.ToInt32(txtdocyear.Text), hfUniqueDocNumber.Value);
                    /*Dhaval-28-04-2016 Here we check therestrict survey number as per requirement*/
                    string restricted_types = obj.funCheckSurveyType(hfDatabaseName.Value, hfschemaname.Value, dtpins, hfvillageccode.Value);

                    // if (restricted_types == "Bogvatdar2Land")
                    // {
                    //string popupScript = "alert('सदर सर्वे हा भोगवटदार वर्ग - २ असून सदर सर्वे वर फेरफार घेण्यासाठी जिल्हा अधिकारी किंवा त्यांचे प्रतिनिधी यांची पुर्व परवानगी  असणे आवश्यक आहे याची नोंद घ्यावी.');";
                    //ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    // }
                    // else if (restricted_types == "1cBlocked")
                    // {
                    //string popupScript = "alert('सदर सर्वे हा प्रतिबंधित सत्ताप्रकारामधील असून सदर सर्वे क्रमांक/ गट क्रमांक वर फेरफार घेण्यासाठी संबंधित सक्षम अधिकाऱ्यांचा आदेश असणे आवश्यक आहे याची नोंद घ्यावी.');";
                    //ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    //}
                    // else if (restricted_types == "GovernmentLand")
                    if (restricted_types == "GovernmentLand")
                    {
                        string popupScript = "<script language='javascript'>alert('सदर सर्वे क्रमांक/ गट क्रमांक हा सरकारी असून सदर सर्वे क्रमांक/ गट क्रमांक वर फेरफार घेता येणार नाही.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        objclsedit.funUpdateValueSevarthID(hfDatabaseName.Value, hfschemaname.Value + ".tblinputentry", "village_code='R'", "censuscode='" + hfvillageccode.Value + "' and documentnumber=" + Convert.ToInt32(txtdocnumber.Text.Trim()) + " and docyear=" + Convert.ToInt32(txtdocyear.Text) + " and uniquedocnumber='" + hfUniqueDocNumber.Value + "'", Convert.ToString(Session["UserName"]));

                        btnSave.Enabled = false;
                        return;
                    }
                    if (pending_mutations.Contains("X"))
                    {
                        string mutation_list = "";
                        string[] arr1;
                        arr1 = new string[pending_mutations.Split('#').Length];
                        arr1 = pending_mutations.Split('#');

                        for (int i = 0; i < pending_mutations.Split('#').Length - 1; i++)
                        {
                            mutation_list += arr1[i];
                        }
                        mutation_list.TrimEnd(' ');
                        mutation_list.TrimEnd(',');

                        string popupScript = "<script language='javascript'>alert('सदर सर्वे क्रमांकावर " + mutation_list + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        btnSave.Enabled = false;
                        obj.funInsertValueSevarthID(hfDatabaseName.Value, hfschemaname.Value + ".tbl_pending_mut_no_on_document", "loginid, documentnumber, docyear, pending_mut_no, ccode, uniquedocnumber", "'" + hfSroId.Value + "','" + txtdocnumber.Text.Trim() + "','" + txtdocyear.Text + "','" + Regex.Replace(pending_mutations, "[^0-9]+", String.Empty) + "','" + hfvillageccode.Value.ToString() + "','" + hfUniqueDocNumber.Value + "'", Convert.ToString(Session["UserName"]));

                        return;
                    }

                    else if (pending_mutations.Contains("W"))
                    {
                        string mutation_list = "";
                        string[] arr1;
                        arr1 = new string[pending_mutations.Split('#').Length];
                        arr1 = pending_mutations.Split('#');

                        for (int i = 0; i < pending_mutations.Split('#').Length - 1; i++)
                        {
                            mutation_list += arr1[i];
                        }
                        mutation_list.TrimEnd(' ');
                        mutation_list.TrimEnd(',');

                        string popupScript = "<script language='javascript'>alert('सदर सर्वे क्रमांकावर " + mutation_list + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        btnSave.Enabled = false;
                        obj.funInsertValueSevarthID(hfDatabaseName.Value, hfschemaname.Value + ".tbl_pending_mut_no_on_document", "loginid, documentnumber, docyear, pending_mut_no, ccode, uniquedocnumber", "'" + hfSroId.Value + "','" + txtdocnumber.Text.Trim() + "','" + txtdocyear.Text + "','" + Regex.Replace(pending_mutations, "[^0-9]+", String.Empty) + "','" + hfvillageccode.Value.ToString() + "','" + hfUniqueDocNumber.Value + "'", Convert.ToString(Session["UserName"]));

                        return;
                    }
                    // else if (pending_mutations == "T")
                    // {
                    //     string popupScript = "alert('सदर सर्वे क्रमांकावर प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');";
                    //     ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                    //     return;
                    //}                

                    else if (pending_mutations != "0")
                    {
                        DataSet dssellerinfo = obj.funReturnDataSet(hfDatabaseName.Value, hfschemaname.Value + ".tblinputentry as t1 join  " + hfschemaname.Value + ".tblpartydetails as t2  on t1.documentnumber=t2.documentnumber and t1.docyear=t2.docyear and t1.uniquedocnumber=t2.uniquedocnumber", "distinct t2.firstname,t2.middlename,t2.surname,'' as topan_name,t2.khata_no", "t1.censuscode='" + hfvillageccode.Value + "'   and t2.pins='" + txtSurveyNoROR.Text + "' and t2.partytype='S' and t1.uniquedocnumber='" + hfUniqueDocNumber.Value + "'", "");

                        string pending = "";
                        foreach (DataRow drnames in dssellerinfo.Tables[0].Rows)
                        {
                            string lbl_khatano1 = "", lbl_fname1 = "", lbl_mname1 = "", lbl_lname1 = "", lbl_topan_name1 = "";

                            lbl_khatano1 = Convert.ToString(drnames["khata_no"]);
                            lbl_fname1 = Convert.ToString(drnames["firstname"]);
                            lbl_mname1 = Convert.ToString(drnames["middlename"]);
                            lbl_lname1 = Convert.ToString(drnames["surname"]);
                            lbl_topan_name1 = Convert.ToString(drnames["topan_name"]);

                            pending = obj.funCheckMutationOnSurveyKharediReg(hfDatabaseName.Value, hfschemaname.Value, hfvillageccode.Value, Convert.ToString(Session["pin"]), Convert.ToString(Session["pin1"]), Convert.ToString(Session["pin2"]), Convert.ToString(Session["pin3"]), Convert.ToString(Session["pin4"]), Convert.ToString(Session["pin5"]), Convert.ToString(Session["pin6"]), Convert.ToString(Session["pin7"]), Convert.ToString(Session["pin8"]), lbl_khatano1, lbl_fname1 + lbl_mname1 + lbl_lname1 + lbl_topan_name1, Convert.ToInt32(txtdocnumber.Text.Trim()), Convert.ToInt32(txtdocyear.Text), hfUniqueDocNumber.Value);
                            if (pending.Contains("Blocked") == true)
                            {
                                break;
                            }
                        }

                        if (pending != "")
                        {
                            if (pending.Contains("Blocked") == true)
                            {
                                string popupScript = "<script language='javascript'>alert('सदर सर्वे क्रमांकावर " + pending.Replace("Blocked", "") + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                btnSave.Enabled = false;
                                obj.funInsertValueSevarthID(hfDatabaseName.Value, hfschemaname.Value + ".tbl_pending_mut_no_on_document", "loginid, documentnumber, docyear, pending_mut_no, ccode, uniquedocnumber", "'" + hfSroId.Value + "','" + txtdocnumber.Text.Trim() + "','" + txtdocyear.Text + "','" + Regex.Replace(pending, "[^0-9]+", String.Empty) + "','" + hfvillageccode.Value.ToString() + "','" + hfUniqueDocNumber.Value + "'", Convert.ToString(Session["UserName"]));

                                return;
                            }
                            else
                            {
                                string popupScript = "<script language='javascript'>alert('सदर सर्वे क्रमांकावर " + pending + " प्रलंबित आहेत.तथापी पुढील प्रक्रिया करू शकतात.');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            }
                        }
                    }
                    #endregion

                    #region [---29-03-2014---]
                    try
                    {
                        string strCode = "";

                        string strPinString = "";//********25/08/2010 New Changes
                        string[] pins = pinConcat.Split('#');
                        string pin_cond = "pin='" + pins[0].ToString() + "' ";
                        strPinString = pins[0].ToString();
                        string pin = "", pin1 = "", pin2 = "", pin3 = "", pin4 = "", pin5 = "", pin6 = "", pin7 = "", pin8 = "";
                        for (int i = 1; i < pins.Length; i++)
                        {
                            pin_cond = pin_cond + " and pin" + i + "='" + pins[i].ToString() + "'";
                            strPinString = strPinString + "," + pins[i].ToString();
                        }


                        //pin_cond = pin_cond.Replace(" and", "");
                        //strPinString = strPinString.Replace(",", "");

                        hfAllPinIndex.Value = strPinString;
                        //ViewState["tblPropery"] = strPinString;

                        string strCondition = "ccode = '" + hfvillageccode.Value + "' AND ";
                        strCondition += pin_cond + " AND marked<>'Y'";


                        int flagchk = 0;
                        if (ViewState["tblPropery"] == null)
                        {
                            CreateTable(NewpropertyTable);
                        }
                        else
                        {
                            foreach (DataRow dr in ((DataTable)ViewState["tblPropery"]).Select("lr_newattributevalue ='" + pinConcat + "' and hector=" + lblHector.Text))
                            {
                                flagchk = 1;
                            }
                            NewpropertyTable = (DataTable)ViewState["tblPropery"];
                        }

                        if (flagchk != 1)
                        {
                            if (hfPropertytype.Value == "M")
                            {
                                Label lblselectedvalue = (Label)grvPropertyDetails.Rows[rno].FindControl("lblSelectValue");
                                lblselectedvalue.Text = lblpin1_10.Text;
                                Label lblpropertySrno = (Label)grvPropertyDetails.Rows[rno].FindControl("lblpropertySrno");
                                Drow = NewpropertyTable.NewRow();
                                Drow["propertySrno"] = lblpropertySrno.Text;
                                Drow["lr_newattributevalue"] = pinConcat;
                                Drow["hector"] = lblHector.Text;

                                NewpropertyTable.Rows.Add(Drow);

                                ViewState["tblPropery"] = ((DataTable)NewpropertyTable);
                            }
                        }

                        if (((DataTable)ViewState["tblRORParty"]) == null)
                            CreateTable();

                        NewRORParty = (DataTable)ViewState["tblRORParty"];
                        DataSet dsTemp1 = objclsLREntry.FillPartyDetailsOnSelectedPIN(hfDatabaseName.Value, hfschemaname.Value, lblpin1_10.Text, strCondition, gvPartyDetails);
                        if (NewRORParty.Rows.Count != 0)
                        {
                            DataTable dt = (DataTable)ViewState["ds_party_details"];
                            if (dsTemp1.Tables[0].Rows.Count > 0)
                            {
                                for (int i = 0; i < dt.Rows.Count; i++)
                                {
                                    foreach (DataRow dr in dsTemp1.Tables[0].Select("Fname='" + Convert.ToString(dt.Rows[i]["firstname"]) + "' and Mname='" + Convert.ToString(dt.Rows[i]["middlename"]) + "' and Lname='" + Convert.ToString(dt.Rows[i]["surname"]) + "'"))
                                    {
                                        NewRORParty.ImportRow(dr);
                                    }
                                }
                            }

                            //NewRORParty.Merge(dsTemp1.Tables[0]);

                            ViewState["tblRORParty"] = NewRORParty;

                            this.FilPartyDetails();
                        }
                        else
                        {
                            DataTable dt = (DataTable)ViewState["ds_party_details"];
                            if (dsTemp1.Tables[0].Rows.Count > 0)
                            {
                                for (int i = 0; i < dt.Rows.Count; i++)
                                {
                                    foreach (DataRow dr in dsTemp1.Tables[0].Select("Fname='" + Convert.ToString(dt.Rows[i]["firstname"]) + "' and Mname='" + Convert.ToString(dt.Rows[i]["middlename"]) + "' and Lname='" + Convert.ToString(dt.Rows[i]["surname"]) + "'"))
                                    {
                                        dsTemp1.Tables[0].Rows.Remove(dr);
                                        //dsTemp1.AcceptChanges();
                                    }
                                }
                                dsTemp1.AcceptChanges();
                            }
                            ViewState["tblRORParty"] = (DataTable)dsTemp1.Tables[0];
                            this.FilPartyDetails();
                        }
                        lblpin1_8.Visible = false;
                        lblpin1_9.Visible = true;
                        btn712.Visible = false;
                        pnlPindown.Visible = false;


                        // objclsLREntry.fundeleteRORDetails(hfDatabaseName.Value, hfschemaname.Value, Convert.ToString(Session["UserName"]), Convert.ToInt32(txtdocnumber.Text.Trim()), Convert.ToInt32(txtdocyear.Text), 0, hfAllPinIndex.Value, ref lblMessage, "S");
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
                    #endregion

                    pnlPindown.Visible = true;
                    lblpin1_8.Visible = true;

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

            rno++;
            rowcount--;
        }

    }
}