using System;
using System.Security.Cryptography;
using System.Text;

namespace ZenFit.src.modules
{
    internal class Authentication
    {
        public static string getHash(string input)
        {
            byte[] tmpHash = stringToHash(input);
            string hash = hashToString(tmpHash);

            return hash;
        }

        public static bool verifyPassword(string input)
        {
            string passwordHash = "68E109F0F40CA72A15E05CC22786F8E6"; // password in json file

            byte[] tmpHash = stringToHash(input);
            string hash = hashToString(tmpHash);

            if (hash == passwordHash)
                return true;
            else
                return false;
        }

        public static byte[] stringToHash(string input)
        {
            string sSourceData = input;
            byte[] tmpSource;
            byte[] tmpHash;

            //convert string into byte array
            tmpSource = ASCIIEncoding.ASCII.GetBytes(sSourceData);

            //compute hash based on source data
            tmpHash = new MD5CryptoServiceProvider().ComputeHash(tmpSource);

            return tmpHash;
        }

        public static string hashToString(byte[] input)
        {
            StringBuilder sOutput = new StringBuilder(input.Length);
            for (int indexer = 0; indexer < input.Length; indexer++)
            {
                sOutput.Append(input[indexer].ToString("X2"));
            }
            return sOutput.ToString();
        }
    }
}
