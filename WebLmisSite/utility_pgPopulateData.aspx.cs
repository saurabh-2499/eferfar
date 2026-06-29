using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NIC.WebLMISLibrary;
using System.Data.Common;
using System.Data;

public partial class pgPopulateData : System.Web.UI.Page
{
    clsCommonFunction objclscommonfun;  
    ExceptionHandling excpt = new ExceptionHandling();
    string error = "";
    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();
        objclscommonfun = new clsCommonFunction((clsUser)Session["User"]); 
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            Cache[Page.Request.FilePath + "page_heading"] = "अहवाल-१, चुकीचे एकक व २० हेक्टर पेक्षा मोठे सर्वे क्रमांक यांची माहिती तयार करणे";
            Page.Title = "अहवाल-१, चुकीचे एकक व २० हेक्टर पेक्षा मोठे सर्वे क्रमांक यांची माहिती तयार करणे";
        }
    }
   

    protected void btnPopulateData_Click(object sender, EventArgs e)
    {
        try
        {
            objclscommonfun.funPopulateData(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["ccode"]));

            string popupScript = "alert('माहिती अद्यावत झालेली आहे.');";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);

            DataSet ds = objclscommonfun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select * from (select pincase,'चुकीचे एकक' as ahwal from (select a.ccode,rtrim(((CASE WHEN a.pin<>'' THEN cast(a.pin as text)|| '/' WHEN a.pin='' THEN '' END)  ||(CASE WHEN a.pin1<>'' THEN cast(a.pin1 as text)|| '/' WHEN a.pin1='' THEN '' END) ||(CASE WHEN a.pin2<>'' THEN cast(a.pin2 as text)|| '/' WHEN a.pin2='' THEN '' END)  ||(CASE WHEN a.pin3<>'' THEN cast(a.pin3 as text)|| '/' WHEN a.pin3='' THEN '' END) ||(CASE WHEN a.pin4<>'' THEN cast(a.pin4 as text)|| '/' WHEN a.pin4='' THEN '' END)  ||(CASE WHEN a.pin5<>'' THEN cast(a.pin5 as text)|| '/' WHEN a.pin5='' THEN '' END)  ||(CASE WHEN a.pin6<>'' THEN cast(a.pin6 as text)|| '/' WHEN a.pin6='' THEN '' END)  ||(CASE WHEN a.pin7<>'' THEN cast(a.pin7 as text)|| '/' WHEN a.pin7='' THEN '' END)    ||(CASE WHEN a.pin8<>'' THEN cast(a.pin8 as text)|| '/' WHEN a.pin8='' THEN '' END)),'/')AS pincase,'हे.आर.चौ.मी' as unit, b.na_area_h as area from " + Convert.ToString(Session["SchemaName"]) + ".form7 as  a ," + Convert.ToString(Session["SchemaName"]) + ".form7_area b where a.ccode  ='" + Convert.ToString(Session["ccode"]) + "' and   a.ccode =b.ccode   and  a.pin=b.pin and  a.pin1=b.pin1 and  a.pin2=b.pin2 and  a.pin3=b.pin3 and  a.pin4=b.pin4 and  a.pin5=b.pin5 and  a.pin6=b.pin6 and  a.pin7=b.pin7 and  a.pin8=b.pin8 and a.khand_no<>'2'  and  b.na_area_h>0  and  ( a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8) not  in (select distinct  pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where ccode ='" + Convert.ToString(Session["ccode"]) + "'  and khata_no='500001') group by a.ccode, a.pin, a.pin1, a.pin2, a.pin3, a.pin4, a.pin5, a.pin6, a.pin7, a.pin8 ,b.na_area_h order by  a.pin, a.pin1, a.pin2, a.pin3, a.pin4, a.pin5, a.pin6, a.pin7, a.pin8) a " +

" union " +

" select pincase,'चुकीचे एकक'  as ahwal from (select  a.ccode,rtrim(((CASE WHEN a.pin<>'' THEN cast(a.pin as text)|| '/' WHEN a.pin='' THEN '' END)  ||(CASE WHEN a.pin1<>'' THEN cast(a.pin1 as text)|| '/' WHEN a.pin1='' THEN '' END) ||(CASE WHEN a.pin2<>'' THEN cast(a.pin2 as text)|| '/' WHEN a.pin2='' THEN '' END)  ||(CASE WHEN a.pin3<>'' THEN cast(a.pin3 as text)|| '/' WHEN a.pin3='' THEN '' END) ||(CASE WHEN a.pin4<>'' THEN cast(a.pin4 as text)|| '/' WHEN a.pin4='' THEN '' END)  ||(CASE WHEN a.pin5<>'' THEN cast(a.pin5 as text)|| '/' WHEN a.pin5='' THEN '' END)  ||(CASE WHEN a.pin6<>'' THEN cast(a.pin6 as text)|| '/' WHEN a.pin6='' THEN '' END)  ||(CASE WHEN a.pin7<>'' THEN cast(a.pin7 as text)|| '/' WHEN a.pin7='' THEN '' END)    ||(CASE WHEN a.pin8<>'' THEN cast(a.pin8 as text)|| '/' WHEN a.pin8='' THEN '' END)),'/')AS pincase,'आर.चौ.मी' as unit, b.net_culti_area_h as area from " + Convert.ToString(Session["SchemaName"]) + ".form7 as  a ," + Convert.ToString(Session["SchemaName"]) + ".form7_area b where  " +
" a.ccode  ='" + Convert.ToString(Session["ccode"]) + "' and  a.ccode =b.ccode and  a.pin=b.pin and  a.pin1=b.pin1 and  a.pin2=b.pin2 and  a.pin3=b.pin3 and  a.pin4=b.pin4 and  a.pin5=b.pin5 and  a.pin6=b.pin6 and  a.pin7=b.pin7 and  a.pin8=b.pin8 and a.khand_no='2' and  b.net_culti_area_h>0  and b.na_area_h=0 and  ( a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8) not  in (select distinct  pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where ccode ='" + Convert.ToString(Session["ccode"]) + "'  and khata_no='500001') group by a.ccode, a.pin, a.pin1, a.pin2, a.pin3, a.pin4, a.pin5, a.pin6, a.pin7, a.pin8 ,b.net_culti_area_h order by  a.pin, a.pin1, a.pin2, a.pin3, a.pin4, a.pin5, a.pin6, a.pin7, a.pin8) as b " +

" union " +

" select pincase,'२० हेक्टर पेक्षा मोठे सर्वे क्रमांक'  as ahwal  from (select rtrim(((CASE WHEN  t.pin<>'' THEN cast( t.pin as text)|| '/' WHEN  t.pin='' THEN '' END)  ||(CASE WHEN  t.pin1<>'' THEN cast( t.pin1 as text)|| '/' WHEN  t.pin1='' THEN '' END)  ||(CASE WHEN  t.pin2<>'' THEN cast( t.pin2 as text)|| '/' WHEN  t.pin2='' THEN '' END)  ||(CASE WHEN  t.pin3<>'' THEN cast( t.pin3 as text)|| '/' WHEN  t.pin3='' THEN '' END)   ||(CASE WHEN  t.pin4<>'' THEN cast( t.pin4 as text)|| '/' WHEN  t.pin4='' THEN '' END)  ||(CASE WHEN  t.pin5<>'' THEN cast( t.pin5 as text)|| '/' WHEN  t.pin5='' THEN '' END)   ||(CASE WHEN  t.pin6<>'' THEN cast( t.pin6 as text)|| '/' WHEN  t.pin6='' THEN '' END)  ||(CASE WHEN  t.pin7<>'' THEN cast( t.pin7 as text)|| '/' WHEN  t.pin7='' THEN '' END)    ||(CASE WHEN  t.pin8<>'' THEN cast( t.pin8 as text)|| '/' WHEN  t.pin8='' THEN '' END)),'/')AS pincase, t.area , t.ror_type from ((SELECT sum(f7k.total_area_h+f7k.potkharaba)||'  हे.आर.चौ.मी ' as area , f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8, 'शेती सातबारा' as ror_type  FROM " + Convert.ToString(Session["SchemaName"]) + ".form7 as f7 join " + Convert.ToString(Session["SchemaName"]) + ".form7_khata as f7k on f7.ccode=f7k.ccode    and	f7.pin=f7k.pin and	f7.pin1=f7k.pin1  and	f7.pin2=f7k.pin2  and f7.pin3=f7k.pin3  and	f7.pin4=f7k.pin4  and	f7.pin5=f7k.pin5  and		f7.pin6=f7k.pin6  and	f7.pin7=f7k.pin7  and	f7.pin8=f7k.pin8      where f7.ccode='" + Convert.ToString(Session["ccode"]) + "'   and khand_no<>'2' and f7k.marked<>'Y' group by f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8 having sum(f7k.total_area_h+f7k.potkharaba)>20 ) union( SELECT sum(f7k.total_area_h+f7k.potkharaba)||'  आर.चौ.मी '  as area , f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8,'बिनशेती सातबारा' as ror_type  FROM " + Convert.ToString(Session["SchemaName"]) + ".form7 as f7 join " + Convert.ToString(Session["SchemaName"]) + ".form7_khata as f7k on f7.ccode=f7k.ccode    and	f7.pin=f7k.pin and	f7.pin1=f7k.pin1  and	f7.pin2=f7k.pin2  and f7.pin3=f7k.pin3  and	f7.pin4=f7k.pin4  and	f7.pin5=f7k.pin5  and		f7.pin6=f7k.pin6  and	f7.pin7=f7k.pin7  and	f7.pin8=f7k.pin8      where f7.ccode='" + Convert.ToString(Session["ccode"]) + "'   and khand_no='2' and f7k.marked<>'Y' group by f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8 having sum(f7k.total_area_h+f7k.potkharaba)>99 )) as t  where (t.pin,t.pin1,t.pin2,t.pin3,t.pin4,t.pin5,t.pin6,t.pin7,t.pin8) not in (select  distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from    " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where  ccode='" + Convert.ToString(Session["ccode"]) + "' and   khata_no='500001' ) order by pincase) as c " +

