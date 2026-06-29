using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NIC.WebLMISLibrary
{
    [Serializable()]
    public class clsUser
    {
        string _val;

        public string talukaCode
        {
            get;

            set;
        }
        
        
        public string userName
        {
            get;

            set;
        }

        public string userType
        {
            get;

            set;
        }

        public string databaseType
        {
            get;

            set;

        }

        public string district_code
        {
            get;

            set;
        }

        public string val
        {

            get
            {
                if (userName == "postgres")
                {
                    return this._val;
                }
                else
                {
                    return SFixLibrary.DecryptString(this._val);
                }
            }

            set
            {
                this._val = value;
            }
        }

        public int work_mem
        {
            get;

            set;
        }
    }
}
