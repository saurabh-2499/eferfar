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
using NIC.WebLMISLibrary;
using System.Data.Common;
using Npgsql;
using ClassLibrary1;
using System.Web.Caching;
using System.Text;
using System.Drawing;
using DisplayClassLibrary;
using System.Text.RegularExpressions;
using System.IO;
using System.Globalization;

public partial class repo_varas_ferfar_register : System.Web.UI.Page
{


    clsInputEntry objclsInputEntry;
    clscommonfunedit objclscommonfunedit;
    clscommonfun objclsCommFun;
    NIC.WebLMISLibrary.clsCommonFunction objclsCommFunction;
    //void Page_PreInit(object sender, EventArgs e)
    //{


    //    //if ((string)Session["user_type"] == "T")
    //    //{
    //    //    if (this.Page.Master.ToString() != "ASP.master_InnerMaster")
    //    //        this.Page.MasterPageFile = "~/master_InnerMaster.master";
    //    //}

    //    //else if ((string)Session["user_type"] == "C")
    //    //{
    //    //    //if (this.Page.Master.ToString() != "ASP.circlemaster_master")
    //    //        this.Page.MasterPageFile = "~/circlemaster.master";
    //    //}

    //}
    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

        objclsInputEntry = new clsInputEntry((clsUser)Session["User"]);
        objclscommonfunedit = new clscommonfunedit((clsUser)Session["User"]);
        objclsCommFun = new clscommonfun((clsUser)Session["User"]);
        objclsCommFunction = new NIC.WebLMISLibrary.clsCommonFunction((clsUser)Session["User"]);
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                if (Convert.ToString(Session["ccode"]) != string.Empty)
                {


                    lblwarasvfvi.Text = get_waras_ferfar_register().ToString();
                }
                else
                {
                    string popupScript = "<script language='javascript'>alert('कृपया, कामाची सुरुवात करण्यापूर्वी गावाची निवड करा.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    Response.Redirect("pgVillageSelection.aspx");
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
    public string get_waras_ferfar_register()
    {
        int CurrentMonth = Convert.ToInt32(DateTime.Now.ToString("MM"));
        int CurrentYear = Convert.ToInt32(DateTime.Now.Year.ToString());
        StringBuilder sb = new StringBuilder();
        DateTime dt = new DateTime(2000, CurrentMonth, 1);
        string sMonthName = dt.ToString("MMMM", CultureInfo.CreateSpecificCulture("mr"));
        DataSet ds = new DataSet();
        sb.Append("<div id='Grid'>");
        sb.Append("<table cellpadding='0' cellspacing='0' width='100%'>");
        sb.Append("<tr>");
        sb.Append("<td style='width: 50%; text-align: right; height: 83px;'  colspan='8'>");
        sb.Append("<span style='font-family: Sakal Marathi'><strong>अहवाल&nbsp;दिनांक&nbsp;:&nbsp;" + DateTime.Now.ToString("dd/MM/yyyy") + "</strong></span></td>");
        sb.Append("</tr>");
        sb.Append("<tr>");
        sb.Append("<td style='height: 29px; text-align: center;' colspan='8'>");
        sb.Append("&nbsp;<strong><span style='font-size: 14pt;font-family: Sakal Marathi;'>गाव नमुना सहा - क</span></strong></td>");
        sb.Append("</tr>");
        sb.Append("<tr>");
        sb.Append("<td style='height: 29px; text-align: center;' colspan='8'>");
        sb.Append("&nbsp;<strong><span style='font-size: 14pt;font-family: Sakal Marathi;'>वारस प्रकरणांची नोंदवही</span></strong></td>");
        sb.Append("</tr>");
        sb.Append("<tr>");
        sb.Append("<td style='height: 29px; text-align: center;' colspan='8'>");
        sb.Append("&nbsp;<strong><span style='font-size: 14pt;font-family: Sakal Marathi;'>[ महाराष्ट्र जमीन महसूल अधिकार अभिलेख आणि नोंदवह्या  (तयार करणे व सुस्थितीत ठेवणे ) नियम,1971 ]</span></strong></td>");
        sb.Append("</tr>");
        sb.Append("<hr/>");
        sb.Append("<tr>");

        sb.Append("<td style='width:33%; height: 29px;text-align: left;'>");
        sb.Append("<span style='font-family: Sakal Marathi'><strong>गाव  : " + Convert.ToString(Session["villagename"]) + "</strong></span></td>");

        sb.Append("<td style='width:33%; height: 29px;text-align: centre;'>");
        sb.Append("<span style='font-family: Sakal Marathi'><strong>तालुका : " + Convert.ToString(Session["TalukaName"]) + "</strong></span></td>");

        sb.Append("<td style='width:33%; height: 29px;text-align: right;'>");
        sb.Append("<span style='font-family: Sakal Marathi'><strong>जिल्हा : " + Convert.ToString(Session["DistrictName"]) + "</strong></span></td>");
        sb.Append("</tr>");

        sb.Append("</table>");
        sb.Append("<table id='a' border='1' cellpading='0' cellspacing='0' width='100%' bordercolorlight='#000000' border-bottom: 5px bordercolordark='#FFFFFF'>");
        sb.Append("<thead>");
        sb.Append("<tr>");
        sb.Append("<td  style='width:2%; height: 5px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;वारस नोंदवही क्रमांक</B>");
        sb.Append("</td>");
        sb.Append("<td   style='width:15%; height: 10px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;मृत भोगवटदाराचे किंवा इतर अधिकाराचे नाव</B>");
        sb.Append("</td>");
        sb.Append("<td   style='width:8%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp; मृत्यूचा दिनांक किंवा आदमासे दिनांक</B>");
        sb.Append("</td>");
        sb.Append("<td   style='width: 15%;height: 30px;font-family: sakal marathi;text-align: center;'><b> &nbsp;गाव नमुना आठ अ मधील जुने खाते क्रमांक</b>");
        sb.Append("</td>");
        sb.Append("<td     style='width: 15%;height: 30px;font-family: sakal marathi;text-align: center;'><b> &nbsp;कायदेशीर वारसांची नावे</b>");
        sb.Append("</td>");
        sb.Append("<td     style='width: 15%;height: 30px;font-family: sakal marathi;text-align: center;'><b> &nbsp;ग्राम महसूल अधिकारी शेरा</b>");
        sb.Append("</td>");
        sb.Append("<td style='width: 10%;height: 30px;font-family: sakal marathi;text-align: center;'><b> &nbsp;स्तंभ (5) मधील वारसापैकी प्रत्यक्ष कब्जा असलेल्या वारसाची नावे</b>");
        sb.Append("</td>");
        sb.Append("<td style='width: 10%;height: 30px;font-family: sakal marathi;text-align: center;'><b> &nbsp;भोगवटदार म्हणुन किंवा इतर अधिकाराच्या स्तंभामध्ये कोणाची नोंद करावी यासंबंधी तहसीलदाराचा आदेश </b>");
        sb.Append("</td>");
        sb.Append("<td style='width: 15%;height: 30px;font-family: sakal marathi;text-align: center;'><b> &nbsp;निर्णय समाविष्ट असलेली गाव नमुना सहा मधील नोंद, दिनांक व मंडळ आधिकारी शेरा</b>");
        sb.Append("</td>");

        sb.Append("<tr>");
        sb.Append("<td  style='width:2%; height: 10px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;(1)</B>"); sb.Append("</td>");
        sb.Append("<td  style='width:15%; height: 10px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;(2)</B>"); sb.Append("</td>");
        sb.Append("<td  style='width: 8%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;(3)</B>"); sb.Append("</td>");
        sb.Append("<td  style='width: 15%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;(4)</B>"); sb.Append("</td>");
        sb.Append("<td  style='width: 15%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;(5)</B>"); sb.Append("</td>");
        sb.Append("<td  style='width: 15%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;(6)</B>"); sb.Append("</td>");
        sb.Append("<td  style='width: 10%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;(7)</B>"); sb.Append("</td>");
        sb.Append("<td  style='width: 10%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;(8)</B>"); sb.Append("</td>");
        sb.Append("<td  style='width: 15%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;(9)</B>"); sb.Append("</td>");
      
        sb.Append("</tr>");

        sb.Append("</thead>");
        sb.Append("<tbody>");
        DataSet ds_mks = new DataSet();
        DataSet ds_mkb = new DataSet();
        ds = objclscommonfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select distinct *  from " + Convert.ToString(Session["SchemaName"]) + ".waras_vfvi_mutregister where ccode='" + Session["ccode"].ToString().Trim() + "' and waras_vfvi_no='" + Session["waras_vfvi_no"].ToString().Trim() + "'");
        ds_mks = objclscommonfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select distinct ccode,waras_vfvi_no, seller_khata_no,replace (string_agg(distinct  rtrim((fname||' '||mname||' '||lname) ,'/') ,'$$ ') ,'$$',' ,') as seller_name   from " + Convert.ToString(Session["SchemaName"]) + ".waras_vfvi_mut_kharedi_seller where ccode='" + Session["ccode"].ToString().Trim() + "' and waras_vfvi_no='" + Session["waras_vfvi_no"].ToString().Trim() + "'  group by ccode,waras_vfvi_no,seller_khata_no");
       //// ds_mkb = objclscommonfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select ccode,waras_vfvi_no,replace (string_agg(distinct  rtrim((fname||' '||mname||' '||lname || ' ' || topan_name) ,'/')  || ' (नाते :' || buyer_relation  || '  वय : '|| buyer_age ||')','$$ ') ,'$$',' ,') as buyer_name  from " + Convert.ToString(Session["SchemaName"]) + ".waras_vfvi_mut_kharedi_buyer where ccode='" + Session["ccode"].ToString().Trim() + "' and waras_vfvi_no='" + Session["waras_vfvi_no"].ToString().Trim() + "'  group by ccode, waras_vfvi_no");
       //// ds_mkb = objclscommonfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select ccode,waras_vfvi_no,replace (string_agg(distinct  rtrim((fname||' '||mname||' '||lname || ' ' || topan_name) ,'/')  ||  ' (' || case when buyer_fname=''then buyer_fname else  ' नात्याचा वर्ग :' || buyer_fname  end || ' नाते :' || buyer_relation  || '  वय : ' || buyer_age || case when buyer_mname = '' then buyer_mname else   ' वारसदाराची स्थिती : ' || buyer_mname  end ||   case when buyer_topan_name ='' then buyer_topan_name else '  मृत्यु दिनांक : ' || buyer_topan_name end  ||' )','$$ ') ,'$$',' ,') as buyer_name  from " + Convert.ToString(Session["SchemaName"]) + ".waras_vfvi_mut_kharedi_buyer where ccode='" + Session["ccode"].ToString().Trim() + "' and waras_vfvi_no='" + Session["waras_vfvi_no"].ToString().Trim() + "'  group by ccode, waras_vfvi_no");
       //// ds_mkb = objclscommonfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select distinct ccode,waras_vfvi_no,replace (string_agg(distinct  rtrim((fname||' '||mname||' '||lname || ' ' || topan_name) ,'/')  ||  ' (' || ' नाते :' || buyer_relation  || '  वय : ' || buyer_age || case when buyer_mname = '' then buyer_mname else   ' वारसदाराची स्थिती : ' || buyer_mname  end ||   case when buyer_topan_name ='' then buyer_topan_name else '  मृत्यु दिनांक : ' || buyer_topan_name end  ||' )','$$ ') ,'$$',' ,') as buyer_name  from " + Convert.ToString(Session["SchemaName"]) + ".waras_vfvi_mut_kharedi_buyer where ccode='" + Session["ccode"].ToString().Trim() + "' and waras_vfvi_no='" + Session["waras_vfvi_no"].ToString().Trim() + "'  group by ccode, waras_vfvi_no");
        ds_mkb = objclscommonfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select distinct ccode,waras_vfvi_no,replace (string_agg(distinct  rtrim((fname||' '||mname||' '||lname || ' ' || topan_name) ,'/')  ||  ' (' || ' नाते :' || buyer_relation  || case when buyer_age=0 then '' else  '  वय : ' || buyer_age end || case when buyer_mname = '' then buyer_mname else   ' वारसदाराची स्थिती : ' || buyer_mname  end ||   case when buyer_topan_name ='' then buyer_topan_name else '  मृत्यु दिनांक : ' || buyer_topan_name end  ||' )','$$ ') ,'$$',' ,') as buyer_name  from " + Convert.ToString(Session["SchemaName"]) + ".waras_vfvi_mut_kharedi_buyer where ccode='" + Session["ccode"].ToString().Trim() + "' and waras_vfvi_no='" + Session["waras_vfvi_no"].ToString().Trim() + "'  group by ccode, waras_vfvi_no");
         
            ds.Tables[0].Columns.Add(new DataColumn("seller_name"));
            ds.Tables[0].Columns.Add(new DataColumn("seller_khata_no"));
            ds.Tables[0].Columns.Add(new DataColumn("buyer_name"));
            foreach (DataRow dr1 in ds.Tables[0].Rows)
            {
                foreach (DataRow dr2 in ds_mks.Tables[0].Select("waras_vfvi_no='" + dr1["waras_vfvi_no"].ToString() + "' and ccode='" + dr1["ccode"].ToString() + "' "))
                {
                    if (dr2["seller_khata_no"].ToString() == "")
                    {
                        dr1["seller_khata_no"] = "";
                    }
                    else
                    {
                        dr1["seller_khata_no"] =   dr1["seller_khata_no"] + ", " + Convert.ToInt32(dr2["seller_khata_no"]);
                    }
                    if (dr2["seller_name"].ToString() == "")
                    {
                        dr1["seller_name"] = "";
                    }
                    else
                    {
                        dr1["seller_name"] = Convert.ToString(dr2["seller_name"]);
                    }
                }
                dr1["seller_khata_no"] = dr1["seller_khata_no"].ToString().TrimStart(',');
            }
             ds.AcceptChanges();

             foreach (DataRow dr1 in ds.Tables[0].Rows)
             {
                 foreach (DataRow dr3 in ds_mkb.Tables[0].Select("waras_vfvi_no='" + dr1["waras_vfvi_no"].ToString() + "' and ccode='" + dr1["ccode"].ToString() + "' "))
                 {
                     if (dr3["buyer_name"].ToString() == "")
                     {
                         dr1["buyer_name"] = "";
                     }
                     else
                     {
                         dr1["buyer_name"] = Convert.ToString(dr3["buyer_name"]);
                     }
                     
                 }
             }
             ds.AcceptChanges();

          

        if (ds.Tables[0].Rows.Count > 0)
        {

           

            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                int sr = 1;
          
                sb.Append("<tr>");
               
                sb.Append("<td  style='width: 2%; height: 30px;font-family: Sakal Marathi;text-align: left;'>&nbsp;" + Convert.ToString(dr["waras_vfvi_no"]));
                sb.Append("</td>");
                sb.Append("<td  style='width:15%; height: 30px;font-family: Sakal Marathi;text-align: left;'>&nbsp;" + Convert.ToString(dr["seller_name"]));
                sb.Append("</td>");
                string ref_date1 = "";
                if (dr["ref_date1"].ToString() == "")
                {

                    if (dr["ref_date2"].ToString() == "")
                    {
                        ref_date1 = "-";
                    }
                    else
                    {
                       
                        DateTime date = System.Convert.ToDateTime(dr["ref_date2"]);

                        ref_date1 = date.ToString("dd-MM-yyyy");
                    }
                }
                else
                {
                    DateTime date = System.Convert.ToDateTime(dr["ref_date1"]);

                    ref_date1 = date.ToString("dd-MM-yyyy");
                }
                sb.Append("<td  style='width:8%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" +ref_date1);
                sb.Append("</td>");

                sb.Append("<td  style='width:15%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(dr["seller_khata_no"]));
                sb.Append("</td>");
                sb.Append("<td  style='width:15%; height: 30px;font-family: Sakal Marathi;text-align: left;'>&nbsp;" + Convert.ToString(dr["buyer_name"]));
                sb.Append("</td>");


                string padnam = "";
                NIC.WebLMISLibrary.DataBaseHandler dbHandler1 = new NIC.WebLMISLibrary.DataBaseHandler((clsUser)Session["User"]);
                DataSet ds4 = new DataSet();
                //string commandText12 = "select fullname from " + Session["SchemaName"] + ".fpusers1 where username in (select username from " + Session["SchemaName"] + ".m_officermast where ccode='" +hfCcode .Value + "' and user_type='2')";
                string commandText13 = "select  distinct sajja_name,circle_name from " + Session["SchemaName"] + ".m_village_census as v " +
                                        "join " + Session["SchemaName"] + ".m_sajja_census as s on v.sajja_code=s.sajja_code " +
                                        "join " + Session["SchemaName"] + ".m_circle_census as c on v.circle_code=c.circle_code " +

                                        "where v.ccode='" + Convert.ToString(Session["ccode"]) + "'";
                DbCommand dbCmd13 = dbHandler1.SetCommandText(commandText13, CommandType.Text);
                ds4 = dbHandler1.FillDataset(dbCmd13);
                if (ds4.Tables[0].Rows.Count > 0)
                {
                    ViewState["saja"] = ds4.Tables[0].Rows[0]["sajja_name"].ToString();
                    ViewState["circle"] = ds4.Tables[0].Rows[0]["circle_name"].ToString();


                }
                else
                {
                    ViewState["saja"] = "";
                    ViewState["circle"] = "";

                }



                ds4.Clear();

                NIC.WebLMISLibrary.DataBaseHandler dbHandler5 = new NIC.WebLMISLibrary.DataBaseHandler("Linkage Connection String1");

                //DataSet dsuser = objclsCommFun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "(select circle_id from " + Convert.ToString(Session["SchemaName"]) + ".waras_vfvi_mutregister where ccode='" + Convert.ToString(Session["ccode"]) + "' waras_vfvi_no='" + Session["waras_vfvi_no"].ToString().Trim() + "'", "circle_id","", "");


                DataSet dsuser = objclsCommFun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".waras_vfvi_mutregister", " distinct circle_id", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no='" + Session["waras_vfvi_no"].ToString().Trim() + "'", "");
                if (dsuser != null && dsuser.Tables[0].Rows[0][0].ToString() != "")
                {
                    NIC.WebLMISLibrary.DataBaseHandler dbHandlert = new NIC.WebLMISLibrary.DataBaseHandler("Linkage Connection String1");
                    DataSet dstalthiname = new DataSet();
                    //string commandText12 = "select fullname from " + Session["SchemaName"] + ".fpusers1 where username in (select username from " + Session["SchemaName"] + ".m_officermast where ccode='" +hfCcode .Value + "' and user_type='2')";
                    string commandText121 = "select marathiname from rcis_uni.fpusers1 where servarthid='" + Convert.ToString(dsuser.Tables[0].Rows[0][0]).Trim() + "'";
                    DbCommand dbCmd121 = dbHandlert.SetCommandText(commandText121, CommandType.Text);
                    dstalthiname = dbHandlert.FillDataset(dbCmd121);
                    if (dstalthiname != null && dstalthiname.Tables[0].Rows.Count > 0)
                    {
                        ViewState["CircleOfficer"] = dstalthiname.Tables[0].Rows[0][0].ToString();
                    }
                    else
                    {
                        ViewState["CircleOfficer"] = "";
                    }


                }
                //else
                //{
                //    dsuser = objclsCommFun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".waras_vfvi_mutregister_audit", " distinct  login_id ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no='" + Session["waras_vfvi_no"].ToString().Trim() + "' and mut_status_code=0 ", "");
                //    if (dsuser != null && dsuser.Tables[0].Rows[0][0].ToString() != "")
                //    {
                //        NIC.WebLMISLibrary.DataBaseHandler dbHandlert = new NIC.WebLMISLibrary.DataBaseHandler("Linkage Connection String1");
                //        DataSet dstalthiname = new DataSet();
                //        //string commandText12 = "select fullname from " + Session["SchemaName"] + ".fpusers1 where username in (select username from " + Session["SchemaName"] + ".m_officermast where ccode='" +hfCcode .Value + "' and user_type='2')";
                //        string commandText121 = "select marathiname from rcis_uni.fpusers1 where servarthid='" + Convert.ToString(dsuser.Tables[0].Rows[0][0]).Trim() + "'";
                //        DbCommand dbCmd121 = dbHandlert.SetCommandText(commandText121, CommandType.Text);
                //        dstalthiname = dbHandlert.FillDataset(dbCmd121);
                //        if (dstalthiname != null && dstalthiname.Tables[0].Rows.Count > 0)
                //        {
                //            ViewState["CircleOfficer"] = dstalthiname.Tables[0].Rows[0][0].ToString();
                //        }
                //        else
                //        {
                //            ViewState["CircleOfficer"] = "";
                //        }
                //    }
                //}



                DataSet dsuser1 = objclsCommFun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".waras_vfvi_mutregister", " distinct talathi_id", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no='" + Session["waras_vfvi_no"].ToString().Trim() + "'", "");
                if (dsuser1 != null && dsuser1.Tables[0].Rows[0][0].ToString() != "")
                {
                    NIC.WebLMISLibrary.DataBaseHandler dbHandlert = new NIC.WebLMISLibrary.DataBaseHandler("Linkage Connection String1");
                    DataSet dstalthi = new DataSet();
                    //string commandText12 = "select fullname from " + Session["SchemaName"] + ".fpusers1 where username in (select username from " + Session["SchemaName"] + ".m_officermast where ccode='" +hfCcode .Value + "' and user_type='2')";
                    string commandText121 = "select marathiname from rcis_uni.fpusers1 where servarthid='" + Convert.ToString(dsuser1.Tables[0].Rows[0][0]).Trim() + "'";
                    DbCommand dbCmd121 = dbHandlert.SetCommandText(commandText121, CommandType.Text);
                    dstalthi = dbHandlert.FillDataset(dbCmd121);
                    if (dstalthi != null && dstalthi.Tables[0].Rows.Count > 0)
                    {
                        Session["talathiname"] = dstalthi.Tables[0].Rows[0][0].ToString();
                    }
                    else
                    {
                        Session["talathiname"] = "";
                    }

                }

                string entryDate = objclscommonfunedit.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".waras_vfvi_mutregister", "to_char(mut_date::date,'dd/MM/yyyy') mut_date", " ccode='" + Session["ccode"].ToString().Trim() + "' and waras_vfvi_no='" + Session["waras_vfvi_no"].ToString().Trim() + "'", "");
                string certDate = objclscommonfunedit.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".waras_vfvi_mutregister", "to_char(certi_inti_date::date,'dd/MM/yyyy') mut_date", " ccode='" + Session["ccode"].ToString().Trim() + "' and waras_vfvi_no='" + Session["waras_vfvi_no"].ToString().Trim() + "'", "");


                string talathi_shera = objclscommonfunedit.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_6c_casefiles", "distinct talathi_remark", " ccode='" + Session["ccode"].ToString().Trim() + "' and talathi_remark <> '' and waras_vfvi_no='" + Session["waras_vfvi_no"].ToString().Trim() + "'", "");

                if (talathi_shera != string.Empty)
                {
                    sb.Append("<td  style='width:15%; height: 30px;font-family: Sakal Marathi;text-align: left;'>&nbsp;" + Convert.ToString(talathi_shera) + " <br/> (" + Convert.ToString(Session["talathiname"]) + " ) <br/> ग्राम महसूल अधिकारी " + padnam + " <br/>  साजा " + Convert.ToString(ViewState["saja"]) + " ता. " + Convert.ToString(Session["TalukaName"]) + " जि. " + Convert.ToString(Session["DistrictName"]) + "<br/> दि.  : " + entryDate);
                    sb.Append("</td>");
                }
                else
                {
                    sb.Append("<td  style='width:15%; height: 30px;font-family: Sakal Marathi;text-align: left;'>&nbsp;");
                    sb.Append("</td>");
                }

                sb.Append("<td  style='width:10%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;");
                sb.Append("</td>");

                sb.Append("<td  style='width:10%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;");
                sb.Append("</td>");


                string waras_mut_date = objclscommonfunedit.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".waras_vfvi_mutregister", "to_char(mut_date::date,'dd/MM/yyyy') mut_date", " ccode='" + Session["ccode"].ToString().Trim() + "' and waras_vfvi_no='" + Session["waras_vfvi_no"].ToString().Trim() + "'", "");
                string waras_correction_remark = objclscommonfunedit.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".waras_vfvi_mut_deal", " distinct deal_text_original_old", " ccode='" + Session["ccode"].ToString().Trim() + "' and waras_vfvi_no='" + Session["waras_vfvi_no"].ToString().Trim() + "'", "");

