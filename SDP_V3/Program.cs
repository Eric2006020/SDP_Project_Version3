using System;
using System.Windows.Forms;
using SDP_V3.UI.Forms; // Add this line back in!

namespace SDP_V3
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Launches your main shell
            // Launches the public Storefront first!
            Application.Run(new MainFrame());
        }
    }
}
