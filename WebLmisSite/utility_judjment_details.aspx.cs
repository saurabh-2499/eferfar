using NIC.WebLMISLibrary;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class judjment_details : System.Web.UI.Page
{
    clsCommonFunction obj ;
    clsMutationLr objclsmut ;

    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

         obj = new clsCommonFunction((clsUser)Session["User"]);
         objclsmut = new clsMutationLr((clsUser)Session["User"]);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        lblMutationNO.Text = "फेरफार क्रमांक :" + Convert.ToString(Session["mut_no"]);
        if(!IsPostBack)
        {
            obj.funSetDropDownList(Convert.ToString(Session["DataBaseName"]), ref ddlOfficer, Session["SchemaName"].ToString() + ".m_gensub", "gen_subtype,gen_subname", "mut_type=6 and gen_subtype  in (1,2,3,11,8,13,6,15,12,7,4,9,5,14) and gen_type<>2", "gen_subtype");

        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        int result = 0;
        if(chkCertified.Checked==false && chkRejected.Checked==false && chkPartialCertified.Checked==false)
        {
            string popupScript = "<script language='javascript'>alert('कृपया , योग्य पर्याय निवडा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }
        else
        {
            if(chkCertified.Checked==true)
            {
                result = 1;
            }
            if (chkRejected.Checked == true)
            {
                result = 2;
            }
            if (chkPartialCertified.Checked == true)
            {
                result = 3;
            }
        }

        if(ddlOfficer.SelectedIndex==0)
        {
            string popupScript = "<script language='javascript'>alert('कृपया, आदेशाचा स्रोत निवडा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }

        if (txtOrderNo.Text== "")
        {
            string popupScript = "<script language='javascript'>alert('कृपया, आदेश क्रमांक भरा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }
        if (txtRemark.Text == "")
        {
            string popupScript = "<script language='javascript'>alert('कृपया, शेरा भरा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }
       
        DataSet dsnoticecode = new DataSet();
        if(txtRemark.Text!="")
        {
            dsnoticecode = obj.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"].ToString() + ".mutregister", "notice_code,isobjection", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToString(Session["mut_no"]), "");
            if ( Convert.ToBoolean(dsnoticecode.Tables[0].Rows[0]["isobjection"]) == true)
            {
                objclsmut.funNoticeGenrationSetObjectionNirgat(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"].ToString(), Convert.ToString(Session["ccode"]), Convert.ToInt32(Session["mut_no"]), "", txtRemark.Text, false, "3", Convert.ToString(Session["UserName"]));

               // objclsmut.funNoticeGenrationSetObjectionNirgat(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"].ToString(), Convert.ToString(Session["ccode"]), Convert.ToInt32(Session["mut_no"]), "", txtRemark.Text, false, "3", Convert.ToString(Session["UserName"]));

                  obj.funUpdate(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"].ToString() + ".judgement_details", "judgement_date=current_date,judgement_details='" + txtRemark.Text + "',circle_sevarthid='" + Convert.ToString(Session["username"]) + "',circle_name='" + Convert.ToString(Session["fullname"]) + "',order_no='"+txtOrderNo.Text+"',order_source='"+ddlOfficer.SelectedItem.Text+"',judjment_result="+result, "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToInt32(Session["mut_no"]));
               
                //if (Cache[Convert.ToString(Session["UserName"]) + Convert.ToString(Session["ccode"]) + "circle_mainGrid"] != null)
                //    Cache.Remove(Convert.ToString(Session["UserName"]) + Convert.ToString(Session["ccode"]) + "circle_mainGrid");
                btnSave.Enabled = false;
                string popupScript = "<script language='javascript'>alert('माहिती साठवली');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            }
            else
            {
                string popupScript = "<script language='javascript'>alert('निवडलेल्या फ़ेरफ़ार क्रंमांकासाठी हरकत प्राप्त झालेली नाही.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }

        }
        else
        {
            string popupScript = "<script language='javascript'>alert('कृपया, रिमार्क भरा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);

        }
    }
    protected void chkPartialCertified_CheckedChanged(object sender, EventArgs e)
    {
        chkCertified.Checked = false;
        chkRejected.Checked = false;
    }
    protected void chkRejected_CheckedChanged(object sender, EventArgs e)
    {
        chkCertified.Checked = false;
        chkPartialCertified.Checked = false;
    }
    protected void chkCertified_CheckedChanged(object sender, EventArgs e)
    {
        chkRejected.Checked = false;
        chkPartialCertified.Checked = false;
    }
}