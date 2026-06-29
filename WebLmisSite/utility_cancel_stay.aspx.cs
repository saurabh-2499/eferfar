using NIC.WebLMISLibrary;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class utility_cancel_stay : System.Web.UI.Page
{
    clsCommonFunction obj;
    clsMutationLr objclsmut;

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
        if (!IsPostBack)
        {
            obj.funSetDropDownList(Convert.ToString(Session["DataBaseName"]), ref ddlOfficer, Session["SchemaName"].ToString() + ".m_gensub", "gen_subtype,gen_subname", "mut_type=6 and gen_subtype  in (1,2,3,11,8,13,6,15,12,7,4,9,5,14) and gen_type<>2", "gen_subtype");
            bindgrid();
            Cache[Page.Request.FilePath + "page_heading"] = "फेरफार स्थगिती नोंद रद्द";
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {


        if (ddlOfficer.SelectedIndex == 0)
        {
            string popupScript = "<script language='javascript'>alert('कृपया, आदेशाचा स्रोत निवडा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }

        if (txtOrderNo.Text == "")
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

        if (DateTime.ParseExact(txtOrderDate.Text, "dd/MM/yyyy", null) > System.DateTime.Now)
        {
            string popupScript = "<script language='javascript'>alert('पुढील तारीख भरता येणार नाही.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }

       
        if (txtRemark.Text != "")
        {
            int cnt = obj.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"].ToString() + ".tbl_stay_on_objection", "Count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToString(Session["mut_no"]), "");
            if (cnt>0)
            {
               
                    if (Upload())
                    {
                        obj.funUpdateValueSevarthID(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"].ToString() + ".tbl_stay_on_objection", "stay_removal_order_no='" + txtOrderNo.Text + "',stay_removal_officer_name='" + ddlOfficer.SelectedItem.Text + "',stay_removal_remark='" + txtRemark.Text + "',stay_removal_order_date='" + obj.ConvertToMDY(txtOrderDate.Text) + "',objection_stay_removal_entry_time=now(),stay_removal_file_path='" + fu1.FileName + "'", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + Convert.ToString(Session["mut_no"]) + "'", Convert.ToString(Session["username"]));
                        bindgrid();
                   
              
                btnSave.Enabled = false;
                string popupScript = "<script language='javascript'>alert('माहिती साठवली');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                txtOrderDate.Enabled = false;
                txtOrderNo.Enabled = false;
                txtRemark.Enabled = false;
                    }
                   
            }
            else
            {
                string popupScript = "<script language='javascript'>alert('निवडलेल्या फ़ेरफ़ार क्रंमांकासाठी स्थगिती आदेश प्राप्त झालेला नाही.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }

        }
        else
        {
            string popupScript = "<script language='javascript'>alert('कृपया, शेरा भरा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);

        }
    }

    protected void CheckBox1_CheckedChanged(object sender, EventArgs e)
    {
        int rno = 0;

        int rowcount = grd1.Rows.Count;

        while (rowcount > 0)
        {
            if (((CheckBox)grd1.Rows[rno].FindControl("CheckBox1")).Checked)
            {
                Session["docpath"] = CreateDirectory() + ((Label)grd1.Rows[rno].FindControl("lblfilename")).Text;
            }
            rno++;
            rowcount--;
        }


        ClientScript.RegisterStartupScript(this.GetType(), "newWindow", String.Format("<script> window.open('{0}','height=200,width=400,status=yes,toolbar=no,menubar=no,location=no');</script>", "utility_pgDocument.aspx"));

    }
    protected bool Upload()
    {
        if (Convert.ToInt32(Session["mut_no"]) > 0)
        {
            if (fu1.HasFile)  //fileupload control contains a file  
            {
                try
                {

                    if (fu1.FileName.Split('.')[1].ToUpper() == "PNG" || fu1.FileName.Split('.')[1].ToUpper() == "JPEG" || fu1.FileName.Split('.')[1].ToUpper() == "PDF" || fu1.FileName.Split('.')[1].ToUpper() == "JPG")
                    {
                        if (!IsFIleExist(CreateDirectory() + fu1.FileName))
                        {
                            
                                fu1.SaveAs(CreateDirectory() + fu1.FileName);          // file path where you want to upload  
                                lblmsg.ForeColor = System.Drawing.Color.Green;
                                lblmsg.Text = "File Uploaded Sucessfully !! ";// +Math.Round(Convert.ToDecimal(fu1.PostedFile.ContentLength / 1024), 0).ToString() + " kb";     // get the size of the uploaded file  
                                return true;
                                // bindgrid();                          

                        }
                        else
                        {
                            lblmsg.ForeColor = System.Drawing.Color.Red;
                            lblmsg.Text = "File already exist.";
                            return true;
                        }
                    }
                    else
                    {
                        lblmsg.ForeColor = System.Drawing.Color.Red;
                        lblmsg.Text = "Upload only supports png,jpeg,jpg and pdf files";
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    lblmsg.ForeColor = System.Drawing.Color.Red;
                    lblmsg.Text = "File Not Uploaded!!" + ex.Message.ToString();
                    return false;
                }
            }
            else
            {
                lblmsg.ForeColor = System.Drawing.Color.Red;
                lblmsg.Text = "Please Select File and Upload Again";
                return false;
            }
        }
        else
        {
            lblmsg.ForeColor = System.Drawing.Color.Red;
            lblmsg.Text = "Please Select mutation number before upload file";
            return false;
        }
    }

    protected void grd1_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblmsg.ForeColor = System.Drawing.Color.Red;
        //lblmsg.Text = "You can not delete this file.";
        //return;
        try
        {
            String fileName = ((Label)grd1.Rows[grd1.SelectedIndex].FindControl("lblfilename")).Text;

            if (File.Exists(CreateDirectory() + fileName))
                File.Open(CreateDirectory() + fileName, FileMode.Open);
        }
        catch (Exception ex)
        {
            lblmsg.ForeColor = System.Drawing.Color.Red;
            lblmsg.Text = "File Not Uploaded!!" + ex.Message.ToString();
        }
        // bindgrid();
    }


    void bindgrid()
    {
        DataSet ds = obj.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_stay_on_objection", "stay_removal_file_path", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToInt64(Convert.ToString(Session["mut_no"])) + " and stay_removal_file_path<>''", "");

        grd1.DataSource = ds;
        grd1.DataBind();

        if (ds != null && ds.Tables.Count>0 && ds.Tables[0].Rows.Count >= 1)
        {
            fu1.Enabled = false;
           
            //lblmsg.ForeColor = System.Drawing.Color.Red;
            //lblmsg.Text = "सदर फेरफारासाठी यापूर्वी फाईल अपलोड केलेली आहे.";
            lblmsg.Visible = true;
            txtOrderDate.Enabled = false;
            txtOrderNo.Enabled = false;
            txtRemark.Enabled = false;
            btnSave.Enabled = false;
            ddlOfficer.Enabled = false;
        }
        else
        {
            fu1.Enabled = true;          

        }
    }
    public bool IsFIleExist(string path)
    {
        if (File.Exists(path.ToLower()))
            return true;
        else
            return false;
    }
    public string CreateDirectory()
    {
        string drive = System.Configuration.ConfigurationManager.AppSettings["drive"];
        string startPath;

        startPath = drive + @"\\MAHARASHTRA\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]).Trim() + @"\\" + Convert.ToString(Session["ccode"]).Trim() + @"\\Stay On Objection Documents\\" + Convert.ToString(Session["mut_no"]) + "\\Stay Cancel Order\\";

        if (!Directory.Exists(startPath.ToLower()))
            Directory.CreateDirectory(startPath);
        return startPath;
    }
}