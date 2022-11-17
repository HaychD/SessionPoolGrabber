using Newtonsoft.Json;
using FluorineFx.AMF3;
using System;
using System.Linq;
using System.Text;

namespace SessionPoolGrabber.Utils
{
    public class FluorineFxConverter : JsonConverter
    {

        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(ByteArray) || objectType == typeof(DateTime) || objectType == typeof(ArrayCollection);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            return null;
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value is DateTime date)
                writer.WriteValue(date.ToString("yyyy-MM-ddTHH:mm:ssZ"));
            else if (value is ByteArray array)
                writer.WriteValue(ByteArrayToString(array.ToArray()));
            else if (value is ArrayCollection collection)
            {
                var list = collection.ToArray().ToList();

                list.Add(new { IsArrayCollection = "DO NOT EDIT THIS. EDITING THIS ARRAY COULD END UP IN AN ERROR TO YOUR NEW REQ/RES." });
                serializer.Serialize(writer, list);
            }
        }

        private static string ByteArrayToString(byte[] bytes)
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
