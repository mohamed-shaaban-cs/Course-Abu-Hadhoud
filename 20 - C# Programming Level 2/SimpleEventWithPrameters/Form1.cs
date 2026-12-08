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
            myUserControl1.OnCalculationComplete += (int personID) => MessageBox.Show("Calculation complete for Person ID: " + personID);

        }
        private void Form1_Load(object sender, EventArgs e)
        {
            //myUserControl1.OnCalculationComplete.Invoke(100);
            //myUserControl1.OnCalculationComplete = null;

        }


        private void myUserControl1_OnCalculationComplete_1(int obj)
        {
            int Results = obj;
            MessageBox.Show("Results =" + obj);
        }

        private void myUserControl1_OnCalculationComplete(int obj)
        {
            int Results = obj;
            MessageBox.Show("Results =" + obj);
        }
    }
}
