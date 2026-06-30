namespace PizzaProject
{
    partial class OrderForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.radioSizeSmall = new System.Windows.Forms.RadioButton();
            this.radSizeMid = new System.Windows.Forms.RadioButton();
            this.radSizelarge = new System.Windows.Forms.RadioButton();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.chkGreenPeppers = new System.Windows.Forms.CheckBox();
            this.chkOlives = new System.Windows.Forms.CheckBox();
            this.chkOnin = new System.Windows.Forms.CheckBox();
            this.chkMurshrooms = new System.Windows.Forms.CheckBox();
            this.chkTomatos = new System.Windows.Forms.CheckBox();
            this.chkExtraChees = new System.Windows.Forms.CheckBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.radTakeAway = new System.Windows.Forms.RadioButton();
            this.radEatIn = new System.Windows.Forms.RadioButton();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.labelTotalPrice = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.labelWhereToEat = new System.Windows.Forms.Label();
            this.labelTopping = new System.Windows.Forms.Label();
            this.labelCrustType = new System.Windows.Forms.Label();
            this.labelSize = new System.Windows.Forms.Label();
            this.labelW = new System.Windows.Forms.Label();
            this.labelT = new System.Windows.Forms.Label();
            this.labelC = new System.Windows.Forms.Label();
            this.labelS = new System.Windows.Forms.Label();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.radThikCrust = new System.Windows.Forms.RadioButton();
            this.radThinCrust = new System.Windows.Forms.RadioButton();
            this.btnOrder = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.LightCoral;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label1.Font = new System.Drawing.Font("Ravie", 28F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label1.Location = new System.Drawing.Point(606, 71);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(713, 78);
            this.label1.TabIndex = 2;
            this.label1.Text = "Make Your Bizza ";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.radioSizeSmall);
            this.groupBox1.Controls.Add(this.radSizeMid);
            this.groupBox1.Controls.Add(this.radSizelarge);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.groupBox1.Location = new System.Drawing.Point(96, 104);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(247, 288);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Size";
            // 
            // radioSizeSmall
            // 
            this.radioSizeSmall.AutoSize = true;
            this.radioSizeSmall.Location = new System.Drawing.Point(41, 201);
            this.radioSizeSmall.Name = "radioSizeSmall";
            this.radioSizeSmall.Size = new System.Drawing.Size(100, 33);
            this.radioSizeSmall.TabIndex = 2;
            this.radioSizeSmall.TabStop = true;
            this.radioSizeSmall.Tag = "10";
            this.radioSizeSmall.Text = "small";
            this.radioSizeSmall.UseVisualStyleBackColor = true;
            this.radioSizeSmall.CheckedChanged += new System.EventHandler(this.radioSizeSmall_CheckedChanged);
            // 
            // radSizeMid
            // 
            this.radSizeMid.AutoSize = true;
            this.radSizeMid.Location = new System.Drawing.Point(41, 127);
            this.radSizeMid.Name = "radSizeMid";
            this.radSizeMid.Size = new System.Drawing.Size(81, 33);
            this.radSizeMid.TabIndex = 1;
            this.radSizeMid.TabStop = true;
            this.radSizeMid.Tag = "20";
            this.radSizeMid.Text = "mid";
            this.radSizeMid.UseVisualStyleBackColor = true;
            this.radSizeMid.CheckedChanged += new System.EventHandler(this.radSizeMid_CheckedChanged);
            // 
            // radSizelarge
            // 
            this.radSizelarge.AutoSize = true;
            this.radSizelarge.Location = new System.Drawing.Point(41, 63);
            this.radSizelarge.Name = "radSizelarge";
            this.radSizelarge.Size = new System.Drawing.Size(98, 33);
            this.radSizelarge.TabIndex = 0;
            this.radSizelarge.TabStop = true;
            this.radSizelarge.Tag = "30";
            this.radSizelarge.Text = "large";
            this.radSizelarge.UseVisualStyleBackColor = true;
            this.radSizelarge.CheckedChanged += new System.EventHandler(this.radSizelarge_CheckedChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.chkGreenPeppers);
            this.groupBox2.Controls.Add(this.chkOlives);
            this.groupBox2.Controls.Add(this.chkOnin);
            this.groupBox2.Controls.Add(this.chkMurshrooms);
            this.groupBox2.Controls.Add(this.chkTomatos);
            this.groupBox2.Controls.Add(this.chkExtraChees);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.groupBox2.Location = new System.Drawing.Point(96, 408);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(486, 236);
            this.groupBox2.TabIndex = 4;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Topping";
            // 
            // chkGreenPeppers
            // 
            this.chkGreenPeppers.AutoSize = true;
            this.chkGreenPeppers.Location = new System.Drawing.Point(236, 154);
            this.chkGreenPeppers.Name = "chkGreenPeppers";
            this.chkGreenPeppers.Size = new System.Drawing.Size(217, 33);
            this.chkGreenPeppers.TabIndex = 5;
            this.chkGreenPeppers.Tag = "3";
            this.chkGreenPeppers.Text = "Green Peppers";
            this.chkGreenPeppers.UseVisualStyleBackColor = true;
            this.chkGreenPeppers.CheckedChanged += new System.EventHandler(this.chkGreenPeppers_CheckedChanged);
            // 
            // chkOlives
            // 
            this.chkOlives.AutoSize = true;
            this.chkOlives.Location = new System.Drawing.Point(236, 59);
            this.chkOlives.Name = "chkOlives";
            this.chkOlives.Size = new System.Drawing.Size(113, 33);
            this.chkOlives.TabIndex = 4;
            this.chkOlives.Tag = "3";
            this.chkOlives.Text = "Olives";
            this.chkOlives.UseVisualStyleBackColor = true;
            this.chkOlives.CheckedChanged += new System.EventHandler(this.chkOlives_CheckedChanged);
            // 
            // chkOnin
            // 
            this.chkOnin.AutoSize = true;
            this.chkOnin.Location = new System.Drawing.Point(236, 104);
            this.chkOnin.Name = "chkOnin";
            this.chkOnin.Size = new System.Drawing.Size(109, 33);
            this.chkOnin.TabIndex = 3;
            this.chkOnin.Tag = "3";
            this.chkOnin.Text = "Onion";
            this.chkOnin.UseVisualStyleBackColor = true;
            this.chkOnin.CheckedChanged += new System.EventHandler(this.chkOnin_CheckedChanged);
            // 
            // chkMurshrooms
            // 
            this.chkMurshrooms.AutoSize = true;
            this.chkMurshrooms.Location = new System.Drawing.Point(54, 104);
            this.chkMurshrooms.Name = "chkMurshrooms";
            this.chkMurshrooms.Size = new System.Drawing.Size(174, 33);
            this.chkMurshrooms.TabIndex = 2;
            this.chkMurshrooms.Tag = "3";
            this.chkMurshrooms.Text = "Mushrooms";
            this.chkMurshrooms.UseVisualStyleBackColor = true;
            this.chkMurshrooms.CheckedChanged += new System.EventHandler(this.chkMurshrooms_CheckedChanged);
            // 
            // chkTomatos
            // 
            this.chkTomatos.AutoSize = true;
            this.chkTomatos.Location = new System.Drawing.Point(54, 154);
            this.chkTomatos.Name = "chkTomatos";
            this.chkTomatos.Size = new System.Drawing.Size(141, 33);
            this.chkTomatos.TabIndex = 1;
            this.chkTomatos.Tag = "3";
            this.chkTomatos.Text = "Tomatos";
            this.chkTomatos.UseVisualStyleBackColor = true;
            this.chkTomatos.CheckedChanged += new System.EventHandler(this.chkTomatos_CheckedChanged);
            // 
            // chkExtraChees
            // 
            this.chkExtraChees.AutoSize = true;
            this.chkExtraChees.Location = new System.Drawing.Point(54, 59);
            this.chkExtraChees.Name = "chkExtraChees";
            this.chkExtraChees.Size = new System.Drawing.Size(178, 33);
            this.chkExtraChees.TabIndex = 0;
            this.chkExtraChees.Tag = "3";
            this.chkExtraChees.Text = "Extra Chess";
            this.chkExtraChees.UseVisualStyleBackColor = true;
            this.chkExtraChees.CheckedChanged += new System.EventHandler(this.chkExtraChees_CheckedChanged);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.radTakeAway);
            this.groupBox3.Controls.Add(this.radEatIn);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.groupBox3.Location = new System.Drawing.Point(100, 693);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(495, 116);
            this.groupBox3.TabIndex = 5;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Where to eat";
            // 
            // radTakeAway
            // 
            this.radTakeAway.AutoSize = true;
            this.radTakeAway.Location = new System.Drawing.Point(256, 53);
            this.radTakeAway.Name = "radTakeAway";
            this.radTakeAway.Size = new System.Drawing.Size(163, 33);
            this.radTakeAway.TabIndex = 1;
            this.radTakeAway.TabStop = true;
            this.radTakeAway.Tag = "0";
            this.radTakeAway.Text = "Take away";
            this.radTakeAway.UseVisualStyleBackColor = true;
            this.radTakeAway.CheckedChanged += new System.EventHandler(this.radTakeAway_CheckedChanged);
            // 
            // radEatIn
            // 
            this.radEatIn.AutoSize = true;
            this.radEatIn.Cursor = System.Windows.Forms.Cursors.Default;
            this.radEatIn.Location = new System.Drawing.Point(41, 53);
            this.radEatIn.Name = "radEatIn";
            this.radEatIn.Size = new System.Drawing.Size(104, 33);
            this.radEatIn.TabIndex = 0;
            this.radEatIn.TabStop = true;
            this.radEatIn.Tag = "0";
            this.radEatIn.Text = "Eat in";
            this.radEatIn.UseVisualStyleBackColor = true;
            this.radEatIn.CheckedChanged += new System.EventHandler(this.radEatIn_CheckedChanged);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.labelTotalPrice);
            this.groupBox4.Controls.Add(this.label2);
            this.groupBox4.Controls.Add(this.labelWhereToEat);
            this.groupBox4.Controls.Add(this.labelTopping);
            this.groupBox4.Controls.Add(this.labelCrustType);
            this.groupBox4.Controls.Add(this.labelSize);
            this.groupBox4.Controls.Add(this.labelW);
            this.groupBox4.Controls.Add(this.labelT);
            this.groupBox4.Controls.Add(this.labelC);
            this.groupBox4.Controls.Add(this.labelS);
            this.groupBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox4.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.groupBox4.Location = new System.Drawing.Point(1392, 134);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(483, 645);
            this.groupBox4.TabIndex = 6;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Summry";
            // 
            // labelTotalPrice
            // 
            this.labelTotalPrice.AutoSize = true;
            this.labelTotalPrice.Font = new System.Drawing.Font("Ravie", 20F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTotalPrice.ForeColor = System.Drawing.Color.ForestGreen;
            this.labelTotalPrice.Location = new System.Drawing.Point(254, 542);
            this.labelTotalPrice.Name = "labelTotalPrice";
            this.labelTotalPrice.Size = new System.Drawing.Size(0, 54);
            this.labelTotalPrice.TabIndex = 9;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Ravie", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.label2.Location = new System.Drawing.Point(256, 472);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(147, 38);
            this.label2.TabIndex = 8;
            this.label2.Text = "Price :";
            // 
            // labelWhereToEat
            // 
            this.labelWhereToEat.AutoSize = true;
            this.labelWhereToEat.Location = new System.Drawing.Point(325, 312);
            this.labelWhereToEat.Name = "labelWhereToEat";
            this.labelWhereToEat.Size = new System.Drawing.Size(0, 29);
            this.labelWhereToEat.TabIndex = 7;
            // 
            // labelTopping
            // 
            this.labelTopping.AutoSize = true;
            this.labelTopping.Location = new System.Drawing.Point(39, 312);
            this.labelTopping.Name = "labelTopping";
            this.labelTopping.Size = new System.Drawing.Size(0, 29);
            this.labelTopping.TabIndex = 6;
            // 
            // labelCrustType
            // 
            this.labelCrustType.AutoSize = true;
            this.labelCrustType.Location = new System.Drawing.Point(325, 150);
            this.labelCrustType.Name = "labelCrustType";
            this.labelCrustType.Size = new System.Drawing.Size(0, 29);
            this.labelCrustType.TabIndex = 5;
            // 
            // labelSize
            // 
            this.labelSize.AutoSize = true;
            this.labelSize.Location = new System.Drawing.Point(25, 131);
            this.labelSize.Name = "labelSize";
            this.labelSize.Size = new System.Drawing.Size(0, 29);
            this.labelSize.TabIndex = 4;
            // 
            // labelW
            // 
            this.labelW.AutoSize = true;
            this.labelW.Font = new System.Drawing.Font("Ravie", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelW.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.labelW.Location = new System.Drawing.Point(208, 243);
            this.labelW.Name = "labelW";
            this.labelW.Size = new System.Drawing.Size(269, 34);
            this.labelW.TabIndex = 3;
            this.labelW.Text = "Where To Eat :";
            // 
            // labelT
            // 
            this.labelT.AutoSize = true;
            this.labelT.Font = new System.Drawing.Font("Ravie", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelT.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.labelT.Location = new System.Drawing.Point(24, 243);
            this.labelT.Name = "labelT";
            this.labelT.Size = new System.Drawing.Size(166, 34);
            this.labelT.TabIndex = 2;
            this.labelT.Text = "Topping :";
            // 
            // labelC
            // 
            this.labelC.AutoSize = true;
            this.labelC.Font = new System.Drawing.Font("Ravie", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelC.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.labelC.Location = new System.Drawing.Point(208, 78);
            this.labelC.Name = "labelC";
            this.labelC.Size = new System.Drawing.Size(225, 34);
            this.labelC.TabIndex = 1;
            this.labelC.Text = "Crust Type :";
            // 
            // labelS
            // 
            this.labelS.AutoSize = true;
            this.labelS.Font = new System.Drawing.Font("Ravie", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelS.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.labelS.Location = new System.Drawing.Point(25, 78);
            this.labelS.Name = "labelS";
            this.labelS.Size = new System.Drawing.Size(109, 34);
            this.labelS.TabIndex = 0;
            this.labelS.Text = "Size :";
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.radThikCrust);
            this.groupBox5.Controls.Add(this.radThinCrust);
            this.groupBox5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox5.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.groupBox5.Location = new System.Drawing.Point(379, 104);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(202, 287);
            this.groupBox5.TabIndex = 7;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Crust";
            // 
            // radThikCrust
            // 
            this.radThikCrust.AutoSize = true;
            this.radThikCrust.Location = new System.Drawing.Point(10, 145);
            this.radThikCrust.Name = "radThikCrust";
            this.radThikCrust.Size = new System.Drawing.Size(89, 33);
            this.radThikCrust.TabIndex = 1;
            this.radThikCrust.TabStop = true;
            this.radThikCrust.Tag = "5";
            this.radThikCrust.Text = "Thik";
            this.radThikCrust.UseVisualStyleBackColor = true;
            this.radThikCrust.CheckedChanged += new System.EventHandler(this.radThikCrust_CheckedChanged);
            // 
            // radThinCrust
            // 
            this.radThinCrust.AutoSize = true;
            this.radThinCrust.Location = new System.Drawing.Point(10, 78);
            this.radThinCrust.Name = "radThinCrust";
            this.radThinCrust.Size = new System.Drawing.Size(90, 33);
            this.radThinCrust.TabIndex = 0;
            this.radThinCrust.TabStop = true;
            this.radThinCrust.Tag = "0";
            this.radThinCrust.Text = "Thin";
            this.radThinCrust.UseVisualStyleBackColor = true;
            this.radThinCrust.CheckedChanged += new System.EventHandler(this.radThinCrust_CheckedChanged);
            // 
            // btnOrder
            // 
            this.btnOrder.BackColor = System.Drawing.Color.Tomato;
            this.btnOrder.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnOrder.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOrder.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnOrder.Location = new System.Drawing.Point(637, 930);
            this.btnOrder.Name = "btnOrder";
            this.btnOrder.Size = new System.Drawing.Size(233, 153);
            this.btnOrder.TabIndex = 9;
            this.btnOrder.Text = "Order";
            this.btnOrder.UseVisualStyleBackColor = false;
            this.btnOrder.Click += new System.EventHandler(this.btnOrder_Click);
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.Tomato;
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnReset.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReset.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnReset.Location = new System.Drawing.Point(959, 930);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(233, 153);
            this.btnReset.TabIndex = 10;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.button2_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = global::PizzaProject.Properties.Resources._25157272_d4ba_4b28_800a_f5bb80a6c8bb;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1924, 1170);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // OrderForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 1170);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnOrder);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Name = "OrderForm";
            this.Text = "OrderForm";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton radioSizeSmall;
        private System.Windows.Forms.RadioButton radSizeMid;
        private System.Windows.Forms.RadioButton radSizelarge;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.CheckBox chkGreenPeppers;
        private System.Windows.Forms.CheckBox chkOlives;
        private System.Windows.Forms.CheckBox chkOnin;
        private System.Windows.Forms.CheckBox chkMurshrooms;
        private System.Windows.Forms.CheckBox chkTomatos;
        private System.Windows.Forms.CheckBox chkExtraChees;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.RadioButton radTakeAway;
        private System.Windows.Forms.RadioButton radEatIn;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label labelW;
        private System.Windows.Forms.Label labelT;
        private System.Windows.Forms.Label labelC;
        private System.Windows.Forms.Label labelS;
        private System.Windows.Forms.Label labelSize;
        private System.Windows.Forms.Label labelWhereToEat;
        private System.Windows.Forms.Label labelTopping;
        private System.Windows.Forms.Label labelCrustType;
        private System.Windows.Forms.Label labelTotalPrice;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.RadioButton radThikCrust;
        private System.Windows.Forms.RadioButton radThinCrust;
        private System.Windows.Forms.Button btnOrder;
        private System.Windows.Forms.Button btnReset;
    }
}