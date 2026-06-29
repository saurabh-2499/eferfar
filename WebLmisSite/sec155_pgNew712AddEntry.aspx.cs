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

public partial class pgNew712AddEntry : System.Web.UI.Page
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
        if (!Page.IsPostBack)
        {
            Cache[Page.Request.FilePath + "page_heading"] = "आदेशाने नविन ७/१२ तयार करणे";
        }
    }
    protected void btnGo_Click(object sender, EventArgs e)
    {
        
        if (txtsurvey.Text.ToString().Trim() != string.Empty)
        {

            txtsurvey.Enabled = false;
            txtpin1.Enabled = false;
            txtpin2.Enabled = false;
            txtpin3.Enabled = false;
            txtpin4.Enabled = false;
            txtpin5.Enabled = false;
            txtpin6.Enabled = false;
            txtpin7.Enabled = false;
            txtpin8.Enabled = false;

        }
        else
        {
            btnCancel.Enabled = true;
            string popupScript2 = "<script language='javascript'>alert('सर्व्हे क्रमांक  भरणे  आवश्यक आहे.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
            // ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सर्व्हे क्रमांकउपलब्ध आहे !');", true);
            return;
        }

        int cnt = con.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form7", "count(*)", "ccode = '" + (string)Session["ccode"] + "' and pin='" + txtsurvey.Text.ToString().Trim() + "' and pin1='" + txtpin1.Text.ToString().Trim() + "' and  pin2='" + txtpin2.Text.ToString().Trim() + "' and pin3='" + txtpin3.Text.ToString().Trim() + "' and pin4='" + txtpin4.Text.ToString().Trim() + "' and pin5='" + txtpin5.Text.ToString().Trim() + "' and pin6='" + txtpin6.Text.ToString().Trim() + "'  and pin7='" + txtpin7.Text.ToString().Trim() + "' and pin8 ='" + txtpin8.Text.ToString().Trim() + "' ", "");
        if (cnt > 0)
        {
            txtsurvey.Text = string.Empty;
            txtpin1.Text = string.Empty;
            txtpin2.Text = string.Empty;
            txtpin3.Text = string.Empty;
            txtpin4.Text = string.Empty;
            txtpin5.Text = string.Empty;
            txtpin6.Text = string.Empty;
            txtpin7.Text = string.Empty;
            txtpin8.Text = string.Empty;
            txtsurvey.Enabled = true;
            btnCancel.Enabled = true;
            string popupScript2 = "<script language='javascript'>alert('हा सर्व्हे क्रमांक अस्तितवात आहे. कृपया दुसरा सर्व्हे क्रमांक भरा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
            return;
        }
        else
        {
            if (Convert.ToBoolean(obj.funReturnsingleValue((string)Session["DataBaseName"], "select  ( case when sum(a.count+b.count+c.count+d.count) >0 then true else false end) as is_survey_exists from (select count(*) from  " + (string)Session["SchemaName"] + ".form7_area where ccode='" + (string)Session["ccode"] + "' and  pin='" + txtsurvey.Text.ToString().Trim() + "' and pin1='" + txtpin1.Text.ToString().Trim() + "' and  pin2='" + txtpin2.Text.ToString().Trim() + "' and pin3='" + txtpin3.Text.ToString().Trim() + "' and pin4='" + txtpin4.Text.ToString().Trim() + "' and pin5='" + txtpin5.Text.ToString().Trim() + "' and pin6='" + txtpin6.Text.ToString().Trim() + "'  and pin7='" + txtpin7.Text.ToString().Trim() + "' and pin8 ='" + txtpin8.Text.ToString().Trim() + "') a,(select count(*) from " + (string)Session["SchemaName"] + ".form7_khata where ccode='" + (string)Session["ccode"] + "' and  pin='" + txtsurvey.Text.ToString().Trim() + "' and pin1='" + txtpin1.Text.ToString().Trim() + "' and  pin2='" + txtpin2.Text.ToString().Trim() + "' and pin3='" + txtpin3.Text.ToString().Trim() + "' and pin4='" + txtpin4.Text.ToString().Trim() + "' and pin5='" + txtpin5.Text.ToString().Trim() + "' and pin6='" + txtpin6.Text.ToString().Trim() + "'  and pin7='" + txtpin7.Text.ToString().Trim() + "' and pin8 ='" + txtpin8.Text.ToString().Trim() + "') b,(select count(*) from " + (string)Session["SchemaName"] + ".form7_orights where ccode='" + (string)Session["ccode"] + "' and  pin='" + txtsurvey.Text.ToString().Trim() + "' and pin1='" + txtpin1.Text.ToString().Trim() + "' and  pin2='" + txtpin2.Text.ToString().Trim() + "' and pin3='" + txtpin3.Text.ToString().Trim() + "' and pin4='" + txtpin4.Text.ToString().Trim() + "' and pin5='" + txtpin5.Text.ToString().Trim() + "' and pin6='" + txtpin6.Text.ToString().Trim() + "'  and pin7='" + txtpin7.Text.ToString().Trim() + "' and pin8 ='" + txtpin8.Text.ToString().Trim() + "') c,(select count(*) from " + (string)Session["SchemaName"] + ".form7_mut_no where ccode='" + (string)Session["ccode"] + "' and  pin='" + txtsurvey.Text.ToString().Trim() + "' and pin1='" + txtpin1.Text.ToString().Trim() + "' and  pin2='" + txtpin2.Text.ToString().Trim() + "' and pin3='" + txtpin3.Text.ToString().Trim() + "' and pin4='" + txtpin4.Text.ToString().Trim() + "' and pin5='" + txtpin5.Text.ToString().Trim() + "' and pin6='" + txtpin6.Text.ToString().Trim() + "'  and pin7='" + txtpin7.Text.ToString().Trim() + "' and pin8 ='" + txtpin8.Text.ToString().Trim() + "') d;")))
            {
                txtsurvey.Text = string.Empty;
                txtpin1.Text = string.Empty;
                txtpin2.Text = string.Empty;
                txtpin3.Text = string.Empty;
                txtpin4.Text = string.Empty;
                txtpin5.Text = string.Empty;
                txtpin6.Text = string.Empty;
                txtpin7.Text = string.Empty;
                txtpin8.Text = string.Empty;
                txtsurvey.Enabled = true;
                btnCancel.Enabled = true;
                string popupScript2 = "<script language='javascript'>alert('सदर सर्व्हे क्रमांक हा रिव्हर्स इन्टिग्रीटीमध्ये आहे. ई - फेरफार अज्ञावली मधिल समस्या निराकरण  - नवीन ७/१२ पूर्वतयारी या पर्यायाचा उपयोग करावा. त्यानंतरच सदर सर्व्हे क्रमांक, नविन ७/१२ तयार करण्यासाठी उपलब्ध होइल याची नोंद घ्यावी.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                return;
            }

            cnt = con.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_newsurvey", "count(*)", "ccode = '" + (string)Session["ccode"] + "'and newpin='" + txtsurvey.Text.ToString().Trim() + "' and newpin1='" + txtpin1.Text.ToString().Trim() + "' and  newpin2='" + txtpin2.Text.ToString().Trim() + "' and newpin3='" + txtpin3.Text.ToString().Trim() + "' and newpin4='" + txtpin4.Text.ToString().Trim() + "' and newpin5='" + txtpin5.Text.ToString().Trim() + "' and newpin6='" + txtpin6.Text.ToString().Trim() + "'  and newpin7='" + txtpin7.Text.ToString().Trim() + "' and newpin8 ='" + txtpin8.Text.ToString().Trim() + "' ", "");
            if (cnt > 0)
            {
                txtsurvey.Text = string.Empty;
                txtpin1.Text = string.Empty;
                txtpin2.Text = string.Empty;
                txtpin3.Text = string.Empty;
                txtpin4.Text = string.Empty;
                txtpin5.Text = string.Empty;
                txtpin6.Text = string.Empty;
                txtpin7.Text = string.Empty;
                txtpin8.Text = string.Empty;
                txtsurvey.Enabled = true;
                btnCancel.Enabled = true;
                string popupScript2 = "<script language='javascript'>alert('सदर सर्व्हे क्रमांक, \"आदेशाने हस्तलिखीत नविन ७/१२ तयार करणे\" या फेरफाराद्वारे नविन ७/१२ तयार करण्यासाठी यापुर्वीच साठविण्यात आलेला आहे.त्यामुळे सदर सर्व्हे क्रमांक आपणास येथे नविन ७/१२ तयार करण्यासाठी साठविता येणार नाही याची नोंद घ्यावी.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                return;
            }
            else
            {
                cnt = con.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey", "count(*)", "ccode = '" + (string)Session["ccode"] + "'and newpin='" + txtsurvey.Text.ToString().Trim() + "' and newpin1='" + txtpin1.Text.ToString().Trim() + "' and  newpin2='" + txtpin2.Text.ToString().Trim() + "' and newpin3='" + txtpin3.Text.ToString().Trim() + "' and newpin4='" + txtpin4.Text.ToString().Trim() + "' and newpin5='" + txtpin5.Text.ToString().Trim() + "' and newpin6='" + txtpin6.Text.ToString().Trim() + "'  and newpin7='" + txtpin7.Text.ToString().Trim() + "' and newpin8 ='" + txtpin8.Text.ToString().Trim() + "' ", "");
                if (cnt > 0)
                {
                    txtsurvey.Text = string.Empty;
                    txtpin1.Text = string.Empty;
                    txtpin2.Text = string.Empty;
                    txtpin3.Text = string.Empty;
                    txtpin4.Text = string.Empty;
                    txtpin5.Text = string.Empty;
                    txtpin6.Text = string.Empty;
                    txtpin7.Text = string.Empty;
                    txtpin8.Text = string.Empty;
                    txtsurvey.Enabled = true;
                    btnCancel.Enabled = true;
                    string popupScript2 = "<script language='javascript'>alert('सदर सर्व्हे क्रमांक, \"आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करणे\" या फेरफाराद्वारे नविन ७/१२ तयार करण्यासाठी यापुर्वीच साठविण्यात आलेला आहे.त्यामुळे सदर सर्व्हे क्रमांक आपणास येथे नविन ७/१२ तयार करण्यासाठी साठविता येणार नाही याची नोंद घ्यावी.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                    return;
                }
                else
                {
                    cnt = con.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_newsurvey_order", "count(*)", "ccode = '" + (string)Session["ccode"] + "'and newpin='" + txtsurvey.Text.ToString().Trim() + "' and newpin1='" + txtpin1.Text.ToString().Trim() + "' and  newpin2='" + txtpin2.Text.ToString().Trim() + "' and newpin3='" + txtpin3.Text.ToString().Trim() + "' and newpin4='" + txtpin4.Text.ToString().Trim() + "' and newpin5='" + txtpin5.Text.ToString().Trim() + "' and newpin6='" + txtpin6.Text.ToString().Trim() + "'  and newpin7='" + txtpin7.Text.ToString().Trim() + "' and newpin8 ='" + txtpin8.Text.ToString().Trim() + "' ", "");
                    if (cnt > 0)
                    {
                        txtsurvey.Text = string.Empty;
                        txtpin1.Text = string.Empty;
                        txtpin2.Text = string.Empty;
                        txtpin3.Text = string.Empty;
                        txtpin4.Text = string.Empty;
                        txtpin5.Text = string.Empty;
                        txtpin6.Text = string.Empty;
                        txtpin7.Text = string.Empty;
                        txtpin8.Text = string.Empty;
                        txtsurvey.Enabled = true;
                        btnCancel.Enabled = true;
                        string popupScript2 = "<script language='javascript'>alert('सदर सर्व्हे क्रमांक, \"आदेशाने नविन ७/१२ तयार करणे\" या फेरफाराद्वारे नविन ७/१२ तयार करण्यासाठी यापुर्वीच साठविण्यात आलेला आहे.त्यामुळे सदर सर्व्हे क्रमांक आपणास येथे नविन ७/१२ तयार करण्यासाठी साठविता येणार नाही याची नोंद घ्यावी.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                        return;
                    }
                    else
                    {
                        btnCancel.Enabled = true;
                        string popupScript2 = "<script language='javascript'>alert('सर्व्हे क्रमांक नविन ७/१२ तयार करण्यासाठी उपलब्ध आहे.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                        drpTenure.Enabled = true;
                        btnGo.Enabled = false;
                    }
                }
            }

        }
    }
    
    protected void drpTenure_SelectedIndexChanged(object sender, EventArgs e)
    {
        if(drpTenure.SelectedItem.Text!= "--निवडा--")
        {
            drpAreaUnit.Enabled = true;
            txtsurvey.Enabled = false;
            txtpin1.Enabled = false;
            txtpin2.Enabled = false;
            txtpin3.Enabled = false;
            txtpin4.Enabled = false;
            txtpin5.Enabled = false;
            txtpin6.Enabled = false;
            txtpin7.Enabled = false;
            txtpin8.Enabled = false;
        }
        else 
        {
            string popupScript2 = "<script language='javascript'>alert('भूधारणा निवडा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
        }
    }
    protected void drpAreaUnit_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpAreaUnit.SelectedItem.Text != "--निवडा--")
        {
            if (Convert.ToInt32(drpAreaUnit.SelectedItem.Value) == 1 )
            {
                drpAreaType.SelectedIndex = 1;
                txtCultiArea.Enabled = true;
                txtPotkharaba.Enabled = true;
                txtAssesment.Enabled = true;
                txtNA.Enabled = false;
                txtNAAssesment.Enabled = false;
            }
            else if (Convert.ToInt32(drpAreaUnit.SelectedItem.Value) == 2)
            {
                drpAreaType.SelectedIndex = 2;
                txtNA.Enabled = true;
                txtNAAssesment.Enabled = true;
                txtCultiArea.Enabled = false;
                txtPotkharaba.Enabled = false;
                txtAssesment.Enabled = false;
            }

           

          //  drpAreaType.Enabled = true;
        }
        else
        {
            string popupScript2 = "<script language='javascript'>alert('क्षेत्राचे एकक निवडा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
        }
    }
    protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void drpAreaType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpAreaType.SelectedItem.Text != "--निवडा--")
        {
           if(Convert.ToInt32(drpAreaType.SelectedItem.Value)==1)
           {
               txtCultiArea.Enabled = true;
               txtPotkharaba.Enabled = true;
               txtAssesment.Enabled = true;
               txtNA.Enabled = false;
               txtNAAssesment.Enabled = false;
           }
           else if ( Convert.ToInt32(drpAreaType.SelectedItem.Value)==2)
           {
               txtNA.Enabled = true;
               txtNAAssesment.Enabled = true;
               txtCultiArea.Enabled = false;
               txtPotkharaba.Enabled = false;
               txtAssesment.Enabled = false;
           }
        }
        else
        {
            string popupScript2 = "<script language='javascript'>alert('क्षेत्राचा प्रकार निवडा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
        }
    }
    protected void txtsurvey_TextChanged(object sender, EventArgs e)
    {
        //try
        //{
            if (txtsurvey.Text.ToString().Trim() != string.Empty)
            {
                if (!obj.validateTextBox_IsSpecialCharLocalNameBoundryId(ref txtsurvey))
                {
                    btnGo.Enabled = false;
                    string popupScript2 = "<script language='javascript'>alert('कृपया, योग्य सर्व्हे क्रमांक भरणे आवश्यक आहे. फक्त अंक किंवा अक्षरे भरा.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                    return;
                }

                txtpin1.Enabled = true;
                btnGo.Enabled = true;
            }
            else
            {
                txtpin1.Enabled = false;
                txtpin2.Enabled = false;
                txtpin3.Enabled = false;
                txtpin4.Enabled = false;
                txtpin5.Enabled = false;
                txtpin6.Enabled = false;
                txtpin7.Enabled = false;
                txtpin8.Enabled = false;
                btnGo.Enabled = false;
                string popupScript2 = "<script language='javascript'>alert('सर्व्हे क्रमांक भरणे आवश्यक आहे.फक्त अंक किंवा अक्षरे भरा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                return;
            }
        //}
        //catch
        //{

        //}


    }
    protected void txtpin1_TextChanged(object sender, EventArgs e)
    {
        if (txtpin1.Text.ToString().Trim() != string.Empty)
        {

            //if (!objclscommonfunction.validateTextBox_IsSpecialChar(ref txt_pr_mut_no) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtaddDeal) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtAdhikarSurvey) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtmut_no1) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtmut_no2) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtmutno) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtname1) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtNewArea1) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtNewArea10) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtNewArea11) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtNewArea12) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtNewArea13) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtNewArea2) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtNewArea3) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtNewArea4) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtNewArea5) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtNewArea6) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtNewArea7) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtNewArea8) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtNewArea9) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtoldArea1) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtoldArea10) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtoldArea11) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtoldArea12) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtoldArea13) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtoldArea2) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtoldArea3) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtoldArea4) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtoldArea5) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtoldArea6) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtoldArea7) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtoldArea8) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtoldArea9) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtOrderdate) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtOrderNo) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtpin1) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtpin2) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtpin3) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtpin4) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtpin5) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtpin6) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtpin7) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtpin8) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtsurvey) || !objclscommonfunction.validateTextBox_IsSpecialChar(ref txtsurveyPin))
            if (!obj.validateTextBox_IsSpecialCharLocalNameBoundryId(ref txtpin1))
            {
                btnGo.Enabled = false;
                string popupScript2 = "<script language='javascript'>alert('कृपया, योग्य सर्व्हे क्रमांक भरणे आवश्यक आहे.फक्त अंक किंवा अक्षरे भरा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                return;
            }

            txtpin2.Enabled = true;
            btnGo.Enabled = true;
        }
        else
        {
            
            txtpin2.Enabled = false;
            txtpin3.Enabled = false;
            txtpin4.Enabled = false;
            txtpin5.Enabled = false;
            txtpin6.Enabled = false;
            txtpin7.Enabled = false;
            txtpin8.Enabled = false;
            btnGo.Enabled = false;
            string popupScript2 = "<script language='javascript'>alert('सर्व्हे क्रमांक उपविभाग भरणे  आवश्यक आहे.फक्त अंक किंवा अक्षरे भरा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
            return;
        }

    }
    protected void txtpin2_TextChanged(object sender, EventArgs e)
    {
        if (txtpin2.Text.ToString().Trim() != string.Empty)
        {
            if (!obj.validateTextBox_IsSpecialCharLocalNameBoundryId(ref txtpin2))
            {
                btnGo.Enabled = false;
                string popupScript2 = "<script language='javascript'>alert('कृपया, योग्य सर्व्हे क्रमांक भरणे आवश्यक आहे.फक्त अंक किंवा अक्षरे भरा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                return;
            }
            btnGo.Enabled = true;
            txtpin3.Enabled = true;
        }
        else
        {
            
            txtpin3.Enabled = false;
            txtpin4.Enabled = false;
            txtpin5.Enabled = false;
            txtpin6.Enabled = false;
            txtpin7.Enabled = false;
            txtpin8.Enabled = false;
            btnGo.Enabled = false;
            string popupScript2 = "<script language='javascript'>alert('सर्व्हे क्रमांक उपविभाग भरणे  आवश्यक आहे.फक्त अंक किंवा अक्षरे भरा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
            return;
        }
    }
    protected void txtpin3_TextChanged(object sender, EventArgs e)
    {
        if (txtpin3.Text.ToString().Trim() != string.Empty)
        {

            if (!obj.validateTextBox_IsSpecialCharLocalNameBoundryId(ref txtpin3))
            {
                btnGo.Enabled = false;
                string popupScript2 = "<script language='javascript'>alert('कृपया, योग्य सर्व्हे क्रमांक भरणे आवश्यक आहे.फक्त अंक किंवा अक्षरे भरा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                return;
            }
            btnGo.Enabled = true;
            txtpin4.Enabled = true;
        }
        else
        {
            txtpin4.Enabled = false;
            txtpin5.Enabled = false;
            txtpin6.Enabled = false;
            txtpin7.Enabled = false;
            txtpin8.Enabled = false;
            btnGo.Enabled = false;
            string popupScript2 = "<script language='javascript'>alert('सर्व्हे क्रमांक उपविभाग भरणे आवश्यक आहे.फक्त अंक किंवा अक्षरे भरा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
            return;
        }
    }
    protected void txtpin4_TextChanged(object sender, EventArgs e)
    {
        if (txtpin4.Text.ToString().Trim() != string.Empty)
        {
            if (!obj.validateTextBox_IsSpecialCharLocalNameBoundryId(ref txtpin4))
            {
                btnGo.Enabled = false;
                string popupScript2 = "<script language='javascript'>alert('कृपया, योग्य सर्व्हे क्रमांक भरणे आवश्यक आहे.फक्त अंक किंवा अक्षरे भरा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                return;
            }
            btnGo.Enabled = true;
            txtpin5.Enabled = true;
        }
        else
        {
            btnGo.Enabled = false;
            txtpin5.Enabled = false;
            txtpin6.Enabled = false;
            txtpin7.Enabled = false;
            txtpin8.Enabled = false;
            string popupScript2 = "<script language='javascript'>alert('सर्व्हे क्रमांक उपविभाग भरणे  आवश्यक आहे.फक्त अंक किंवा अक्षरे भरा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
            return;
        }
    }
    protected void txtpin5_TextChanged(object sender, EventArgs e)
    {
        if (txtpin5.Text.ToString().Trim() != string.Empty)
        {
            if (!obj.validateTextBox_IsSpecialCharLocalNameBoundryId(ref txtpin5))
            {
                btnGo.Enabled = false;
                string popupScript2 = "<script language='javascript'>alert('कृपया, योग्य सर्व्हे क्रमांक भरणे आवश्यक आहे.फक्त अंक किंवा अक्षरे भरा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                return;
            }
            btnGo.Enabled = true;
            txtpin6.Enabled = true;
        }
        else
        {
            btnGo.Enabled = false;
            txtpin6.Enabled = false;
            txtpin7.Enabled = false;
            txtpin8.Enabled = false;
            string popupScript2 = "<script language='javascript'>alert('सर्व्हे क्रमांक उपविभाग भरणे  आवश्यक आहे.फक्त अंक किंवा अक्षरे भरा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
            return;
        }
    }
    protected void txtpin6_TextChanged(object sender, EventArgs e)
    {
        if (txtpin6.Text.ToString().Trim() != string.Empty)
        {
            if (!obj.validateTextBox_IsSpecialCharLocalNameBoundryId(ref txtpin6))
            {
                btnGo.Enabled = false;
                string popupScript2 = "<script language='javascript'>alert('कृपया, योग्य सर्व्हे क्रमांक भरणे आवश्यक आहे.फक्त अंक किंवा अक्षरे भरा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                return;
            }
            btnGo.Enabled = true;
            txtpin7.Enabled = true;
        }
        else
        {
            btnGo.Enabled = false;
            txtpin7.Enabled = false;
            txtpin8.Enabled = false;
            string popupScript2 = "<script language='javascript'>alert('सर्व्हे क्रमांक उपविभाग भरणे  आवश्यक आहे.फक्त अंक किंवा अक्षरे भरा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
            return;
        }
    }
    protected void txtpin7_TextChanged(object sender, EventArgs e)
    {
        if (txtpin7.Text.ToString().Trim() != string.Empty)
        {
            if (!obj.validateTextBox_IsSpecialCharLocalNameBoundryId(ref txtpin7))
            {
                btnGo.Enabled = false;
                string popupScript2 = "<script language='javascript'>alert('कृपया, योग्य सर्व्हे क्रमांक भरणे आवश्यक आहे.फक्त अंक किंवा अक्षरे भरा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                return;
            }
            btnGo.Enabled = true;
            txtpin8.Enabled = true;
        }
        else
        {
            btnGo.Enabled = false;
            string popupScript2 = "<script language='javascript'>alert('सर्व्हे क्रमांक उपविभाग भरणे  आवश्यक आहे.फक्त अंक किंवा अक्षरे भरा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
            return;
        }
    }
    protected void txtpin8_TextChanged(object sender, EventArgs e)
    {
        if (txtpin8.Text.ToString().Trim() != string.Empty)
        {
            if (!obj.validateTextBox_IsSpecialCharPin8(ref txtpin8))
            {
                btnGo.Enabled = false;
                string popupScript2 = "<script language='javascript'>alert('कृपया, योग्य सर्व्हे क्रमांक भरणे आवश्यक आहे.फक्त अंक, अक्षरे किंवा / भरा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                return;
            }
            btnGo.Enabled = true;
        }
        else
        {
            btnGo.Enabled = false;
            string popupScript2 = "<script language='javascript'>alert('सर्व्हे क्रमांक उपविभाग भरणे आवश्यक आहे.फक्त अंक, अक्षरे किंवा / भरा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
            return;
        }
    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        try
        {
            btnSave.Enabled = false;
            txtsurvey.Text = string.Empty;
            txtpin1.Text = string.Empty;
            txtpin2.Text = string.Empty;
            txtpin3.Text = string.Empty;
            txtpin4.Text = string.Empty;
            txtpin5.Text = string.Empty;
            txtpin6.Text = string.Empty;
            txtpin7.Text = string.Empty;
            txtpin8.Text = string.Empty;

            txtsurvey.Enabled = true;
            txtpin1.Enabled = false;
            txtpin2.Enabled = false;
            txtpin3.Enabled = false;
            txtpin4.Enabled = false;
            txtpin5.Enabled = false;
            txtpin6.Enabled = false;
            txtpin7.Enabled = false;
            txtpin8.Enabled = false;

            btnGo.Enabled = false;
            drpTenure.SelectedIndex = 0;
            drpAreaUnit.SelectedIndex = 0;
            drpAreaType.SelectedIndex = 0;
            drpTenure.Enabled = false;
            drpAreaUnit.Enabled = false;
            drpAreaType.Enabled = false;

            txtCultiArea.Text = "0.0000";
            txtPotkharaba.Text = "0.0000";
            txtAssesment.Text = "0.00";
            txtNA.Text = "0.0000";
            txtNAAssesment.Text = "0.00";
            txtCultiArea.Enabled = false;
            txtPotkharaba.Enabled = false;
            txtAssesment.Enabled = false;
            txtNA.Enabled = false;
            txtNAAssesment.Enabled = false;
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
    protected void btnSave_Click(object sender, EventArgs e)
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
                        dbCommand.CommandType = CommandType.StoredProcedure;
                        //-----
                        try
                        {


                            if (drpTenure.SelectedItem.Text == "--निवडा--")
                            {
                                string popupScript2 = "<script language='javascript'>alert('भूधारणा निवडा.');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                                return;
                            }

                            if (drpAreaUnit.SelectedItem.Text == "--निवडा--")
                            {
                                string popupScript2 = "<script language='javascript'>alert('क्षेत्राचे एकक निवडा.');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                                return;
                            }

                            if (drpAreaType.SelectedItem.Text == "--निवडा--")
                            {
                                string popupScript2 = "<script language='javascript'>alert('क्षेत्राचा प्रकार निवडा.');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                                return;
                            }
                        

                            if (Convert.ToUInt32(drpAreaType.SelectedItem.Value) == 1)
                            {
                                //,'" + System.DateTime.Today.Date.ToString("MM-dd-yyyy") + "'
                                obj.funInserSingleValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_newSurvey", "ccode, talathi_sevarthid,newpin, newpin1,newpin2, newpin3, newpin4, newpin5, newpin6, newpin7, newpin8,tenure_code, unit, area_type, culti_area, assessment,potkharaba", "'" + Convert.ToString(Session["ccode"]) + "','" + Convert.ToString(Session["UserName"]) + "','" + Convert.ToString(txtsurvey.Text).Trim() + "','" + Convert.ToString(txtpin1.Text).Trim() + "','" + Convert.ToString(txtpin2.Text).Trim() + "','" + Convert.ToString(txtpin3.Text).Trim() + "','" + Convert.ToString(txtpin4.Text).Trim() + "','" + Convert.ToString(txtpin5.Text).Trim() + "','" + Convert.ToString(txtpin6.Text).Trim() + "','" + Convert.ToString(txtpin7.Text).Trim() + "','" + Convert.ToString(txtpin8.Text).Trim() + "','" + drpTenure.SelectedItem.Value + "','" + drpAreaUnit.SelectedItem.Value + "','" + drpAreaType.SelectedItem.Value + "','"+txtCultiArea.Text+"' , '"+txtAssesment.Text+"','"+txtPotkharaba.Text+"'", Convert.ToString(Session["UserName"]), ref dbCommand);
                            }
                            else
                            {
                                obj.funInserSingleValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_newSurvey", "ccode, talathi_sevarthid,newpin, newpin1,newpin2, newpin3, newpin4, newpin5, newpin6, newpin7, newpin8,tenure_code, unit, area_type,na_area_h, na_assessment", "'" + Convert.ToString(Session["ccode"]) + "','" + Convert.ToString(Session["UserName"]) + "','" + Convert.ToString(txtsurvey.Text).Trim() + "','" + Convert.ToString(txtpin1.Text).Trim() + "','" + Convert.ToString(txtpin2.Text).Trim() + "','" + Convert.ToString(txtpin3.Text).Trim() + "','" + Convert.ToString(txtpin4.Text).Trim() + "','" + Convert.ToString(txtpin5.Text).Trim() + "','" + Convert.ToString(txtpin6.Text).Trim() + "','" + Convert.ToString(txtpin7.Text).Trim() + "','" + Convert.ToString(txtpin8.Text).Trim() + "','" + drpTenure.SelectedItem.Value + "','" + drpAreaUnit.SelectedItem.Value + "','" + drpAreaType.SelectedItem.Value + "','"+txtNA.Text+"','"+txtNAAssesment.Text+"'", Convert.ToString(Session["UserName"]), ref dbCommand);
                            }

                           //// obj.funInserSingleValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_155", "ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,mut_type,mut_name,time", "'" + Convert.ToString(Session["ccode"]) + "','" + Convert.ToString(txtsurvey.Text).Trim() + "','" + Convert.ToString(txtpin1.Text).Trim() + "','" + Convert.ToString(txtpin2.Text).Trim() + "','" + Convert.ToString(txtpin3.Text).Trim() + "','" + Convert.ToString(txtpin4.Text).Trim() + "','" + Convert.ToString(txtpin5.Text).Trim() + "','" + Convert.ToString(txtpin6.Text).Trim() + "','" + Convert.ToString(txtpin7.Text).Trim() + "','" + Convert.ToString(txtpin8.Text).Trim() + "',108,'कलम १५५ च्या आदेशाने नवीन ७/१२ तयार करणे',now()", Convert.ToString(Session["UserName"]), ref dbCommand);

                            dbTransaction.Commit();
                            btnSave.Enabled = false;
                            txtsurvey.Text = string.Empty;
                            txtpin1.Text = string.Empty;
                            txtpin2.Text = string.Empty;
                            txtpin3.Text = string.Empty;
                            txtpin4.Text = string.Empty;
                            txtpin5.Text = string.Empty;
                            txtpin6.Text = string.Empty;
                            txtpin7.Text = string.Empty;
                            txtpin8.Text = string.Empty;

                            txtsurvey.Enabled = true;
                            txtpin1.Enabled = false;
                            txtpin2.Enabled = false;
                            txtpin3.Enabled = false;
                            txtpin4.Enabled = false;
                            txtpin5.Enabled = false;
                            txtpin6.Enabled = false;
                            txtpin7.Enabled = false;
                            txtpin8.Enabled = false;

                            btnGo.Enabled = false;
                            drpTenure.SelectedIndex = 0;
                            drpAreaUnit.SelectedIndex = 0;
                            drpAreaType.SelectedIndex = 0;
                            drpTenure.Enabled = false;
                            drpAreaUnit.Enabled = false;
                            drpAreaType.Enabled = false;

                            txtCultiArea.Text="0.0000";
                            txtPotkharaba.Text = "0.0000";
                            txtAssesment.Text = "0.00";
                            txtNA.Text="0.0000";
                            txtNAAssesment.Text = "0.00";
                             txtCultiArea.Enabled= false;
                             txtPotkharaba.Enabled = false;
                             txtAssesment.Enabled = false;
                             txtNA.Enabled = false;
                             txtNAAssesment.Enabled = false;



                            string popupScript = "<script language='javascript'>alert('माहिती साठवली.');</script>";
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
    protected void txtCultiArea_TextChanged(object sender, EventArgs e)
    {
        if(Convert.ToDouble(txtCultiArea.Text) != 0.000)
        {
            btnSave.Enabled = true;
        }
    }
    protected void txtNA_TextChanged(object sender, EventArgs e)
    {
        if (Convert.ToDouble(txtNA.Text) != 0.000)
        {
            btnSave.Enabled = true;
        }
    }
    protected void txtPotkharaba_TextChanged(object sender, EventArgs e)
    {
        if (Convert.ToDouble(txtPotkharaba.Text) != 0.000)
        {
            btnSave.Enabled = true;
        }
    }
    protected void txtAssesment_TextChanged(object sender, EventArgs e)
    {

    }
}