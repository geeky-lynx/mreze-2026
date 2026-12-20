using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server
{
    public class ServerDebug
    {
        public static void StartClients(int count)
        {
            string clientBin = Path.Combine(AppContext.BaseDirectory, @"..\..\..\..\Client\bin\Debug");
            string clientExe = Path.GetFullPath(Path.Combine(clientBin, "net10.0", OperatingSystem.IsWindows() ? "Client.exe" : "Client"));

            if (File.Exists(clientExe))
            {
                for (int i = 0; i < count; i++)
                {
                    Process.Start(new ProcessStartInfo(clientExe) { UseShellExecute = true });
                }
            }
            else
            {
                Console.WriteLine($"Client not found: {clientExe}");
            }
        }
    }
}