                string CO_remark = objclscommonfunedit.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_6c_casefiles", "distinct  circle_remark", " ccode='" + Session["ccode"].ToString().Trim() + "' and circle_remark <> '' and  waras_vfvi_no='" + Session["waras_vfvi_no"].ToString().Trim() + "'", "");
                string CO_mut_remark = objclscommonfunedit.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".waras_vfvi_mut_checklist", "distinct  string_agg(checklist_name,',') as checklist_name", " ccode='" + Session["ccode"].ToString().Trim() + "' and waras_vfvi_no='" + Session["waras_vfvi_no"].ToString().Trim() + "'", "");

                
                if (CO_remark != string.Empty)
                {
                    if (Convert.ToString(dr["mut_no"]) != "0")
                    {
                         if (Convert.ToString(ViewState["CircleOfficer"]) != string.Empty)
                         {
                             sb.Append("<td  style='width:15%; height: 30px;font-family: Sakal Marathi;text-align: left;'>&nbsp;" + Convert.ToString(dr["mut_no"]) + ",   " + waras_mut_date + "  , " + Convert.ToString(CO_remark) + "  " + Convert.ToString(waras_correction_remark) + " " + Convert.ToString(dr["circle_remark"]) + "<br/> ( " + Convert.ToString(ViewState["CircleOfficer"]) + " ) <br/>मंडळ अधिकारी " + padnam + " <br/>  मंडळ " + Convert.ToString(ViewState["circle"]) + " ता. " + Convert.ToString(Session["TalukaName"]) + " जि. " + Convert.ToString(Session["DistrictName"]) + "<br/> दि.  : " + certDate);
                         }
                        else
                        {

                             sb.Append("<td  style='width:15%; height: 30px;font-family: Sakal Marathi;text-align: left;'>&nbsp;" + Convert.ToString(dr["mut_no"]) + ",   " + waras_mut_date + "  , " + Convert.ToString(CO_remark) + "  " + Convert.ToString(waras_correction_remark) + " " + Convert.ToString(dr["circle_remark"]) + "<br/>  मंडळ अधिकारी " + padnam + " <br/>  मंडळ " + Convert.ToString(ViewState["circle"]) + " ता. " + Convert.ToString(Session["TalukaName"]) + " जि. " + Convert.ToString(Session["DistrictName"]) + "<br/>दि.  : " + certDate);
                        }
           


                    }
                    else
                    {

                        if (certDate != string.Empty)
                        {
                            if (Convert.ToString(ViewState["CircleOfficer"]) != string.Empty)
                            {
                                sb.Append("<td  style='width:15%; height: 30px;font-family: Sakal Marathi;text-align: left;'>&nbsp;"  + Convert.ToString(CO_remark) + "  " + Convert.ToString(waras_correction_remark) + " " + Convert.ToString(dr["circle_remark"]) + "<br/> ( " + Convert.ToString(ViewState["CircleOfficer"]) + " ) <br/>मंडळ अधिकारी " + padnam + " <br/>  मंडळ " + Convert.ToString(ViewState["circle"]) + " ता. " + Convert.ToString(Session["TalukaName"]) + " जि. " + Convert.ToString(Session["DistrictName"]) + "<br/> दि.  : " + certDate);
                            }
                            else
                            {

                                sb.Append("<td  style='width:15%; height: 30px;font-family: Sakal Marathi;text-align: left;'>&nbsp;"  + Convert.ToString(CO_remark) + "  " + Convert.ToString(waras_correction_remark) + " " + Convert.ToString(dr["circle_remark"]) + "  <br/>मंडळ अधिकारी " + padnam + " <br/>  मंडळ " + Convert.ToString(ViewState["circle"]) + " ता. " + Convert.ToString(Session["TalukaName"]) + " जि. " + Convert.ToString(Session["DistrictName"]) + "<br/>दि.  : " + certDate);
                            }
                        }
                        else
                        {


                            sb.Append("<td  style='width:15%; height: 30px;font-family: Sakal Marathi;text-align: left;'>&nbsp;" + Convert.ToString(CO_remark) + "  " + Convert.ToString(waras_correction_remark) + "  " + Convert.ToString(dr["circle_remark"]));
                        }
                    }
                    sb.Append("</td>");
                }
                else
                {
                    sb.Append("<td  style='width:15%; height: 30px;font-family: Sakal Marathi;text-align: left;'>&nbsp;");
                    sb.Append("</td>");
                    
                }

                sb.Append("</tr>");
                sr++;

            }
            sb.Append("</table>");




            //// sb.Append("<table width='100%' face='Sakal Marathi'>");

            ////sb.Append("<tr width='100%'>");
           
            ////sb.Append("<td style='text-align:left'><font size='2' face='Sakal Marathi' width='40%'></td>");
            ////sb.Append("</tr>");

            ////sb.Append("</table>"); 



            ////if (Convert.ToString(ViewState["saja"]) != "")
            ////{
               

            ////    if (Convert.ToString(Session["talathiname"]) != string.Empty)
            ////    {
            ////        sb.Append("<table width='100%'><tr><td style='text-align:left'><font size='2' face='Sakal Marathi Normal' width='50%'><br/>( " + Convert.ToString(Session["talathiname"]) + " ) <br/>ग्राम महसूल अधिकारी " + padnam + " <br/>  साजा " + Convert.ToString(ViewState["saja"]) + " ता. " + Convert.ToString(Session["TalukaName"]) + " जि. " + Convert.ToString(Session["DistrictName"]) + " </font><td/></tr></table>");
            ////        sb.Append("<table width='50%'><tr><td style='text-align:right'><font size='2' face='Sakal Marathi Normal'><br/>( " + ds.Tables[0].Rows[0]["circle_remark"].ToString() + " ) <br/>मंडळ अधिकारी " + padnam + " <br/>  मंडळ " + Convert.ToString(ViewState["circle"]) + " ता. " + Convert.ToString(Session["TalukaName"]) + " जि. " + Convert.ToString(Session["DistrictName"]) + "<br/>&nbsp; दि.  : " + certDate + " </font><td/></tr></table>");
            ////    }
            ////    else
            ////    {
            ////        sb.Append("<table width='50%'><tr><td style='text-align:left'><font size='2' face='Sakal Marathi Normal'><br/>ग्राम महसूल अधिकारी " + padnam + "  <br/>  साजा " + Convert.ToString(ViewState["saja"]) + " ता. " + Convert.ToString(Session["TalukaName"]) + " जि. " + Convert.ToString(Session["DistrictName"]) + " </font><td/></tr></table>");
            ////    }
            ////}
            ////else
            ////{
            ////    // sb.Append("<table width='100%'><tr><td style='text-align:right'><font size='2' face='Sakal Marathi Normal'><br/>( " + Convert.ToString(Session["talathiname"]) + ")<br/>ग्राम महसूल अधिकारी " + padnam + ",  " + lblvillagename.Text + "<br/> साझा " + Convert.ToString(ViewState["saja"]) + " ता. " + Convert.ToString(Session["TalukaName"]) + " जि. " + Convert.ToString(Session["DistrictName"]) + " </font><td/></tr></table>");

            ////    if (Convert.ToString(Session["talathiname"]) != string.Empty)
            ////    {
            ////        sb.Append("<table width='50%'><tr><td style='text-align:left'><font size='2' face='Sakal Marathi Normal'><br/>( " + Convert.ToString(Session["talathiname"]) + " ) <br/>ग्राम महसूल अधिकारी " + padnam + "  <br/>  साजा &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;ता. " + Convert.ToString(Session["TalukaName"]) + " जि. " + Convert.ToString(Session["DistrictName"]) + " </font><td/></tr></table>");
            ////    }
            ////    else
            ////    {
            ////        sb.Append("<table width='50%'><tr><td style='text-align:left'><font size='2' face='Sakal Marathi Normal'><br/>ग्राम महसूल अधिकारी " + padnam + "  <br/>  साजा &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;ता. " + Convert.ToString(Session["TalukaName"]) + " जि. " + Convert.ToString(Session["DistrictName"]) + " </font><td/></tr></table>");
            ////    }
            ////}
            //////////sb.Append("</font></td>");
            

            ////if (Convert.ToString(ViewState["CircleOfficer"]) != string.Empty)
            ////{
            ////    sb.Append("<table width='50%'><tr><td style='text-align:right'><font size='2' face='Sakal Marathi Normal'><br/>( " + ds.Tables[0].Rows[0]["circle_remark"].ToString() + " ) <br/>मंडळ अधिकारी " + padnam + " <br/>  मंडळ " + Convert.ToString(ViewState["circle"]) + " ता. " + Convert.ToString(Session["TalukaName"]) + " जि. " + Convert.ToString(Session["DistrictName"]) + "<br/>&nbsp; दि.  : " + certDate +  " </font><td/></tr></table>");
            ////  //  sb.Append("<td width='30%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'> &nbsp;" + ds.Tables[0].Rows[0]["circle_remark"].ToString() + "<BR/><BR/><BR/><BR/><BR/><BR/><BR/><BR/><BR/><font size='2' face='Sakal Marathi Normal'>&nbsp; ( " + Convert.ToString(ViewState["CircleOfficer"]) + "  ) <br/>&nbsp; मंडळ अधिकारी <br/>&nbsp; मंडळ :  " + Convert.ToString(ViewState["circle"]) + " <br/>&nbsp; ता. : " + Convert.ToString(Session["TalukaName"]) + "<br/>&nbsp; जि. : " + Convert.ToString(Session["DistrictName"]) + "<br/>&nbsp; दि.  : " + certDate + " </font></td>");
            ////}
            ////else
            ////{
             ////   sb.Append("<table width='50%'><tr><td style='text-align:right'><font size='2' face='Sakal Marathi Normal'><br/>( " + ds.Tables[0].Rows[0]["circle_remark"].ToString() + " ) <br/>मंडळ अधिकारी " + padnam + " <br/>  मंडळ " + Convert.ToString(ViewState["circle"]) + " ता. " + Convert.ToString(Session["TalukaName"]) + " जि. " + Convert.ToString(Session["DistrictName"]) + "<br/>&nbsp; दि.  : " + certDate + " </font><td/></tr></table>");
              //  sb.Append("<td width='30%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'> &nbsp;" + ds.Tables[0].Rows[0]["circle_remark"].ToString() + "<BR/><BR/><BR/><BR/><BR/><BR/><BR/><BR/><BR/><font size='2' face='Sakal Marathi Normal'>&nbsp;  <br/>&nbsp; मंडळ अधिकारी<br/>&nbsp; मंडळ :  " + Convert.ToString(ViewState["circle"]) + " <br/>&nbsp; ता. : " + Convert.ToString(Session["TalukaName"]) + "<br/>&nbsp; जि. : " + Convert.ToString(Session["DistrictName"]) + "<br/>&nbsp; दि.  : " + certDate + " </font></td>");
         ///   }

        }
        else
        {
            sb.Append("<tr>");
            sb.Append("<td colspan ='8' style='height: 29px;font-family: Sakal Marathi;width: 90%;'><center>  माहिती उपलब्ध नाही. </center> ");
            sb.Append("</td>");
            sb.Append("</tr>");
        }
        sb.Append("</tbody>");
        sb.Append("</table>");
        sb.Append("<div>");
        return sb.ToString();
    }
}