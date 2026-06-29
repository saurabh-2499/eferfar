using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NIC.WebLMISLibrary;
using System.Data;

public partial class pgCheckSurveyArea : System.Web.UI.Page
{
    clscommonfun con;
    clsCommonFunc func;
    clsCommonFunction obj;
    ExceptionHandling excpt = new ExceptionHandling(); string error = "";
    string survey = "";
    string survey1 = "";


    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

        con = new clscommonfun((clsUser)Session["User"]);
        func = new clsCommonFunc((clsUser)Session["User"]);
        obj = new clsCommonFunction((clsUser)Session["User"]);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {
            int a = con.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "'","");

            tblTotalNoOfSurveys.Text = "गावातील एकूण सर्व्हे : " + a;

            ViewState["total_cnt"] = a;
            txtLimit.Attributes.Add("onkeypress", "IsDigit(this,event)");
            txtSurvey.Attributes.Add("onkeypress", "IsDigit(this,event)");
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        for (int i = 0; i < gdvSurveySearch.Rows.Count; i++)
        {
            CheckBox chk = (CheckBox)gdvSurveySearch.Rows[i].FindControl("chkselect");
            if (chk.Checked == true)
            {
              
                string pin = ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn")).Text;
                string pin1 = ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn1")).Text;
                string pin2 = ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn2")).Text;
                string pin3 = ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn3")).Text;
                string pin4 = ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn4")).Text;
                string pin5 = ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn5")).Text;
                string pin6 = ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn6")).Text;
                string pin7 = ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn7")).Text;
                string pin8 = ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn8")).Text;
                 string area = ((Label)gdvSurveySearch.Rows[i].FindControl("lblTotalAreaH")).Text;
                 string potkharaba = ((Label)gdvSurveySearch.Rows[i].FindControl("lblPotkharaba")).Text;
                 string unit = ((Label)gdvSurveySearch.Rows[i].FindControl("lblUnit")).Text;

                 if (unit == "आर.चौ.मी.")
                 {
                     unit = "2";
                 }
                 else
                 {
                     unit = "1";
                 }

               con.funInserSingleRecord((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_manual_areaunit", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, total_area_h, potkharaba_h, unit_type, mut_gen_flg, mut_no,entry_date", "'" + Session["ccode"] + "','" + pin + "','" + pin1 + "','" + pin2 + "','" + pin3 + "','" + pin4 + "','" + pin5 + "','" + pin6 + "','" + pin7 + "','" + pin8 + "'," + area + "," + potkharaba + "," + unit + ",'false',0,now()");

                  
            }
        }
        string Script = "alert('माहिती साठवली आहे.');";
        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", Script, true);
        bindgrid();
    }

