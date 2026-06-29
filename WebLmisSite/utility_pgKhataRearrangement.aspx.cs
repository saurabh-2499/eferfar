using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NIC.WebLMISLibrary;
using System.Data.Common;
using System.Data;
using Npgsql;

public partial class utility_pgKhataRearrangement : System.Web.UI.Page
{
    clsCommonFunction objclscommonfun;
    clscommonfunedit objclscommonfunedit;
    clsKhataSeperation objKhataSeperation;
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
        objclscommonfunedit = new clscommonfunedit((clsUser)Session["User"]);
        objKhataSeperation = new clsKhataSeperation((clsUser)Session["User"]);

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            bindGrid();
            Cache[Page.Request.FilePath + "page_heading"] = "खाता क्रमांक पुनर्रचना ";
            Page.Title = "खाता क्रमांक पुनर्रचना ";
        }
    }

    protected void bindGrid()
    {
        try
        {
            string khata_no = objclscommonfun.funReturnsingleValue(Convert.ToString(Session["DistCode"]), "  select min(n_khata_no) from(select distinct khata_no::int as m_khata_no,((row_number() over (order by khata_no::int asc))-1) as m_number  from  " + Convert.ToString(Session["SchemaName"]) + ".holder_detail where ccode='" + Convert.ToString(Session["ccode"]) + "' and  khata_no not like '%TKN%'" +
                    " and khata_no<>'500001' order by  khata_no::int offset 1) as a join (select distinct khata_no::int as n_khata_no,((row_number() over (order by khata_no::int asc))) as n_number " +
                    " from  " + Convert.ToString(Session["SchemaName"]) + ".holder_detail where ccode='" + Convert.ToString(Session["ccode"]) + "' and  khata_no not like '%TKN%' " +
                    " and khata_no<>'500001' order by  khata_no::int offset 1) as b on m_number=n_number where m_khata_no-n_khata_no>100 limit 1");

            ViewState["khata_no"] = khata_no;
            if (khata_no == null || khata_no == "")
            {
                lblmsg.Text = " सदर गावाची खाता क्रमांक रचना योग्य आहे. ";
                lblmsg.ForeColor = System.Drawing.Color.LawnGreen;
                //string popupScript = "alert('सदर गावाची खाता क्रमांक पुनर्रचना पूर्ण झाली आहे.');";
                //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
            }
            {
                lblmsg.Text = "सदर गावाची खाता क्रमांक पुनर्रचना खाता क्रमांक : " + khata_no + " पासून पुढे होईल. कृपया, याची नोंद घ्यावी.";
                lblmsg.ForeColor = System.Drawing.Color.Red;

            }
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

    protected void btnKhataRearrangement_Click(object sender, EventArgs e)
    {
        try
        {
            if (Convert.ToString(ViewState["khata_no"]) != "")
            {
                objclscommonfun.funExecuteQuery(Convert.ToString(Session["DistCode"]), "delete from " + Convert.ToString(Session["SchemaName"]) + ".tbl_khata_rearrangement where ccode='" + Convert.ToString(Session["ccode"]) + "' ; insert into " + Convert.ToString(Session["SchemaName"]) + ".tbl_khata_rearrangement (select '" + Convert.ToString(Session["ccode"]) + "',khata_no, "
              + " (row_number() over (order by khata_no::int asc))+" + Convert.ToString(ViewState["khata_no"]) + " as new_khata_no,now() from (select distinct khata_no::int from " + Convert.ToString(Session["SchemaName"]) + ".holder_detail where ccode='" + Convert.ToString(Session["ccode"]) + "' and " +
               " khata_no::int>" + Convert.ToString(ViewState["khata_no"]) + " and khata_no not like '%TKN%' and khata_no<>'500001' and khata_no<>'' order by khata_no::int) a)");
            }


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
                        //7
                        objclscommonfun.funExecuteQuery(Convert.ToString(Session["DistCode"]), "UPDATE  " + Convert.ToString(Session["SchemaName"]) + ".holder_detail as a SET khata_no = b.new_khata_no  FROM  " + Convert.ToString(Session["SchemaName"]) + ".tbl_khata_rearrangement as b WHERE a.ccode='" + Convert.ToString(Session["ccode"]) + "' and a.ccode=b.ccode and a.khata_no=b.khata_no", ref dbCommand);
                        objclscommonfun.funExecuteQuery(Convert.ToString(Session["DistCode"]), "UPDATE  " + Convert.ToString(Session["SchemaName"]) + ".form7_khata as a SET khata_no = b.new_khata_no  FROM  " + Convert.ToString(Session["SchemaName"]) + ".tbl_khata_rearrangement as b WHERE a.ccode='" + Convert.ToString(Session["ccode"]) + "' and a.ccode=b.ccode and a.khata_no=b.khata_no", ref dbCommand);
                       //SELLER
                        objclscommonfun.funExecuteQuery(Convert.ToString(Session["DistCode"]), "UPDATE  " + Convert.ToString(Session["SchemaName"]) + ".mut_kharedi_seller as a SET seller_khata_no = b.new_khata_no  FROM  " + Convert.ToString(Session["SchemaName"]) + ".tbl_khata_rearrangement as b WHERE a.ccode='" + Convert.ToString(Session["ccode"]) + "' and a.ccode=b.ccode and a.seller_khata_no=b.khata_no", ref dbCommand);
                        objclscommonfun.funExecuteQuery(Convert.ToString(Session["DistCode"]), "UPDATE  " + Convert.ToString(Session["SchemaName"]) + ".mut_kharedi_seller_khata as a SET khata_no = b.new_khata_no  FROM  " + Convert.ToString(Session["SchemaName"]) + ".tbl_khata_rearrangement as b WHERE a.ccode='" + Convert.ToString(Session["ccode"]) + "' and a.ccode=b.ccode and a.khata_no=b.khata_no", ref dbCommand);
                        //BUYER
                        objclscommonfun.funExecuteQuery(Convert.ToString(Session["DistCode"]), "UPDATE  " + Convert.ToString(Session["SchemaName"]) + ".mut_kharedi_buyer as a SET khata_no = b.new_khata_no  FROM  " + Convert.ToString(Session["SchemaName"]) + ".tbl_khata_rearrangement as b WHERE a.ccode='" + Convert.ToString(Session["ccode"]) + "' and a.ccode=b.ccode and a.khata_no=b.khata_no", ref dbCommand);
                        objclscommonfun.funExecuteQuery(Convert.ToString(Session["DistCode"]), "UPDATE  " + Convert.ToString(Session["SchemaName"]) + ".mut_kharedi_buyer as a SET buyer_khata_no = b.new_khata_no  FROM  " + Convert.ToString(Session["SchemaName"]) + ".tbl_khata_rearrangement as b WHERE a.ccode='" + Convert.ToString(Session["ccode"]) + "' and a.ccode=b.ccode and a.buyer_khata_no=b.khata_no", ref dbCommand);
                        objclscommonfun.funExecuteQuery(Convert.ToString(Session["DistCode"]), "UPDATE  " + Convert.ToString(Session["SchemaName"]) + ".mut_kharedi_buyer_khata as a SET khata_no = b.new_khata_no  FROM  " + Convert.ToString(Session["SchemaName"]) + ".tbl_khata_rearrangement as b WHERE a.ccode='" + Convert.ToString(Session["ccode"]) + "' and a.ccode=b.ccode and a.khata_no=b.khata_no", ref dbCommand);
                        objclscommonfun.funExecuteQuery(Convert.ToString(Session["DistCode"]), "UPDATE  " + Convert.ToString(Session["SchemaName"]) + ".mut_kharedi_buyer_khata as a SET seller_khata_no = b.new_khata_no  FROM  " + Convert.ToString(Session["SchemaName"]) + ".tbl_khata_rearrangement as b WHERE a.ccode='" + Convert.ToString(Session["ccode"]) + "' and a.ccode=b.ccode and a.seller_khata_no=b.khata_no", ref dbCommand);
                       
                        //REG PARTIES
                        objclscommonfun.funExecuteQuery(Convert.ToString(Session["DistCode"]), "UPDATE  " + Convert.ToString(Session["SchemaName"]) + ".tblpartydetails as a SET khata_no = b.new_khata_no  FROM  " + Convert.ToString(Session["SchemaName"]) + ".tbl_khata_rearrangement as b WHERE a.ccode='" + Convert.ToString(Session["ccode"]) + "' and a.censuscode=b.ccode and a.khata_no=b.khata_no", ref dbCommand);
                        objclscommonfun.funExecuteQuery(Convert.ToString(Session["DistCode"]), "UPDATE  " + Convert.ToString(Session["SchemaName"]) + ".tblpartydetails as a SET seller_khata_no = b.new_khata_no  FROM  " + Convert.ToString(Session["SchemaName"]) + ".tbl_khata_rearrangement as b WHERE a.ccode='" + Convert.ToString(Session["ccode"]) + "' and a.censuscode=b.ccode and a.seller_khata_no=b.khata_no", ref dbCommand);
                   
                    }


                }

            }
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