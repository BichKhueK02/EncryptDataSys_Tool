using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace EncryptDataSys_Tool
{
    internal class Program
    {
        // 🔐 KHÓA NỘI BỘ (đổi tên được, nhưng KHÔNG đổi giá trị)
        private static readonly byte[] AES_KEY = new byte[]
{
    // Bản công khai: khóa thật đã được thay bằng giá trị ngẫu nhiên, hãy dùng khóa riêng
    0x6D,0xA2,0xE9,0x91,0x0C,0x7E,0xA5,0xB3,0x41,0x5C,0x64,0x10,0x62,0x73,0x63,0x1A,0x5B,0x18,0x07,0xCE,0x08,0xF3,0xAB,0x9B,0xFC,0xED,0xF8,0x1C,0x74,0xF5,0x9D,0xDF
}; // 32 byte
        private static readonly byte[] AES_IV = new byte[]
        {
    0x2E,0x8A,0x2E,0x73,0x53,0x6C,0x82,0x7B,0xBA,0x76,0x3C,0x2B,0xCA,0x63,0xFE,0x5A
        }; // 16 byte

        static void Main(string[] args)
        {
            string baseDir = AppContext.BaseDirectory;

            string src = Path.Combine(baseDir, "window-x64");
            string dst = Path.Combine(baseDir, "Chukyso_KhoiphucDataSys");

            if (!Directory.Exists(src))
            {
                Console.WriteLine("❌ Không tìm thấy window-x64");
                return;
            }

            Directory.CreateDirectory(dst);

            string[] files =
            {
                "cs1", "cs2", "cs3", "cs4", "csex", "hd"
            };

            using SHA256 sha = SHA256.Create();
            using MemoryStream signStream = new MemoryStream();

            foreach (string f in files)
            {
                string srcFile = Path.Combine(src, f);
                if (!File.Exists(srcFile))
                {
                    Console.WriteLine($"❌ Thiếu file: {f}");
                    return;
                }

                byte[] raw = File.ReadAllBytes(srcFile);
                byte[] enc = EncryptAES(raw);

                File.WriteAllBytes(Path.Combine(dst, f + ".enc"), enc);

                byte[] hash = sha.ComputeHash(enc);
                signStream.Write(hash, 0, hash.Length);

                Console.WriteLine($"✔ Đã mã hóa: {f}");
            }

            // 🔏 Chữ ký số nội bộ
            byte[] finalSign = sha.ComputeHash(signStream.ToArray());
            File.WriteAllBytes(Path.Combine(dst, "sign.dat"), finalSign);

            Console.WriteLine("✅ Hoàn tất ký số nội bộ");
            Console.WriteLine("👉 BẠN CÓ THỂ ĐÓNG GÓI PHẦN MỀM");
            Console.ReadKey();
        }

        static byte[] EncryptAES(byte[] data)
        {
            using Aes aes = Aes.Create();
            aes.Key = AES_KEY;
            aes.IV = AES_IV;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            using MemoryStream ms = new MemoryStream();
            using CryptoStream cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write);
            cs.Write(data, 0, data.Length);
            cs.FlushFinalBlock();
            return ms.ToArray();
        }
    }
}
