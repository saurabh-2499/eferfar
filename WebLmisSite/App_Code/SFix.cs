using Microsoft.VisualBasic;
using System.Security.Cryptography;
using System.Text;
using System;
using System.Linq;


    public static class SFix
    {
        public static object RandomString(int intValue)
        {
            object value = null;
            int i, r;
            VBMath.Randomize();
            for (i = 0; i <= intValue; i++)
            {
                r = Convert.ToInt16(VBMath.Rnd() * 62);
                if (r < 10)
                {
                    r = r + 48;
                }
                else if (r < 36)
                {
                    r = (r - 10) + 65;
                }
                else
                {
                    r = (r - 10 - 26) + 97;
                }
                if (value == null)
                    value = Convert.ToChar(r);
                else
                    value = value.ToString() + Convert.ToChar(r);
            }
            return value;
        }


        public static object RandomString_alphanumeric()
        {
            StringBuilder builder = new StringBuilder();
            builder.Append(RandomString(4, true));
            builder.Append(RandomNumber(1000, 9999));
            //builder.Append(RandomString(2, false));
            return RearrangeString(builder.ToString()); 
        }

        private static string RearrangeString(string startingPoint)
        {
            Random num = new Random();
            string rand = new string(startingPoint.
                OrderBy(s => (num.Next(2) % 2) == 0).ToArray());
            return rand;
        }
        public static int RandomNumber(int min, int max)
        {
            Random random = new Random();
            return random.Next(min, max);
        }

        public static string RandomString(int size, bool lowerCase)
        {
            StringBuilder builder = new StringBuilder();
            Random random = new Random();
            char ch;
            for (int i = 0; i < size; i++)
            {
                ch = Convert.ToChar(Convert.ToInt32(Math.Floor(26 * random.NextDouble() + 65)));
                builder.Append(ch);
            }
            if (lowerCase)
                return builder.ToString().ToLower();
            return builder.ToString();
        }  


        public static object RandomString4Chars(int intValue)
        {
            object value = null;
            int i, r = 0;
            VBMath.Randomize();
            Random rdm = new Random();
            for (i = 0; i <= intValue; i++)
            {
                // p = rdm.Next(1, 2);
                // if (p == 1)
                //r = Convert.ToInt32(rdm.Next(65, 90));
                // else if (p == 2)
                r = Convert.ToInt32(rdm.Next(97, 122));

                if (value == null)
                    value = Convert.ToChar(r);
                else
                    value = value.ToString() + Convert.ToChar(r);
            }
            return value;
        }

        //Public Function md5Enc(ByVal passwdEnc As String) As Byte() 
        // 'Encrypt the password 
        // Dim md5Hasher As New MD5CryptoServiceProvider() 
        // Dim hashedBytes As Byte() 
        // Dim encoder As New UTF8Encoding() 
        // hashedBytes = md5Hasher.ComputeHash(encoder.GetBytes(passwdEnc)) 
        // Return hashedBytes 
        //End Function 

        public static string md5en(string pass)
        {

            MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider();

            UTF8Encoding textencoder = new UTF8Encoding();

            md5.ComputeHash(textencoder.GetBytes(pass));

            byte[] hash = md5.Hash;
            StringBuilder buff = new StringBuilder();
            // byte hashByte = 0;
            foreach (byte hashByte in hash)
            {
                buff.Append(string.Format("{0:X2}", hashByte));
            }

            return buff.ToString().ToLower();
        }


        public static string sha1(string pass)
        {
            //create new instance of md5
            SHA1 sha1 = SHA1.Create();
            UTF8Encoding textencoder = new UTF8Encoding();

            //convert the input text to array of bytes
            byte[] hashData = sha1.ComputeHash(textencoder.GetBytes(pass));

            //create new instance of StringBuilder to save hashed data
            StringBuilder buff = new StringBuilder();

            foreach (byte hashByte in hashData)
            {
                buff.Append(string.Format("{0:X2}", hashByte));
            }

            return buff.ToString().ToLower();
        }


        public static string ComputeSha256Hash(string rawData)
        {
            // Create a SHA256   
            using (SHA256 sha256Hash = SHA256.Create())
            {
                // ComputeHash - returns byte array  
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));

                // Convert byte array to a string   
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        public static string EncryptData(string Message,string passkey)
        {
            // Message = "21232f297a57a5a743894a0e4a801fc3";
            if (Message != "" && Message != null)
            {


                byte[] Results;
                System.Text.UTF8Encoding UTF8 = new System.Text.UTF8Encoding();
                MD5CryptoServiceProvider HashProvider = new MD5CryptoServiceProvider();
                byte[] TDESKey = HashProvider.ComputeHash(UTF8.GetBytes(passkey));
                TripleDESCryptoServiceProvider TDESAlgorithm = new TripleDESCryptoServiceProvider();
                TDESAlgorithm.Key = TDESKey;
                TDESAlgorithm.Mode = CipherMode.ECB;
                TDESAlgorithm.Padding = PaddingMode.PKCS7;
                byte[] DataToEncrypt = UTF8.GetBytes(Message);


                ICryptoTransform Encryptor = TDESAlgorithm.CreateEncryptor();
                Results = Encryptor.TransformFinalBlock(DataToEncrypt, 0, DataToEncrypt.Length);

                TDESAlgorithm.Clear();
                HashProvider.Clear();

                return Convert.ToBase64String(Results);

            }
            else
            {
                return "";
            }

        }


        public static string DecryptString(string Message, string passkey)
        {
            if (Message != "" && Message != null)
            {


                byte[] Results;
                System.Text.UTF8Encoding UTF8 = new System.Text.UTF8Encoding();
                MD5CryptoServiceProvider HashProvider = new MD5CryptoServiceProvider();
                byte[] TDESKey = HashProvider.ComputeHash(UTF8.GetBytes(passkey));
                TripleDESCryptoServiceProvider TDESAlgorithm = new TripleDESCryptoServiceProvider();
                TDESAlgorithm.Key = TDESKey;
                TDESAlgorithm.Mode = CipherMode.ECB;
                TDESAlgorithm.Padding = PaddingMode.PKCS7;
                byte[] DataToDecrypt = Convert.FromBase64String(Message);


                ICryptoTransform Decryptor = TDESAlgorithm.CreateDecryptor();
                Results = Decryptor.TransformFinalBlock(DataToDecrypt, 0, DataToDecrypt.Length);

                TDESAlgorithm.Clear();
                HashProvider.Clear();

                return UTF8.GetString(Results);

            }
            else
            {
                return "";
            }
        }

        public static string key_creator(string district_code,string taluka_code, string ccode, string pins)
        {
            return ccode + taluka_code + pins + district_code;
        }
    }