    public void bindgrid()
    {
        if (txtLimit.Text == "" && txtSurvey.Text == "0")
        {
            con.funSetGridList((string)Session["DatabaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7_area as f7a join " + (string)Session["SchemaName"] + ".form7 as f7 on f7a.ccode=f7.ccode and f7a.pin=f7.pin and f7a.pin1=f7.pin1 and f7a.pin2=f7.pin2 and f7a.pin3=f7.pin3 and f7a.pin4=f7.pin4 and f7a.pin5=f7.pin5 and f7a.pin6=f7.pin6 and f7a.pin7=f7.pin7 and f7a.pin8=f7.pin8", "f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8, (case when f7a.na_area_h=0 then  f7a.total_area_h else f7a.na_area_h end) as area,(f7a.potkharaba_a_h+f7a.potkharaba_b_h) as potkharaba,(case when f7.khand_no='2' then  'आर.चौ.मी.' else 'हे.आर.चौ.मी.' end) as unit", "f7a.ccode='" + Convert.ToString(Session["ccode"]) + "'  and f7a.pin !~ E'^[+-]?[0-9]+(\\\\.[0-9]*)?([Ee][+-]?[0-9]+)?\\$' and (f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8) not in (select pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from " + (string)Session["SchemaName"] + ".tbl_manual_areaunit where ccode='" + Convert.ToString(Session["ccode"]) + "')", "f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8  ");
       
        }
        else if (txtLimit.Text != "" && txtSurvey.Text == "0")
        {
            con.funSetGridList((string)Session["DatabaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7_area as f7a join " + (string)Session["SchemaName"] + ".form7 as f7 on f7a.ccode=f7.ccode and f7a.pin=f7.pin and f7a.pin1=f7.pin1 and f7a.pin2=f7.pin2 and f7a.pin3=f7.pin3 and f7a.pin4=f7.pin4 and f7a.pin5=f7.pin5 and f7a.pin6=f7.pin6 and f7a.pin7=f7.pin7 and f7a.pin8=f7.pin8", "f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8, (case when f7a.na_area_h=0 then  f7a.total_area_h else f7a.na_area_h end) as area,(f7a.potkharaba_a_h+f7a.potkharaba_b_h) as potkharaba,(case when f7.khand_no='2' then  'आर.चौ.मी.' else 'हे.आर.चौ.मी.' end) as unit", "f7a.ccode='" + Convert.ToString(Session["ccode"]) + "'  and f7a.pin !~ E'^[+-]?[0-9]+(\\\\.[0-9]*)?([Ee][+-]?[0-9]+)?\\$' and (f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8) not in (select pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from " + (string)Session["SchemaName"] + ".tbl_manual_areaunit where ccode='" + Convert.ToString(Session["ccode"]) + "')", "f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8 limit " + txtLimit.Text);
       
        }
        else if (txtLimit.Text == "" && txtSurvey.Text == "")
        {
            con.funSetGridList((string)Session["DatabaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7_area as f7a join " + (string)Session["SchemaName"] + ".form7 as f7 on f7a.ccode=f7.ccode and f7a.pin=f7.pin and f7a.pin1=f7.pin1 and f7a.pin2=f7.pin2 and f7a.pin3=f7.pin3 and f7a.pin4=f7.pin4 and f7a.pin5=f7.pin5 and f7a.pin6=f7.pin6 and f7a.pin7=f7.pin7 and f7a.pin8=f7.pin8", "f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8, (case when f7a.na_area_h=0 then  f7a.total_area_h else f7a.na_area_h end) as area,(f7a.potkharaba_a_h+f7a.potkharaba_b_h) as potkharaba,(case when f7.khand_no='2' then  'आर.चौ.मी.' else 'हे.आर.चौ.मी.' end) as unit", "f7a.ccode='" + Convert.ToString(Session["ccode"]) + "' and (f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8) not in (select pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from " + (string)Session["SchemaName"] + ".tbl_manual_areaunit where ccode='" + Convert.ToString(Session["ccode"]) + "')", "f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8");
        }
        else if (txtLimit.Text == "" && txtSurvey.Text != "")
        {
            con.funSetGridList((string)Session["DatabaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7_area as f7a join " + (string)Session["SchemaName"] + ".form7 as f7 on f7a.ccode=f7.ccode and f7a.pin=f7.pin and f7a.pin1=f7.pin1 and f7a.pin2=f7.pin2 and f7a.pin3=f7.pin3 and f7a.pin4=f7.pin4 and f7a.pin5=f7.pin5 and f7a.pin6=f7.pin6 and f7a.pin7=f7.pin7 and f7a.pin8=f7.pin8", "f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8, (case when f7a.na_area_h=0 then  f7a.total_area_h else f7a.na_area_h end) as area,(f7a.potkharaba_a_h+f7a.potkharaba_b_h) as potkharaba,(case when f7.khand_no='2' then  'आर.चौ.मी.' else 'हे.आर.चौ.मी.' end) as unit", "f7a.ccode='" + Convert.ToString(Session["ccode"]) + "' and f7a.pin like '"+txtSurvey.Text+"%' and (f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8) not in (select pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from " + (string)Session["SchemaName"] + ".tbl_manual_areaunit where ccode='" + Convert.ToString(Session["ccode"]) + "')", "f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8 ");
       
        } 
        else if (txtLimit.Text != "" && txtSurvey.Text == "")
        {
            con.funSetGridList((string)Session["DatabaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7_area as f7a join " + (string)Session["SchemaName"] + ".form7 as f7 on f7a.ccode=f7.ccode and f7a.pin=f7.pin and f7a.pin1=f7.pin1 and f7a.pin2=f7.pin2 and f7a.pin3=f7.pin3 and f7a.pin4=f7.pin4 and f7a.pin5=f7.pin5 and f7a.pin6=f7.pin6 and f7a.pin7=f7.pin7 and f7a.pin8=f7.pin8", "f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8, (case when f7a.na_area_h=0 then  f7a.total_area_h else f7a.na_area_h end) as area,(f7a.potkharaba_a_h+f7a.potkharaba_b_h) as potkharaba,(case when f7.khand_no='2' then  'आर.चौ.मी.' else 'हे.आर.चौ.मी.' end) as unit", "f7a.ccode='" + Convert.ToString(Session["ccode"]) + "' and (f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8) not in (select pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from " + (string)Session["SchemaName"] + ".tbl_manual_areaunit where ccode='" + Convert.ToString(Session["ccode"]) + "')", "f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8 limit " + txtLimit.Text);
       
        }
        else
        {
            con.funSetGridList((string)Session["DatabaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7_area as f7a join " + (string)Session["SchemaName"] + ".form7 as f7 on f7a.ccode=f7.ccode and f7a.pin=f7.pin and f7a.pin1=f7.pin1 and f7a.pin2=f7.pin2 and f7a.pin3=f7.pin3 and f7a.pin4=f7.pin4 and f7a.pin5=f7.pin5 and f7a.pin6=f7.pin6 and f7a.pin7=f7.pin7 and f7a.pin8=f7.pin8", "f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8, (case when f7a.na_area_h=0 then  f7a.total_area_h else f7a.na_area_h end) as area,(f7a.potkharaba_a_h+f7a.potkharaba_b_h) as potkharaba,(case when f7.khand_no='2' then  'आर.चौ.मी.' else 'हे.आर.चौ.मी.' end) as unit", "f7a.ccode='" + Convert.ToString(Session["ccode"]) + "'  and f7a.pin like '" + txtSurvey.Text + "%' and (f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8) not in (select pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from " + (string)Session["SchemaName"] + ".tbl_manual_areaunit where ccode='" + Convert.ToString(Session["ccode"]) + "')", "f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8 limit " + txtLimit.Text);
       
        }

    }
    protected void btnSelect_Click(object sender, EventArgs e)
    {
        bindgrid();
        Button1.Enabled = true;
    }
}