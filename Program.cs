using System;
using System.Windows.Forms;

namespace VisualizadorEstructuras
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.Run(new FrmVisualizador());
        }
    }
}
