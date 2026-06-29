using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NIC.WebLMISLibrary;
using System.Data;
using System.Text;
using System.Web.Caching;
using System.Threading;
using System.ComponentModel;
using System.Reflection;

public partial class pgTCChat : System.Web.UI.Page
{
    clscommonfunedit objedit ;
    clsCommonFunction objclscommonfun ;
    DataSet ds = new DataSet();

    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

         objedit = new clscommonfunedit((clsUser)Session["User"]);
         objclscommonfun = new clsCommonFunction((clsUser)Session["User"]);
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            Session["pageid"] = Guid.NewGuid(); ViewState[Convert.ToString(Session["pageid"])] = Convert.ToString(Session["pageid"]);
        }
        else
        {
            if (Convert.ToString(Session["pageid"]) != Convert.ToString(ViewState[Convert.ToString(Session["pageid"])]))
            {
                try
                {
                    Session["ccode"] = "";
                    if (Convert.ToString(Session["user_type"]) == "T")
                    {
                        Response.Redirect("utility_pgVillageSelection.aspx", true);
                    }
                    else
                    {
                        Response.Redirect("dashboard_pgEntryverify.aspx", true);
                    }
                }
                catch (Exception ex) { }
                return;
            }
        }
        if (Convert.ToString(Session["newsession_id"]) != null)
        {
            //check for tocken id of current user
            if (!Session[Convert.ToString(Session["newsession_id"])].ToString().Equals(Request.Cookies[Convert.ToString(Session["newsession_id"])].Value))
            {
                Response.Redirect("Logout.aspx", false);
            }
            else
            {
                string guid = Guid.NewGuid().ToString();
                Session[Convert.ToString(Session["newsession_id"])] = guid;
                Response.Cookies.Add(new HttpCookie(Convert.ToString(Session["newsession_id"]), guid));
            }

            //checking dsc
            if (Session["UserDSCCheck"] == null)
            {
                Session["UserDSCCheck"] = System.DateTime.Now;// -TimeSpan.FromMinutes(16);
            }

            if ((System.DateTime.Now - Convert.ToDateTime(Session["UserDSCCheck"])) > TimeSpan.FromMinutes(15))
            {
                ScriptManager.RegisterStartupScript((sender as Control), this.GetType(), "Activex", "CheckSign();", true);
                Session["UserDSCCheck"] = null;
            }
        }
        else
        {
            Response.Redirect("Logout.aspx", false);
        }
        if (!IsPostBack)
        {
            txtMsg.Attributes.Add("onkeypress", "IsAlphabet(this,event)");
            Label2.Text = "सूचना : ( १ ) सर्व माहिती सादर फेरफार संदर्भात व संक्षिप्त स्वरूपात असावी.<br/>( २ ) मंडळ अधिकारी   यांनी फेरफारासंबंधी मार्गदर्शन अथवा  सूचना ग्राम महसूल अधिकारी यांचेसाठी देणे.<br/>( ३ ) ग्राम महसूल अधिकारी यांनी सदर सूचनांच्या संदर्भात मंडळ अधिकारी   याना अवगत करावे. ";
            objclscommonfun.funSetDropDownList(Convert.ToString(Session["DatabaseName"]), ref ddlVillage, Convert.ToString(Session["SchemaName"]) + ".m_village_census as v," + Convert.ToString(Session["SchemaName"]) + ".m_officermast as o", "distinct v.ccode,v.village_name", "v.ccode=o.ccode and o.username='" + Convert.ToString(Session["UserName"]) + "'", "village_name");

        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (txtMsg.Text != "")
        {
            if (txtMsg.Text.Contains("'") != true && txtMsg.Text.Contains("=") != true && txtMsg.Text.Contains(" or ") != true && txtMsg.Text.Contains(" OR ") != true && txtMsg.Text.Contains(" CREATE ") != true && txtMsg.Text.Contains(" create ") != true && txtMsg.Text.Contains(" DROP ") != true && txtMsg.Text.Contains(" drop ") != true && txtMsg.Text.Contains("%") != true && txtMsg.Text.Contains("<") != true && txtMsg.Text.Contains(">") != true && txtMsg.Text.Contains("!") != true && txtMsg.Text.Contains("@") != true && txtMsg.Text.Contains("#") != true && txtMsg.Text.Contains("$") != true && txtMsg.Text.Contains("^") != true)
            {
                if (ddlmutno.SelectedIndex > 0)
                {
                    //int cnt = objedit.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), "rcis_uni.tc_chat", "count(*)", "ccode='" + Session["ccode"] + "' and mut_no=" + ddlmutno.SelectedValue + " and usertype='" + Convert.ToString(Session["user_type"]) + "'", "");
                    //if (cnt < 5)
                    //{
                        objedit.funInserSingleRecord(Convert.ToString(Session["DataBaseName"]), "rcis_uni.tc_chat", "ccode, mut_no, username, usertype, timestaus, chat_text,talathi_msg_pending,circle_msg_pending", "'" + Session["ccode"] + "'," + ddlmutno.SelectedValue + ",'" + Convert.ToString(Session["UserName"]) + "','" + Convert.ToString(Session["user_type"]) + "',now(),'" + txtMsg.Text + "','" + (Convert.ToString(Session["user_type"]) != "T") + "','" + (Convert.ToString(Session["user_type"]) != "C") + "'");
                        show();
                        txtMsg.Text = "";
                    //}
                    //else
                    //{
                    //    string popupScript = "<script language='javascript'>alert('सदर पर्यायांमधून एका वापरकर्त्याला एका फेरफारासाठी ५ पेक्षा जास्त मेसेज पाठवता येणार नाहीत');</script>";
                    //    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    //}
                }
                else
                {
                    string popupScript = "<script language='javascript'>alert('कृपया, फेरफार क्रमांक निवडा.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    lblmsg.Text = "";
                }

            }
            else
            {
                string popupScript = "<script language='javascript'>alert('कृपया, योग्य माहिती भरा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            }
        }


    }

    void show()
    {
        try
        {
            string usermarathiname = "";
            TextBox txt = new TextBox();
            int row = 0, Column = 0;

            ds = objedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "rcis_uni.tc_chat", "ccode, mut_no, username, usertype, timestaus, chat_text", "ccode='" + Session["ccode"] + "' and mut_no=" + ddlmutno.SelectedValue, "timestaus");

            if (Convert.ToString(Session["user_type"]) == "T")
            {
                objedit.funUpdateValue(Convert.ToString(Session["DataBaseName"]), "rcis_uni", "rcis_uni.tc_chat", "talathi_msg_pending='FALSE'", "ccode='" + Session["ccode"] + "' and mut_no=" + ddlmutno.SelectedValue + " and usertype='C'");
            }
            else
            {
                if (Convert.ToString(Session["user_type"]) == "C")
                {
                    objedit.funUpdateValue(Convert.ToString(Session["DataBaseName"]), "rcis_uni", "rcis_uni.tc_chat", "circle_msg_pending='FALSE'", "ccode='" + Session["ccode"] + "' and mut_no=" + ddlmutno.SelectedValue + " and usertype='T'");
                }
            }

            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {

                DataSet dsfpusers1 = objclscommonfun.funReturnds("rcis_uni.fpusers1", "distinct servarthid, password, desg, district_code, taluka_code, user_type, marathiname", "district_code='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["TalukaCode"]) + "' and user_status='L'", "");
                  
                StringBuilder sb = new StringBuilder();
                sb.Append("<br/>");
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    foreach (DataRow dr1 in dsfpusers1.Tables[0].Select("servarthid='" + Convert.ToString(dr["username"]).Trim() + "'"))
                    {
                        usermarathiname = Convert.ToString(dr1["marathiname"]);
                    }

                    if (Convert.ToString(dr["chat_text"]).Length > 115)
                    {
                        Column = 400 + 100;
                        row = (Convert.ToString(dr["chat_text"]).Length / 115) + 2;
                    }
                    else
                    {
                        Column = Convert.ToString(dr["chat_text"]).Length + 175;
                        row = 2;
                    }

                    if (Convert.ToString(dr["usertype"]) == "T")
                    {
                        sb.Append("<div class='row' style='width:80%; text-align:left;'>");
                        sb.Append("&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;ग्राम महसूल अधिकारी : " + usermarathiname + " (" + Convert.ToString(dr["username"]) + ") :  <br/>");
                        // sb.Append("<textarea cols='" + Column + "'  rows='" + row + "'  type='text' style='overflow:auto;background-image:url(Image/bgcontent.jpg);min-width:150px;min-height:25px;border-radius:20px;margin-left:25px;font-family:Sakal Marathi;' readonly>  " + Convert.ToString(dr["timestaus"]) + "&#13;&#10;" + Convert.ToString(dr["chat_text"]) + " </textarea>");
                        sb.Append("<textarea cols='" + Column + "'  rows='" + row + "'  type='text' style='overflow:auto;background-image:url(Image/bgcontent.jpg);min-width:150px;max-width:500px;min-height:25px;border-radius:20px;margin-left:25px;font-family:Sakal Marathi;' readonly>  " + Convert.ToString(dr["timestaus"]) + "&#13;&#10;" + Convert.ToString(dr["chat_text"]) + " </textarea>");

                        sb.Append("</div><br/><br/>");
                    }
                    else
                    {
                        if (Convert.ToString(dr["usertype"]) == "C")
                        {
                            sb.Append("<div class='row' style='width:80%; margin-left:20%; text-align:right;'>");
                            sb.Append("मंडळ अधिकारी   : " + usermarathiname + " (" + Convert.ToString(dr["username"]) + ") :  <br/>");
                            sb.Append("<textarea cols='" + Column + "'  rows='" + row + "'  type='text' style='overflow:auto;background-image:url(Image/bgcontent.jpg);min-width:150px;max-width:500px;min-height:25px;border-radius:20px;margin-right:25px;font-family:Sakal Marathi;'   readonly> " + Convert.ToString(dr["timestaus"]) + "&#13;&#10;" + Convert.ToString(dr["chat_text"]) + " </textarea>");
                            sb.Append("</div><br/>");
                        }

                    }
                }
                lblmsg.Text = sb.ToString();
            }
            else
            {
                string popupScript = "<script language='javascript'>alert('सदर फ़ेरफ़ारसंबंधी कोणताही संवाद उपलब्ध नाही');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                lblmsg.Text = "";
            }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            lblmsg.Text = "";
        }
    }
    protected void ddlVillage_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlVillage.SelectedIndex > 0)
        {
            Session["ccode"] = ddlVillage.SelectedValue;
            objclscommonfun.funSetDropDownListSameTextValue(Convert.ToString(Session["DatabaseName"]), ref ddlmutno, Convert.ToString(Session["SchemaName"]) + ".mutregister as m," + Convert.ToString(Session["SchemaName"]) + ".m_village_census as mv", "distinct m.mut_no", "m.ccode=mv.ccode and m.mut_no>mv.pending_mut_no_cnt and m.ccode='" + Convert.ToString(Session["ccode"]) + "'", "m.mut_no::integer");
        }
        else
        {
            lblmsg.Text = "";
        }
    }
    protected void btnOK_Click(object sender, EventArgs e)
    {
        if (ddlmutno.SelectedIndex > 0)
        {
            show();
        }
        else
        {
            string popupScript = "<script language='javascript'>alert('कृपया, फेरफार क्रमांक निवडा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            lblmsg.Text = "";
        }
    }
    protected void btnBAck_Click(object sender, EventArgs e)
    {
        if (Convert.ToString(Session["user_type"]) == "T")
        {
            Response.Redirect("utility_pgVillageSelection.aspx", false);
        }
        else
        {
            if (Convert.ToString(Session["user_type"]) == "C")
            {
                Response.Redirect("dashboard_pgEntryverify.aspx", false);
            }
        }
    }
}