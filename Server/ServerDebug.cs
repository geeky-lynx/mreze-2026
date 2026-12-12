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
            string clientExe = Path.GetFullPath(Path.Combine(clientBin, "net472", "Client.exe"));

            // Check .NET 8.0 build if .NET Framework build is not found.
            if (!File.Exists(clientExe))
            {
                clientExe = Path.GetFullPath(Path.Combine(clientBin, "net8.0", "Client.exe"));
            }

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
