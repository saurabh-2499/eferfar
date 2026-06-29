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

public partial class pgAreaUnitCorrectSurvey : System.Web.UI.Page
{
    clscommonfun con;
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
            Cache[Page.Request.FilePath + "page_heading"] = "कृषिक ७/१२ चे क्षेत्र २० हेक्टर पेक्षा जास्त,अकृषिक ७/१२ चे क्षेत्र ९९ आर पेक्षा जास्त असुन सदर क्षेत्र व एकक बरोबर असल्याने  आधिकारी यांची मान्यता घेणे ";

            string imaginary_mut_no_flag = con.funReturnSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_village_census_check", "imaginary_mut_no_check", "ccode='" + Convert.ToString(Session["ccode"]) + "'", "");
            if (Convert.ToBoolean(imaginary_mut_no_flag))
            {
                Session["imaginary_mutno"] = "100000";
            }
            else
            {
                Session["imaginary_mutno"] = "5000000";
            }
            string pincase = "rtrim(((CASE WHEN f7.pin<>'' THEN cast(f7.pin as text)|| '/' WHEN f7.pin='' THEN '' END)  ||";
            pincase += "(CASE WHEN f7.pin1<>'' THEN cast(f7.pin1 as text)|| '/' WHEN f7.pin1='' THEN '' END)  ||";
            pincase += "(CASE WHEN f7.pin2<>'' THEN cast(f7.pin2 as text)|| '/' WHEN f7.pin2='' THEN '' END)  ||";
            pincase += "(CASE WHEN f7.pin3<>'' THEN cast(f7.pin3 as text)|| '/' WHEN f7.pin3='' THEN '' END)  ||";
            pincase += "(CASE WHEN f7.pin4<>'' THEN cast(f7.pin4 as text)|| '/' WHEN f7.pin4='' THEN '' END)  ||";
            pincase += "(CASE WHEN f7.pin5<>'' THEN cast(f7.pin5 as text)|| '/' WHEN f7.pin5='' THEN '' END)  ||";
            pincase += "(CASE WHEN f7.pin6<>'' THEN cast(f7.pin6 as text)|| '/' WHEN f7.pin6='' THEN '' END)  ||";
            pincase += "(CASE WHEN f7.pin7<>'' THEN cast(f7.pin7 as text)|| '/' WHEN f7.pin7='' THEN '' END)  ||";
            pincase += "(CASE WHEN f7.pin8<>'' THEN cast(f7.pin8 as text)|| '/' WHEN f7.pin8='' THEN '' END)),'/')AS pins";


