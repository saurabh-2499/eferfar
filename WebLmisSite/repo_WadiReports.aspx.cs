using System;
using System.Collections.Generic;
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

public partial class WadiReports : System.Web.UI.Page
{
    clscommonfun objclscommonfun;

    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();
        objclscommonfun = new clscommonfun((clsUser)Session["User"]);

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Convert.ToString(Session["ccode"]) == null)
            {
                string popupScriptw = "<script language='javascript'>alert('Please select the Village ....!!!');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScriptw);
                return;
            }

        }
       
    }

    protected void btnchange_Click(object sender, EventArgs e)
    {

        DataSet dssurveyold = objclscommonfun.funReturnDataSet((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "trim(trailing '/' FROM  pin || '/' || pin1 || '/' || pin2 || '/' || pin3 ||'/' || pin4 || '/' ||pin5 || '/' ||pin6 || '/' ||pin7|| '/' ||pin8)  as SurveyNo,trim( trailing '/' FROM newpin||'/'||newpin1||'/'||newpin2||'/'||newpin3||'/'||newpin4||'/'||newpin5||'/'||newpin6||'/'||newpin7||'/'||newpin8) as NewSurveyNo", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and village='OLD' and flag='O' ", "NewSurveyNo");
        DataSet dssurveynew = objclscommonfun.funReturnDataSet((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "trim(trailing '/' FROM  pin || '/' || pin1 || '/' || pin2 || '/' || pin3 ||'/' || pin4 || '/' ||pin5 || '/' ||pin6 || '/' ||pin7|| '/' ||pin8)  as SurveyNo,trim( trailing '/' FROM newpin||'/'||newpin1||'/'||newpin2||'/'||newpin3||'/'||newpin4||'/'||newpin5||'/'||newpin6||'/'||newpin7||'/'||newpin8) as NewSurveyNo", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and village='NEW' and flag='N' ", "NewSurveyNo");

        DataSet dssurveyoldnc = objclscommonfun.funReturnDataSet((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "trim(trailing '/' FROM  pin || '/' || pin1 || '/' || pin2 || '/' || pin3 ||'/' || pin4 || '/' ||pin5 || '/' ||pin6 || '/' ||pin7|| '/' ||pin8)  as SurveyNo,trim( trailing '/' FROM newpin||'/'||newpin1||'/'||newpin2||'/'||newpin3||'/'||newpin4||'/'||newpin5||'/'||newpin6||'/'||newpin7||'/'||newpin8) as NewSurveyNo", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and village='OLD' and flag<>'O' ", "NewSurveyNo");
        DataSet dssurveynewnc = objclscommonfun.funReturnDataSet((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "trim(trailing '/' FROM  pin || '/' || pin1 || '/' || pin2 || '/' || pin3 ||'/' || pin4 || '/' ||pin5 || '/' ||pin6 || '/' ||pin7|| '/' ||pin8)  as SurveyNo,trim( trailing '/' FROM newpin||'/'||newpin1||'/'||newpin2||'/'||newpin3||'/'||newpin4||'/'||newpin5||'/'||newpin6||'/'||newpin7||'/'||newpin8) as NewSurveyNo", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and village='NEW' and flag<>'N' ", "NewSurveyNo");

       // DataSet dsoldvillage = objclscommonfun.funReturnDataSet((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form7_khata", " distinct trim(trailing '/' FROM  pin || '/' || pin1 || '/' || pin2 || '/' || pin3 ||'/' || pin4 || '/' ||pin5 || '/' ||pin6 || '/' ||pin7|| '/' ||pin8)  as SurveyNo", "ccode = '" + Convert.ToString(Session["ccode"]) + "' and marked <> 'Y' and khata_no<>'500001' and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in(select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".temp_wadi where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + txtmutno.Text + "')", "SurveyNo");

        
        Session["oldvillagename"] = objclscommonfun.funReturnSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_village_census", "village_name", "ccode='" + Convert.ToString(Session["ccode"]) + "'", "");
        Session["newvillagename"] = objclscommonfun.funReturnSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_village_census", "village_name", "ccode='" + Convert.ToString(Session["NewCcode"]) + "'", "");

        Session["dssurveyold"] = dssurveyold;
        Session["dssurveynew"] = dssurveynew;
        Session["dssurveyoldnc"] = dssurveyoldnc;
        Session["dssurveynewnc"] = dssurveynewnc;
       // Session["dsoldvillage"] = dsoldvillage;

     

        //openreport()
        ClientScript.RegisterStartupScript(GetType(), "Javascript", "javascript:openreport(); ", true);
    }
    
}