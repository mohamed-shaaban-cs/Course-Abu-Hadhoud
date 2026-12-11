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
    public partial class MyUserControl : UserControl
    {

        // Define a custom event handler delegate with parameters
        public event EventHandler<int> OnCalculationComplete;
        public event EventHandler OnCalculationComplete1;
        // Create a protected method to raise the event with a parameter
        protected virtual void CalculationComplete(int PersonID)
        { 
            if (OnCalculationComplete != null)
            {
                OnCalculationComplete.Invoke(this, PersonID); // Raise the event with the parameter
            }
        }
        protected virtual void CalculationComplete1(int PersonID)
        { 
            if (OnCalculationComplete1 != null)
            {
                OnCalculationComplete1.Invoke(this, EventArgs.Empty); // Raise the event with the parameter
            }
        }

        public MyUserControl()
        {
            InitializeComponent();
            
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            
            int Result =  Convert.ToInt32 ( txtNumber1.Text) + Convert.ToInt32(txtNumber2.Text);
            lblResult.Text = Result.ToString();

             CalculationComplete1(Result);

        }

        private void MyUserControl_Load(object sender, EventArgs e)
        {
            
        }
    }
}
