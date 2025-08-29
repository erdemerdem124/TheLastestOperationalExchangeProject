using System;
using System.Text;
using System.Security.Cryptography;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace UMS.Common.Utilities.Utility
{
    public static class StringCipher
    {
        private const string keyString = "E546C8DF278CD5931059B522E695D4F1";
        private static byte[] IV = new byte[16] {0,1,2,3,4,5,6,7,8,9,10,11,12,13,14,15};
        public static string Encrypt(string text)
        {
            return EncryptDataWithAes(text);//, out string key, out string iv);
        }

        public static string Decrypt(string cipherText)
        {
            return DecryptDataWithAes(cipherText);
        }

        private static string EncryptDataWithAes(string plainText)//, out string keyBase64, out string vectorBase64)
        {
            using (Aes aesAlgorithm = Aes.Create())
            {
                //Console.WriteLine($"Aes Cipher Mode : {aesAlgorithm.Mode}");
                //Console.WriteLine($"Aes Padding Mode: {aesAlgorithm.Padding}");
                //Console.WriteLine($"Aes Key Size : {aesAlgorithm.KeySize}");
                //Console.WriteLine($"Aes Block Size : {aesAlgorithm.BlockSize}");

                //set the parameters with out keyword
                //keyBase64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(keyString));
                //vectorBase64 = Convert.ToBase64String(IV);
                aesAlgorithm.Key = Encoding.UTF8.GetBytes(keyString);
                aesAlgorithm.IV = IV;
                // Create encryptor object
                ICryptoTransform encryptor = aesAlgorithm.CreateEncryptor();

                byte[] encryptedData;

                //Encryption will be done in a memory stream through a CryptoStream object
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter sw = new StreamWriter(cs))
                        {
                            sw.Write(plainText);
                        }
                        encryptedData = ms.ToArray();
                    }
                }

                return Convert.ToBase64String(encryptedData);
            }
        }

        private static string DecryptDataWithAes(string cipherText)//, string keyBase64, string vectorBase64)
        {
            using (Aes aesAlgorithm = Aes.Create())
            {
                aesAlgorithm.Key = Encoding.UTF8.GetBytes(keyString);
                aesAlgorithm.IV = IV;//Convert.FromBase64String(vectorBase64);

                //Console.WriteLine($"Aes Cipher Mode : {aesAlgorithm.Mode}");
                //Console.WriteLine($"Aes Padding Mode: {aesAlgorithm.Padding}");
                //Console.WriteLine($"Aes Key Size : {aesAlgorithm.KeySize}");
                //Console.WriteLine($"Aes Block Size : {aesAlgorithm.BlockSize}");

                // Create decryptor object
                ICryptoTransform decryptor = aesAlgorithm.CreateDecryptor();

                byte[] cipher = Convert.FromBase64String(cipherText);

                //Decryption will be done in a memory stream through a CryptoStream object
                using (MemoryStream ms = new MemoryStream(cipher))
                {
                    using (CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader sr = new StreamReader(cs))
                        {
                            return sr.ReadToEnd();
                        }
                    }
                }
            }
        }
    }
}