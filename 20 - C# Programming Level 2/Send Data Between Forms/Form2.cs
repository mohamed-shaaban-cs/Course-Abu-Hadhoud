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
    public partial class Form2 : Form
    {
        public delegate void SendDataBack(object seder ,int PersonID);
        public event SendDataBack sendDataBack;
        int _PersonID;
        public Form2()
        {
            
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
           
           
        }

        private void btnSendDDataBack_Click(object sender, EventArgs e)
        {
            if(int.TryParse(tbPersonID.Text, out _PersonID))
            {
                sendDataBack(this, _PersonID);
                this.Close();
            }
            else
            {
                MessageBox.Show("Please enter a valid Person ID.");
            }
        }
    }
}
