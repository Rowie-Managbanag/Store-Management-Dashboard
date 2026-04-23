using System;
using System.Windows.Forms;
using StarBuko;

namespace StarBuko
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            
            // Explicitly start with LoginForm, not Form1
            LoginForm loginForm = new LoginForm();
            Application.Run(loginForm);
        }
    }
}