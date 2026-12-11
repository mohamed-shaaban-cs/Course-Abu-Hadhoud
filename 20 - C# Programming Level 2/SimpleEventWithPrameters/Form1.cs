using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SimpleEventWithPrameters
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void myUserControl1_OnCalculationComplete(object sender, int PersonID)
        {
            MessageBox.Show("Calculation completed for Person ID: " + PersonID);
        }
        private void myUserControl1_OnCalculationComplete1(object sender, EventArgs e)
        {
            MessageBox.Show("Calculation completed;");
        }
    }
}
