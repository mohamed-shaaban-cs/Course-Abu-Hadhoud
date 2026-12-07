using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Send_Data_Between_Forms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSendDataToForm2_Click(object sender, EventArgs e)
        {
                Form2 form2 = new Form2();
                form2.sendDataBack += Form2_sendDataBack;

            form2.ShowDialog();
            
        }

        void Form2_sendDataBack(object seder, int PersonID)
        {
            tbPersonID.Text = PersonID.ToString();
        }
    }
}
