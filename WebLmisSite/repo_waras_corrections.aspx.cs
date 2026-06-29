using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Text.RegularExpressions;
using System.IO;
using NIC.WebLMISLibrary;
using System.Diagnostics;
using Npgsql;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel;
using System.Reflection;

public partial class repo_waras_corrections : System.Web.UI.Page
{
    DataTable NewPurTable = new DataTable("tblVars");
    DataTable NewVarsTable = new DataTable("tblnewVars");
    clsDateTime objClsDatetme = new clsDateTime();
    DataTable Dthaksod = new DataTable("tblhaksod");
    clsValidInput objvalidip = new clsValidInput();
    clsCommonFunction obj;
    ClsVarsInformation objClsVarsInformation;
    DataRow Drow;

    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();
        obj = new clsCommonFunction((clsUser)Session["User"]);
        objClsVarsInformation = new ClsVarsInformation((clsUser)Session["User"]);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

            ViewState["mut_no"] = 0;
            // and mr.waras_vfvi_no>mv.waras_pending_mut_no_cnt

            if (Convert.ToString(Session["ccode"]).Trim() == string.Empty)
            {
                string popupScript = "<script language='javascript'>alert('गाव निवडा');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }

           
                obj.funSetDropDownList(Convert.ToString(Session["DataBaseName"]), ref ddlmut_no, Convert.ToString(Session["SchemaName"]) + ".waras_vfvi_mutregister AS mr join " + Convert.ToString(Session["SchemaName"]) + ".m_village_census as mv on mr.ccode=mv.ccode join " + Convert.ToString(Session["SchemaName"]) + ".waras_vfvi_mut_kharedi as mk on mr.ccode=mk.ccode and mr.waras_vfvi_no=mk.waras_vfvi_no", "distinct mr.waras_vfvi_no,mr.waras_vfvi_no", "mr.ccode='" + Convert.ToString(Session["ccode"]) + "' and mr.mut_status_code=1  and mk.or_code4 in (0,1) and  mr.mut_no =0  and mr.waras_vfvi_no  in ( select waras_vfvi_no from  " + Convert.ToString(Session["SchemaName"]) + ".tbl_6c_casefiles WHERE ccode='" + Convert.ToString(Session["ccode"]) + "' and  talathi_remark<>'' and  document_upload_decl<> false and circle_remark<>'' and document_seen_status=true  )  ", "mr.waras_vfvi_no::int");




                Cache[Page.Request.FilePath + "page_heading"] = "गाव नमुना ६ क - वारसदारांची माहिती दुरुस्त करणे";
        }
    }
    protected void ddlmut_no_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            DataSet dsKhata = new DataSet();
            dsKhata = obj.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".waras_vfvi_mut_kharedi_buyer", "distinct usrno,fname,mname,lname,topan_name,buyer_age,buyer_relation,buyer_apk", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no='" + Convert.ToString(ddlmut_no.SelectedItem.Text) + "'", "");
            Session["tblVars"] = dsKhata.Tables[0];
            grvVars.DataSource = dsKhata.Tables[0].DefaultView;
            grvVars.DataBind();
            Session["allkhata"] = (DataTable)dsKhata.Tables[0];
            if (dsKhata != null && dsKhata.Tables.Count > 0)
            {
              
                btnsave.Enabled = true;
            }
            pnlWarasNames.Visible = true;
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
        }
    }
    protected void grvVars_RowDataBound(object sender, GridViewRowEventArgs e)
    {

    }
    protected void grvVars_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        try
        {
            // TextBox txtAno = (TextBox)grvVars.Rows[e.RowIndex].FindControl("txtAno");

            TextBox txtFirstName = (TextBox)grvVars.Rows[e.RowIndex].FindControl("txtFirstNameS");
            TextBox txtMiddleName = (TextBox)grvVars.Rows[e.RowIndex].FindControl("txtMiddleNameS");
            TextBox txtSurName = (TextBox)grvVars.Rows[e.RowIndex].FindControl("txtSurNameS");
            TextBox txtAddress = (TextBox)grvVars.Rows[e.RowIndex].FindControl("txtAddressS");
            TextBox txtPinCode = (TextBox)grvVars.Rows[e.RowIndex].FindControl("txtPinCodeS");
            TextBox txtArea = (TextBox)grvVars.Rows[e.RowIndex].FindControl("txtAreaS");
            TextBox txtPresent = (TextBox)grvVars.Rows[e.RowIndex].FindControl("txtPresentS");

            if (!objvalidip.IsValidInput("not special char", txtFirstName.Text) || !objvalidip.IsValidInput("not special char", txtMiddleName.Text) || !objvalidip.IsValidInput("not special char", txtSurName.Text) || !objvalidip.IsValidInput("not special char", txtAddress.Text) || !objvalidip.IsValidInput("not special char", txtPinCode.Text))
            {
                //string error = "माहिती  बरोबर भरा.";
                //string popupScript = "alert('" + error + "')";
                //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);

                lblMessagehow.Text = "माहिती  बरोबर भरा.";
            }
            else
            {


                // string strtxtAno = Regex.IsMatch(txtAno.Text, @"^[0-9०-९'.\s][0-9०-९'.\s]{1,2}$") ? String.Replace(txtAno.Text, "'", "''") : "Error";
                string strtxtFirstName = Regex.IsMatch(txtFirstName.Text, @"^[0-9०-९'.\s]{1,40}$") ? "Error" : txtFirstName.Text.Replace("'", "''");
                string strtxtMiddleName = Regex.IsMatch(txtMiddleName.Text, @"^[0-9०-९'.\s]{1,40}$") ? "Error" : txtMiddleName.Text.Replace("'", "''");
                string strtxtSurName = Regex.IsMatch(txtSurName.Text, @"^[0-9०-९'.\s]{1,40}$") ? "Error" : txtSurName.Text.Replace("'", "''");
                string strtxtAddress = "", strtxtPinCode = "", strtxtPresent = "", strtxtArea = "";
                if (txtAddress.Text.ToString() != "")
                {
                    strtxtAddress = Regex.IsMatch(txtAddress.Text, @"^[`|@#$%^&*{}~:<>?[]]{1,500}$") ? "Error" : txtAddress.Text.Replace("'", "''");
                }
                if (txtPinCode.Text.ToString() != "")
                {
                    strtxtPinCode = Regex.IsMatch(txtPinCode.Text, @"^\d{1,2}$") ? txtPinCode.Text.Replace("'", "''") : "Error";
                }
                if (txtArea.Text != "")
                {
                    strtxtArea = Regex.IsMatch(txtArea.Text, @"^[0-9०-९,.\s]{1,6}$") ? "Error" : txtArea.Text.Replace("'", "''");
                }
                if (txtPresent.Text != "")
                {
                    strtxtPresent = Regex.IsMatch(txtPresent.Text, @"^[0-9०-९,.\s]{1,12}$") ? txtPresent.Text.Replace("'", "''") : "Error";
                }
                //if (strtxtAno == "Error" || strtxtFirstName == "Error" || strtxtMiddleName == "Error" || strtxtSurName == "Error" || strtxtAddress == "Error" || strtxtPinCode == "Error" || strtxtArea == "Error")
                //{
                //    lblMessage.Enabled = true;
                //    lblMessage.Text = "माहिती  बरोबर भरा";
                //    return;
                //}
                if (strtxtFirstName == "Error" || strtxtMiddleName == "Error" || strtxtSurName == "Error" || strtxtAddress == "Error" || strtxtArea == "Error")
                {
                    lblMessage.Enabled = true;
                    lblMessage.Text = "माहिती  बरोबर भरा";
                    return;
                }


                if (hdfMutType.Value != "34" && hdfMutType.Value != "60" && hdfMutType.Value != "28" && hdfMutType.Value != "33")
                {
                    if (strtxtPinCode == "Error")
                    {
                        lblMessage.Enabled = true;
                        lblMessage.Text = "वय बरोबर भरा";
                        lblMessage.Visible = true;
                        return;
                    }
                    if (strtxtPinCode == "")
                    {
                        //string popupScript = "alert('योग्य वय भरा.')";
                        //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                        lblMessagehow.Text = "योग्य वय भरा.";
                        return;
                    }

                    if (strtxtArea.Length > 13 || strtxtArea.Length == 0)
                    {
                        //string popupScript = "alert('योग्य नाते भरा.')";
                        //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                        lblMessagehow.Text = "योग्य नाते भरा.";
                        return;
                    }
                }

                grvVars.EditIndex = -1;

                if (Session["tblVars"] != null)
                {

                    NewPurTable = ((DataTable)Session["tblVars"]);
                }

                if (Session["purindex"] == null)
                {
                    Drow = NewPurTable.Rows[0];
                }
                else
                {
                    Drow = NewPurTable.Rows[Convert.ToInt16(Session["purindex"])];
                }
                if (ViewState["usrno"] == null)
                {
                    Drow["usrno"] = 1;
                    ViewState["usrno"] = 1;
                }
                else
                {
                    Drow["usrno"] = ((int)ViewState["usrno"]) + 1;
                    ViewState["usrno"] = ((int)ViewState["usrno"]) + 1;
                }
                Drow["fname"] = strtxtFirstName;
                Drow["mname"] = strtxtMiddleName;
                Drow["lname"] = strtxtSurName;
                Drow["topan_name"] = strtxtAddress;
                Drow["buyer_age"] = strtxtPinCode;
                Drow["buyer_relation"] = strtxtArea;
                Drow["buyer_apk"] = strtxtPresent;
                Session["tblVars"] = (DataTable)NewPurTable;
                FilPartyDetails('P');
                Session["purindex"] = -1;

            }

        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            //string popupScript = "alert('" + error + "')";
            //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
            lblMessagehow.Text = error;
        }
    }
    protected void grvVars_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        try
        {
            grvVars.EditIndex = -1;
            Session["purindex"] = -1;
            FilPartyDetails('P');
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            //string popupScript = "alert('" + error + "')";
            //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
            lblMessagehow.Text = error;
        }
    }
    protected void grvVars_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            // TextBox txtNewAno = (TextBox)grvVars.FooterRow.FindControl("txtNewAnoS");

            TextBox txtNewFirstName = (TextBox)grvVars.FooterRow.FindControl("txtNewFirstNameS");
            TextBox txtNewMiddleName = (TextBox)grvVars.FooterRow.FindControl("txtNewMiddleNameS");
            TextBox txtNewSurName = (TextBox)grvVars.FooterRow.FindControl("txtNewSurNameS");
            TextBox txtNewAddress = (TextBox)grvVars.FooterRow.FindControl("txtNewAddressS");
            TextBox txtNewPinCode = (TextBox)grvVars.FooterRow.FindControl("txtNewPinCodeS");
            TextBox txtNewArea = (TextBox)grvVars.FooterRow.FindControl("txtNewAreaS");
            TextBox txtNewPresent = (TextBox)grvVars.FooterRow.FindControl("txtNewPresentS");
            //LinkButton btnSudharna = (LinkButton)grvVars.FooterRow.FindControl("LinkButton5");
            //LinkButton btnRadd = (LinkButton)grvVars.FooterRow.FindControl("LinkButton6");


            if (!objvalidip.IsValidInput("not special char", txtNewFirstName.Text) || !objvalidip.IsValidInput("not special char", txtNewMiddleName.Text) || !objvalidip.IsValidInput("not special char", txtNewSurName.Text) || !objvalidip.IsValidInput("not special char", txtNewAddress.Text) || !objvalidip.IsValidInput("not special char", txtNewPinCode.Text))
            {
                //string error = "माहिती  बरोबर भरा.";
                //string popupScript = "alert('" + error + "')";
                //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                lblMessagehow.Text = "माहिती बरोबर भरा.";
            }
            else
            {

                if (e.CommandName.Equals("New"))
                {
                    LinkButton btnNew = (LinkButton)grvVars.FooterRow.FindControl("LinkButton7");

                    if ((((DataTable)Session["tblVars"]) != null) && (((DataTable)Session["tblVars"]).Rows.Count == 1) && (hdfMutType.Value == "34" || hdfMutType.Value == "60"))
                    {
                        return;
                    }

                    if (btnNew.Text == "साठवा")
                    {
                        if (txtNewFirstName.Text == "")
                        {
                            lblMessage.Visible = true;
                            lblMessage.Text = "संपुर्ण माहिती भरा";
                            return;
                        }
                        // string strtxtAno = Regex.IsMatch(txtNewAno.Text, @"^[0-9०-९,.\s]{1,6}$") ? String.Replace(txtNewAno.Text, "'", "''") : "Error";
                        string strtxtNewFirstName = Regex.IsMatch(txtNewFirstName.Text, @"^[0-9०-९'.\s]{1,40}$") ? "Error" : txtNewFirstName.Text.Replace("'", "''");
                        string strtxtNewMiddleName = Regex.IsMatch(txtNewMiddleName.Text, @"^[0-9०-९'.\s]{1,40}$") ? "Error" : txtNewMiddleName.Text.Replace("'", "''");
                        string strtxtNewSurName = Regex.IsMatch(txtNewSurName.Text, @"^[0-9०-९'.\s]{1,40}$") ? "Error" : txtNewSurName.Text.Replace("'", "''");
                        string strtxtNewAddress = "", strtxtNewPinCode = "", strtxtNewPresent = "", strtxtNewArea = "";
                        if (txtNewAddress.Text.ToString() != "")
                        {
                            strtxtNewAddress = Regex.IsMatch(txtNewAddress.Text, @"^[`|@#$%^&*{}~:<>?[]]{1,500}$") ? "Error" : txtNewAddress.Text.Replace("'", "''");
                        }
                        if (txtNewPinCode.Text.ToString() != "")
                        {
                            strtxtNewPinCode = Regex.IsMatch(txtNewPinCode.Text, @"^\d{1,2}$") ? txtNewPinCode.Text.Replace("'", "''") : "Error";
                        }
                        if (txtNewArea.Text != "")
                        {
                            strtxtNewArea = Regex.IsMatch(txtNewArea.Text, @"^[0-9०-९,.\s]{1,12}$") ? "Error" : txtNewArea.Text.Replace("'", "''");
                        }
                        if (txtNewPresent.Text != "")
                        {
                            strtxtNewPresent = Regex.IsMatch(txtNewPresent.Text, @"^[0-9०-९,.\s]{1,6}$") ? txtNewPresent.Text.Replace("'", "''") : "Error";
                        }
                        //if (strtxtAno == "Error" || strtxtNewFirstName == "Error" || strtxtNewMiddleName == "Error" || strtxtNewSurName == "Error" || strtxtNewAddress == "Error" || strtxtNewPinCode == "Error" || strtxtNewArea == "Error")
                        //{
                        //    lblMessage.Text = "माहिती बरेबर भरा";
                        //    return;
                        //}
                        if (strtxtNewFirstName == "Error" || strtxtNewMiddleName == "Error" || strtxtNewSurName == "Error" || strtxtNewAddress == "Error" || strtxtNewArea == "Error")
                        {
                            lblMessage.Visible = true;
                            lblMessage.Text = "माहिती  बरोबर भरा";
                            return;
                        }
                        if (hdfMutType.Value != "34" && hdfMutType.Value != "60" && hdfMutType.Value != "28" && hdfMutType.Value != "33")
                        {
                            if (strtxtNewPinCode == "Error" || strtxtNewPinCode.Trim().Length == 0)
                            {
                                lblMessage.Visible = true;
                                lblMessage.Text = "योग्य वय भरा";
                                return;
                            }




                            if (txtNewArea.Text.Length > 13 || txtNewArea.Text.Length == 0)
                            {
                                //string popupScript = "alert('योग्य नाते भरा.')";
                                //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                                lblMessagehow.Text = "योग्य नाते भरा.";
                                return;
                            }
                        }

                        if (((DataTable)Session["tblVars"]) == null)
                            CreateTable('P', NewPurTable);
                        else
                            NewPurTable = ((DataTable)Session["tblVars"]);

                        //ddlVarsanumber.Items.Add(strtxtAno);


                        Drow = NewPurTable.NewRow();
                        if (ViewState["usrno"] == null)
                        {
                            Drow["usrno"] = 1;
                            ViewState["usrno"] = 1;
                        }
                        else
                        {
                            Drow["usrno"] = ((int)ViewState["usrno"]) + 1;
                            ViewState["usrno"] = ((int)ViewState["usrno"]) + 1;
                        }
                        Drow["fname"] = strtxtNewFirstName;
                        Drow["mname"] = strtxtNewMiddleName;
                        Drow["lname"] = strtxtNewSurName;
                        Drow["topan_name"] = strtxtNewAddress;
                        Drow["buyer_age"] = strtxtNewPinCode;
                        Drow["buyer_relation"] = strtxtNewArea;
                        Drow["buyer_apk"] = strtxtNewPresent;
                        NewPurTable.Rows.Add(Drow);

                        Session["tblVars"] = (DataTable)NewPurTable;
                        FilPartyDetails('P');



                        // txtNewAno.Visible = false;
                        txtNewFirstName.Visible = false;
                        txtNewMiddleName.Visible = false;
                        txtNewSurName.Visible = false;
                        txtNewAddress.Visible = false;
                        txtNewPinCode.Visible = false;
                        txtNewArea.Visible = false;
                        txtNewPresent.Visible = false;

                        btnNew.Text = "New";
                        lblMessage.Visible = false;



                    }
                    else
                    {
                        int maxCount = grvVars.Rows.Count;
                        maxCount = maxCount + 1;
                        // txtNewAno.Visible = true;
                        txtNewFirstName.Visible = true;
                        txtNewMiddleName.Visible = true;
                        txtNewSurName.Visible = true;
                        txtNewAddress.Visible = true;
                        txtNewPinCode.Visible = true;
                        txtNewPresent.Visible = true;
                        txtNewArea.Visible = true;
                        //RequiredFieldValidator rfvNewFirstName2 = (RequiredFieldValidator)grvVars.FooterRow.FindControl("rfvtxtNewFirstNameS2");

                        RequiredFieldValidator rfvNewFirstName = (RequiredFieldValidator)grvVars.FooterRow.FindControl("rfvtxtNewFirstNameS");
                        //   RequiredFieldValidator rfvNewMiddleName = (RequiredFieldValidator)grvVars.FooterRow.FindControl("rfvtxtNewMiddleNameS");
                        //  RequiredFieldValidator rfvNewSurName = (RequiredFieldValidator)grvVars.FooterRow.FindControl("rfvtxtNewSurNameS");
                        // RequiredFieldValidator rfvNewAddress = (RequiredFieldValidator)grvVars.FooterRow.FindControl("rfvtxtNewAddressS");
                        RequiredFieldValidator rfvNewPinCode = (RequiredFieldValidator)grvVars.FooterRow.FindControl("rfvtxtNewPinCodeS");
                        RequiredFieldValidator rfvNewArea = (RequiredFieldValidator)grvVars.FooterRow.FindControl("rfvtxtNewAreaS");
                        // RequiredFieldValidator rfvprsent = (RequiredFieldValidator)grvVars.FooterRow.FindControl("rfvtxtNewPresentS");

                        // rfvNewFirstName2.Enabled = true;
                        rfvNewFirstName.Enabled = true;
                        //   rfvNewMiddleName.Enabled = true;
                        //  rfvNewSurName.Enabled = true;
                        // rfvNewAddress.Enabled = true;
                        rfvNewPinCode.Enabled = true;
                        rfvNewArea.Enabled = true;
                        //rfvprsent.Enabled = true;
                        btnNew.Text = "साठवा";
                    }
                }
                else
                {
                    if (grvVars.Rows.Count == 1 && ((DataTable)(Session["tblVars"])).Rows.Count == 0)
                    {
                        //string popupScript = "alert('कृपया, नवीन या बटनावर क्लिक करा.')";
                        //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                        lblMessagehow.Text = "कृपया, नवीन या बटनावर क्लिक करा.";
                    }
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
            //string popupScript = "alert('" + error + "')";
            //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
            lblMessagehow.Text = error;
        }
    }
    protected void grvVars_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        try
        {
            if (((DataTable)Session["tblhaksod"]) == null)
                CreateTable('H', Dthaksod);
            else
            {
                NewPurTable = ((DataTable)Session["txtPresent"]);
                Dthaksod = (DataTable)Session["tblhaksod"];
            }


            Label lblAnoS = (Label)grvVars.Rows[e.RowIndex].FindControl("lblAnoS");
            Label lblPartyFNameS = (Label)grvVars.Rows[e.RowIndex].FindControl("lblPartyFNameS");
            Label lblPartyMNameS = (Label)grvVars.Rows[e.RowIndex].FindControl("lblPartyMNameS");
            Label lblPartyLNameS = (Label)grvVars.Rows[e.RowIndex].FindControl("lblPartyLNameS");
            Label Lbltopanname = (Label)grvVars.Rows[e.RowIndex].FindControl("Label18");
            Label txtPinCode = (Label)grvVars.Rows[e.RowIndex].FindControl("Label19");
            Label lblrelation = (Label)grvVars.Rows[e.RowIndex].FindControl("Label16");
            Label txtPresent = (Label)grvVars.Rows[e.RowIndex].FindControl("Label20");


            Drow = Dthaksod.NewRow();
            Drow["usrno"] = lblAnoS.Text;
            Drow["fname"] = lblPartyFNameS.Text;
            Drow["mname"] = lblPartyMNameS.Text;
            Drow["lname"] = lblPartyLNameS.Text;
            Drow["topan_name"] = Lbltopanname.Text;
            Drow["buyer_age"] = txtPinCode.Text;
            Drow["buyer_relation"] = lblrelation.Text;
            Drow["buyer_apk"] = txtPresent.Text;
            Dthaksod.Rows.Add(Drow);

            Session["Dthaksod"] = (DataTable)Dthaksod;

            if (Session["tblVars"] != null)
            {
                NewPurTable = ((DataTable)Session["tblVars"]);
            }

            if (NewPurTable != null && NewPurTable.Rows.Count > 0)
            {
                Drow = NewPurTable.Rows[e.RowIndex];
                NewPurTable.Rows.Remove(Drow);
                Session["tblVars"] = (DataTable)NewPurTable;
            }
            FilPartyDetails('P');


        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            //string popupScript = "alert('" + error + "')";
            //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
            lblMessagehow.Text = error;
        }
 
    }
    protected void grvVars_RowEditing(object sender, GridViewEditEventArgs e)
    {
        try
        {
            if (grvVars.Rows.Count >= 1 && ((DataTable)(Session["tblVars"])).Rows.Count > 0)
            {
                grvVars.EditIndex = e.NewEditIndex;
                FilPartyDetails('P');
                Session["purindex"] = e.NewEditIndex;
            }
            else
            {

            }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            //string popupScript = "alert('" + error + "')";
            //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
            lblMessagehow.Text = error;
        }
    }



    private void FilPartyDetails(char type)
    {
        //  lblMessage.Text = "";
        //customer.Fetch();

        if (type == 'P')
        {
            DataTable dtPurchaser = (DataTable)Session["tblVars"];
            if (dtPurchaser != null && dtPurchaser.Rows.Count > 0)
            {
                grvVars.DataSource = dtPurchaser;
                grvVars.DataBind();
            }
            else
            {
                dtPurchaser.Rows.Add(dtPurchaser.NewRow());
                grvVars.DataSource = dtPurchaser;
                grvVars.DataBind();
                if (dtPurchaser.Rows.Count == 1) dtPurchaser.Rows.RemoveAt(0);
            }
        }


    }

    protected void CreateTable(string type)
    {

        if (type == "grvVars")
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("usrno");
            dt.Columns.Add("fname");
            dt.Columns.Add("mname");
            dt.Columns.Add("lname");
            dt.Columns.Add("topan_name");
            dt.Columns.Add("buyer_age");
            dt.Columns.Add("buyer_relation");
            dt.Columns.Add("buyer_apk");

            Session["tblVars"] = dt;
            //Session["AddNewBuyersMKB"] = dt;
        }
        if (type == "dgvEffectareano")
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("khata_no");
            //dt.Columns.Add("pin1");
            //dt.Columns.Add("pin2");
            //dt.Columns.Add("pin3");
            //dt.Columns.Add("pin4");
            //dt.Columns.Add("pin5");
            //dt.Columns.Add("pin6");
            //dt.Columns.Add("pin7");
            //dt.Columns.Add("pin8");
            Session["allkhata"] = dt;
            //Session["AddNewBuyersMKB"] = dt;
        }
        // Session["dgvEffectareano"] = null;
    }

    protected void CreateTable(char type, DataTable dt)
    {
        dt.Columns.Clear();
        dt.Columns.Add("usrno");
        dt.Columns.Add("PartyNo");
        dt.Columns.Add("fname");
        dt.Columns.Add("mname");
        dt.Columns.Add("lname");
        dt.Columns.Add("topan_name");
        dt.Columns.Add("buyer_age");
        dt.Columns.Add("buyer_relation");
        dt.Columns.Add("buyer_apk");

        if (type == 'P')
            Session["tblVars"] = dt;
        if (type == 'H')
            Session["tblhaksod"] = dt;


    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
          string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val);;
                            //-------- transaction block on 15/11/2014 by Ar
                            using (System.Data.Common.DbConnection connection = new NpgsqlConnection(_connectionString))
                            {
                                connection.Open();
                                System.Data.Common.DbTransaction dbTransaction;
                                using (dbTransaction = connection.BeginTransaction())
                                {
                                    System.Data.Common.DbCommand dbCommand;
                                    using (dbCommand = connection.CreateCommand())
                                    {
                                        dbCommand.Transaction = dbTransaction;
                                        dbCommand.CommandType = CommandType.StoredProcedure;
                                        try
                                        {
                                            if (Request.Form["confirm_value"] != "notOk")
                                            {

                                                DataTable dtsurvey = new DataTable();
                                                dtsurvey = obj.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".waras_vfvi_mut_kharedi_buyer", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no='" + Convert.ToString(ddlmut_no.SelectedItem.Text) + "'", "");
                                                if (dtsurvey != null && dtsurvey.Rows.Count > 0)
                                                {
                                                    string name = "";
                                                    int k = 0;
                                                    obj.funDeleteRecordSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".waras_vfvi_mut_kharedi_buyer", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no='" + Convert.ToString(ddlmut_no.SelectedItem.Text) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                                    for (int i = 0; i < grvVars.Rows.Count; i++)
                                                    {
                                                        Label fname = (Label)grvVars.Rows[i].FindControl("lblPartyFNameS");
                                                        Label mname = (Label)grvVars.Rows[i].FindControl("lblPartyMNameS");
                                                        Label lname = (Label)grvVars.Rows[i].FindControl("lblPartyLNameS");
                                                        Label topan_name = (Label)grvVars.Rows[i].FindControl("Label18");
                                                        Label age = (Label)grvVars.Rows[i].FindControl("Label19");
                                                        Label relation = (Label)grvVars.Rows[i].FindControl("Label16");
                                                        Label apk = (Label)grvVars.Rows[i].FindControl("Label20");
                                                        Label usrno = (Label)grvVars.Rows[i].FindControl("lblAnoS");
                                                        k = i + 1;
                                                        name += "\n   " + k + ") " + fname.Text.ToString().Trim() + " " + mname.Text.ToString().Trim() + " " + lname.Text.ToString().Trim() + " " + topan_name.Text.ToString().Trim() + "  नाते : " + relation.Text.ToString().Trim() + " , वय :" + age.Text.ToString().Trim() + "  ";
                                                        for (int j = 0; j < dtsurvey.Rows.Count; j++)
                                                        {
                                                            obj.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".waras_vfvi_mut_kharedi_buyer", "ccode,waras_vfvi_no,fname,mname,lname,topan_name,buyer_age,buyer_relation,buyer_apk,usrno,buyer_doc_type1,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "'" + Convert.ToString(Session["ccode"]) + "','" + Convert.ToString(ddlmut_no.SelectedItem.Text) + "','" + Convert.ToString(fname.Text).Trim() + "' ,'" + Convert.ToString(mname.Text).Trim() + "' ,'" + Convert.ToString(lname.Text).Trim() + "' ,'" + Convert.ToString(topan_name.Text).Trim() + "' ,'" + Convert.ToString(age.Text).Trim() + "' ,'" + Convert.ToString(relation.Text).Trim() + "' ,'" + Convert.ToString(apk.Text).Trim() + "' ,'" + Convert.ToString(usrno.Text).Trim() + "','64','" + Convert.ToString(dtsurvey.Rows[j]["pin"]) + "' ,'" + Convert.ToString(dtsurvey.Rows[j]["pin1"]) + "','" + Convert.ToString(dtsurvey.Rows[j]["pin2"]) + "' ,'" + Convert.ToString(dtsurvey.Rows[j]["pin3"]) + "','" + Convert.ToString(dtsurvey.Rows[j]["pin4"]) + "','" + Convert.ToString(dtsurvey.Rows[j]["pin5"]) + "','" + Convert.ToString(dtsurvey.Rows[j]["pin6"]) + "','" + Convert.ToString(dtsurvey.Rows[j]["pin7"]) + "','" + Convert.ToString(dtsurvey.Rows[j]["pin8"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                                        }
                                                        
                                                    }
                                                    

                                                    string deal_text = obj.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".waras_vfvi_mut_deal", "distinct deal_text", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no='" + Convert.ToString(ddlmut_no.SelectedItem.Text) + "'", "");

                                                    string waras_deal_text = obj.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".waras_vfvi_mut_deal", "distinct waras_deal_text", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no='" + Convert.ToString(ddlmut_no.SelectedItem.Text) + "'", "");

                                                    ////string old_names = deal_text.ToString().Split('#')[1].TrimStart('\n');
                                                    ////string waras_old_names = waras_deal_text.ToString().Split('#')[3].TrimStart('\n');

                                                    ////deal_text.ToString().Replace(old_names, name);
                                                    ////waras_deal_text.ToString().Replace(waras_old_names, name);


                                                    deal_text = deal_text.ToString().Split('#')[0] +'#'+ name;
                                                    waras_deal_text = waras_deal_text.ToString().Split('#')[0] + '#' + waras_deal_text.ToString().Split('#')[1] + '#' + waras_deal_text.ToString().Split('#')[2] + '#'  + name;

                                                    obj.funUpdateMutTables(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".waras_vfvi_mut_deal", "deal_text='" + deal_text + "',waras_deal_text='" + waras_deal_text + "',deal_text_original_old='वारसदारांची माहिती दुरुस्त केली आहे.'", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no='" + Convert.ToString(ddlmut_no.SelectedItem.Text) + "'", ref dbCommand, Convert.ToString(Session["UserName"]));
                                                
                                                    
                                                    dbTransaction.Commit();
                                                    grvVars.DataSource = null;
                                                    grvVars.DataBind();
                                                    btnsave.Enabled = false;

                                                    string popupScript = "<script language='javascript'>alert('माहिती साठवली.');</script>";
                                                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);

                                                }

                                            }
                                            else
                                            {
                                                string popupScript = "<script language='javascript'>alert('कृपया, गाव नमुना ६ क - वारस नोंदवहीतील वारसदारांची माहिती दुरुस्त करुन साठवा करा.');</script>";
                                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                            }
                                        }

                                        catch (NpgsqlException x)
                                        {
                                            if (x.Code == "55P03")
                                            {
                                                // string popupscript = "alert('* सदर गावामध्ये अन्य वापरकर्त्याकडून काम सुरू आहे.' )";
                                                // ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupscript, true);
                                                lblMessagehow.Text = "* सदर गावामध्ये अन्य वापरकर्त्याकडून काम सुरू आहे.";
                                            }
                                            else
                                            {
                                                // string popupscript = "alert('" + x.Message.Replace("'", " ") + "' )";
                                                //  ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupscript, true);
                                                lblMessagehow.Text = x.Message.Replace("'", " ");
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
                                            //09/05/2017
                                            // obj.resetMutationFlag(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["ccode"]), "T");


                                            //string popupScript = "alert(' " + ex.Message.Replace("'", " ") + " ')";
                                            //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);

                                            lblMessagehow.Text = ex.Message.Replace("'", " ");
                                        }
                                    }
                                }
                                connection.Close();
                                //--------------------------
                            }
    }
}