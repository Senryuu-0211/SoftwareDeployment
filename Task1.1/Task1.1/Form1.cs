using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Task1Library;
using Task1SubLibrary;

namespace Task1._1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            string msg1 = Task1Library.MessageHelper.GetWelcomeMessage();         
            string msg2 = Task1SubLibrary.Util.GetInfo();

            MessageBox.Show(msg1 + " | " + msg2);
        }
    }
}
