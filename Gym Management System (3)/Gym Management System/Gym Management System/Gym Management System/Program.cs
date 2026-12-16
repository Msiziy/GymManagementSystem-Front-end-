using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gym_Management_System
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // NEW:
            // Prevent multiple copies of the application
            // from running at the same time.
            const string appName = "GymManagementSystem";

            bool createdNew;

            using (Mutex mutex = new Mutex(
                true,
                appName,
                out createdNew))
            {
                if (!createdNew)
                {
                    MessageBox.Show(
                        "Gym Management System is already running.",
                        "Application Already Open",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }

                // Your original code
                //Ile Right
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new LoginForm());
            }
        }
    }
}