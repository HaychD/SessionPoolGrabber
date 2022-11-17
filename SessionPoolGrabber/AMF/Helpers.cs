using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using FluorineFx.IO;
using System.IO;
using SessionPoolGrabber.Utils;

namespace SessionPoolGrabber.AMF
{
    public static class Helpers
    {

        public static string ToJson(byte[] body, bool indent = false)
        {
            try
            {
                var jsonoutput = "";
                AMFMessage message = null;
                var stream = new MemoryStream(body);

                try
                {
                    var deserializer = new AMFDeserializer(stream);
                    message = deserializer.ReadAMFMessage();
                }
                catch (DecoderFallbackException)
                {
                    stream.Position = 0;

                    var reader = new AMFReader(stream);
                    reader.FaultTolerancy = true;

                    var data = reader.ReadAMF3Data();

                    message = new AMFMessage(3);
                    message.AddBody(new AMFBody(string.Empty, string.Empty, data));
                }

                foreach (var amfBody in message.Bodies)
                {
                    if (indent)
                        jsonoutput = JsonConvert.SerializeObject(amfBody.Content, Formatting.None, new JsonSerializerSettings()
                        {
                            ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                            Converters = new List<JsonConverter>() { new FluorineFxConverter() }
                        });
                    else
                        jsonoutput = JsonConvert.SerializeObject(amfBody.Content, Formatting.None, new JsonSerializerSettings()
                        {
                            ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                            Converters = new List<JsonConverter>() { new FluorineFxConverter() }
                        });
                }

                return jsonoutput;
            }
            catch (Exception x) { Console.WriteLine("Unable to decode request/response. (This could mean there was a server error on MSPs end)\r\n\r\n" + x.ToString()); return null; }
        }

    }
}
