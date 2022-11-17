using System.Text;

namespace SessionPoolGrabber.Utils.Extensions
{
    public static class Hex
    {

        public static string FromArray(byte[] bytes)
        {
            var sb = new StringBuilder();
            foreach (byte b in bytes)
            {
                var hex = b.ToString("x2");
                sb.Append(hex);
            }
            return sb.ToString();
        }

    }
}
