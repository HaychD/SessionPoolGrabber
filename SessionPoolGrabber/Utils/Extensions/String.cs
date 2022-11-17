using FluorineFx.AMF3;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;

namespace SessionPoolGrabber.Utils.Extensions
{
    public static class String
    {

        public static string[] Splitter(this string text)
        {
            List<string> charList = new List<string>();

            foreach (var str in text.ToCharArray())
                charList.Add(str.ToString());

            return charList.ToArray();
        }

        public static bool IsNumber(this string text)
            => int.TryParse(text, out int _);

        public static string GetAMFMethod(this string text)
            => text.Split(new string[] { "Gateway.aspx?method=" }, StringSplitOptions.None)[1];

        public static byte[] ToByteArray(this string text)
        {
            var a = Enumerable.Range(0, text.Length)
                             .Where(x => x % 2 == 0)
                             .Select(x => Convert.ToByte(text.Substring(x, 2), 16))
                             .ToArray();

            return a;
        }

        public static ByteArray ToAsByteArray(this string text)
        {
            var a = Enumerable.Range(0, text.Length)
                             .Where(x => x % 2 == 0)
                             .Select(x => Convert.ToByte(text.Substring(x, 2), 16))
                             .ToArray();

            var stream = new MemoryStream(a);
            var byteArray = new ByteArray(stream);
            byteArray.Position = 0;

            return byteArray;
        }

        public static byte[] StringToByteArrayFastest(this string hex)
        {
            if (hex.Length % 2 == 1)
                throw new Exception("The binary key cannot have an odd number of digits");

            byte[] arr = new byte[hex.Length >> 1];

            for (int i = 0; i < hex.Length >> 1; ++i)
            {
                arr[i] = (byte)((GetHexVal(hex[i << 1]) << 4) + (GetHexVal(hex[(i << 1) + 1])));
            }

            return arr;
        }

        private static int GetHexVal(char hex)
        {
            int val = (int)hex;
            //For uppercase A-F letters:
            //return val - (val < 58 ? 48 : 55);
            //For lowercase a-f letters:
            //return val - (val < 58 ? 48 : 87);
            //Or the two combined, but a bit slower:
            return val - (val < 58 ? 48 : (val < 97 ? 55 : 87));
        }

        public static string Slice(this string text, int start, int end)
        {
            try
            {
                if (end < 0)
                    end = text.Length + end;

                int len = end - start;
                return text.Substring(start, len);
            }
            catch (Exception) { return ""; }
        }

        public static int IntFromHex(this string text)
        {
            try { return Convert.ToInt32(text, 16); }
            catch (Exception) { return 0; }
        }

        public static bool JsonCompare(this string json, string json2)
            => json == json2;

        public static dynamic ToJsonObject(this string json)
        {
            try
            {
                return JsonConvert.DeserializeObject(json, new JsonSerializerSettings()
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                    Converters = new List<JsonConverter>() { new FluorineFxConverter() },
                    DateParseHandling = DateParseHandling.None
                });
            }
            catch (Exception) { return null; }
        }

        public static void ToJsonStr(out string jsonStrObj, object jsonObj)
        {
            jsonStrObj = JsonConvert.SerializeObject(jsonObj, Formatting.None, new JsonSerializerSettings()
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                Converters = new List<JsonConverter>() { new FluorineFxConverter() }
            });
        }

    }
}
