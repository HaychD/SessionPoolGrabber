using FluorineFx.AMF3;
using Newtonsoft.Json;
using Newtonsoft.Json.Bson;
using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace SessionPoolGrabber.Utils.Extensions
{
    public static class Base64
    {

        public static string Base64EncodeEx(this string text)
            => Convert.ToBase64String(Encoding.UTF8.GetBytes(text));

        public static string Base64EncodeEx(this string text, Encoding encoding)
            => Convert.ToBase64String(encoding.GetBytes(text));

        public static string Base64EncodeEx(this string text, int offset, int length)
            => Convert.ToBase64String(Encoding.UTF8.GetBytes(text), offset, length);

        public static string Base64EncodeEx(this string text, int offset, int length, Encoding encoding)
            => Convert.ToBase64String(encoding.GetBytes(text), offset, length);

        public static string Encode(string text)
            => Convert.ToBase64String(Encoding.UTF8.GetBytes(text));

        public static string Encode(string text, Encoding encoding)
            => Convert.ToBase64String(encoding.GetBytes(text));

        public static string Encode(byte[] bytes)
            => Convert.ToBase64String(bytes);

        public static string Encode(byte[] bytes, int offset, int length)
            => Convert.ToBase64String(bytes, offset, length);

        public static string Encode(string text, int offset, int length)
            => Convert.ToBase64String(Encoding.UTF8.GetBytes(text), offset, length);

        public static string Encode(string text, int offset, int length, Encoding encoding)
            => Convert.ToBase64String(encoding.GetBytes(text), offset, length);

        public static string Base64DecodeEx(this string text)
            => Encoding.UTF8.GetString(Convert.FromBase64String(text));

        public static string Base64DecodeEx(this string text, Encoding encoding)
            => encoding.GetString(Convert.FromBase64String(text));

        public static string Decode(string text)
            => Encoding.UTF8.GetString(Convert.FromBase64String(text));

        public static string Decode(string text, Encoding encoding)
            => encoding.GetString(Convert.FromBase64String(text));

        public static ByteArray DecodeToByteArray(string text)
        {
            byte[] loc1 = Convert.FromBase64String(text);
            MemoryStream stream = new MemoryStream(loc1);
            ByteArray byteArray = new ByteArray(stream);
            byteArray.Position = 0;
            return byteArray;
        }

        /*public static dynamic DecodeFromBson(string b64)
        {
            var Regex = new Regex(@"[^-A-Za-z0-9+/=]|=[^=]|={3,}$");
            byte[] data = Convert.FromBase64String(b64);
            MemoryStream ms = new MemoryStream(data);
            BsonDataReader reader = new BsonDataReader(ms);

            JsonSerializer serializer = new JsonSerializer();
            var test = serializer.Deserialize<dynamic>(reader);

            var contentDataB64 = (byte[])test.Resources[0].data;

            //var data2 = Convert.FromBase64String(actorDataB64);
            var ms2 = new MemoryStream(contentDataB64);
            var reader2 = new BsonDataReader(ms2);

            var test2 = serializer.Deserialize<dynamic>(reader2);

            var actorDataB64 = (byte[])test2.Content;
            var ms3 = new MemoryStream(actorDataB64);
            var reader3 = new BsonDataReader(ms3);

            var test3 = serializer.Deserialize<dynamic>(reader3);

            Console.WriteLine(JsonConvert.SerializeObject(test3));

            return test2;
        }*/

    }
}
