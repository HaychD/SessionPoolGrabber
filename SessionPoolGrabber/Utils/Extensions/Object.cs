using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Newtonsoft.Json;

namespace SessionPoolGrabber.Utils.Extensions
{
    public static class Object
    {

        public static bool IsBoolType(this object _control)
        {
            try
            {
                bool test = (bool)_control;
                return true;
            }
            catch (Exception) { return false; }
        }

        public static string ToJson(this object _control, bool indent = false)
        {
            if (!CanConvertToJson(_control))
                return null;

            try
            {
                return RemoveEmojis(JsonConvert.SerializeObject(_control, (indent ? Formatting.Indented : Formatting.None), new JsonSerializerSettings()
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                    Converters = new List<JsonConverter>() { new FluorineFxConverter() }
                }));
            }
            catch (Exception) { return null; }
        }

        private static bool CanConvertToJson(object _control)
        {
            try
            {
                string json = JsonConvert.SerializeObject(_control);
                return true;
            }
            catch (Exception) { return false; }
        }

        private static string RemoveEmojis(string input)
        {
            string result = Regex.Replace(input, @"\p{Cs}", "(SpCh)");
            result = Regex.Replace(result, @"[^\u0000-\u007F]+", "(SpCh)");
            return result;
        }

    }
}
