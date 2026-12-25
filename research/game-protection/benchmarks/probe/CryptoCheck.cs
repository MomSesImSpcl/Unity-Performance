using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

/// <summary>Tries the cryptography calls a content check needs in a Player: start it with <c>-crypto</c> and a file for the result.</summary>
public static class CryptoCheck
{
    /// <summary>Modulus of a key pair that was made for this test only; the exponent is 65537.</summary>
    private const string Modulus = "vu2RziiIItHhXhBiRT5343VXd5rF2iw+DJH3YtKWlo7rq3xPCJccnU1/qSn+cX+x+YR6HFvbWGQXRf+MTXH8YiSsI3qtuQZgTkKy8q7fVWc0+P5/3m7n3WIj5yhy5qO860uJ7x2MkGV6eVQEUKlU4sjMShFMnRFb13rmy6TdCl9LVJQ7N5hXrAHtlc+iWHD3AWT0lNFXAiEc74GJJ2Haz0bMnQTM0qwHuxpx6gcF8kZy7veO1DJvRNAahmdT1uQEe1e7o2TMoxX7Hi1LPm0ATNFTMUTgLNeP4sCWFdBJxr7yrjEJKsk7KhuCKl+4ztJyW5NhQx6qkFG1aCY720SA5Q==";

    /// <summary>Signature over the text "manifest": RSA, PKCS #1, SHA-256.</summary>
    private const string Signature = "lIG4aULYHrfxviBR7/vmT78XnR1kMh1bW03eL4wM5oG+tM/CsXUSq4sUIJkxYTmSJtWZyuBWC+JVjrl48vsl8asLXLxshz1NxEZYQ6YnnbMRhhNSkp55BJrkd19C8k4zSLkDDEx/DL66mLHAlZRRw1UTJ/Xa9uxQRbrySFBhfrojy63AM4PbharYRUf5IxWzCL/xCdGE9LNT6+Z5e4iQtCIA5aL9kIFEXnnub04FUlWF6UXHwCopgRUzSxH69qNUH4dNR2Tw/snzv6TEk3CWRnTOVkRkGmpX2rMcqsFZNQdhWyBjsaoi/+IVnVys4WTP43jRU2FzhTMOUf3vkoM71Q==";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Run()
    {
        string[] args = Environment.GetCommandLineArgs();
        int at = Array.IndexOf(args, "-crypto");
        if (at < 0) return;
        var lines = new List<string>();
        void Try(string name, Func<bool> test)
        {
            string result;
            try { result = test() ? "works" : "WRONG RESULT"; }
            catch (Exception e) { result = "throws " + e.GetType().Name; }
            lines.Add(name + ": " + result);
        }

        byte[] text = Encoding.UTF8.GetBytes("manifest"), other = Encoding.UTF8.GetBytes("manifesT"), signature = Convert.FromBase64String(Signature);
        byte[] key = Enumerable.Range(0, 32).Select(i => (byte)i).ToArray(), macKey = key.Reverse().ToArray();
        var parameters = new RSAParameters { Modulus = Convert.FromBase64String(Modulus), Exponent = new byte[] { 1, 0, 1 } };
        Try("RSA.Create, ImportParameters, VerifyData", () =>
        {
            using RSA rsa = RSA.Create();
            rsa.ImportParameters(parameters);
            return rsa.VerifyData(text, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1) && !rsa.VerifyData(other, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        });
        Try("RSA.ImportRSAPublicKey", () =>
        {
            using RSA rsa = RSA.Create();
            byte[] der = new byte[] { 0x30, 0x82, 0x01, 0x0A, 0x02, 0x82, 0x01, 0x01, 0 }.Concat(parameters.Modulus).Concat(new byte[] { 2, 3, 1, 0, 1 }).ToArray();
            rsa.ImportRSAPublicKey(der, out _);
            return rsa.VerifyData(text, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        });
        Try("ECDsa.Create, SignData, VerifyData", () =>
        {
            using ECDsa ec = ECDsa.Create();
            return ec.VerifyData(text, ec.SignData(text, HashAlgorithmName.SHA256), HashAlgorithmName.SHA256);
        });
        Try("AesGcm", () =>
        {
            using var gcm = new AesGcm(key);
            byte[] nonce = new byte[12], cipher = new byte[text.Length], tag = new byte[16], plain = new byte[text.Length];
            gcm.Encrypt(nonce, text, cipher, tag);
            gcm.Decrypt(nonce, cipher, tag, plain);
            return plain.SequenceEqual(text);
        });
        Try("AES-CBC with a random IV, then HMAC-SHA256 and FixedTimeEquals", () =>
        {
            using Aes aes = Aes.Create();
            aes.Key = key;
            aes.GenerateIV();
            using ICryptoTransform encryptor = aes.CreateEncryptor(), decryptor = aes.CreateDecryptor();
            byte[] file = aes.IV.Concat(encryptor.TransformFinalBlock(text, 0, text.Length)).ToArray();
            using var hmac = new HMACSHA256(macKey);
            byte[] mac = hmac.ComputeHash(file);
            bool same = CryptographicOperations.FixedTimeEquals(mac, hmac.ComputeHash(file));
            byte[] plain = decryptor.TransformFinalBlock(file, 16, file.Length - 16);
            file[20] ^= 1;
            return same && plain.SequenceEqual(text) && !CryptographicOperations.FixedTimeEquals(mac, hmac.ComputeHash(file));
        });
        File.WriteAllLines(args[at + 1], lines);
        Application.Quit();
    }
}
