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

       
        public OrderForm()
        {
            InitializeComponent();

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

        private void updateSize()
        {

            UpdateTotalPrice();
            if (radSizelarge.Checked)
            {
                labelSize.Text = "Large";
            }
            if (radSizeMid.Checked)
            {
                labelSize.Text = "Medium";
            }

            if (radioSizeSmall.Checked)
            {
                labelSize.Text = "Small";
            }
        }

        private void updateCrustType()
        {
            UpdateTotalPrice();


            if (radThinCrust.Checked)
            {
                labelCrustType.Text = "Thin";
            }
            if (radThikCrust.Checked)
            {
                labelCrustType.Text = "Thick";
            }
        }

        void updateInOut()
        {

            if(radEatIn.Checked)
            {
                labelWhereToEat.Text = "Eat In";
            }
            if (radTakeAway.Checked)
            {
                labelWhereToEat.Text = "Take Away";
            }   
        }

        private void updateToping()
        {

            UpdateTotalPrice();

            string tooping = "";

            if (chkExtraChees.Checked)
            {
                tooping += "Extra Cheese,\n";
            }
           

            if (chkOlives.Checked)
            {
                tooping += "Olives, \n";
            }
           

            if (chkOlives.Checked)
            {
                tooping += "Onions,\n ";
            } 

            

            if (chkMurshrooms.Checked)
            {
                tooping += "Mushrooms,\n ";
            }
            

            if (chkTomatos.Checked)
            {
                tooping += "Tomatoes,\n ";
               
            }
           

            if (chkGreenPeppers.Checked)
            {
                tooping += "Green Peppers, \n";
              
            }

            labelTopping.Text = tooping;
        }

        private float CalculateCrustPrice()
        {
            if (radThinCrust.Checked)
            {
                return Convert.ToSingle(radThinCrust.Tag);
            }
            if (radThikCrust.Checked)
            {
                return Convert.ToSingle(radThikCrust.Tag);
            }
            return 0.0f;
        }

        private float calculateToppingPrice()
        {

            float price = 0.0f;

            if(chkExtraChees.Checked)
            {
                price += Convert.ToSingle(chkExtraChees.Tag);
            }

            if(chkOlives.Checked)
            {
                price += Convert.ToSingle(chkOlives.Tag);
            }

            if(chkOnin.Checked)
            {
                price += Convert.ToSingle(chkOnin.Tag);
            }

            if (chkMurshrooms.Checked)
            {
                price += Convert.ToSingle(chkMurshrooms.Tag);
            }

            if (chkTomatos.Checked)
            {
                price += Convert.ToSingle(chkTomatos.Tag);
            }

            if (chkGreenPeppers.Checked)
            {
                price += Convert.ToSingle(chkGreenPeppers.Tag);
            }

            return price;
        }

        private float calculateSizePrice()
        {

           if(radSizelarge.Checked)
           {
                return Convert.ToSingle(radSizelarge.Tag);
           }

           if(radSizeMid.Checked)
           {
                return Convert.ToSingle(radSizeMid.Tag);
           }

           if(radioSizeSmall.Checked)
           {
                return Convert.ToSingle(radioSizeSmall.Tag);
           }
            return 0.0f;
        }

        private float CalculateTotalPrice()
        {

            return calculateSizePrice() + calculateToppingPrice() + CalculateCrustPrice();

        }

        void UpdateTotalPrice()
        {
            labelTotalPrice.Text = CalculateTotalPrice().ToString("F2") + " $";
        }


        private void radSizelarge_CheckedChanged(object sender, EventArgs e)
        {

            updateSize();
        }

        private void radSizeMid_CheckedChanged(object sender, EventArgs e)
        {

            updateSize();
        }

        private void radioSizeSmall_CheckedChanged(object sender, EventArgs e)
        {

            updateSize();
        }

        private void radThinCrust_CheckedChanged(object sender, EventArgs e)
        {

            updateCrustType();


        }

        private void radThikCrust_CheckedChanged(object sender, EventArgs e)
        {

            updateCrustType();

            


        }

        private void chkExtraChees_CheckedChanged(object sender, EventArgs e)
        {

            updateToping();
       


        }

        private void chkOlives_CheckedChanged(object sender, EventArgs e)
        {

            updateToping();
           
        }

        private void chkOnin_CheckedChanged(object sender, EventArgs e)
        {

            updateToping();

           



        }

        private void chkMurshrooms_CheckedChanged(object sender, EventArgs e)
        {

            updateToping();




        }

        private void chkTomatos_CheckedChanged(object sender, EventArgs e)
        {


            updateToping();

          


        }

        private void chkGreenPeppers_CheckedChanged(object sender, EventArgs e)
        {

            updateToping();

            


        }

        private void radEatIn_CheckedChanged(object sender, EventArgs e)
        {

            updateInOut();
            


        }

        private void radTakeAway_CheckedChanged(object sender, EventArgs e)
        {

            updateInOut();
           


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

            UpdateTotalPrice();
            labelTopping.Text = ""; 
            labelSize.Text = "";
            labelWhereToEat.Text = "";
            labelCrustType.Text = "";
        }

        private void OrderForm_Load(object sender , EventArgs e)
        {
            UpdateOrderSummary();
        }


        void UpdateOrderSummary()
        {
            updateCrustType();
            updateInOut();
            updateSize();
            updateToping();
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
                
                SumaryFrame frame = new SumaryFrame(this,labelSize.Text , labelCrustType.Text , labelTopping.Text , labelTotalPrice.Text , labelWhereToEat.Text);

                frame.ShowDialog();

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
