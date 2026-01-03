using nanoFramework.M2Mqtt;
using nanoFramework.Networking;
using System;
using System.Device.Wifi;
using System.Diagnostics;
using System.Text;
using System.Threading;

namespace nanoFramework_MQTT_Loop
{
    public class Program
    {
        private static string _ssid = "";
        private static string _password = "";
        private static string _broker = "192.168.1.250";
        private static string _clientID = Guid.NewGuid().ToString();

        public static void Main()
        {
            Debug.WriteLine("Hello from nanoFramework!");
            Debug.WriteLine("Wait 3 Seconds ");
            Thread.Sleep(3_000);

            CancellationTokenSource cancelToken = new CancellationTokenSource(60_000);
            bool isConnected = WifiNetworkHelper.ConnectDhcp(_ssid, _password, WifiReconnectionKind.Automatic, requiresDateTime: true, token: cancelToken.Token);

            var th = new Thread(ShowConsole);
            th.Start();
            int count = 0;
            byte[] msg = new byte[] { };
            if (isConnected)
            {
                MqttClient mqttClient = new MqttClient(_broker);

                while (true)
                {

                    count++;
                    Thread.Sleep(1_000);
                    msg = Encoding.UTF8.GetBytes($"Count: {count} ");
                
                    if (WifiNetworkHelper.Status == NetworkHelperStatus.NetworkIsReady)
                    {
                        try
                        {
                            if (!mqttClient.IsConnected)
                            {
                                var reason = mqttClient.Connect(_clientID);
                                Debug.WriteLine("Connection Reason: " + reason.ToString());
                            }
                            else
                            {
                                var res = mqttClient.Publish("publish/topic", msg);
                                Debug.WriteLine($"Publish ID: {res}");
                            }
                        }
                        catch (Exception ex) 
                        {
                            Debug.WriteLine("Mqtt Error: " + ex.Message);
                        }

                        Thread.Sleep(1_000);
                    }
                    else
                    {
                        Debug.WriteLine("No Connected: " + count);
                    }
                }
            }

            Thread.Sleep(Timeout.Infinite);


        }
        private static void ShowConsole()
        {
            int count = 0;
            while (true)
            {
                Console.WriteLine("Thread Count: " + count++);
                Thread.Sleep(5_000);
            }
        }
    }
}
