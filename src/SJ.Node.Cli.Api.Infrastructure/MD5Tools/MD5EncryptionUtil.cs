using System.Security.Cryptography;
using System.Text;

namespace SJ.Node.Cli.Api.Infrastructure.MD5Tools;

public static class MD5EncryptionUtil
{
    public static string GetMD5Hash(string input)
    {
        using var md5Hash = MD5.Create();
        byte[] data = md5Hash.ComputeHash(Encoding.UTF8.GetBytes(input));

        StringBuilder builder = new StringBuilder();
        for (int i = 0; i < data.Length; i++)
        {
            builder.Append(data[i].ToString("x2"));
        }
        return builder.ToString();
    }

    public static bool VerifyMD5Hash(string input, string hash)
    {
        string hashOfInput = GetMD5Hash(input);
        StringComparer comparer = StringComparer.OrdinalIgnoreCase;
        return comparer.Compare(hashOfInput, hash) == 0;
    }
}