" union " +

" select  pins,'अहवाल-१ (०.०१ पेक्षा जास्त फरक असलेले)'  as ahwal from (select  * from (select distinct * from  (select ( case   when pk_type=0 then (case when( form7_area<> form7_khata_area and  form7_area+potkharaba_a_h<>form7_khata_area) then 'D' else'' end )  else  ( case when( form7_area+potkharaba_a_h<> form7_khata_area  + form7_khata_potkharaba) then 'D' else'' end)  end) as report1_status  ,* from  (select form7_area,potkharaba_a_h,r.pins,form7_khata_area,form7_khata_potkharaba , (case when h.form7_khata_potkharaba=0.0000 then  0 else 1 end)pk_type  from (select  distinct  (a.net_culti_area_h+a.na_area_h) as form7_area,(a.potkharaba_a_h+a.potkharaba_b_h) as potkharaba_a_h,rtrim(((CASE WHEN a.pin<>'' THEN cast(a.pin as text)|| '/' WHEN a.pin='' THEN '' END)  ||(CASE WHEN a.pin1<>'' THEN cast(a.pin1 as text)|| '/' WHEN a.pin1='' THEN '' END)  ||(CASE WHEN a.pin2<>'' THEN cast(a.pin2 as text)|| '/' WHEN a.pin2='' THEN '' END)  ||(CASE WHEN a.pin3<>'' THEN cast(a.pin3 as text)|| '/' WHEN a.pin3='' THEN '' END)  ||(CASE WHEN a.pin4<>'' THEN cast(a.pin4 as text)|| '/' WHEN a.pin4='' THEN '' END)  ||(CASE WHEN a.pin5<>'' THEN cast(a.pin5 as text)|| '/' WHEN a.pin5='' THEN '' END)  ||(CASE WHEN a.pin6<>'' THEN cast(a.pin6 as text)|| '/' WHEN a.pin6='' THEN '' END)  ||(CASE WHEN a.pin7<>'' THEN cast(a.pin7 as text)|| '/' WHEN a.pin7='' THEN '' END)  ||(CASE WHEN a.pin8<>'' THEN cast(a.pin8 as text)|| '/' WHEN a.pin8='' THEN '' END)),'/') as pins from  " + Convert.ToString(Session["SchemaName"]) + ".form7_area a," + Convert.ToString(Session["SchemaName"]) + ".form7 b where  a.ccode='" + Convert.ToString(Session["ccode"]) + "'  and a.ccode=b.ccode  and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8 ) r , (select distinct sum(a.total_area_h) as form7_khata_area,sum(a.potkharaba) form7_khata_potkharaba,rtrim(((CASE WHEN a.pin<>'' THEN cast(a.pin as text)|| '/' WHEN a.pin='' THEN '' END)  ||(CASE WHEN a.pin1<>'' THEN cast(a.pin1 as text)|| '/' WHEN a.pin1='' THEN '' END)  ||(CASE WHEN a.pin2<>'' THEN cast(a.pin2 as text)|| '/' WHEN a.pin2='' THEN '' END)  ||(CASE WHEN a.pin3<>'' THEN cast(a.pin3 as text)|| '/' WHEN a.pin3='' THEN '' END)  ||(CASE WHEN a.pin4<>'' THEN cast(a.pin4 as text)|| '/' WHEN a.pin4='' THEN '' END)  ||(CASE WHEN a.pin5<>'' THEN cast(a.pin5 as text)|| '/' WHEN a.pin5='' THEN '' END)  ||(CASE WHEN a.pin6<>'' THEN cast(a.pin6 as text)|| '/' WHEN a.pin6='' THEN '' END)  ||(CASE WHEN a.pin7<>'' THEN cast(a.pin7 as text)|| '/' WHEN a.pin7='' THEN '' END)  ||(CASE WHEN a.pin8<>'' THEN cast(a.pin8 as text)|| '/' WHEN a.pin8='' THEN '' END)),'/') as pins from   " + Convert.ToString(Session["SchemaName"]) + ".form7_khata a where a.ccode='" + Convert.ToString(Session["ccode"]) + "' and a.marked<>'Y' and  a.mut_no<(select (case when imaginary_mut_no_check=true then 100000 else 5000000 end) as imaginary_mut_no from " + Convert.ToString(Session["SchemaName"]) + ".m_village_census_check where  ccode ='" + Convert.ToString(Session["ccode"]) + "' ) group by pins) as h where  r.pins=h.pins)a) as a where  a.report1_status='D' and a.pins not in ( select distinct  rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  ||(CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END) ||(CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  ||(CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END) ||(CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  ||(CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)   ||(CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  ||(CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  ||(CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/')AS pins from  " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where  ccode='" + Convert.ToString(Session["ccode"]) + "' and   khata_no='500001') ) a  where  abs( (form7_area+potkharaba_a_h)-(form7_khata_area  + form7_khata_potkharaba))>0.01) as d ) as tmp order by ahwal,pincase");
            gdvSurveySearch.DataSource = ds;
            gdvSurveySearch.DataBind();
        }
        catch (Exception ex)
        {
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "alert('" + error + "');";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
        }
    }
}