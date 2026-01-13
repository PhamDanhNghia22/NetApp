using System.Security.Cryptography;
using System.Text;

namespace WebApp.Services;

public static class Helper
{
    public static string RandomString(int len)
    {
        char[] arr = new char[len];
        Random rand = new Random();
        string pattern = "0123456789qwertyuiopasdfghjkl";
        for (int i = 0; i < len; i++)
        {
            arr[i] = pattern[rand.Next(0, pattern.Length)];
        }
        return string.Join(String.Empty, arr);

    }

    public static string Upload(IFormFile f, string root, int len = 32)
    {
        string ext = Path.GetExtension(f.FileName);
        string imageUrl = RandomString(len - ext.Length) + ext;
        using (Stream stream = new FileStream(Path.Combine(root, imageUrl), FileMode.Create))
        {
            f.CopyTo(stream);

        }
        return imageUrl;
    }

    public static bool DeleteFile(string root, string name)
    {
        string path = Path.Combine(root,name);
        if (File.Exists(path))
        {
            File.Delete(path);
            return true;
        }
        return false;
    }
    
    public static bool DeleteFile(string name)
    {
        return DeleteFile(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "products"),name);
    }

    public static string HmacSha512(string plantext, string key)
    {
        using (HMACSHA512 hMACSHA = new HMACSHA512(Encoding.ASCII.GetBytes(key)))
        {
            return Convert.ToHexString(hMACSHA.ComputeHash(Encoding.ASCII.GetBytes(plantext)));
        }
    }
}