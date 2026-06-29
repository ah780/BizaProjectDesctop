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
    public partial class AboutUsForm: Form
    {
        public AboutUsForm()
        {
            InitializeComponent();
        }

        private void btnCloseAboutUS_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
