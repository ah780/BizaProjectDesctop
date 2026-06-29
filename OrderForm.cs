using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace PizzaProject
{
    public partial class OrderForm: Form
    {

        enum enCrustPrices
        {
            thin = 5,
            thick = 10
        }

        enum enSizePrices
        {
            small = 5,
            medium = 10,
            large = 15
        }

        enum enToppingPrices
        {
            
            mushrooms = 3,
            onions = 3,
            extraCheese = 3,
            greenPeppers = 3,
            olives = 3,
            tomatoes = 3,
        }

        enum enEatInOut
        {
            eatIn = 5,
            takeOut = 0,
        }

        
        double price = 0.0 ;


        public OrderForm()
        {
            InitializeComponent();

            labelTotalPrice.Text = price.ToString();

            groupBox1.Parent = pictureBox1;
            groupBox1.BackColor = Color.Transparent;

            groupBox2.Parent = pictureBox1;
            groupBox2.BackColor = Color.Transparent;

            groupBox3.Parent = pictureBox1;
            groupBox3.BackColor = Color.Transparent;

            groupBox4.Parent = pictureBox1;
            groupBox4.BackColor = Color.Transparent;

            groupBox5.Parent = pictureBox1;
            groupBox5.BackColor = Color.Transparent;

        }

        private void radSizelarge_CheckedChanged(object sender, EventArgs e)
        {
            
            if(radSizelarge.Checked)
            {
                labelSize.Text = "Large";
                price += enSizePrices.large.GetHashCode();

            }
            else
            {
                labelSize.Text = "";
                price -= enSizePrices.large.GetHashCode();
            }
            labelTotalPrice.Text = price.ToString("F2") + " $";


        }

        private void radSizeMid_CheckedChanged(object sender, EventArgs e)
        {

            if(radSizeMid.Checked)
            {
                labelSize.Text = "Medium";
                price += enSizePrices.medium.GetHashCode();
            }
            else
            {
                labelSize.Text = "";
                price -= enSizePrices.medium.GetHashCode();
            }
            labelTotalPrice.Text = price.ToString("F2") + " $";


        }

        private void radioSizeSmall_CheckedChanged(object sender, EventArgs e)
        {

            if (radioSizeSmall.Checked)
            {
                labelSize.Text = "Small";
                price += enSizePrices.small.GetHashCode();
            }
            else
            {
                labelSize.Text = "";
                price -= enSizePrices.small.GetHashCode();

            }
            labelTotalPrice.Text = price.ToString("F2") + " $";

        }

        private void radThinCrust_CheckedChanged(object sender, EventArgs e)
        {

            if (radThinCrust.Checked)
            {
                labelCrustType.Text = "Thin";
                price += enCrustPrices.thin.GetHashCode();
            }
            else
            {
                labelCrustType.Text = "";
                price -= enCrustPrices.thin.GetHashCode();
            }
            labelTotalPrice.Text = price.ToString("F2") + " $";

        }

        private void radThikCrust_CheckedChanged(object sender, EventArgs e)
        {

            if(radThikCrust.Checked)
            {
                labelCrustType.Text = "Thick";
                price += enCrustPrices.thick.GetHashCode();
            }
            else
            {
                labelCrustType.Text = "";
                price -= enCrustPrices.thick.GetHashCode();
            }
            labelTotalPrice.Text = price.ToString("F2") + " $";

        }

        private void chkExtraChees_CheckedChanged(object sender, EventArgs e)
        {

            if (chkExtraChees.Checked)
            {
                labelTopping.Text += "Extra Cheese,\n";
                price += enToppingPrices.extraCheese.GetHashCode();
            }
            else
            {
                labelTopping.Text = labelTopping.Text.Replace("Extra Cheese, ", "");
                price -= enToppingPrices.extraCheese.GetHashCode();
            }
            labelTotalPrice.Text = price.ToString("F2") + " $";


        }

        private void chkOlives_CheckedChanged(object sender, EventArgs e)
        {

            if (chkOlives.Checked)
            {

                labelTopping.Text += "Olives, \n";
                price += enToppingPrices.olives.GetHashCode();
            }
            else
            {
                labelTopping.Text = labelTopping.Text.Replace("Olives, ", "");
                price -= enToppingPrices.olives.GetHashCode();
            }
            labelTotalPrice.Text = price.ToString("F2") + " $";

        }

        private void chkOnin_CheckedChanged(object sender, EventArgs e)
        {

            if(chkOlives.Checked)
            {
                labelTopping.Text += "Onions,\n ";
                price += enToppingPrices.onions.GetHashCode();
            }
            else
            {
                labelTopping.Text = labelTopping.Text.Replace("Onions, ", "");
                price -= enToppingPrices.onions.GetHashCode();
            }
            labelTotalPrice.Text = price.ToString("F2") + " $";


        }

        private void chkMurshrooms_CheckedChanged(object sender, EventArgs e)
        {

            if (chkMurshrooms.Checked)
            {
                labelTopping.Text += "Mushrooms,\n ";
                price += enToppingPrices.mushrooms.GetHashCode();
            }
            else
            {
                labelTopping.Text = labelTopping.Text.Replace("Mushrooms, ", "");
                price -= enToppingPrices.mushrooms.GetHashCode();

            }

            labelTotalPrice.Text = price.ToString("F2") + " $";

        }

        private void chkTomatos_CheckedChanged(object sender, EventArgs e)
        {


            if (chkTomatos.Checked)
            {
                labelTopping.Text += "Tomatoes,\n ";
                price += enToppingPrices.tomatoes.GetHashCode();
            }
            else
            {
                labelTopping.Text = labelTopping.Text.Replace("Tomatoes, ", "");
                price -= enToppingPrices.tomatoes.GetHashCode();

            }
            labelTotalPrice.Text = price.ToString("F2") + " $";

        }

        private void chkGreenPeppers_CheckedChanged(object sender, EventArgs e)
        {

            if (chkGreenPeppers.Checked)
            {


                labelTopping.Text += "Green Peppers, \n";
                price += enToppingPrices.greenPeppers.GetHashCode();
            }
            else
            {
                labelTopping.Text = labelTopping.Text.Replace("Green Peppers, ", "");
                price -= enToppingPrices.greenPeppers.GetHashCode();
            }
            labelTotalPrice.Text = price.ToString("F2") + " $";

        }

        private void radEatIn_CheckedChanged(object sender, EventArgs e)
        {

            if(radEatIn.Checked)
            {
                labelWhereToEat.Text = "Eat In";
                price += enEatInOut.eatIn.GetHashCode();
            }

            else
            {
                labelWhereToEat.Text = "";
                price -= enEatInOut.eatIn.GetHashCode();
            }
            labelTotalPrice.Text = price.ToString("F2") + " $";

        }

        private void radTakeAway_CheckedChanged(object sender, EventArgs e)
        {

            if (radTakeAway.Checked)
            {
                labelWhereToEat.Text = "Take Away";
                price += enEatInOut.takeOut.GetHashCode();
            }
            else
            {
                labelWhereToEat.Text = "";
                price -= enEatInOut.takeOut.GetHashCode();
            }

            labelTotalPrice.Text = price.ToString("F2") + " $";

        }

        private void button2_Click(object sender, EventArgs e)
        {

            chkExtraChees.Checked = false;
            chkGreenPeppers.Checked = false;
            chkMurshrooms.Checked = false;
            chkOlives.Checked = false;
            chkOnin.Checked = false;
            chkTomatos.Checked = false;

            radEatIn.Checked = false;
            radTakeAway.Checked = false;
            radThinCrust.Checked = false;
            radThikCrust.Checked = false;
            radioSizeSmall.Checked = false;
            radSizelarge.Checked = false;
            radSizeMid.Checked = false;



            price = 0.0;
            labelTotalPrice.Text = price.ToString("F2") + " $";
            labelTopping.Text = ""; 
            labelSize.Text = "";
            labelWhereToEat.Text = "";
            labelCrustType.Text = "";
        }

       

        private void btnOrder_Click(object sender, EventArgs e)
        {

            if (labelSize.Text == "" || labelCrustType.Text == "" || labelWhereToEat.Text == "")
            {
                MessageBox.Show("Please select size, crust type, and whether you want to eat in or take away.", "Incomplete Order", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            else
            {

                groupBox1.Enabled = false;
                groupBox2.Enabled = false;
                groupBox3.Enabled = false;
                groupBox4.Enabled = false;
                groupBox5.Enabled = false;
                
                SumaryFrame frame = new SumaryFrame(this,labelSize.Text , labelCrustType.Text , labelTopping.Text , price , labelWhereToEat.Text);

                frame.Show();


            }


        }
        public void EnableOrderAgain()
        {
            groupBox1.Enabled = true;
            groupBox2.Enabled = true;
            groupBox3.Enabled = true;
            groupBox4.Enabled = true;
            groupBox5.Enabled = true;
        }
    }
}
