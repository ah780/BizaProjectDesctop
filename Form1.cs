using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PizzaProject
{
    public partial class SumaryFrame: Form
    {

        OrderForm parentForm;
        public SumaryFrame (OrderForm form, string size , string crustType , string topping , string price , string whereToEat)
        {
            InitializeComponent();

            parentForm = form;

            labelCrustSummay.Text = crustType;
            labelSizeSummary.Text = size;
            labelTotalPriceSummary.Text = "$" + price;
            labelWhereToEatSumary.Text = whereToEat;
            labelToppingsSummary.Text = topping;
        }

        private void btnConform_Click(object sender, EventArgs e)
        {

            MessageBox.Show("Your order has been placed successfully!", "Order Confirmation", MessageBoxButtons.OK, MessageBoxIcon.Information);

            parentForm.EnableOrderAgain();

            this.Close();

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            parentForm.EnableOrderAgain();
            this.Close();
        }
    }
}