            //DataSet ds_survey = obj.funReturnDataSet((string)Session["DataBaseName"], "( SELECT sum(f7k.total_area_h+f7k.potkharaba) as area ,f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8," + pincase + "  FROM  " + (string)Session["SchemaName"] + ".form7 as f7 join " + (string)Session["SchemaName"] + ".form7_khata as f7k on f7.ccode=f7k.ccode and f7.pin=f7k.pin and	f7.pin1=f7k.pin1  and	f7.pin2=f7k.pin2  and f7.pin3=f7k.pin3  and	f7.pin4=f7k.pin4  and	f7.pin5=f7k.pin5  and		f7.pin6=f7k.pin6  and	f7.pin7=f7k.pin7  and	f7.pin8=f7k.pin8  ", "*,'' as is_khata_selected,'कृषिक ७/१२'  as type,'हेक्टर.आर.चौ.मी.' as unit, '1' as unit_code, 'सदर ७/१२ चे क्षेत्र व एकक, हस्तलिखीत अभिलेख व इतर दस्तावेज मी स्वतः तपासुन योग्य असल्याचे निदर्शनास आल्याने सदर ७/१२ फेरफार घेण्यास पात्र आहे.' as talathi_remark ,'' as talathi_remark_check ,'' as ah1_flag", " f7.ccode='" + Convert.ToString(Session["ccode"]) + "'  and khand_no<>'2' and f7k.marked<>'Y' group by f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8 ) as tmp where area>20 and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)  not in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + (string)Session["SchemaName"] + ".tbl_allowbigsurvey where ccode='" + Convert.ToString(Session["ccode"]) + "' )  	union    ( select *,'' as is_khata_selected ,'अकृषिक ७/१२'  as type,'आर.चौ.मी.' as unit, '2' as unit_code ,'सदर ७/१२ चे क्षेत्र व एकक, हस्तलिखीत अभिलेख व इतर दस्तावेज मी स्वतः तपासुन योग्य असल्याचे निदर्शनास आल्याने सदर ७/१२ फेरफार घेण्यास पात्र आहे.' as talathi_remark ,'' as talathi_remark_check ,'' as ah1_flag   from ( SELECT sum(f7k.total_area_h+f7k.potkharaba) as area ,f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8 ," + pincase + " FROM " + (string)Session["SchemaName"] + ".form7 as f7 join " + (string)Session["SchemaName"] + ".form7_khata as f7k on f7.ccode=f7k.ccode 	and	f7.pin=f7k.pin and	f7.pin1=f7k.pin1  and	f7.pin2=f7k.pin2  and 	f7.pin3=f7k.pin3  and	f7.pin4=f7k.pin4  and	f7.pin5=f7k.pin5  and	    f7.pin6=f7k.pin6  and	f7.pin7=f7k.pin7  and	f7.pin8=f7k.pin8  where f7.ccode='" + Convert.ToString(Session["ccode"]) + "'   and khand_no='2' and f7k.marked<>'Y' group by f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8) as tmp where area>99 and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)  not in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + (string)Session["SchemaName"] + ".tbl_allowbigsurvey where ccode='" + Convert.ToString(Session["ccode"]) + "' ) )", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
            // DataSet ds_survey = obj.funReturnDataSet((string)Session["DataBaseName"], "(  sum(f7k.total_area_h+f7k.potkharaba) as area ,f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8,"   + pincase + "  FROM  " + (string)Session["SchemaName"] + ".form7 as f7 join " + (string)Session["SchemaName"] + ".form7_khata as f7k on f7.ccode=f7k.ccode and f7.pin=f7k.pin and	f7.pin1=f7k.pin1  and	f7.pin2=f7k.pin2  and f7.pin3=f7k.pin3  and	f7.pin4=f7k.pin4  and f7.pin5=f7k.pin5  and f7.pin6=f7k.pin6  and f7.pin7=f7k.pin7  and	f7.pin8=f7k.pin8", "(select distinct *,'' as is_khata_selected,'कृषिक ७/१२'  as type,'हेक्टर.आर.चौ.मी.' as unit, '1' as unit_code, 'सदर ७/१२ चे क्षेत्र व एकक, हस्तलिखीत अभिलेख व इतर दस्तावेज मी स्वतः तपासुन योग्य असल्याचे निदर्शनास आल्याने सदर ७/१२ फेरफार घेण्यास पात्र आहे.' as talathi_remark ,'' as talathi_remark_check ,'' as ah1_flag ", " f7.ccode='" + Convert.ToString(Session["ccode"]) + "'  and khand_no<>'2' and f7k.marked<>'Y' group by f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8 ) as tmp where area>20 and  (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)  not in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + (string)Session["SchemaName"] + ".tbl_allowbigsurvey where ccode='" + Convert.ToString(Session["ccode"]) + "' ) union  ( select *,'' as is_khata_selected ,'अकृषिक ७/१२'  as type,'आर.चौ.मी.' as unit, '2' as unit_code ,'सदर ७/१२ चे क्षेत्र व एकक, हस्तलिखीत अभिलेख व इतर दस्तावेज मी स्वतः तपासुन योग्य असल्याचे निदर्शनास आल्याने सदर ७/१२ फेरफार घेण्यास पात्र आहे.' as talathi_remark ,'' as talathi_remark_check ,'' as ah1_flag   from ( SELECT sum(f7k.total_area_h+f7k.potkharaba) as area ,f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8 ,rtrim(((CASE WHEN f7.pin<>'' THEN cast(f7.pin as text)|| '/' WHEN f7.pin='' THEN '' END)  ||(CASE WHEN f7.pin1<>'' THEN cast(f7.pin1 as text)|| '/' WHEN f7.pin1='' THEN '' END)  ||(CASE WHEN f7.pin2<>'' THEN cast(f7.pin2 as text)|| '/' WHEN f7.pin2='' THEN '' END)  ||(CASE WHEN f7.pin3<>'' THEN cast(f7.pin3 as text)|| '/' WHEN f7.pin3='' THEN '' END)  ||(CASE WHEN f7.pin4<>'' THEN cast(f7.pin4 as text)|| '/' WHEN f7.pin4='' THEN '' END)  ||(CASE WHEN f7.pin5<>'' THEN cast(f7.pin5 as text)|| '/' WHEN f7.pin5='' THEN '' END)  ||(CASE WHEN f7.pin6<>'' THEN cast(f7.pin6 as text)|| '/' WHEN f7.pin6='' THEN '' END)  ||(CASE WHEN f7.pin7<>'' THEN cast(f7.pin7 as text)|| '/' WHEN f7.pin7='' THEN '' END)  ||(CASE WHEN f7.pin8<>'' THEN cast(f7.pin8 as text)|| '/' WHEN f7.pin8='' THEN '' END)),'/')AS pins FROM " + (string)Session["SchemaName"] + ".form7 as f7 join " + (string)Session["SchemaName"] + ".form7_khata as f7k on f7.ccode=f7k.ccode 	and	f7.pin=f7k.pin and	f7.pin1=f7k.pin1  and	f7.pin2=f7k.pin2  and 	f7.pin3=f7k.pin3  and	f7.pin4=f7k.pin4  and	f7.pin5=f7k.pin5  and	    f7.pin6=f7k.pin6  and	f7.pin7=f7k.pin7  and	f7.pin8=f7k.pin8  where f7.ccode='" + Convert.ToString(Session["ccode"]) + "'   and khand_no='2' and f7k.marked<>'Y' group by f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8) as tmp where area>99 and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)  not in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + (string)Session["SchemaName"] + ".tbl_allowbigsurvey where ccode='" + Convert.ToString(Session["ccode"]) + "' ) ) Order by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 ) union all (select distinct *,'' as is_khata_selected,'कृषिक ७/१२'  as type,'हेक्टर.आर.चौ.मी.' as unit, '1' as unit_code, 'सदर ७/१२ चे क्षेत्र व एकक, हस्तलिखीत अभिलेख व इतर दस्तावेज मी स्वतः तपासुन योग्य असल्याचे निदर्शनास आल्याने सदर ७/१२ फेरफार घेण्यास पात्र आहे.' as talathi_remark ,'' as talathi_remark_check ,'' as ah1_flag  from ( SELECT sum(f7k.net_culti_area_h+f7k.potkharaba_a_h+f7k.potkharaba_b_h) as area , f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8 ,rtrim(((CASE WHEN f7.pin<>'' THEN cast(f7.pin as text)|| '/' WHEN f7.pin='' THEN '' END)  ||(CASE WHEN f7.pin1<>'' THEN cast(f7.pin1 as text)|| '/' WHEN f7.pin1='' THEN '' END)  ||(CASE WHEN f7.pin2<>'' THEN cast(f7.pin2 as text)|| '/' WHEN f7.pin2='' THEN '' END)  ||(CASE WHEN f7.pin3<>'' THEN cast(f7.pin3 as text)|| '/' WHEN f7.pin3='' THEN '' END)  ||(CASE WHEN f7.pin4<>'' THEN cast(f7.pin4 as text)|| '/' WHEN f7.pin4='' THEN '' END)  ||(CASE WHEN f7.pin5<>'' THEN cast(f7.pin5 as text)|| '/' WHEN f7.pin5='' THEN '' END)  ||(CASE WHEN f7.pin6<>'' THEN cast(f7.pin6 as text)|| '/' WHEN f7.pin6='' THEN '' END)  ||(CASE WHEN f7.pin7<>'' THEN cast(f7.pin7 as text)|| '/' WHEN f7.pin7='' THEN '' END)  ||(CASE WHEN f7.pin8<>'' THEN cast(f7.pin8 as text)|| '/' WHEN f7.pin8='' THEN '' END)),'/')AS pins  FROM " + (string)Session["SchemaName"] + ".form7 as f7 join " + (string)Session["SchemaName"] + ".form7_area as f7k on f7.ccode=f7k.ccode and	f7.pin=f7k.pin and f7.pin1=f7k.pin1  and	f7.pin2=f7k.pin2  and f7.pin3=f7k.pin3  and f7.pin4=f7k.pin4  and	f7.pin5=f7k.pin5  and	f7.pin6=f7k.pin6  and	f7.pin7=f7k.pin7  and	f7.pin8=f7k.pin8  where f7.ccode='" + Convert.ToString(Session["ccode"]) + "'  and khand_no<>'2' and (f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".tbl_allowbigsurvey where ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='5' and pin1='' and pin2='' and pin3='' and pin4='' and pin5='' and pin6='' and pin7='' and pin8='' and approval_flag=true) group by  f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8  ) as tmp where area>20 union select * ,'' as is_khata_selected,'कृषिक ७/१२'  as type,'हेक्टर.आर.चौ.मी.' as unit, '1' as unit_code, 'सदर ७/१२ चे क्षेत्र व एकक, हस्तलिखीत अभिलेख व इतर दस्तावेज मी स्वतः तपासुन योग्य असल्याचे निदर्शनास आल्याने सदर ७/१२ फेरफार घेण्यास पात्र आहे.' as talathi_remark ,'' as talathi_remark_check ,'' as ah1_flag  from ( SELECT sum(f7k.na_area_h+f7k.potkharaba_a_h+f7k.potkharaba_b_h) as area, f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8,rtrim(((CASE WHEN f7.pin<>'' THEN cast(f7.pin as text)|| '/' WHEN f7.pin='' THEN '' END)  ||(CASE WHEN f7.pin1<>'' THEN cast(f7.pin1 as text)|| '/' WHEN f7.pin1='' THEN '' END)  ||(CASE WHEN f7.pin2<>'' THEN cast(f7.pin2 as text)|| '/' WHEN f7.pin2='' THEN '' END)  ||(CASE WHEN f7.pin3<>'' THEN cast(f7.pin3 as text)|| '/' WHEN f7.pin3='' THEN '' END)  ||(CASE WHEN f7.pin4<>'' THEN cast(f7.pin4 as text)|| '/' WHEN f7.pin4='' THEN '' END)  ||(CASE WHEN f7.pin5<>'' THEN cast(f7.pin5 as text)|| '/' WHEN f7.pin5='' THEN '' END)  ||(CASE WHEN f7.pin6<>'' THEN cast(f7.pin6 as text)|| '/' WHEN f7.pin6='' THEN '' END)  ||(CASE WHEN f7.pin7<>'' THEN cast(f7.pin7 as text)|| '/' WHEN f7.pin7='' THEN '' END)  ||(CASE WHEN f7.pin8<>'' THEN cast(f7.pin8 as text)|| '/' WHEN f7.pin8='' THEN '' END)),'/')AS pins   FROM " + (string)Session["SchemaName"] + ".form7 as f7 join " + (string)Session["SchemaName"] + ".form7_area as f7k on f7.ccode=f7k.ccode and	f7.pin=f7k.pin and	f7.pin1=f7k.pin1  and	f7.pin2=f7k.pin2  and f7.pin3=f7k.pin3  and	f7.pin4=f7k.pin4  and	f7.pin5=f7k.pin5  and	f7.pin6=f7k.pin6  and	f7.pin7=f7k.pin7  and	f7.pin8=f7k.pin8 where f7.ccode='" + Convert.ToString(Session["ccode"]) + "'  and khand_no='2' and (f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".tbl_allowbigsurvey where ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='5' and pin1='' and pin2='' and pin3='' and pin4='' and pin5='' and pin6='' and pin7='' and pin8='' and approval_flag=true) group by  f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8) as tmp where area>100 )", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
            //////  DataSet ds_survey = obj.funReturnDataSet((string)Session["DataBaseName"], " (select distinct *,'' as is_khata_selected,'कृषिक ७/१२'  as type,'हेक्टर.आर.चौ.मी.' as unit, '1' as unit_code, 'सदर ७/१२ चे क्षेत्र व एकक, हस्तलिखीत अभिलेख व इतर दस्तावेज मी स्वतः तपासुन योग्य असल्याचे निदर्शनास आल्याने सदर ७/१२ फेरफार घेण्यास पात्र आहे.' as talathi_remark ,'' as talathi_remark_check ,'' as ah1_flag  from ( SELECT sum(f7k.total_area_h+f7k.potkharaba) as area ,f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8,rtrim(((CASE WHEN f7.pin<>'' THEN cast(f7.pin as text)|| '/' WHEN f7.pin='' THEN '' END)  ||(CASE WHEN f7.pin1<>'' THEN cast(f7.pin1 as text)|| '/' WHEN f7.pin1='' THEN '' END)  ||(CASE WHEN f7.pin2<>'' THEN cast(f7.pin2 as text)|| '/' WHEN f7.pin2='' THEN '' END)  ||(CASE WHEN f7.pin3<>'' THEN cast(f7.pin3 as text)|| '/' WHEN f7.pin3='' THEN '' END)  ||(CASE WHEN f7.pin4<>'' THEN cast(f7.pin4 as text)|| '/' WHEN f7.pin4='' THEN '' END)  ||(CASE WHEN f7.pin5<>'' THEN cast(f7.pin5 as text)|| '/' WHEN f7.pin5='' THEN '' END)  ||(CASE WHEN f7.pin6<>'' THEN cast(f7.pin6 as text)|| '/' WHEN f7.pin6='' THEN '' END)  ||(CASE WHEN f7.pin7<>'' THEN cast(f7.pin7 as text)|| '/' WHEN f7.pin7='' THEN '' END)  ||(CASE WHEN f7.pin8<>'' THEN cast(f7.pin8 as text)|| '/' WHEN f7.pin8='' THEN '' END)),'/')AS pins  FROM  " + (string)Session["SchemaName"] + ".form7 as f7 join " + (string)Session["SchemaName"] + ".form7_khata as f7k on f7.ccode=f7k.ccode and f7.pin=f7k.pin and	f7.pin1=f7k.pin1  and	f7.pin2=f7k.pin2  and f7.pin3=f7k.pin3  and	f7.pin4=f7k.pin4  and f7.pin5=f7k.pin5  and f7.pin6=f7k.pin6  and f7.pin7=f7k.pin7  and	f7.pin8=f7k.pin8 WHERE  f7.ccode='" + Convert.ToString(Session["ccode"]) + "'  and khand_no<>'2' and f7k.marked<>'Y' group by f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8 ) as tmp where area>20 and  (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)  not in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + (string)Session["SchemaName"] + ".tbl_allowbigsurvey where ccode='" + Convert.ToString(Session["ccode"]) + "' ) union  ( select *,'' as is_khata_selected ,'अकृषिक ७/१२'  as type,'आर.चौ.मी.' as unit, '2' as unit_code ,'सदर ७/१२ चे क्षेत्र व एकक, हस्तलिखीत अभिलेख व इतर दस्तावेज मी स्वतः तपासुन योग्य असल्याचे निदर्शनास आल्याने सदर ७/१२ फेरफार घेण्यास पात्र आहे.' as talathi_remark ,'' as talathi_remark_check ,'' as ah1_flag   from ( SELECT sum(f7k.total_area_h+f7k.potkharaba) as area ,f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8 ,rtrim(((CASE WHEN f7.pin<>'' THEN cast(f7.pin as text)|| '/' WHEN f7.pin='' THEN '' END)  ||(CASE WHEN f7.pin1<>'' THEN cast(f7.pin1 as text)|| '/' WHEN f7.pin1='' THEN '' END)  ||(CASE WHEN f7.pin2<>'' THEN cast(f7.pin2 as text)|| '/' WHEN f7.pin2='' THEN '' END)  ||(CASE WHEN f7.pin3<>'' THEN cast(f7.pin3 as text)|| '/' WHEN f7.pin3='' THEN '' END)  ||(CASE WHEN f7.pin4<>'' THEN cast(f7.pin4 as text)|| '/' WHEN f7.pin4='' THEN '' END)  ||(CASE WHEN f7.pin5<>'' THEN cast(f7.pin5 as text)|| '/' WHEN f7.pin5='' THEN '' END)  ||(CASE WHEN f7.pin6<>'' THEN cast(f7.pin6 as text)|| '/' WHEN f7.pin6='' THEN '' END)  ||(CASE WHEN f7.pin7<>'' THEN cast(f7.pin7 as text)|| '/' WHEN f7.pin7='' THEN '' END)  ||(CASE WHEN f7.pin8<>'' THEN cast(f7.pin8 as text)|| '/' WHEN f7.pin8='' THEN '' END)),'/')AS pins FROM " + (string)Session["SchemaName"] + ".form7 as f7 join " + (string)Session["SchemaName"] + ".form7_khata as f7k on f7.ccode=f7k.ccode 	and	f7.pin=f7k.pin and	f7.pin1=f7k.pin1  and	f7.pin2=f7k.pin2  and 	f7.pin3=f7k.pin3  and	f7.pin4=f7k.pin4  and	f7.pin5=f7k.pin5  and	    f7.pin6=f7k.pin6  and	f7.pin7=f7k.pin7  and	f7.pin8=f7k.pin8  where f7.ccode='" + Convert.ToString(Session["ccode"]) + "'   and khand_no='2' and f7k.marked<>'Y' group by f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8) as tmp where area>99 and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)  not in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + (string)Session["SchemaName"] + ".tbl_allowbigsurvey where ccode='" + Convert.ToString(Session["ccode"]) + "' ) ) Order by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  ) union (select distinct *,'' as is_khata_selected,'कृषिक ७/१२'  as type,'हेक्टर.आर.चौ.मी.' as unit, '1' as unit_code, 'सदर ७/१२ चे क्षेत्र व एकक, हस्तलिखीत अभिलेख व इतर दस्तावेज मी स्वतः तपासुन योग्य असल्याचे निदर्शनास आल्याने सदर ७/१२ फेरफार घेण्यास पात्र आहे.' as talathi_remark ,'' as talathi_remark_check ,'' as ah1_flag  from ( SELECT sum(f7k.net_culti_area_h+f7k.potkharaba_a_h+f7k.potkharaba_b_h) as area , f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8 ,rtrim(((CASE WHEN f7.pin<>'' THEN cast(f7.pin as text)|| '/' WHEN f7.pin='' THEN '' END)  ||(CASE WHEN f7.pin1<>'' THEN cast(f7.pin1 as text)|| '/' WHEN f7.pin1='' THEN '' END)  ||(CASE WHEN f7.pin2<>'' THEN cast(f7.pin2 as text)|| '/' WHEN f7.pin2='' THEN '' END)  ||(CASE WHEN f7.pin3<>'' THEN cast(f7.pin3 as text)|| '/' WHEN f7.pin3='' THEN '' END)  ||(CASE WHEN f7.pin4<>'' THEN cast(f7.pin4 as text)|| '/' WHEN f7.pin4='' THEN '' END)  ||(CASE WHEN f7.pin5<>'' THEN cast(f7.pin5 as text)|| '/' WHEN f7.pin5='' THEN '' END)  ||(CASE WHEN f7.pin6<>'' THEN cast(f7.pin6 as text)|| '/' WHEN f7.pin6='' THEN '' END)  ||(CASE WHEN f7.pin7<>'' THEN cast(f7.pin7 as text)|| '/' WHEN f7.pin7='' THEN '' END)  ||(CASE WHEN f7.pin8<>'' THEN cast(f7.pin8 as text)|| '/' WHEN f7.pin8='' THEN '' END)),'/')AS pins  FROM " + (string)Session["SchemaName"] + ".form7 as f7 join " + (string)Session["SchemaName"] + ".form7_area as f7k on f7.ccode=f7k.ccode and	f7.pin=f7k.pin and f7.pin1=f7k.pin1  and	f7.pin2=f7k.pin2  and f7.pin3=f7k.pin3  and f7.pin4=f7k.pin4  and	f7.pin5=f7k.pin5  and	f7.pin6=f7k.pin6  and	f7.pin7=f7k.pin7  and	f7.pin8=f7k.pin8  where f7.ccode='" + Convert.ToString(Session["ccode"]) + "'  and khand_no<>'2' and (f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".tbl_allowbigsurvey where ccode='" + Convert.ToString(Session["ccode"]) + "' and approval_flag=true) group by  f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8  ) as tmp where area>20 union select * ,'' as is_khata_selected,'अकृषिक ७/१२'  as type,'आर.चौ.मी.' as unit, '2' as unit_code, 'सदर ७/१२ चे क्षेत्र व एकक, हस्तलिखीत अभिलेख व इतर दस्तावेज मी स्वतः तपासुन योग्य असल्याचे निदर्शनास आल्याने सदर ७/१२ फेरफार घेण्यास पात्र आहे.' as talathi_remark ,'' as talathi_remark_check ,'' as ah1_flag  from ( SELECT sum(f7k.na_area_h+f7k.potkharaba_a_h+f7k.potkharaba_b_h) as area, f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8,rtrim(((CASE WHEN f7.pin<>'' THEN cast(f7.pin as text)|| '/' WHEN f7.pin='' THEN '' END)  ||(CASE WHEN f7.pin1<>'' THEN cast(f7.pin1 as text)|| '/' WHEN f7.pin1='' THEN '' END)  ||(CASE WHEN f7.pin2<>'' THEN cast(f7.pin2 as text)|| '/' WHEN f7.pin2='' THEN '' END)  ||(CASE WHEN f7.pin3<>'' THEN cast(f7.pin3 as text)|| '/' WHEN f7.pin3='' THEN '' END)  ||(CASE WHEN f7.pin4<>'' THEN cast(f7.pin4 as text)|| '/' WHEN f7.pin4='' THEN '' END)  ||(CASE WHEN f7.pin5<>'' THEN cast(f7.pin5 as text)|| '/' WHEN f7.pin5='' THEN '' END)  ||(CASE WHEN f7.pin6<>'' THEN cast(f7.pin6 as text)|| '/' WHEN f7.pin6='' THEN '' END)  ||(CASE WHEN f7.pin7<>'' THEN cast(f7.pin7 as text)|| '/' WHEN f7.pin7='' THEN '' END)  ||(CASE WHEN f7.pin8<>'' THEN cast(f7.pin8 as text)|| '/' WHEN f7.pin8='' THEN '' END)),'/')AS pins   FROM " + (string)Session["SchemaName"] + ".form7 as f7 join " + (string)Session["SchemaName"] + ".form7_area as f7k on f7.ccode=f7k.ccode and	f7.pin=f7k.pin and	f7.pin1=f7k.pin1  and	f7.pin2=f7k.pin2  and f7.pin3=f7k.pin3  and	f7.pin4=f7k.pin4  and	f7.pin5=f7k.pin5  and	f7.pin6=f7k.pin6  and	f7.pin7=f7k.pin7  and	f7.pin8=f7k.pin8 where f7.ccode='" + Convert.ToString(Session["ccode"]) + "'  and khand_no='2' and (f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".tbl_allowbigsurvey where ccode='" + Convert.ToString(Session["ccode"]) + "' and approval_flag=true) group by  f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8) as tmp where area>100 ) Order by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
           ////  DataSet ds_survey = obj.funReturnDataSet((string)Session["DataBaseName"] "(( SELECT sum(f7k.total_area_h+f7k.potkharaba) as area ,f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8," + pincase + "  FROM  " + (string)Session["SchemaName"] + ".form7 as f7 join " + (string)Session["SchemaName"] + ".form7_khata as f7k on f7.ccode=f7k.ccode and f7.pin=f7k.pin and	f7.pin1=f7k.pin1  and	f7.pin2=f7k.pin2  and f7.pin3=f7k.pin3  and	f7.pin4=f7k.pin4  and	f7.pin5=f7k.pin5  and		f7.pin6=f7k.pin6  and	f7.pin7=f7k.pin7  and	f7.pin8=f7k.pin8  ", "*,'' as is_khata_selected,'कृषिक ७/१२'  as type,'हेक्टर.आर.चौ.मी.' as unit, '1' as unit_code, 'सदर ७/१२ चे क्षेत्र व एकक, हस्तलिखीत अभिलेख व इतर दस्तावेज मी स्वतः तपासुन योग्य असल्याचे निदर्शनास आल्याने सदर ७/१२ फेरफार घेण्यास पात्र आहे.' as talathi_remark ,'' as talathi_remark_check ,'' as ah1_flag", " f7.ccode='" + Convert.ToString(Session["ccode"]) + "'  and khand_no<>'2' and f7k.marked<>'Y' group by f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8 ) as tmp where area>20 and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)  not in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + (string)Session["SchemaName"] + ".tbl_allowbigsurvey where ccode='" + Convert.ToString(Session["ccode"]) + "' )  	union    ( select *,'' as is_khata_selected ,'अकृषिक ७/१२'  as type,'आर.चौ.मी.' as unit, '2' as unit_code ,'सदर ७/१२ चे क्षेत्र व एकक, हस्तलिखीत अभिलेख व इतर दस्तावेज मी स्वतः तपासुन योग्य असल्याचे निदर्शनास आल्याने सदर ७/१२ फेरफार घेण्यास पात्र आहे.' as talathi_remark ,'' as talathi_remark_check ,'' as ah1_flag   from ( SELECT sum(f7k.total_area_h+f7k.potkharaba) as area ,f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8 ," + pincase + " FROM " + (string)Session["SchemaName"] + ".form7 as f7 join " + (string)Session["SchemaName"] + ".form7_khata as f7k on f7.ccode=f7k.ccode 	and	f7.pin=f7k.pin and	f7.pin1=f7k.pin1  and	f7.pin2=f7k.pin2  and 	f7.pin3=f7k.pin3  and	f7.pin4=f7k.pin4  and	f7.pin5=f7k.pin5  and	    f7.pin6=f7k.pin6  and	f7.pin7=f7k.pin7  and	f7.pin8=f7k.pin8  where f7.ccode='" + Convert.ToString(Session["ccode"]) + "'   and khand_no='2' and f7k.marked<>'Y' group by f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8) as tmp where area>99 and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)  not in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + (string)Session["SchemaName"] + ".tbl_allowbigsurvey where ccode='" + Convert.ToString(Session["ccode"]) + "' ) ) Order by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) union ((select distinct *,'' as is_khata_selected,'कृषिक ७/१२'  as type,'हेक्टर.आर.चौ.मी.' as unit, '1' as unit_code, 'सदर ७/१२ चे क्षेत्र व एकक, हस्तलिखीत अभिलेख व इतर दस्तावेज मी स्वतः तपासुन योग्य असल्याचे निदर्शनास आल्याने सदर ७/१२ फेरफार घेण्यास पात्र आहे.' as talathi_remark ,'' as talathi_remark_check ,'' as ah1_flag  from ( SELECT sum(f7k.net_culti_area_h+f7k.potkharaba_a_h+f7k.potkharaba_b_h) as area , f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8 ," + pincase + "  FROM mhrorwas_man.form7 as f7 join mhrorwas_man.form7_area as f7k on f7.ccode=f7k.ccode and	f7.pin=f7k.pin and f7.pin1=f7k.pin1  and	f7.pin2=f7k.pin2  and f7.pin3=f7k.pin3  and f7.pin4=f7k.pin4  and	f7.pin5=f7k.pin5  and	f7.pin6=f7k.pin6  and	f7.pin7=f7k.pin7  and	f7.pin8=f7k.pin8  where f7.ccode='" + Convert.ToString(Session["ccode"]) + "'  and khand_no<>'2' and (f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".tbl_allowbigsurvey where ccode='" + Convert.ToString(Session["ccode"]) + "'  and approval_flag=true) group by  f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8  ) as tmp where area>20 union select * ,'' as is_khata_selected,'कृषिक ७/१२'  as type,'हेक्टर.आर.चौ.मी.' as unit, '1' as unit_code, 'सदर ७/१२ चे क्षेत्र व एकक, हस्तलिखीत अभिलेख व इतर दस्तावेज मी स्वतः तपासुन योग्य असल्याचे निदर्शनास आल्याने सदर ७/१२ फेरफार घेण्यास पात्र आहे.' as talathi_remark ,'' as talathi_remark_check ,'' as ah1_flag  from ( SELECT sum(f7k.na_area_h+f7k.potkharaba_a_h+f7k.potkharaba_b_h) as area, f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8," + pincase + "  FROM mhrorwas_man.form7 as f7 join " + (string)Session["SchemaName"] + ".form7_area as f7k on f7.ccode=f7k.ccode and	f7.pin=f7k.pin and	f7.pin1=f7k.pin1  and	f7.pin2=f7k.pin2  and f7.pin3=f7k.pin3  and	f7.pin4=f7k.pin4  and	f7.pin5=f7k.pin5  and	f7.pin6=f7k.pin6  and	f7.pin7=f7k.pin7  and	f7.pin8=f7k.pin8 where f7.ccode='" + Convert.ToString(Session["ccode"]) + "'  and khand_no='2' and (f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".tbl_allowbigsurvey where ccode='" + Convert.ToString(Session["ccode"]) + "'  and approval_flag=true) group by  f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8) as tmp where area>100 ) Order by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) ", "");
           // DataSet ds_survey_f7a = obj.funReturnDataSet((string)Session["DataBaseName"], "( SELECT sum(f7k.total_area_h+f7k.potkharaba) as area ,f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8," + pincase + "  FROM  " + (string)Session["SchemaName"] + ".form7 as f7 join " + (string)Session["SchemaName"] + ".form7_khata as f7k on f7.ccode=f7k.ccode and f7.pin=f7k.pin and	f7.pin1=f7k.pin1  and	f7.pin2=f7k.pin2  and f7.pin3=f7k.pin3  and	f7.pin4=f7k.pin4  and	f7.pin5=f7k.pin5  and		f7.pin6=f7k.pin6  and	f7.pin7=f7k.pin7  and	f7.pin8=f7k.pin8  ", "*,'' as is_khata_selected,'कृषिक ७/१२'  as type,'हेक्टर.आर.चौ.मी.' as unit, '1' as unit_code, 'सदर ७/१२ चे क्षेत्र व एकक, हस्तलिखीत अभिलेख व इतर दस्तावेज मी स्वतः तपासुन योग्य असल्याचे निदर्शनास आल्याने सदर ७/१२ फेरफार घेण्यास पात्र आहे.' as talathi_remark ,'' as talathi_remark_check ,'' as ah1_flag", " f7.ccode='" + Convert.ToString(Session["ccode"]) + "'  and khand_no<>'2' and f7k.marked<>'Y' group by f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8 ) as tmp where area>20 and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)  not in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + (string)Session["SchemaName"] + ".tbl_allowbigsurvey where ccode='" + Convert.ToString(Session["ccode"]) + "' )  	union    ( select *,'' as is_khata_selected ,'अकृषिक ७/१२'  as type,'आर.चौ.मी.' as unit, '2' as unit_code ,'सदर ७/१२ चे क्षेत्र व एकक, हस्तलिखीत अभिलेख व इतर दस्तावेज मी स्वतः तपासुन योग्य असल्याचे निदर्शनास आल्याने सदर ७/१२ फेरफार घेण्यास पात्र आहे.' as talathi_remark ,'' as talathi_remark_check ,'' as ah1_flag   from ( SELECT sum(f7k.total_area_h+f7k.potkharaba) as area ,f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8 ," + pincase + " FROM " + (string)Session["SchemaName"] + ".form7 as f7 join " + (string)Session["SchemaName"] + ".form7_khata as f7k on f7.ccode=f7k.ccode 	and	f7.pin=f7k.pin and	f7.pin1=f7k.pin1  and	f7.pin2=f7k.pin2  and 	f7.pin3=f7k.pin3  and	f7.pin4=f7k.pin4  and	f7.pin5=f7k.pin5  and	    f7.pin6=f7k.pin6  and	f7.pin7=f7k.pin7  and	f7.pin8=f7k.pin8  where f7.ccode='" + Convert.ToString(Session["ccode"]) + "'   and khand_no='2' and f7k.marked<>'Y' group by f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8) as tmp where area>99 and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)  not in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + (string)Session["SchemaName"] + ".tbl_allowbigsurvey where ccode='" + Convert.ToString(Session["ccode"]) + "' ) )", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
          //  DataSet ds_survey = obj.funReturnDataSet((string)Session["DataBaseName"],

