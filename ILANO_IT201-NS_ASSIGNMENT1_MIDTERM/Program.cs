using System;
using System.Windows.Forms;

namespace ILANO_IT201_NS_ASSIGNMENT1_MIDTERM
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
