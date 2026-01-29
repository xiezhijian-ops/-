using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.Share
{
    public class Cryptography
    {
        public static string Encrypt(string text)
        {
            // 创建 Rijndael 算法实例
            Rijndael crypt =Rijndael.Create();
            // 创建 Rijndael 算法实例
            byte[] key = new byte[32] { 0XA6, 0X7D, 0XE1, 0X3F, 0X35, 0X0E, 0XE1, 0XA9, 0X83, 0XA5, 0X62, 0XAA, 0X7A, 0XAE, 0X79, 0X98, 0XA7, 0X33, 0X49, 0XFF, 0XE6, 0XAE, 0XBF, 0X8D, 0X8D, 0X20, 0X8A, 0X49, 0X31, 0X3A, 0X12, 0X40 };
            // 128位初始向量（16字节），增强加密随机性
            byte[] iv = new byte[16] { 0XF8, 0X8B, 0X01, 0XFB, 0X08, 0X85, 0X9A, 0XA4, 0XBE, 0X45, 0X28, 0X56, 0X03, 0X42, 0XF6, 0X19 };
            crypt.Key = key;//设置秘钥
            crypt.IV = iv;//设置初始向量
            MemoryStream ms = new MemoryStream();// 内存流：临时存储加密后的字节
            ICryptoTransform transformEncode = new ToBase64Transform();// 1. Base64 编码器：将二进制加密结果转为可打印字符串（便于存储）
            // 2. Rijndael 加密器：对原始数据进行加密
            CryptoStream csEncode = new CryptoStream(ms, transformEncode,CryptoStreamMode.Write);
            CryptoStream csEncrypt = new CryptoStream(csEncode, crypt.CreateEncryptor(),CryptoStreamMode.Write);
            // 字符编码工具
            System.Text.UTF8Encoding enc = new System.Text.UTF8Encoding();
            // 明文字符串转字节数组
            byte[] rawData = enc.GetBytes(text);
            // 写入加密流
            
            csEncrypt.Write(rawData, 0, rawData.Length);
            // 完成加密，清空缓冲区
            csEncrypt.FlushFinalBlock();
            byte[] encreyptedData = new byte[ms.Length];
            ms.Position = 0;// 重置内存流位置
            ms.Read(encreyptedData,0,(int)ms.Length);// 读取加密后的字节
            return enc.GetString(encreyptedData);// 字节转字符串返回（密文）
        }


        public static string Decrypt(string text)
        {
            Rijndael crypt = Rijndael.Create();
            byte[] key = new byte[32] { 0XA6, 0X7D, 0XE1, 0X3F, 0X35, 0X0E, 0XE1, 0XA9, 0X83, 0XA5, 0X62, 0XAA, 0X7A, 0XAE, 0X79, 0X98, 0XA7, 0X33, 0X49, 0XFF, 0XE6, 0XAE, 0XBF, 0X8D, 0X8D, 0X20, 0X8A, 0X49, 0X31, 0X3A, 0X12, 0X40 };
            byte[] iv = new byte[16] { 0XF8, 0X8B, 0X01, 0XFB, 0X08, 0X85, 0X9A, 0XA4, 0XBE, 0X45, 0X28, 0X56, 0X03, 0X42, 0XF6, 0X19 };
            crypt.Key = key;
            crypt.IV = iv;
            MemoryStream ms = new MemoryStream();
            // 1. 创建 Rijndael 解密器（基于当前密钥和 IV）
            CryptoStream csDecrypt = new CryptoStream(ms, crypt.CreateDecryptor(), CryptoStreamMode.Write);
            // 2. 创建 Base64 解码器（加密时先加密再 Base64 编码，解密需先解码）
            ICryptoTransform transformDecode = new FromBase64Transform();
            // 3. 构建解密流链：csDecode（Base64解码）→ csDecrypt（Rijndael解密）→ ms（内存流）
            CryptoStream csDecode = new CryptoStream(csDecrypt, transformDecode, CryptoStreamMode.Write);
            // 字符编码工具
            System.Text.UTF8Encoding enc = new System.Text.UTF8Encoding();
            // 将加密字符串（密文）转为字节数组
            byte[] rawData = enc.GetBytes(text);
            // 将字节数据写入解密流链，执行解码和解密
            csDecode.Write(rawData, 0, rawData.Length);
            // 完成解密，清空流缓冲区（确保所有数据被处理）
            csDecode.FlushFinalBlock();
            byte[] decryptedData = new byte[ms.Length];
            ms.Position = 0;
            ms.Read(decryptedData, 0, (int)ms.Length);
            return (enc.GetString(decryptedData));
        }   
    }
}
