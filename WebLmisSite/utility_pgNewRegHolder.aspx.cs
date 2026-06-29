using System;
using System.Data;
using System.Data.Common;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using NIC.WebLMISLibrary;
using Npgsql;
using NpgsqlTypes;
using System.Text.RegularExpressions;

public partial class pgNewRegHolder : System.Web.UI.Page
{
    #region
    DataSet dsNewBuyer = new DataSet();
    clscommonfun objclscommonfun ;
    clsCommonFunction objclscommon ;
    clscommonfunedit objclscommonedit ;
    string temp_khata_no = "";
    string temp_survey_no = "";
    int i21 = 0;
    #endregion

    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

         objclscommonfun = new clscommonfun((clsUser)Session["User"]);
         objclscommon = new clsCommonFunction((clsUser)Session["User"]);
         objclscommonedit = new clscommonfunedit((clsUser)Session["User"]);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            Page.MaintainScrollPositionOnPostBack = true;
            if (!Page.IsPostBack)
            {
               
                Session["NewkhataNo"] = null;
                string pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, ccode, val;
                pin = Session["pin"].ToString();
                pin1 = Session["pin1"].ToString();
                pin2 = Session["pin2"].ToString();
                pin3 = Session["pin3"].ToString();
                pin4 = Session["pin4"].ToString();
                pin5 = Session["pin5"].ToString();
                pin6 = Session["pin6"].ToString();
                pin7 = Session["pin7"].ToString();
                pin8 = Session["pin8"].ToString();
                ccode = Session["ccode"].ToString();
                val = Session["val"].ToString(); //mut_no
                Session["DatabaseName"] = Session["DataBaseName"].ToString();
                Session["SchemaName"] = Session["SchemaName"].ToString();

                int documentnumber = objclscommonfun.funReturnSingleValueInt(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".mutregister", "ref_no2", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + (string)Session["val"], "");
                dsNewBuyer = objclscommonfun.funReturnDataSet(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".tblpartydetails as t1 join " + Convert.ToString(Session["SchemaName"]) + ".tblinputentry as t2 on t1.documentnumber=t2.documentnumber and t1.docyear=t2.docyear and t1.srocode=t2.loginid", "*,'' as buyer_khata_type,'' as khata_type_No", "t2.mutationno=" + val + " and t2.censuscode = '" + ccode + "' and t1.partytype='P' and (t1.khata_no='0' or t1.khata_no like '%TKN%') and t2.documentnumber=" + documentnumber, "seller_khata_no,pins,khata_no");
                if (dsNewBuyer != null && dsNewBuyer.Tables[0].Rows.Count > 0)
                {
                    grdSellerPartDef.DataSource = dsNewBuyer.Tables[0];
                    grdSellerPartDef.DataBind();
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
    protected void rdbSellerPartDef_CheckedChanged(object sender, EventArgs e)
    {
        int rno = 0;

        int rowcount = grdSellerPartDef.Rows.Count;

        while (rowcount > 0)
        {
            RadioButton rd = (RadioButton)grdSellerPartDef.Rows[rno].FindControl("rdbSellerPartDef");

            //new change

            if (rd.Checked != true)
            {
                grdSellerPartDef.Rows[rno].Enabled = false;
            }
            else
            {
                grdSellerPartDef.Rows[rno].Enabled = true;
            }

            rno++;
            rowcount--;
        }
        if (hfSellerPartDefKno.Value == null || hfSellerPartDefKno.Value == "")
        {
            hfSellerPartDefKno.Value = "1";
            Session["rbbtn"] = hfSellerPartDefKno.Value;
        }
        else
        {
            hfSellerPartDefKno.Value = Convert.ToString((Convert.ToInt32(hfSellerPartDefKno.Value) + 1));
            Session["rbbtn"] = hfSellerPartDefKno.Value;
        }
    }
    protected void chkSellerPartDef_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            int rno = 0;
           
            int rowcount = grdSellerPartDef.Rows.Count;

            while (rowcount > 0)
            {
                CheckBox chk1 = (CheckBox)grdSellerPartDef.Rows[rno].FindControl("chkSellerPartDef");
                RadioButton rdb = (RadioButton)grdSellerPartDef.Rows[rno].FindControl("rdbSellerPartDef");
                TextBox txt_khata_no = (TextBox)grdSellerPartDef.Rows[rno].FindControl("lblkhatano");
                
                //new change

                if (chk1.Checked == true && chk1.Enabled==true)
                {
                    rdb.Enabled = false;
                    chk1.Enabled = false;
                    txt_khata_no.Enabled = true;
                }
                else
                {
                    txt_khata_no.Enabled = false;
                }

                if (rdb.Checked == false && chk1.Checked == true)
                {
                    grdSellerPartDef.Rows[rno].Enabled = false;
                }


                rno++;
                rowcount--;
            }


            GridViewRow gvr = ((GridViewRow)((Control)sender).Parent.Parent);
            int rowno = gvr.RowIndex;
            CheckBox chk = (CheckBox)gvr.FindControl("chkSellerPartDef");
            RadioButton rbchk = (RadioButton)gvr.FindControl("rdbSellerPartDef");
            if (rbchk.Checked)
            {
                if (chk != null & chk.Checked)
                {
                    Label lblColumn2 = (Label)gvr.FindControl("lblColumn2");
                    DropDownList dr = (DropDownList)gvr.FindControl("grd2text2");
                    objclscommonfun.funSetDropDownList((string)Session["DatabaseName"], ref dr, Session["SchemaName"] + ".m_khata_type", "khata_type,khata_description", "", "khata_type");
                }
            }
            else
            {
                if (Session["NewkhataNo"] == null || Convert.ToString(Session["NewkhataNo"]) == "")
                {
                    string popupScript = "<script language='javascript'>alert('नवीन ग्रुप तयार करणे या पर्यायावर क्लीक करा');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;
                }

                DropDownList dr = (DropDownList)gvr.FindControl("grd2text2");
                Label lblColumn2 = (Label)gvr.FindControl("lblColumn2");
                TextBox lblkhatano = (TextBox)gvr.FindControl("lblkhatano");
                Label lblkhata_type = (Label)gvr.FindControl("lblkhata_type");

                dr.Visible = false;
                lblkhatano.Visible = true;

                if (rowno > 0)
                {
                    TextBox txtBox = (TextBox)grdSellerPartDef.Rows[rowno - 1].FindControl("lblkhatano");
                    
                    lblColumn2.Text = Convert.ToString(Session["khataType"]);
                    lblkhatano.Text = txtBox.Text;
                    lblkhata_type.Text = Convert.ToString(Session["khataTypeNo"]);
                }
                else
                {

                    lblColumn2.Text = Convert.ToString(Session["khataType"]);
                    lblkhatano.Text = Convert.ToString(Session["NewkhataNo"]);
                    lblkhata_type.Text = Convert.ToString(Session["khataTypeNo"]);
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
    protected void dropselectedchange(object sender, EventArgs e)
    {
        int rno = 0;

        int rowcount = grdSellerPartDef.Rows.Count;

        while (rowcount > 0)
        {
            CheckBox chk1 = (CheckBox)grdSellerPartDef.Rows[rno].FindControl("chkSellerPartDef");

            RadioButton rdo1 = (RadioButton)grdSellerPartDef.Rows[rno].FindControl("rdbSellerPartDef");
          
            //new change

            if (chk1.Checked != true)
            {
                chk1.Enabled = true;
                rdo1.Enabled = true;
                grdSellerPartDef.Rows[rno].Enabled = true;
            }
            else
            {
                chk1.Enabled = false;
                rdo1.Enabled = false;
            }

            rno++;
            rowcount--;
        }
        GridViewRow gvr = ((GridViewRow)((Control)sender).Parent.Parent);
        DropDownList dr = (DropDownList)gvr.FindControl("grd2text2");

        Label lblColumn2 = (Label)gvr.FindControl("lblColumn2");
        Label lblkhata_type = (Label)gvr.FindControl("lblkhata_type");

        lblColumn2.Text = dr.SelectedItem.Text;
        lblkhata_type.Text = dr.SelectedItem.Value;

        Session["khataType"] = lblColumn2.Text;
        Session["khataTypeNo"] = lblkhata_type.Text;

        dr.Visible = false;
        btnsave.Enabled = true;
        RadioButton rb = (RadioButton)gvr.FindControl("rdbSellerPartDef");
        if (rb.Checked)
        {
            if (Convert.ToString(Session["rbbtn"]) == "1")
            {
                i21 = objclscommonfun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".holder_detail", "max( CAST(khata_no AS numeric)) as khata_no", "ccode = '" + Convert.ToString(Session["ccode"]) + "' and  khata_no not like '%TKN%'  and khata_no<>'500001'", "");
                TextBox lblkhatano = (TextBox)gvr.FindControl("lblkhatano");
                lblkhatano.Visible = true;
                int i23 = i21 + 1;
                lblkhatano.Text = Convert.ToString(i23);
                Session["NewkhataNo"] = i23;
                lblkhatano.Enabled = true;
            }
            else
            {
                TextBox lblkhatano = (TextBox)gvr.FindControl("lblkhatano");
                lblkhatano.Visible = true;
                int i22 = Convert.ToInt32(Session["NewkhataNo"]) + 1;
                lblkhatano.Text = Convert.ToString(i22);
                Session["NewkhataNo"] = i22;
                lblkhatano.Enabled = true;
            }
        }
    }

    public static DataTable GetSortedTable(DataTable dt, string sort)
    {
        dt.DefaultView.Sort = sort;
        return dt.DefaultView.ToTable();
    }
    protected void btnsave_Click(object sender, EventArgs e)
    {
        try
        {
            string pincase = "rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/')AS pins";//Aliased as pins 
            ViewState["pincase"] = pincase;
            string names = "";
            DataTable dtTemp = new DataTable();
            this.createTable(dtTemp, "censuscode,mutationno,documentnumber,docyear,firstname,middlename,surname,partytype,pins,nave_area,vikri_area,khata_no,seller_khata_no,seller_fname,seller_mname,seller_lname,seller_topan_name,nave_pot,vikri_pot,khata_type,seller_temp_khata_no");
            int flagDel = 0, usrno = 1, flagcomplete = 0,khata_no=0;


            foreach (GridViewRow gvRow in grdSellerPartDef.Rows)
            {
                Label lblpins = (Label)gvRow.FindControl("lblpins");
                Label lblfname = (Label)gvRow.FindControl("lblfname");
                Label lblmname = (Label)gvRow.FindControl("lblmname");
                Label lbllname = (Label)gvRow.FindControl("lbl_lname");
                TextBox lblkhatano = (TextBox)gvRow.FindControl("lblkhatano");
                Label lblseller_khata_no = (Label)gvRow.FindControl("lblseller_khata_no");
                Label lblkhata_type = (Label)gvRow.FindControl("lblkhata_type");
                Label lbldocumentnumer = (Label)gvRow.FindControl("lbldocumentnumer");
                Label lbldocyear = (Label)gvRow.FindControl("lbldocyear");
                Label lblcensuscodee = (Label)gvRow.FindControl("lblcensuscodee");
                Label lblmutationno = (Label)gvRow.FindControl("lblmutationno");
                Label lblpartytype = (Label)gvRow.FindControl("lblpartytype");
                Label lblnave_area = (Label)gvRow.FindControl("lblnave_area");
                Label lblvikri_area = (Label)gvRow.FindControl("lblvikri_area");
                Label lblseller_fname = (Label)gvRow.FindControl("lblseller_fname");
                Label lblseller_mname = (Label)gvRow.FindControl("lblseller_mname");
                Label lblseller_lname = (Label)gvRow.FindControl("lblseller_lname");
                Label lblseller_topan_name = (Label)gvRow.FindControl("lblseller_topan_name");
                Label lblnave_pot = (Label)gvRow.FindControl("lblnave_pot");
                Label lblvikri_pot = (Label)gvRow.FindControl("lblvikri_pot");
                Label lblseller_temp_khata_no = (Label)gvRow.FindControl("lblseller_temp_khata_no");


                DataRow drtemp = dtTemp.NewRow();
                drtemp["censuscode"] = Convert.ToString(lblcensuscodee.Text);
                drtemp["mutationno"] = Convert.ToString(lblmutationno.Text);
                drtemp["documentnumber"] = Convert.ToString(lbldocumentnumer.Text);
                drtemp["docyear"] = Convert.ToString(lbldocyear.Text);
                drtemp["firstname"] = Convert.ToString(lblfname.Text);
                drtemp["middlename"] = Convert.ToString(lblmname.Text);
                drtemp["surname"] = Convert.ToString(lbllname.Text);
                drtemp["partytype"] = Convert.ToString(lblpartytype.Text);
                drtemp["pins"] = Convert.ToString(lblpins.Text);
                drtemp["nave_area"] = Convert.ToString(lblnave_area.Text);
                drtemp["vikri_area"] = Convert.ToString(lblvikri_area.Text);
                drtemp["khata_no"] = Convert.ToString(lblkhatano.Text);
                drtemp["seller_khata_no"] = Convert.ToString(lblseller_khata_no.Text);
                drtemp["seller_fname"] = Convert.ToString(lblseller_fname.Text);
                drtemp["seller_mname"] = Convert.ToString(lblseller_mname.Text);
                drtemp["seller_lname"] = Convert.ToString(lblseller_lname.Text);
                drtemp["seller_topan_name"] = Convert.ToString(lblseller_topan_name.Text);
                drtemp["nave_pot"] = Convert.ToString(lblnave_pot.Text);
                drtemp["vikri_pot"] = Convert.ToString(lblvikri_pot.Text);
                drtemp["khata_type"] = Convert.ToString(lblkhata_type.Text);
                drtemp["seller_temp_khata_no"] = Convert.ToString(lblseller_temp_khata_no.Text);

                dtTemp.Rows.Add(drtemp);
                //dtTemp.AcceptChanges();
            }
            dtTemp.AcceptChanges();

            DataView view = new DataView(dtTemp);
            DataTable distinctkhataValues = view.ToTable(true, "khata_no");
            DataTable distinctKhataWithNamesValues = GetSortedTable(view.ToTable(true, "khata_no", "firstname", "middlename", "surname"), "khata_no,firstname,middlename,surname");
            string allnames = "";
            foreach (DataRow dr in distinctkhataValues.Rows)
            {
                allnames = "";
                foreach (DataRow dr_names in distinctKhataWithNamesValues.Select("khata_no='"+Convert.ToString(dr["khata_no"])+"'"))
                {
                    if (allnames == "")
                    {
                        allnames = Convert.ToString(dr_names["firstname"]) + " " + Convert.ToString(dr_names["middlename"]) + " " + Convert.ToString(dr_names["surname"]);
                    }
                    else
                    {
                        allnames +=", "+ Convert.ToString(dr_names["firstname"]) + " " + Convert.ToString(dr_names["middlename"]) + " " + Convert.ToString(dr_names["surname"]);
                    }
                }
                int a=objclscommonfun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".holder_detail", "count(*)", "ccode = '" + Convert.ToString(Session["ccode"]) + "' and  khata_no='" + Convert.ToString(dr["khata_no"]) + "'", "");
                if (a > 0)
                {
                    int verified_count = objclscommonfun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".holder_detail", "case when string_agg(fname||' '||mname||' '||lname,', '  ORDER BY fname,mname,lname)='" + allnames + "' then 1 else 0 end", "ccode = '" + Convert.ToString(Session["ccode"]) + "' and  khata_no='" + Convert.ToString(dr["khata_no"]) + "'", "");
                    if (verified_count == 0)
                    {
                        lblmsg.Visible = true;
                        lblmsg.Text = "भरलेल्या खाता क्रमांकावरील नावे  व सदर फेरफारावरील नावे ही वेगळी आहेत. कृपया योग्य खाता क्रमांक भरा.";
                        return;
                    }
                }
                else
                {
                    if (!int.TryParse(Convert.ToString(dr["khata_no"]), out khata_no))
                    {
                        lblmsg.Visible = true;
                        lblmsg.Text = "कृपया, योग्य खाता क्रमांक भरा. (" + Convert.ToString(dr["khata_no"]) + ")";
                        return;
                    }
                }
            }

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
                            if (dtTemp != null && dtTemp.Rows.Count > 0)
                            {
                                foreach (DataRow gvRow in dtTemp.Rows)
                                {
                                    if (Convert.ToString(gvRow["khata_type"]) != "")
                                    {
                                        if (gvRow["khata_type"].ToString() == "2" || gvRow["khata_type"].ToString() =="3")
                                        {
                                            if (dtTemp.Select("khata_no='" + Convert.ToString(gvRow["khata_no"]) + "' and pins='" + Convert.ToString(gvRow["pins"]) + "'").Length > 1)
                                            {
                                                names = "";
                                                foreach (DataRow drname in dtTemp.Select("khata_no='" + Convert.ToString(gvRow["khata_no"]) + "' and pins='" + Convert.ToString(gvRow["pins"]) + "'"))
                                                {
                                                    if (names == "")
                                                    {
                                                        names = Convert.ToString(drname["firstname"]) + "#" + Convert.ToString(drname["middlename"]) + "#" + Convert.ToString(drname["surname"]);
                                                    }
                                                    else
                                                    {
                                                        if (!names.Contains(Convert.ToString(drname["firstname"]) + "#" + Convert.ToString(drname["middlename"]) + "#" + Convert.ToString(drname["surname"])))
                                                        names += "," + Convert.ToString(drname["firstname"]) + "#" + Convert.ToString(drname["middlename"]) + "#" + Convert.ToString(drname["surname"]);
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                lblmsg.Visible = true;
                                                lblmsg.Text = "सदर खाते प्रकार चुकीचा आहे , योग्य पर्याय निवडून साठवा बटन क्लिक करा.";
                                                return;
                                            }
                                        }
                                        else
                                        {
                                            if (dtTemp.Select("khata_no='" + Convert.ToString(gvRow["khata_no"]) + "' and pins='" + Convert.ToString(gvRow["pins"]) + "' and seller_khata_no='" + Convert.ToString(gvRow["seller_khata_no"]) + "'").Length == 1)
                                            {
                                            }
                                            else
                                            {
                                                //if (gvRow["khata_type"].ToString() == "1" || gvRow["khata_type"].ToString() == "4" || gvRow["khata_type"].ToString() == "7" || gvRow["khata_type"].ToString() == "8" || gvRow["khata_type"].ToString() == "10" || gvRow["khata_type"].ToString() == "16")
                                                //{
                                                    lblmsg.Visible = true;
                                                    lblmsg.Text = "सदर खाते प्रकार चुकीचा आहे , योग्य पर्याय निवडून साठवा बटन क्लिक करा.";
                                                    return;
                                                //}
                                            }

                                        }





                                        if (flagDel != 1)
                                        {
                                            objclscommonedit.funDeleteRecordSevarthID(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi_buyer_khata", "ccode='" + gvRow["censuscode"].ToString() + "' and mut_no=" + gvRow["mutationno"].ToString() + " and (khata_no='0' or khata_no like '%TKN%')", Convert.ToString(Session["UserName"]), ref dbCommand);
                                            flagDel = 1;
                                        }

                                        string[] arr = Convert.ToString(gvRow["pins"]).Split('/');
                                        for (int j = 0; j < arr.Length; j++)
                                        {
                                            if (j > 0)
                                            {
                                                ViewState["pins" + j] = arr[j];
                                            }
                                            else
                                            {
                                                ViewState["pins"] = arr[0];
                                            }
                                        }

                                        for (int j = arr.Length; j < 9; j++)
                                        {
                                            if (j > 0)
                                            {
                                                ViewState["pins" + j] = "";
                                            }
                                        }

                                        objclscommonedit.funUpdateValueSevarthID_Tr_LNK(Convert.ToString(Session["SchemaName"]) + ".tblpartydetails", "khata_no = '" + Convert.ToString(gvRow["khata_no"]) + "'", "firstname = '" + Convert.ToString(gvRow["firstname"]) + "' and middlename = '" + Convert.ToString(gvRow["middlename"]) + "' and surname = '" + Convert.ToString(gvRow["surname"]) + "' and (khata_no = '" + 0 + "' or khata_no like '%TKN%') and partytype='P' and seller_khata_no='" + Convert.ToString(gvRow["seller_khata_no"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                        if (gvRow["khata_type"].ToString() == "2" || gvRow["khata_type"].ToString() =="3")
                                        {

                                            if (temp_survey_no != Convert.ToString(gvRow["pins"]) || temp_khata_no != Convert.ToString(gvRow["khata_no"]))
                                            {
                                                decimal nave_area = 0, nave_pot = 0;
                                                foreach (DataRow dr in dtTemp.Select(" pins='" + Convert.ToString(gvRow["pins"]) + "' and khata_no = '" + Convert.ToString(gvRow["khata_no"]) + "' "))
                                                {
                                                    nave_area += Math.Round(Convert.ToDecimal(dr["nave_area"]), 4);
                                                    nave_pot += Math.Round(Convert.ToDecimal(dr["nave_pot"]), 4);                                       
                                                }

                                               objclscommonedit.funInserSingleValueSevarthID_Tr_LNK(Convert.ToString(Session["SchemaName"]) + ".mut_kharedi_buyer_khata", "ccode, mut_no, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no, purchase_area, purchase_pot, seller_khata_no,fname, mname, lname,topan_name, seller_fname,seller_mname, seller_lname, seller_topan_name, seller_temp_khata_no", "'" + Convert.ToString(gvRow["censuscode"]) + "'," + Convert.ToString(gvRow["mutationno"]) + ",'" + Convert.ToString(ViewState["pins"]) + "','" + Convert.ToString(ViewState["pins1"]) + "','" + Convert.ToString(ViewState["pins2"]) + "','" + Convert.ToString(ViewState["pins3"]) + "','" + Convert.ToString(ViewState["pins4"]) + "','" + Convert.ToString(ViewState["pins5"]) + "','" + Convert.ToString(ViewState["pins6"]) + "','" + Convert.ToString(ViewState["pins7"]) + "','" + Convert.ToString(ViewState["pins8"]) + "','" + Convert.ToString(gvRow["khata_no"]) + "'," + nave_area + "," + nave_pot + ",'" + Convert.ToString(gvRow["seller_khata_no"]) + "','" + names + "','-','-','-','" + Convert.ToString(gvRow["seller_fname"]) + "','" + Convert.ToString(gvRow["seller_mname"]) + "','" + Convert.ToString(gvRow["seller_lname"]) + "','" + Convert.ToString(gvRow["seller_topan_name"]) + "','" + Convert.ToString(gvRow["seller_temp_khata_no"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                            }
                                        }
                                        else
                                        {
                                            objclscommonedit.funDeleteRecordSevarthID_Tr_LNK(Convert.ToString(Session["SchemaName"]) + ".mut_kharedi_buyer_khata", "ccode='" + Convert.ToString(gvRow["censuscode"]) + "' and mut_no=" + Convert.ToString(gvRow["mutationno"]) + " and pin='" + Convert.ToString(ViewState["pins"]) + "' and pin1='" + Convert.ToString(ViewState["pins1"]) + "' and pin2='" + Convert.ToString(ViewState["pins2"]) + "' and pin3='" + Convert.ToString(ViewState["pins3"]) + "' and pin4='" + Convert.ToString(ViewState["pins4"]) + "' and pin5='" + Convert.ToString(ViewState["pins5"]) + "' and pin6='" + Convert.ToString(ViewState["pins6"]) + "' and pin7='" + Convert.ToString(ViewState["pins7"]) + "' and pin8='" + Convert.ToString(ViewState["pins8"]) + "' and khata_no='" + Convert.ToString(gvRow["khata_no"]) + "' and seller_khata_no='" + Convert.ToString(gvRow["seller_khata_no"]) + "' and fname='" + Convert.ToString(gvRow["firstname"]) + "' and mname='" + Convert.ToString(gvRow["middlename"]) + "' and lname='" + Convert.ToString(gvRow["surname"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                            objclscommonedit.funInserSingleValueSevarthID_Tr_LNK(Convert.ToString(Session["SchemaName"]) + ".mut_kharedi_buyer_khata", "ccode, mut_no, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no, purchase_area, purchase_pot, seller_khata_no,fname, mname, lname, seller_fname,seller_mname, seller_lname, seller_topan_name, seller_temp_khata_no", "'" + Convert.ToString(gvRow["censuscode"]) + "'," + Convert.ToString(gvRow["mutationno"]) + ",'" + Convert.ToString(ViewState["pins"]) + "','" + Convert.ToString(ViewState["pins1"]) + "','" + Convert.ToString(ViewState["pins2"]) + "','" + Convert.ToString(ViewState["pins3"]) + "','" + Convert.ToString(ViewState["pins4"]) + "','" + Convert.ToString(ViewState["pins5"]) + "','" + Convert.ToString(ViewState["pins6"]) + "','" + Convert.ToString(ViewState["pins7"]) + "','" + Convert.ToString(ViewState["pins8"]) + "','" + Convert.ToString(gvRow["khata_no"]) + "'," + Convert.ToString(gvRow["nave_area"]) + "," + Convert.ToString(gvRow["nave_pot"]) + ",'" + Convert.ToString(gvRow["seller_khata_no"]) + "','" + Convert.ToString(gvRow["firstname"]) + "','" + Convert.ToString(gvRow["middlename"]) + "','" + Convert.ToString(gvRow["surname"]) + "','" + Convert.ToString(gvRow["seller_fname"]) + "','" + Convert.ToString(gvRow["seller_mname"]) + "','" + Convert.ToString(gvRow["seller_lname"]) + "','" + Convert.ToString(gvRow["seller_topan_name"]) + "','" + Convert.ToString(gvRow["seller_temp_khata_no"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                        }

                                        if (temp_survey_no != Convert.ToString(gvRow["pins"]) || temp_khata_no != Convert.ToString(gvRow["khata_no"]))
                                        {
                                            usrno = 1;
                                        }
                                        else
                                        {
                                            usrno++;
                                        }

                                        int a = objclscommonfun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".holder_detail", "count(*)", "ccode = '" + Convert.ToString(Session["ccode"]) + "' and  khata_no='" + Convert.ToString(gvRow["khata_no"]) + "'", "");
                                         if (a == 0)
                                         {

                                             if (gvRow["khata_type"].ToString() != "2" && gvRow["khata_type"].ToString() != "3")
                                             {
                                                 if (temp_khata_no != Convert.ToString(gvRow["khata_no"]))
                                                 {
                                                     objclscommonedit.funInserSingleValueSevarthID_Tr_LNK(Convert.ToString(Session["SchemaName"]) + ".holder_detail", "ccode,usrno,fname,mname,lname,khata_no,khata_type", "'" + Convert.ToString(gvRow["censuscode"]) + "'," + usrno + ",'" + Convert.ToString(gvRow["firstname"]) + "','" + Convert.ToString(gvRow["middlename"]) + "','" + Convert.ToString(gvRow["surname"]) + "','" + Convert.ToString(gvRow["khata_no"]) + "','" + Convert.ToString(gvRow["khata_type"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                                 }
                                             }
                                             else
                                             {
                                                 objclscommonedit.funInserSingleValueSevarthID_Tr_LNK(Convert.ToString(Session["SchemaName"]) + ".holder_detail", "ccode,usrno,fname,mname,lname,khata_no,khata_type", "'" + Convert.ToString(gvRow["censuscode"]) + "'," + usrno + ",'" + Convert.ToString(gvRow["firstname"]) + "','" + Convert.ToString(gvRow["middlename"]) + "','" + Convert.ToString(gvRow["surname"]) + "','" + Convert.ToString(gvRow["khata_no"]) + "','" + Convert.ToString(gvRow["khata_type"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                             }
                                         }

                                        temp_khata_no = Convert.ToString(gvRow["khata_no"]);
                                        temp_survey_no = Convert.ToString(gvRow["pins"]);
                                        flagcomplete++;
                                    }
                                    else
                                    {
                                        lblmsg.Visible = true;
                                        lblmsg.Text = "खाते प्रकार निवडा.";
                                    }
                                }

                                if (Convert.ToInt32(dtTemp.Rows.Count) == flagcomplete)
                                {
                                    dbTransaction.Commit();
                                    Session["NewkhataNo"] = null;
                                    lblmsg.Visible = true;
                                    lblmsg.Text = "माहिती साठवली आहे.";
                                    grdSellerPartDef.DataSource = null;
                                    grdSellerPartDef.DataBind();
                                    btnsave.Enabled = false;
                                }
                                else
                                {
                                    lblmsg.Visible = true;
                                    lblmsg.Text = "योग्य पर्याय निवडून साठवा बटन क्लिक करा.";
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            dbTransaction.Rollback();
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
                connection.Close();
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

    #region[--User Defined--]
    public DataTable createTable(DataTable TableName, string colName)
    {
        string[] strSplitArr = colName.Split(',');
        int count = strSplitArr.Length;
        TableName.Columns.Clear();
        for (int i = 0; i < count; i++)
            TableName.Columns.Add(strSplitArr[i]);
        TableName.AcceptChanges();
        return TableName;
    }
    #endregion
}