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
    public partial class MainForm: Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnAboutUs_Click(object sender, EventArgs e)
        {

            AboutUsForm frm = new AboutUsForm();
            frm.ShowDialog();


        }

        private void btnOrderNow_Click(object sender, EventArgs e)
        {

            OrderForm frm = new OrderForm();
            frm.ShowDialog();
        }
    }
}
