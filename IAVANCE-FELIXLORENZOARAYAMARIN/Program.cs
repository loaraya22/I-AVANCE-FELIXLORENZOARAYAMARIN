using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using IAVANCE_FELIXLORENZOARAYAMARIN.Formularios;

namespace IAVANCE_FELIXLORENZOARAYAMARIN
{ 

    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            using (FrmLogin formularioLogin = new FrmLogin())
            {
                if (formularioLogin.ShowDialog() != DialogResult.OK)
                {
                    return;
                }
            }
            Application.Run(new Form1());
        }
    }
}
