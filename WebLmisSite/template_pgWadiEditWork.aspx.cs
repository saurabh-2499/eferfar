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

public partial class pgWadiEditWork : System.Web.UI.Page
{
    clscommonfun objclscommonfun ;
   clsCommonFunction objclscomfun ;

    DataSet dsdup = new DataSet();

    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();
        objclscommonfun = new clscommonfun((clsUser)Session["User"]);
        objclscomfun = new clsCommonFunction((clsUser)Session["User"]);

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
            else
            {
                DataSet ds = new DataSet();

                ds = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".m_village_census v ," + (string)Session["SchemaName"] + ".survey_no_assign s," + (string)Session["SchemaName"] + ".m_officermast o", "distinct v.ccode,v.village_name", "v.district_code='" + Convert.ToString(Session["DistCode"]) + "' and v.taluka_code='" + Convert.ToString(Session["TalukaCode"]) + "' and v.ccode=s.ccode_new and v.ccode=o.ccode and  o.username='" + Convert.ToString(Session["UserName"]) + "'", "village_name");

                // ds = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".m_village_census", "ccode,village_name", "district_code='35' and taluka_code='7'", "village_name");

                //ddlVillageold.DataSource = ds.Tables[0].DefaultView;
                //ddlVillageold.DataValueField = ds.Tables[0].Columns[0].ColumnName;
                //ddlVillageold.DataTextField = ds.Tables[0].Columns[1].ColumnName;
                //ddlVillageold.DataBind();
                //ddlVillageold.Items.Insert(0, "--निवडा--");

                ddlVillagenew.DataSource = ds.Tables[0].DefaultView;
                ddlVillagenew.DataValueField = ds.Tables[0].Columns[0].ColumnName;
                ddlVillagenew.DataTextField = ds.Tables[0].Columns[1].ColumnName;
                ddlVillagenew.DataBind();
                ddlVillagenew.Items.Insert(0, "--निवडा--");
      
            }
        }
    }



    protected void btnchange_Click(object sender, System.EventArgs e)
    {
        
            // Session["ccode"];
            string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val);;
            using (DbConnection connection3 = new NpgsqlConnection(_connectionString))
            {
                connection3.Open();
                DbTransaction dbTransaction;
                using (dbTransaction = connection3.BeginTransaction())
                {
                    try
                    {
                        DbCommand dbCommand;
                        using (dbCommand = connection3.CreateCommand())
                        {
                            dbCommand.Transaction = dbTransaction;
                            dbCommand.CommandType = CommandType.StoredProcedure;

                          //  DataSet dsedit = new DataSet();
                            int countold = objclscommonfun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tblewc_proforma3", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "'", "");

                            if (countold > 0)
                            {

                                int count = objclscommonfun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".edit_mut", "count(*)", "ccode='" + Convert.ToString(Session["ccode_new"]) + "'", "");

                                if (count > 0)
                                {
                                    //"सदरची सुविधा फक्त वाडी विभाजनाने तयार झालेल्या अश्या नवीन गावांसाठी आहे ज्यांच्या जुन्या गावाचे Declaration3 झालेले आहे ...!!!";
                                    lblmessage.Text = "सदरच्या नवीन गावाचे एडिटचे काम झालेले आहे ...!!!";

                                    string popupScriptw = "<script language='javascript'>alert('सदरच्या नवीन गावाचे एडिटचे काम झालेले आहे ...!!!');</script>";
                                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScriptw);

                                    return;

                                }
                                else
                                {
                                    objclscomfun.funInserSingleValue(Convert.ToString(Session["DataBaseName"]), (string)Session["SchemaName"] + ".edit_mut", "", "(select ccode,0,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,'',0,'1','edit','Confirm','','','','',''  from  " + (string)Session["SchemaName"] + ".form7  where ccode='" + Convert.ToString(Session["ccode_new"]) + "' and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)  in (select newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8  from " + (string)Session["SchemaName"] + ".survey_no_assign where ccode='" + Convert.ToString(Session["ccode"]) + "'  and village='NEW' ))", ref dbCommand);
                                }

                                // if (Convert.ToString(Session["ccode_new"]) != "")
                                // {
                                // int l = objclscomfun.funKhatanoupdate(Convert.ToString(Session["SchemaName"]).Split('.')[0].ToString(), Convert.ToString(Session["ccode"]), Convert.ToString(Session["ccode_new"]), Convert.ToInt32(txtmutno.Text), ref dbCommand);
                                // }
                                dbTransaction.Commit();
                                string popupScript = "<script language='javascript'>alert('आपले नवीन गावाचे एडिटचे काम पूर्ण झाले आहे.कृपया रि-एडिट मध्ये लॉगिन करुन सदरच्या नवीन गावाचे Declaration-1 ,Declaration-2,Declaration-3 करा ..!!!');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);

                                lblmessage.Text = "आपले नवीन गावाचे एडिटचे काम पूर्ण झाले आहे.कृपया रि-एडिट मध्ये लॉगिन करुन सदरच्या नवीन गावाचे Declaration-1 ,Declaration-2,Declaration-3 करा ..!!!";
                            }
                            else
                            {
                                string popupScript = "<script language='javascript'>alert('वाडी विभाजनासाठी घेतलेल्या जुन्या गावाचे Declaration-3 पूर्ण झालेले नाही  ..!!!');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);

                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        //dbTransaction.Rollback();
                       
                        string popupScript = "<script language='javascript'>alert('" + ex.Message + "');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        return;
                    }
                }
                connection3.Close();
            }
        
    }
    protected void btnchangenew_Click(object sender, System.EventArgs e)
    {
        string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val);;
        using (DbConnection connection2 = new NpgsqlConnection(_connectionString))
        {
            connection2.Open();
            DbTransaction dbTransaction;
            using (dbTransaction = connection2.BeginTransaction())
            {
                DbCommand dbCommand;
                using (dbCommand = connection2.CreateCommand())
                {
                    try
                    {
                        dbCommand.Transaction = dbTransaction;
                        dbCommand.CommandType = CommandType.StoredProcedure;
                        // if (Convert.ToString(Session["ccode_new"]) != "")
                       // {
                        //    int l = objclscomfun.funKhatanoupdatefinal(Convert.ToString(Session["SchemaName"]).Split('.')[0].ToString(), Convert.ToString(Session["ccode"]), Convert.ToString(Session["ccode_new"]), Convert.ToInt32(txtmutno.Text), ref dbCommand);
                       // }
                        dbTransaction.Commit();
                        lblmessage.Text = "Done...!!!";
                    }                    
                    catch (Exception ex)
                    {
                        //dbTransaction.Rollback();
                       
                        string popupScript = "<script language='javascript'>alert('" + ex.Message + "');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        return;
                    }
                }
            }
            connection2.Close();
        }



    }
    protected void txtmutno_TextChanged(object sender, System.EventArgs e)
    {

      
       // btnchangenew.Enabled = true;
    }
    protected void ddlVillageold_SelectedIndexChanged(object sender, System.EventArgs e)
    {
       // Session["ccode"] = ddlVillageold.SelectedValue.ToString().Trim();

    }
    protected void ddlVillagenew_SelectedIndexChanged(object sender, System.EventArgs e)
    {
        Session["ccode_new"] = ddlVillagenew.SelectedValue.ToString().Trim();

        btnchange.Enabled = true;
    }
}