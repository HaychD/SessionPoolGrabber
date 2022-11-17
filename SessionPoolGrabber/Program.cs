using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using Newtonsoft.Json;
using SessionPoolGrabber.AMF;
using SessionPoolGrabber.AMF.ValueObjects;
using SessionPoolGrabber.Utils.Extensions;
using Titanium.Web.Proxy;
using Titanium.Web.Proxy.Models;
using System.Net;
using Titanium.Web.Proxy.EventArguments;
using System.Diagnostics;

namespace SessionPoolGrabber
{
    internal class Program
    {

        private static ProxyServer proxyServer;
        private static SessionData[] SessionData = new SessionData[] { };
        public static string CurDirectory = Directory.GetCurrentDirectory();

        private static string tjDM = "";
        private static string histoM = "";

        static void Main(string[] args)
        {
            Console.Title = "SessionPoolGrabber | HD/Des";
            MainAsync(args).GetAwaiter().GetResult();
        }

        private static async Task MainAsync(string[] args)
        {
            /*var osService = new AMF.Services.Os("FR");

            while(true)
            {
                var osRefRes = await osService.CreateOsRefAsync();

                try
                {
                    if(!(osRefRes is null) && AMF.Server.SessionData.Select(x => x).Where(x => x.TjData == (string)osRefRes.TjData).Count() < 1)
                    {
                        var poolData = new List<object>(AMF.Server.SessionData);
                        poolData.Add(new { TjData = (string)osRefRes.TjData });
                    }
                }
                catch(Exception) { await Task.Delay(1000); continue; }
            }*/

            proxyServer = new ProxyServer(true)
            {
                ForwardToUpstreamGateway = true
            };
            proxyServer.DisableAllSystemProxies();

            proxyServer.BeforeRequest += ProxyServer_BeforeRequest;
            proxyServer.BeforeResponse += ProxyServer_BeforeResponse;
            var explicitEndPoint = new ExplicitProxyEndPoint(IPAddress.Any, 8002, true);
            proxyServer.AddEndPoint(explicitEndPoint);
            proxyServer.Start();

            proxyServer.SetAsSystemHttpProxy(explicitEndPoint);
            proxyServer.SetAsSystemHttpsProxy(explicitEndPoint);
            Console.Clear();

            Console.WriteLine("Starting Pool Grabbing Process ...\n");
            Process.Start(@"C:\Games\MovieStarPlanet\ml.exe");

            await Task.Delay(-1);
        }

        private async static Task ProxyServer_BeforeRequest(object sender, SessionEventArgs sess)
        {
            try
            {
                if (!sess.HttpClient.Request.Url.Contains("mspapis") && !sess.HttpClient.Request.Url.Contains("Gateway.aspx"))
                    return;

                string amfMethod = sess.HttpClient.Request.Url.GetAMFMethod();

                switch(amfMethod)
                {
                    case "MovieStarPlanet.WebService.Os.AMFOs.RunOsCheck":
                        dynamic osCheckReq = JsonConvert.DeserializeObject(Helpers.ToJson(await sess.GetRequestBody()));

                        if(tjDM != string.Empty && histoM != "1")
                        {
                            histoM = (string)osCheckReq[1];

                            var poolData = new List<SessionData>(SessionData)
                            {
                                new SessionData { TjData = tjDM, Histogram = histoM }
                            };

                            SessionData = poolData.ToArray();
                            File.WriteAllText($@"{CurDirectory}\sessionIds.json", JsonConvert.SerializeObject(poolData, Formatting.Indented));
                            Console.WriteLine($"[{DateTime.Now}]: Successfully added data to Session Pool.");
                        }

                        tjDM = "";
                        histoM = "";

                        foreach(var process in Process.GetProcesses())
                            if(process.ProcessName.ToLower().Contains("ml"))
                            {
                                process.Kill();
                                process.WaitForExit();
                            }

                        Process.Start(@"C:\Games\MovieStarPlanet\ml.exe");
                        return;
                    default:
                        return;
                }
            }
            catch(Exception) {}
        }

        private async static Task ProxyServer_BeforeResponse(object sender, SessionEventArgs sess)
        {
            try
            {
                if (!sess.HttpClient.Request.Url.Contains("mspapis") && !sess.HttpClient.Request.Url.Contains("Gateway.aspx"))
                    return;

                string amfMethod = sess.HttpClient.Request.Url.GetAMFMethod();

                switch(amfMethod)
                {
                    case "MovieStarPlanet.WebService.Os.AMFOs.CreateOsRef":
                        dynamic osRefRes = JsonConvert.DeserializeObject(Helpers.ToJson(await sess.GetResponseBody()));

                        try
                        {
                            if (!(osRefRes is null) && tjDM == string.Empty && SessionData.Select(x => x).Where(x => x.TjData == (string)osRefRes.TjData).Count() < 1)
                                tjDM = (string)osRefRes.TjData;
                            else
                                histoM = "1";
                        }
                        catch (Exception) { }

                        return;
                    default:
                        return;
                }
            }
            catch (Exception) {}
        }
    }
}
