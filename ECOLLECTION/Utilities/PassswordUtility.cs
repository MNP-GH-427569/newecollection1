using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace LMSAPI.V1.Utilities
{
    public class PassswordUtility
    {
        public string Encrypt(string text)
        {
            byte[] bytes1 = Encoding.UTF8.GetBytes("8080808080808080");
            byte[] bytes2 = Encoding.UTF8.GetBytes("8080808080808080");
            string encryptedText = Convert.ToBase64String(EncryptStringToBytes(text, bytes1, bytes2));
            return encryptedText;
        }

        public string Decrypt(string text)
        {
            byte[] bytes1 = Encoding.UTF8.GetBytes("8080808080808080");
            byte[] bytes2 = Encoding.UTF8.GetBytes("8080808080808080");
            string decryptedText = DecryptStringFromBytess(Convert.FromBase64String(text), bytes1, bytes2);
            return decryptedText;
        }

        private static byte[] EncryptStringToBytes(string plainText, byte[] key, byte[] iv)
        {
            if (plainText == null || plainText.Length <= 0)
                throw new ArgumentNullException(nameof(plainText));
            if (key == null || key.Length <= 0)
                throw new ArgumentNullException(nameof(key));
            if (iv == null || iv.Length <= 0)
                throw new ArgumentNullException("IV");
            using (RijndaelManaged rijndaelManaged = new RijndaelManaged())
            {
                rijndaelManaged.Mode = CipherMode.CBC;
                rijndaelManaged.Padding = PaddingMode.PKCS7;
                rijndaelManaged.FeedbackSize = 128;
                rijndaelManaged.Key = key;
                rijndaelManaged.IV = iv;
                ICryptoTransform encryptor = rijndaelManaged.CreateEncryptor(rijndaelManaged.Key, rijndaelManaged.IV);
                using (MemoryStream memoryStream = new MemoryStream())
                {
                    using (CryptoStream cryptoStream = new CryptoStream((Stream)memoryStream, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter streamWriter = new StreamWriter((Stream)cryptoStream))
                            streamWriter.Write(plainText);
                        return memoryStream.ToArray();
                    }
                }
            }
        }

        static string DecryptStringFromBytess(byte[] cipherText, byte[] Key, byte[] IV)
        {
            if (cipherText == null || cipherText.Length <= 0)
                throw new ArgumentNullException("cipherText");
            if (Key == null || Key.Length <= 0)
                throw new ArgumentNullException("Key");
            if (IV == null || IV.Length <= 0)
                throw new ArgumentNullException("Key");
            string plaintext = null;
            using (RijndaelManaged rijAlg = new RijndaelManaged())
            {
                rijAlg.Key = Key;
                rijAlg.IV = IV;
                ICryptoTransform decryptor = rijAlg.CreateDecryptor(rijAlg.Key,
                                             rijAlg.IV);
                using (MemoryStream msDecrypt = new MemoryStream(cipherText))
                {
                    using (CryptoStream csDecrypt = new CryptoStream(msDecrypt,
                           decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                        {
                            plaintext = srDecrypt.ReadToEnd();
                        }
                    }
                }

            }

            return plaintext;
        }
        public bool CheckRepeatingSequence(string pswd)
        {
            try
            {
                bool flag = true;
                int len = pswd.Length;
                char first, second;

                for (int i = 0; i < len - 1; ++i)
                {
                    if (Char.IsDigit(pswd[i]))
                    {
                        first = pswd[i];
                        if (Char.IsDigit(pswd[i + 1]))
                        {
                            second = pswd[i + 1];
                            if (second == first + 1)
                                flag = false;
                            else if (second == first - 1)
                                flag = false;
                            else if (second == first)
                                flag = false;

                        }
                    }
                }



                return flag;
            }
            catch
            {
                return false;
            }
        }
        private static string DecryptStringFromBytes(byte[] cipherText, byte[] key, byte[] iv)
        {
            // Check arguments.  
            if (cipherText == null || cipherText.Length <= 0)
            {
                throw new ArgumentNullException("cipherText");
            }
            if (key == null || key.Length <= 0)
            {
                throw new ArgumentNullException("key");
            }
            if (iv == null || iv.Length <= 0)
            {
                throw new ArgumentNullException("key");
            }

            // Declare the string used to hold  
            // the decrypted text.  
            string plaintext = null;

            // Create an RijndaelManaged object  
            // with the specified key and IV.  
            using (var rijAlg = new RijndaelManaged())
            {
                //Settings  
                rijAlg.Mode = CipherMode.CBC;
                rijAlg.Padding = PaddingMode.PKCS7;
                rijAlg.FeedbackSize = 128;

                rijAlg.Key = key;
                rijAlg.IV = iv;

                // Create a decrytor to perform the stream transform.  
                var decryptor = rijAlg.CreateDecryptor(rijAlg.Key, rijAlg.IV);

                try
                {
                    // Create the streams used for decryption.  
                    using (var msDecrypt = new MemoryStream(cipherText))
                    {
                        using (var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                        {

                            using (var srDecrypt = new StreamReader(csDecrypt))
                            {
                                // Read the decrypted bytes from the decrypting stream  
                                // and place them in a string.  
                                plaintext = srDecrypt.ReadToEnd();

                            }

                        }
                    }
                }
                catch
                {
                    plaintext = "keyError";
                }
            }

            return plaintext;
        }
        public string DecryptPassword(string EncryptedText)
        {

            string ret = string.Empty;
            string key = "7x!A%D*G-KaPdSgV";
            var keybytes = Encoding.UTF8.GetBytes(key);
            var iv = Encoding.UTF8.GetBytes(key);
            var encrypted = Convert.FromBase64String(EncryptedText);
            var decriptedFromJavascript = DecryptStringFromBytes(encrypted, keybytes, iv);
            return decriptedFromJavascript;

        }

        //public string DecryptPassword(string cipherText)
        //{
        //    string password = "LD@8RG#3SEZ";
        //    byte[] cipherBytes = Convert.FromBase64String(cipherText);
        //    using (Aes encryptor = Aes.Create())
        //    {
        //        // extract salt (first 16 bytes)
        //        var salt = cipherBytes.Take(16).ToArray();
        //        // extract iv (next 16 bytes)
        //        var iv = cipherBytes.Skip(16).Take(16).ToArray();
        //        // the rest is encrypted data
        //        var encrypted = cipherBytes.Skip(32).ToArray();
        //        Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(password, salt, 100);
        //        encryptor.Key = pdb.GetBytes(32);
        //        encryptor.Padding = PaddingMode.PKCS7;
        //        encryptor.Mode = CipherMode.CBC;
        //        encryptor.IV = iv;
        //        // you need to decrypt this way, not the way in your question
        //        using (MemoryStream ms = new MemoryStream(encrypted))
        //        {
        //            using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Read))
        //            {
        //                using (var reader = new StreamReader(cs, Encoding.UTF8))
        //                {
        //                    return reader.ReadToEnd();
        //                }
        //            }
        //        }
        //    }
        //}
    }

}
