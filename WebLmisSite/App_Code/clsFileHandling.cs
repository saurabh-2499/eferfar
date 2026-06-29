using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

/// <summary>
/// Summary description for clsFileHandling
/// </summary>
public static class clsFileHandling
{
	

    public static void deleteHtmlFile(string district_code, string taluka_code, string ccode, DataTable dt)
    {
        string drive = System.Configuration.ConfigurationManager.AppSettings["drive"];
        string startPath = string.Empty;
        string startPath_his = string.Empty;
        startPath = drive + @"\\ROR\\" + district_code.ToString() + @"\\" + taluka_code.ToString() + @"\\" + ccode.ToString() + "" + @"\\7";
        startPath_his = drive + @"\\ROR\\" + district_code.ToString() + @"\\" + taluka_code.ToString() + @"\\" + ccode.ToString() + "" + @"\\7" + @"\\HISTORY";

        if (dt != null)
        {
            foreach (DataRow dr in dt.Rows)
            {
                string sno = "";

                sno = Convert.ToString(dr["pin"]);
                for (int i = 1; i < 9; i++)
                {
                    if (Convert.ToString(dr["pin" + i]) != "")
                    {
                        sno += "#" + Convert.ToString(dr["pin" + i]);
                    }
                    else
                    {
                        break;
                    }
                }

                sno = Regex.Replace(sno, @"\s+", string.Empty);

                if (System.IO.Directory.Exists(startPath))
                {
                    if (System.IO.File.Exists(startPath + @"\\" + sno + ".html"))
                    {
                        string htmlText = System.IO.File.ReadAllText(startPath + @"\\" + sno + ".html");
                        System.IO.File.Delete(startPath + @"\\" + sno + ".html");
                        if (!Directory.Exists(startPath_his))
                        {
                            Directory.CreateDirectory(startPath_his);
                        }
                        System.IO.File.WriteAllText(startPath_his + @"\\" + sno + "_" + DateTime.Now.ToString("yyyyMMdd_hhmmss") + ".html", htmlText);
                    }
                }

            }
        }


    }
}