           //// DataSet ds_survey = obj.funReturnDataSet((string)Session["DataBaseName"], " (select distinct *,'' as is_khata_selected,'कृषिक ७/१२'  as type,'हेक्टर.आर.चौ.मी.' as unit, '1' as unit_code, 'सदर ७/१२ चे क्षेत्र व एकक, हस्तलिखीत अभिलेख व इतर दस्तावेज मी स्वतः तपासुन योग्य असल्याचे निदर्शनास आल्याने सदर ७/१२ फेरफार घेण्यास पात्र आहे.' as talathi_remark ,'' as talathi_remark_check ,'' as ah1_flag  from ( SELECT sum(f7k.total_area_h+f7k.potkharaba) as area ,f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8,rtrim(((CASE WHEN f7.pin<>'' THEN cast(f7.pin as text)|| '/' WHEN f7.pin='' THEN '' END)  ||(CASE WHEN f7.pin1<>'' THEN cast(f7.pin1 as text)|| '/' WHEN f7.pin1='' THEN '' END)  ||(CASE WHEN f7.pin2<>'' THEN cast(f7.pin2 as text)|| '/' WHEN f7.pin2='' THEN '' END)  ||(CASE WHEN f7.pin3<>'' THEN cast(f7.pin3 as text)|| '/' WHEN f7.pin3='' THEN '' END)  ||(CASE WHEN f7.pin4<>'' THEN cast(f7.pin4 as text)|| '/' WHEN f7.pin4='' THEN '' END)  ||(CASE WHEN f7.pin5<>'' THEN cast(f7.pin5 as text)|| '/' WHEN f7.pin5='' THEN '' END)  ||(CASE WHEN f7.pin6<>'' THEN cast(f7.pin6 as text)|| '/' WHEN f7.pin6='' THEN '' END)  ||(CASE WHEN f7.pin7<>'' THEN cast(f7.pin7 as text)|| '/' WHEN f7.pin7='' THEN '' END)  ||(CASE WHEN f7.pin8<>'' THEN cast(f7.pin8 as text)|| '/' WHEN f7.pin8='' THEN '' END)),'/')AS pins  FROM  " + (string)Session["SchemaName"] + ".form7 as f7 join " + (string)Session["SchemaName"] + ".form7_khata as f7k on f7.ccode=f7k.ccode and f7.pin=f7k.pin and	f7.pin1=f7k.pin1  and	f7.pin2=f7k.pin2  and f7.pin3=f7k.pin3  and	f7.pin4=f7k.pin4  and f7.pin5=f7k.pin5  and f7.pin6=f7k.pin6  and f7.pin7=f7k.pin7  and	f7.pin8=f7k.pin8 WHERE  f7.ccode='" + Convert.ToString(Session["ccode"]) + "'  and khand_no<>'2' and f7k.marked<>'Y' group by f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8 ) as tmp where area>20 and  (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)  not in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + (string)Session["SchemaName"] + ".tbl_allowbigsurvey where ccode='" + Convert.ToString(Session["ccode"]) + "' ) union  ( select *,'' as is_khata_selected ,'अकृषिक ७/१२'  as type,'आर.चौ.मी.' as unit, '2' as unit_code ,'सदर ७/१२ चे क्षेत्र व एकक, हस्तलिखीत अभिलेख व इतर दस्तावेज मी स्वतः तपासुन योग्य असल्याचे निदर्शनास आल्याने सदर ७/१२ फेरफार घेण्यास पात्र आहे.' as talathi_remark ,'' as talathi_remark_check ,'' as ah1_flag   from ( SELECT sum(f7k.total_area_h+f7k.potkharaba) as area ,f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8 ,rtrim(((CASE WHEN f7.pin<>'' THEN cast(f7.pin as text)|| '/' WHEN f7.pin='' THEN '' END)  ||(CASE WHEN f7.pin1<>'' THEN cast(f7.pin1 as text)|| '/' WHEN f7.pin1='' THEN '' END)  ||(CASE WHEN f7.pin2<>'' THEN cast(f7.pin2 as text)|| '/' WHEN f7.pin2='' THEN '' END)  ||(CASE WHEN f7.pin3<>'' THEN cast(f7.pin3 as text)|| '/' WHEN f7.pin3='' THEN '' END)  ||(CASE WHEN f7.pin4<>'' THEN cast(f7.pin4 as text)|| '/' WHEN f7.pin4='' THEN '' END)  ||(CASE WHEN f7.pin5<>'' THEN cast(f7.pin5 as text)|| '/' WHEN f7.pin5='' THEN '' END)  ||(CASE WHEN f7.pin6<>'' THEN cast(f7.pin6 as text)|| '/' WHEN f7.pin6='' THEN '' END)  ||(CASE WHEN f7.pin7<>'' THEN cast(f7.pin7 as text)|| '/' WHEN f7.pin7='' THEN '' END)  ||(CASE WHEN f7.pin8<>'' THEN cast(f7.pin8 as text)|| '/' WHEN f7.pin8='' THEN '' END)),'/')AS pins FROM " + (string)Session["SchemaName"] + ".form7 as f7 join " + (string)Session["SchemaName"] + ".form7_khata as f7k on f7.ccode=f7k.ccode 	and	f7.pin=f7k.pin and	f7.pin1=f7k.pin1  and	f7.pin2=f7k.pin2  and 	f7.pin3=f7k.pin3  and	f7.pin4=f7k.pin4  and	f7.pin5=f7k.pin5  and	    f7.pin6=f7k.pin6  and	f7.pin7=f7k.pin7  and	f7.pin8=f7k.pin8  where f7.ccode='" + Convert.ToString(Session["ccode"]) + "'   and khand_no='2' and f7k.marked<>'Y' group by f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8) as tmp where area>99 and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)  not in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + (string)Session["SchemaName"] + ".tbl_allowbigsurvey where ccode='" + Convert.ToString(Session["ccode"]) + "' ) ) Order by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  ) union (select distinct *,'' as is_khata_selected,'कृषिक ७/१२'  as type,'हेक्टर.आर.चौ.मी.' as unit, '1' as unit_code, 'सदर ७/१२ चे क्षेत्र व एकक, हस्तलिखीत अभिलेख व इतर दस्तावेज मी स्वतः तपासुन योग्य असल्याचे निदर्शनास आल्याने सदर ७/१२ फेरफार घेण्यास पात्र आहे.' as talathi_remark ,'' as talathi_remark_check ,'' as ah1_flag  from ( SELECT sum(f7k.net_culti_area_h+f7k.potkharaba_a_h+f7k.potkharaba_b_h) as area , f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8 ,rtrim(((CASE WHEN f7.pin<>'' THEN cast(f7.pin as text)|| '/' WHEN f7.pin='' THEN '' END)  ||(CASE WHEN f7.pin1<>'' THEN cast(f7.pin1 as text)|| '/' WHEN f7.pin1='' THEN '' END)  ||(CASE WHEN f7.pin2<>'' THEN cast(f7.pin2 as text)|| '/' WHEN f7.pin2='' THEN '' END)  ||(CASE WHEN f7.pin3<>'' THEN cast(f7.pin3 as text)|| '/' WHEN f7.pin3='' THEN '' END)  ||(CASE WHEN f7.pin4<>'' THEN cast(f7.pin4 as text)|| '/' WHEN f7.pin4='' THEN '' END)  ||(CASE WHEN f7.pin5<>'' THEN cast(f7.pin5 as text)|| '/' WHEN f7.pin5='' THEN '' END)  ||(CASE WHEN f7.pin6<>'' THEN cast(f7.pin6 as text)|| '/' WHEN f7.pin6='' THEN '' END)  ||(CASE WHEN f7.pin7<>'' THEN cast(f7.pin7 as text)|| '/' WHEN f7.pin7='' THEN '' END)  ||(CASE WHEN f7.pin8<>'' THEN cast(f7.pin8 as text)|| '/' WHEN f7.pin8='' THEN '' END)),'/')AS pins  FROM " + (string)Session["SchemaName"] + ".form7 as f7 join " + (string)Session["SchemaName"] + ".form7_area as f7k on f7.ccode=f7k.ccode and	f7.pin=f7k.pin and f7.pin1=f7k.pin1  and	f7.pin2=f7k.pin2  and f7.pin3=f7k.pin3  and f7.pin4=f7k.pin4  and	f7.pin5=f7k.pin5  and	f7.pin6=f7k.pin6  and	f7.pin7=f7k.pin7  and	f7.pin8=f7k.pin8  where f7.ccode='" + Convert.ToString(Session["ccode"]) + "'  and khand_no<>'2' and (f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".tbl_allowbigsurvey where ccode='" + Convert.ToString(Session["ccode"]) + "' ) group by  f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8  ) as tmp where area>20 union select * ,'' as is_khata_selected,'अकृषिक ७/१२'  as type,'आर.चौ.मी.' as unit, '2' as unit_code, 'सदर ७/१२ चे क्षेत्र व एकक, हस्तलिखीत अभिलेख व इतर दस्तावेज मी स्वतः तपासुन योग्य असल्याचे निदर्शनास आल्याने सदर ७/१२ फेरफार घेण्यास पात्र आहे.' as talathi_remark ,'' as talathi_remark_check ,'' as ah1_flag  from ( SELECT sum(f7k.na_area_h+f7k.potkharaba_a_h+f7k.potkharaba_b_h) as area, f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8,rtrim(((CASE WHEN f7.pin<>'' THEN cast(f7.pin as text)|| '/' WHEN f7.pin='' THEN '' END)  ||(CASE WHEN f7.pin1<>'' THEN cast(f7.pin1 as text)|| '/' WHEN f7.pin1='' THEN '' END)  ||(CASE WHEN f7.pin2<>'' THEN cast(f7.pin2 as text)|| '/' WHEN f7.pin2='' THEN '' END)  ||(CASE WHEN f7.pin3<>'' THEN cast(f7.pin3 as text)|| '/' WHEN f7.pin3='' THEN '' END)  ||(CASE WHEN f7.pin4<>'' THEN cast(f7.pin4 as text)|| '/' WHEN f7.pin4='' THEN '' END)  ||(CASE WHEN f7.pin5<>'' THEN cast(f7.pin5 as text)|| '/' WHEN f7.pin5='' THEN '' END)  ||(CASE WHEN f7.pin6<>'' THEN cast(f7.pin6 as text)|| '/' WHEN f7.pin6='' THEN '' END)  ||(CASE WHEN f7.pin7<>'' THEN cast(f7.pin7 as text)|| '/' WHEN f7.pin7='' THEN '' END)  ||(CASE WHEN f7.pin8<>'' THEN cast(f7.pin8 as text)|| '/' WHEN f7.pin8='' THEN '' END)),'/')AS pins   FROM " + (string)Session["SchemaName"] + ".form7 as f7 join " + (string)Session["SchemaName"] + ".form7_area as f7k on f7.ccode=f7k.ccode and	f7.pin=f7k.pin and	f7.pin1=f7k.pin1  and	f7.pin2=f7k.pin2  and f7.pin3=f7k.pin3  and	f7.pin4=f7k.pin4  and	f7.pin5=f7k.pin5  and	f7.pin6=f7k.pin6  and	f7.pin7=f7k.pin7  and	f7.pin8=f7k.pin8 where f7.ccode='" + Convert.ToString(Session["ccode"]) + "'  and khand_no='2' and (f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".tbl_allowbigsurvey where ccode='" + Convert.ToString(Session["ccode"]) + "' ) group by  f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8) as tmp where area>100 ) Order by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
          //////  DataSet ds_survey = obj.funReturnDataSet((string)Session["DataBaseName"], "(select distinct *,'' as is_khata_selected,'कृषिक ७/१२'  as type,'हेक्टर.आर.चौ.मी.' as unit, '1' as unit_code, 'सदर ७/१२ चे क्षेत्र व एकक, हस्तलिखीत अभिलेख व इतर दस्तावेज मी स्वतः तपासुन योग्य असल्याचे निदर्शनास आल्याने सदर ७/१२ फेरफार घेण्यास पात्र आहे.' as talathi_remark ,'' as talathi_remark_check ,'' as ah1_flag  from ( SELECT sum(f7k.net_culti_area_h+f7k.potkharaba_a_h+f7k.potkharaba_b_h) as area , f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8 ,rtrim(((CASE WHEN f7.pin<>'' THEN cast(f7.pin as text)|| '/' WHEN f7.pin='' THEN '' END)  ||(CASE WHEN f7.pin1<>'' THEN cast(f7.pin1 as text)|| '/' WHEN f7.pin1='' THEN '' END)  ||(CASE WHEN f7.pin2<>'' THEN cast(f7.pin2 as text)|| '/' WHEN f7.pin2='' THEN '' END)  ||(CASE WHEN f7.pin3<>'' THEN cast(f7.pin3 as text)|| '/' WHEN f7.pin3='' THEN '' END)  ||(CASE WHEN f7.pin4<>'' THEN cast(f7.pin4 as text)|| '/' WHEN f7.pin4='' THEN '' END)  ||(CASE WHEN f7.pin5<>'' THEN cast(f7.pin5 as text)|| '/' WHEN f7.pin5='' THEN '' END)  ||(CASE WHEN f7.pin6<>'' THEN cast(f7.pin6 as text)|| '/' WHEN f7.pin6='' THEN '' END)  ||(CASE WHEN f7.pin7<>'' THEN cast(f7.pin7 as text)|| '/' WHEN f7.pin7='' THEN '' END)  ||(CASE WHEN f7.pin8<>'' THEN cast(f7.pin8 as text)|| '/' WHEN f7.pin8='' THEN '' END)),'/')AS pins  FROM " + (string)Session["SchemaName"] + ".form7 as f7 join " + (string)Session["SchemaName"] + ".form7_area as f7k on f7.ccode=f7k.ccode and	f7.pin=f7k.pin and f7.pin1=f7k.pin1  and	f7.pin2=f7k.pin2  and f7.pin3=f7k.pin3  and f7.pin4=f7k.pin4  and	f7.pin5=f7k.pin5  and	f7.pin6=f7k.pin6  and	f7.pin7=f7k.pin7  and	f7.pin8=f7k.pin8  where f7.ccode='" + Convert.ToString(Session["ccode"]) + "'  and khand_no<>'2' and (f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".tbl_allowbigsurvey where ccode='" + Convert.ToString(Session["ccode"]) + "' ) group by  f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8  ) as tmp where area>20 union select * ,'' as is_khata_selected,'अकृषिक ७/१२'  as type,'आर.चौ.मी.' as unit, '2' as unit_code, 'सदर ७/१२ चे क्षेत्र व एकक, हस्तलिखीत अभिलेख व इतर दस्तावेज मी स्वतः तपासुन योग्य असल्याचे निदर्शनास आल्याने सदर ७/१२ फेरफार घेण्यास पात्र आहे.' as talathi_remark ,'' as talathi_remark_check ,'' as ah1_flag  from ( SELECT sum(f7k.na_area_h+f7k.potkharaba_a_h+f7k.potkharaba_b_h) as area, f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8,rtrim(((CASE WHEN f7.pin<>'' THEN cast(f7.pin as text)|| '/' WHEN f7.pin='' THEN '' END)  ||(CASE WHEN f7.pin1<>'' THEN cast(f7.pin1 as text)|| '/' WHEN f7.pin1='' THEN '' END)  ||(CASE WHEN f7.pin2<>'' THEN cast(f7.pin2 as text)|| '/' WHEN f7.pin2='' THEN '' END)  ||(CASE WHEN f7.pin3<>'' THEN cast(f7.pin3 as text)|| '/' WHEN f7.pin3='' THEN '' END)  ||(CASE WHEN f7.pin4<>'' THEN cast(f7.pin4 as text)|| '/' WHEN f7.pin4='' THEN '' END)  ||(CASE WHEN f7.pin5<>'' THEN cast(f7.pin5 as text)|| '/' WHEN f7.pin5='' THEN '' END)  ||(CASE WHEN f7.pin6<>'' THEN cast(f7.pin6 as text)|| '/' WHEN f7.pin6='' THEN '' END)  ||(CASE WHEN f7.pin7<>'' THEN cast(f7.pin7 as text)|| '/' WHEN f7.pin7='' THEN '' END)  ||(CASE WHEN f7.pin8<>'' THEN cast(f7.pin8 as text)|| '/' WHEN f7.pin8='' THEN '' END)),'/')AS pins   FROM " + (string)Session["SchemaName"] + ".form7 as f7 join " + (string)Session["SchemaName"] + ".form7_area as f7k on f7.ccode=f7k.ccode and	f7.pin=f7k.pin and	f7.pin1=f7k.pin1  and	f7.pin2=f7k.pin2  and f7.pin3=f7k.pin3  and	f7.pin4=f7k.pin4  and	f7.pin5=f7k.pin5  and	f7.pin6=f7k.pin6  and	f7.pin7=f7k.pin7  and	f7.pin8=f7k.pin8 where f7.ccode='" + Convert.ToString(Session["ccode"]) + "'  and khand_no='2' and (f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".tbl_allowbigsurvey where ccode='" + Convert.ToString(Session["ccode"]) + "' ) group by  f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8) as tmp where area>100 ) Order by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
            DataSet ds_survey = obj.funReturnDataSet((string)Session["DataBaseName"], "(select distinct *,'' as is_khata_selected,'कृषिक ७/१२'  as type,'हेक्टर.आर.चौ.मी.' as unit, '1' as unit_code, 'सदर ७/१२ चे क्षेत्र व एकक, हस्तलिखीत अभिलेख व इतर दस्तावेज मी स्वतः तपासुन योग्य असल्याचे निदर्शनास आल्याने सदर ७/१२ फेरफार घेण्यास पात्र आहे.' as talathi_remark ,'' as talathi_remark_check ,'' as ah1_flag  from ( SELECT sum(f7k.net_culti_area_h+f7k.potkharaba_a_h+f7k.potkharaba_b_h) as area , f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8 ,rtrim(((CASE WHEN f7.pin<>'' THEN cast(f7.pin as text)|| '/' WHEN f7.pin='' THEN '' END)  ||(CASE WHEN f7.pin1<>'' THEN cast(f7.pin1 as text)|| '/' WHEN f7.pin1='' THEN '' END)  ||(CASE WHEN f7.pin2<>'' THEN cast(f7.pin2 as text)|| '/' WHEN f7.pin2='' THEN '' END)  ||(CASE WHEN f7.pin3<>'' THEN cast(f7.pin3 as text)|| '/' WHEN f7.pin3='' THEN '' END)  ||(CASE WHEN f7.pin4<>'' THEN cast(f7.pin4 as text)|| '/' WHEN f7.pin4='' THEN '' END)  ||(CASE WHEN f7.pin5<>'' THEN cast(f7.pin5 as text)|| '/' WHEN f7.pin5='' THEN '' END)  ||(CASE WHEN f7.pin6<>'' THEN cast(f7.pin6 as text)|| '/' WHEN f7.pin6='' THEN '' END)  ||(CASE WHEN f7.pin7<>'' THEN cast(f7.pin7 as text)|| '/' WHEN f7.pin7='' THEN '' END)  ||(CASE WHEN f7.pin8<>'' THEN cast(f7.pin8 as text)|| '/' WHEN f7.pin8='' THEN '' END)),'/')AS pins  FROM " + (string)Session["SchemaName"] + ".form7 as f7 join " + (string)Session["SchemaName"] + ".form7_area as f7k on f7.ccode=f7k.ccode and	f7.pin=f7k.pin and f7.pin1=f7k.pin1  and	f7.pin2=f7k.pin2  and f7.pin3=f7k.pin3  and f7.pin4=f7k.pin4  and	f7.pin5=f7k.pin5  and	f7.pin6=f7k.pin6  and	f7.pin7=f7k.pin7  and	f7.pin8=f7k.pin8  where f7.ccode='" + Convert.ToString(Session["ccode"]) + "'  and khand_no<>'2' and (f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".tbl_allowbigsurvey where ccode='" + Convert.ToString(Session["ccode"]) + "' ) group by  f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8  ) as tmp where area>20 union select * ,'' as is_khata_selected,'अकृषिक ७/१२'  as type,'आर.चौ.मी.' as unit, '2' as unit_code, 'सदर ७/१२ चे क्षेत्र व एकक, हस्तलिखीत अभिलेख व इतर दस्तावेज मी स्वतः तपासुन योग्य असल्याचे निदर्शनास आल्याने सदर ७/१२ फेरफार घेण्यास पात्र आहे.' as talathi_remark ,'' as talathi_remark_check ,'' as ah1_flag  from ( SELECT sum(f7k.na_area_h+f7k.potkharaba_a_h+f7k.potkharaba_b_h) as area, f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8,rtrim(((CASE WHEN f7.pin<>'' THEN cast(f7.pin as text)|| '/' WHEN f7.pin='' THEN '' END)  ||(CASE WHEN f7.pin1<>'' THEN cast(f7.pin1 as text)|| '/' WHEN f7.pin1='' THEN '' END)  ||(CASE WHEN f7.pin2<>'' THEN cast(f7.pin2 as text)|| '/' WHEN f7.pin2='' THEN '' END)  ||(CASE WHEN f7.pin3<>'' THEN cast(f7.pin3 as text)|| '/' WHEN f7.pin3='' THEN '' END)  ||(CASE WHEN f7.pin4<>'' THEN cast(f7.pin4 as text)|| '/' WHEN f7.pin4='' THEN '' END)  ||(CASE WHEN f7.pin5<>'' THEN cast(f7.pin5 as text)|| '/' WHEN f7.pin5='' THEN '' END)  ||(CASE WHEN f7.pin6<>'' THEN cast(f7.pin6 as text)|| '/' WHEN f7.pin6='' THEN '' END)  ||(CASE WHEN f7.pin7<>'' THEN cast(f7.pin7 as text)|| '/' WHEN f7.pin7='' THEN '' END)  ||(CASE WHEN f7.pin8<>'' THEN cast(f7.pin8 as text)|| '/' WHEN f7.pin8='' THEN '' END)),'/')AS pins   FROM " + (string)Session["SchemaName"] + ".form7 as f7 join " + (string)Session["SchemaName"] + ".form7_area as f7k on f7.ccode=f7k.ccode and	f7.pin=f7k.pin and	f7.pin1=f7k.pin1  and	f7.pin2=f7k.pin2  and f7.pin3=f7k.pin3  and	f7.pin4=f7k.pin4  and	f7.pin5=f7k.pin5  and	f7.pin6=f7k.pin6  and	f7.pin7=f7k.pin7  and	f7.pin8=f7k.pin8 where f7.ccode='" + Convert.ToString(Session["ccode"]) + "'  and khand_no='2' and (f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".tbl_allowbigsurvey where ccode='" + Convert.ToString(Session["ccode"]) + "' ) group by  f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8) as tmp where area>99 ) Order by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
          
            if (ds_survey != null && ds_survey.Tables[0].Rows.Count > 0)
            {


                for (int j = 0; j < ds_survey.Tables[0].Rows.Count; j++)
                {
                    DataSet f7_closed = obj.funReturnDataSet((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form7_khata ", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and pin='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin"]) + "' and pin1='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin1"]) + "' and pin2='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin2"]) + "' and pin3='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin3"]) + "' and pin4='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin4"]) + "' and pin5='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin5"]) + "' and  pin6='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin6"]) + "' and pin7='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin7"]) + "'  and pin8='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin8"]) + "' and  khata_no ='500001' ", "");
                    int rpt1_flag = 0;
                    if (f7_closed == null || f7_closed.Tables.Count == 0 || Convert.ToInt32(f7_closed.Tables[0].Rows[0][0]) == 0)
                    {
                        DataSet f7_area = obj.funReturnDataSet((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form7_area a," + (string)Session["SchemaName"] + ".form7 b", "distinct a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,(a.net_culti_area_h+a.na_area_h) as form7_area,(a.potkharaba_a_h+a.potkharaba_b_h) as potkharaba_a_h", "a.ccode='" + Convert.ToString(Session["ccode"]) + "' and a.ccode=b.ccode  and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8 and a.pin='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin"]) + "' and a.pin1='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin1"]) + "' and a.pin2='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin2"]) + "' and a.pin3='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin3"]) + "' and a.pin4='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin4"]) + "' and a.pin5='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin5"]) + "' and  a.pin6='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin6"]) + "' and a.pin7='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin7"]) + "'  and a.pin8='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin8"]) + "' and (a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8)  not  in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + (string)Session["SchemaName"] + ".form7_khata where  ccode='" + Convert.ToString(Session["ccode"]) + "' and   khata_no='500001')", "a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8");
                        DataSet f7_khata = obj.funReturnDataSet((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form7_khata a", "a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,sum(a.total_area_h) as form7_khata_area,sum(a.potkharaba) form7_khata_potkharaba", "a.ccode='" + Convert.ToString(Session["ccode"]) + "' and a.marked<>'Y' and a.pin='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin"]) + "' and a.pin1='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin1"]) + "' and a.pin2='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin2"]) + "' and a.pin3='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin3"]) + "' and a.pin4='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin4"]) + "' and a.pin5='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin5"]) + "' and  a.pin6='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin6"]) + "' and a.pin7='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin7"]) + "'  and a.pin8='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin8"]) + "' and  mut_no <=" + Convert.ToInt32(Session["imaginary_mutno"]) + " and a.marked<>'Y'  and (a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8)  not  in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + (string)Session["SchemaName"] + ".form7_khata where  ccode='" + Convert.ToString(Session["ccode"]) + "' and   khata_no='500001') group by a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8", " a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8");
                        if (f7_area == null || f7_khata == null || f7_area.Tables[0].Rows.Count == 0 || f7_khata.Tables[0].Rows.Count == 0)
                        {
                            if (f7_area == null && f7_khata == null)
                            {
                                rpt1_flag = 0;
                                ds_survey.Tables[0].Rows[j]["ah1_flag"] = 0;

                            }
                            else if (f7_area != null && f7_khata != null && f7_area.Tables[0].Rows.Count == 0 && f7_khata.Tables[0].Rows.Count == 0)
                            {
                                rpt1_flag = 0;
                                ds_survey.Tables[0].Rows[j]["ah1_flag"] = 0;
                            }
                            else
                            {
                                rpt1_flag = 1;

                                ds_survey.Tables[0].Rows.Remove(ds_survey.Tables[0].Rows[j]);
                                ds_survey.Tables[0].AcceptChanges();
                                j = j - 1;
                            }
                        }
                        else
                        {
                            for (int i = 0; i < f7_area.Tables[0].Rows.Count; i++)
                            {
                                #region [---CASE 1 : Potkharaba is 0.00 in form7_khata but non zero in form7_area---]
                                if (Convert.ToString(f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"]) == "0.0000")
                                {
                                    // if (Convert.ToDecimal(Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_area"]) - Convert.ToDecimal(f7_area.Tables[0].Rows[i]["form7_area"])) > Convert.ToDecimal(0.01) || ((Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_area"]) + Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"])) - (Convert.ToDecimal(f7_area.Tables[0].Rows[i]["form7_area"]) + Convert.ToDecimal(f7_area.Tables[0].Rows[i]["potkharaba_a_h"])) > Convert.ToDecimal(0.01)) || Convert.ToDecimal(Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_area"]) - Convert.ToDecimal(f7_area.Tables[0].Rows[i]["form7_area"])) < Convert.ToDecimal(-0.01) || ((Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_area"]) + Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"])) - (Convert.ToDecimal(f7_area.Tables[0].Rows[i]["form7_area"]) + Convert.ToDecimal(f7_area.Tables[0].Rows[i]["potkharaba_a_h"])) < Convert.ToDecimal(-0.01)))

                                    if (((Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_area"]) + Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"])) - (Convert.ToDecimal(f7_area.Tables[0].Rows[i]["form7_area"]) + Convert.ToDecimal(f7_area.Tables[0].Rows[i]["potkharaba_a_h"])) > Convert.ToDecimal(0.01)) || Convert.ToDecimal(Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_area"]) - Convert.ToDecimal(f7_area.Tables[0].Rows[i]["form7_area"])) < Convert.ToDecimal(-0.01) || ((Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_area"]) + Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"])) - (Convert.ToDecimal(f7_area.Tables[0].Rows[i]["form7_area"]) + Convert.ToDecimal(f7_area.Tables[0].Rows[i]["potkharaba_a_h"])) < Convert.ToDecimal(-0.01)))
                                    {

                                        if (Convert.ToDecimal(Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_area"]) - Convert.ToDecimal(f7_area.Tables[0].Rows[i]["form7_area"])) > Convert.ToDecimal(0.01))
                                        {
                                            rpt1_flag = 1;

                                            ds_survey.Tables[0].Rows.Remove(ds_survey.Tables[0].Rows[j]);
                                            ds_survey.Tables[0].AcceptChanges();
                                            j = j - 1;
                                        }


                                    }
                                }
                                #endregion

                                #region [---CASE 2 : Potkharaba is non zero in form7_khata and non zero in form7_area]
                                if (Convert.ToString(f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"]) != "0.0000")
                                {
                                    if ((Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_area"]) + Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"])) - (Convert.ToDecimal(f7_area.Tables[0].Rows[i]["form7_area"]) + Convert.ToDecimal(f7_area.Tables[0].Rows[i]["potkharaba_a_h"])) > Convert.ToDecimal(0.01) || (Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_area"]) + Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"])) - (Convert.ToDecimal(f7_area.Tables[0].Rows[i]["form7_area"]) + Convert.ToDecimal(f7_area.Tables[0].Rows[i]["potkharaba_a_h"])) < Convert.ToDecimal(-0.01))
                                    {
                                        rpt1_flag = 1;

                                        ds_survey.Tables[0].Rows.Remove(ds_survey.Tables[0].Rows[j]);
                                        ds_survey.Tables[0].AcceptChanges();
                                        j = j - 1;
                                    }
                                }
                                #endregion
                            }

                        }
                    }
                }
                //-------------------------
                this.BindGrid(ds_survey, gdvSurvey, 0);
                Session["ds"] = ds_survey;
                btnAreaUnitCorrectSave.Enabled = true;
            }
            else
            {
                btnAreaUnitCorrectSave.Enabled = false;
                string popupScript = "<script language='javascript'>alert('निवडलेल्या गावात माहिती उपलब्ध नाही.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }
        }
    }
    protected void gdvSurvey_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            foreach (GridViewRow gvr in gdvSurvey.Rows)
            {
                CheckBox CheckBox1 = (CheckBox)gvr.FindControl("CheckBox1");
                Label lblSurvey_no = (Label)gvr.FindControl("lblSurvey_no");
                CheckBox CheckBox_talathi_remark = (CheckBox)gvr.FindControl("CheckBox_talathi_remark");
                if (CheckBox1.Checked == true)
                {
                    DataRow[] dr = ((DataSet)Session["ds"]).Tables[0].Select("pins='" + Convert.ToString(lblSurvey_no.Text) + "'");
                    foreach (DataRow drnew in dr)
                    {
                        drnew["is_khata_selected"] = "Y";
                    }

                }
                else
                {
                    DataRow[] dr = ((DataSet)Session["ds"]).Tables[0].Select("pins='" + Convert.ToString(lblSurvey_no.Text) + "'");
                    foreach (DataRow drnew in dr)
                    {
                        drnew["is_khata_selected"] = "";
                    }
                }

                if (CheckBox_talathi_remark.Checked == true)
                {
                    DataRow[] dr = ((DataSet)Session["ds"]).Tables[0].Select("pins='" + Convert.ToString(lblSurvey_no.Text) + "'");
                    foreach (DataRow drnew in dr)
                    {
                        drnew["talathi_remark_check"] = "Y";
                    }

                }
                else
                {
                    DataRow[] dr = ((DataSet)Session["ds"]).Tables[0].Select("pins='" + Convert.ToString(lblSurvey_no.Text) + "'");
                    foreach (DataRow drnew in dr)
                    {
                        drnew["talathi_remark_check"] = "";
                    }
                }

                ((DataSet)Session["ds"]).Tables[0].AcceptChanges();
            }

            gdvSurvey.PageIndex = e.NewPageIndex;
            //dgvVillageSelection.DataSource = ((DataSet)Session["ds"]).Tables[0];
            // dgvVillageSelection.DataBind();
            this.BindGrid(((DataSet)Session["ds"]), gdvSurvey, e.NewPageIndex);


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
    protected void gdvSurvey_RowCommand(object sender, GridViewCommandEventArgs e)
    {

    }
    protected void btnAreaUnitCorrectSave_Click(object sender, EventArgs e)
    {
        try
        {

            DataRow[] _dr = ((DataSet)Session["ds"]).Tables[0].Select("is_khata_selected='Y' and  talathi_remark_check='Y' ");
            foreach (GridViewRow gvr in gdvSurvey.Rows)
            {
                CheckBox CheckBox1 = (CheckBox)gvr.FindControl("CheckBox1");
                Label lblSurvey_no = (Label)gvr.FindControl("lblSurvey_no");
                if (CheckBox1.Checked == true)
                {
                    DataRow[] dr = ((DataSet)Session["ds"]).Tables[0].Select("pins='" + Convert.ToString(lblSurvey_no.Text) + "'");
                    foreach (DataRow drnew in dr)
                    {
                        drnew["is_khata_selected"] = "Y";
                    }
                }
               //--
                CheckBox CheckBox_talathi_remark = (CheckBox)gvr.FindControl("CheckBox_talathi_remark");
                if (CheckBox_talathi_remark.Checked == true)
                {
                    DataRow[] dr = ((DataSet)Session["ds"]).Tables[0].Select("pins='" + Convert.ToString(lblSurvey_no.Text) + "'");
                    foreach (DataRow drnew in dr)
                    {
                        drnew["talathi_remark_check"] = "Y";
                    }
                }
                //--
                ((DataSet)Session["ds"]).Tables[0].AcceptChanges();
            }
            string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val);;
            using (DbConnection connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                using (DbTransaction transaction = connection.BeginTransaction())
                {
                    DbCommand dbCmd;
                    using (dbCmd = connection.CreateCommand())
                    {
                        try
                        {
                            int check = 0;
                            foreach (DataRow dr in ((DataSet)Session["ds"]).Tables[0].Select("is_khata_selected='Y' and  talathi_remark_check='Y'"))
                            {
                                obj.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_allowbigsurvey", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, survey,area_type, area, unit_text, unit_code, talathi_sevarthid, descripancy_status,save_date,talathi_remark", "'" + Convert.ToString(Session["ccode"]) + "','" + Convert.ToString(dr["pin"]) + "' ,'" + Convert.ToString(dr["pin1"]) + "' ,'" + Convert.ToString(dr["pin2"]) + "' ,'" + Convert.ToString(dr["pin3"]) + "' ,'" + Convert.ToString(dr["pin4"]) + "' ,'" + Convert.ToString(dr["pin5"]) + "' ,'" + Convert.ToString(dr["pin6"]) + "','" + Convert.ToString(dr["pin7"]) + "','" + Convert.ToString(dr["pin8"]) + "' ,'" + Convert.ToString(dr["pins"]) + "','" + Convert.ToString(dr["type"]) + "','" + Convert.ToDecimal(dr["area"]) + "' , '" + Convert.ToString(dr["unit"]) + "', '" + Convert.ToString(dr["unit_code"]) + "','" + Convert.ToString(Session["UserName"]) + "','OK','now()','सदर ७/१२ चे   क्षेत्र , हस्तलिखीत  अभिलेख  व इतर दस्तावेज   मी स्वतः  तपासुन योग्य  असल्याचे  निदर्शनास  आल्याने सदर  ७/१२ फेरफार घेण्यास पात्र आहे .' ", Convert.ToString(Session["UserName"]), ref dbCmd);
                                check = 1;
                            }
                            transaction.Commit();
                            gdvSurvey.DataSource = null;
                            gdvSurvey.DataBind();
                            if (check == 1)
                            {
                                string popupScript = "<script language='javascript'>alert('माहिती साठवली आहे.');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                check = 0;
                                btnAreaUnitCorrectSave.Enabled = false;
                                return;
                            }
                            else
                            {
                                string popupScript = "<script language='javascript'>alert('कृषिक ७/१२ चे क्षेत्र २० हेक्टर पेक्षा जास्त,अकृषिक ७/१२ चे क्षेत्र ९९ आर पेक्षा जास्त असुन सदर क्षेत्र व एकक बरोबर असल्याने आधिकारी यांची मान्यता घेण्यासाठी सर्व्हे क्रमांक व ग्राम महसूल अधिकारी शेरा  हे दोन्ही निवडणे आवश्यक आहे याची नोंद घ्यावी.');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                return;
                            }

                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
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
    protected void btnCancel_Click(object sender, EventArgs e)
    {

    }
    protected void btnback_Click(object sender, EventArgs e)
    {
        Response.Redirect("sec155_pgCIR_Permission.aspx", false);
    }

    private void BindGrid(DataSet ds_survey, GridView gdvSurvey, int pageindex)
    {
        try
        {
            if (ds_survey.Tables[0].Rows.Count > 0)
            {
                int pagesize = gdvSurvey.PageSize;
                pageindex = pageindex + 1;
                gdvSurvey.DataSource = ds_survey.Tables[0];
                gdvSurvey.DataBind();
                int i = 0;
                foreach (DataRow dr in ds_survey.Tables[0].Rows)
                {
                    if ((pageindex == 1 && i < pagesize) || (i > pagesize * (pageindex - 1) && i <= (pageindex) * pagesize))
                    {
                        if (Convert.ToString(dr["is_khata_selected"]).Trim() != string.Empty)
                        {
                            CheckBox CheckBox1 = (CheckBox)gdvSurvey.Rows[(i % 20)].FindControl("CheckBox1");
                            CheckBox CheckBox_talathi_remark = (CheckBox)gdvSurvey.Rows[(i % 20)].FindControl("CheckBox_talathi_remark");
                            //Label is_khata_selected = (Label)dgvVillageSelection.Rows[i].FindControl("is_khata_selected");
                            if (Convert.ToString(dr["is_khata_selected"]) == "Y")
                                CheckBox1.Checked = true;
                            else
                                CheckBox1.Checked = false;

                            if (Convert.ToString(dr["talathi_remark_check"]) == "Y")
                                CheckBox_talathi_remark.Checked = true;
                            else
                                CheckBox_talathi_remark.Checked = false;
                        }
                    }
                    i++;
                }
                gdvSurvey.Visible = true;
                //Session["ds"] = ds;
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
    protected void gdvSurvey_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
}