using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NIC.WebLMISLibrary
{
    public static class clsRandomNumber
    {
        public static string Generate(int range)
        {            
            int size = range / 2;
            string max = "9";
            string min = "0";
            for (int i = 0; i < size-1;i++ )
            {               
                min += "0";                
                max += "9";
            }            
            Random rnd = new Random();
            Int64 random0 = rnd.Next(0, 4);
            Int64 random1=rnd.Next(Convert.ToInt32(min), Convert.ToInt32(max));
            if (range % 2 == 0)
            {
                min = min.Remove(min.Length-1);
                max = max.Remove(max.Length - 1);
            }
            Int64 random2 = rnd.Next(Convert.ToInt32(min), Convert.ToInt32(max));
            string random1str = "", random2str = "";
            if(random1.ToString().Length<size)
            {
                int diff = Convert.ToInt32(size - random1.ToString().Length);
                for(int i=0;i<diff;i++)
                {
                    random1str += "0";
                }
                random1str += random1.ToString();
            }
            else
            {
                random1str += random1.ToString();
            }

            if (random2.ToString().Length < size)
            {
                int diff = Convert.ToInt32(size - random2.ToString().Length);
                if (range % 2 == 0)
                {
                    diff--;
                }
                for (int i = 0; i < diff; i++)
                {
                    random2str += "0";
                }
               
                random2str += random2.ToString();
            }
            else
            {
                random2str += random2.ToString();
            }

            string final_no = (random0.ToString() + random1str.ToString() + random2str.ToString());
            int length = final_no.Length+1;
            int total = 0;
            foreach(char ch in final_no.ToCharArray())
            {
                total += Convert.ToInt16(ch.ToString()) * length;
                length--;
            }
            return final_no + total.ToString().ToCharArray()[total.ToString().Length-1];
        }
    }
}
