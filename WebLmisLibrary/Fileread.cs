using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.IO;

namespace NIC.WebLMISLibrary
{
    public static class Fileread
    {
        public static string base64readfile(string filepath)
        {
            string base64String = "";
            string pdfUrl = filepath;
            using (WebClient client = new WebClient())
            {
                byte[] fileBytes = File.ReadAllBytes(filepath);
                // var bytes = client.DownloadData(pdfUrl);
                base64String = Convert.ToBase64String(fileBytes);
            }


            // Read the file into a byte array
            //byte[] fileBytes = File.ReadAllBytes(filepath);
            // Convert byte array to Base64 string
            //string base64String = Convert.ToBase64String(fileBytes);
            return base64String;
        }
    }
}
