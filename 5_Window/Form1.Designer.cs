namespace _5_Window
{
    partial class frmWindow
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            labelW = new Label();
            txtW = new TextBox();
            labelWUnit = new Label();
            labelH = new Label();
            txtH = new TextBox();
            labelHUnit = new Label();
            groupBox2 = new GroupBox();
            rbt1 = new RadioButton();
            rbt2 = new RadioButton();
            rbt3 = new RadioButton();
            labelPriceTitle = new Label();
            lblPrice = new Label();
            groupBox3 = new GroupBox();
            chkShip = new CheckBox();
            chkPod = new CheckBox();
            labelSumTitle = new Label();
            lblSum = new Label();
            btCalc = new Button();
            btExit = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(labelW);
            groupBox1.Controls.Add(txtW);
            groupBox1.Controls.Add(labelWUnit);
            groupBox1.Controls.Add(labelH);
            groupBox1.Controls.Add(txtH);
            groupBox1.Controls.Add(labelHUnit);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(200, 110);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Розмір вікна:";
            // 
            // labelW
            // 
            labelW.AutoSize = true;
            labelW.Location = new Point(10, 28);
            labelW.Name = "labelW";
            labelW.Size = new Size(71, 20);
            labelW.TabIndex = 0;
            labelW.Text = "Ширина:";
            // 
            // txtW
            // 
            txtW.Location = new Point(80, 25);
            txtW.Name = "txtW";
            txtW.Size = new Size(80, 26);
            txtW.TabIndex = 1;
            // 
            // labelWUnit
            // 
            labelWUnit.AutoSize = true;
            labelWUnit.Location = new Point(165, 28);
            labelWUnit.Name = "labelWUnit";
            labelWUnit.Size = new Size(28, 20);
            labelWUnit.TabIndex = 2;
            labelWUnit.Text = "см";
            // 
            // labelH
            // 
            labelH.AutoSize = true;
            labelH.Location = new Point(10, 65);
            labelH.Name = "labelH";
            labelH.Size = new Size(68, 20);
            labelH.TabIndex = 3;
            labelH.Text = "Висота:";
            // 
            // txtH
            // 
            txtH.Location = new Point(80, 62);
            txtH.Name = "txtH";
            txtH.Size = new Size(80, 26);
            txtH.TabIndex = 4;
            // 
            // labelHUnit
            // 
            labelHUnit.AutoSize = true;
            labelHUnit.Location = new Point(165, 65);
            labelHUnit.Name = "labelHUnit";
            labelHUnit.Size = new Size(28, 20);
            labelHUnit.TabIndex = 5;
            labelHUnit.Text = "см";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(rbt1);
            groupBox2.Controls.Add(rbt2);
            groupBox2.Controls.Add(rbt3);
            groupBox2.Controls.Add(labelPriceTitle);
            groupBox2.Controls.Add(lblPrice);
            groupBox2.Location = new Point(225, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(215, 165);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Склопакет:";
            // 
            // rbt1
            // 
            rbt1.AutoSize = true;
            rbt1.Checked = true;
            rbt1.Location = new Point(10, 28);
            rbt1.Name = "rbt1";
            rbt1.Size = new Size(141, 24);
            rbt1.TabIndex = 0;
            rbt1.TabStop = true;
            rbt1.Text = "Однокамерний";
            rbt1.UseVisualStyleBackColor = true;
            rbt1.CheckedChanged += rbt1_CheckedChanged;
            // 
            // rbt2
            // 
            rbt2.AutoSize = true;
            rbt2.Location = new Point(10, 58);
            rbt2.Name = "rbt2";
            rbt2.Size = new Size(130, 24);
            rbt2.TabIndex = 1;
            rbt2.Text = "Двокамерний";
            rbt2.UseVisualStyleBackColor = true;
            rbt2.CheckedChanged += rbt2_CheckedChanged;
            // 
            // rbt3
            // 
            rbt3.AutoSize = true;
            rbt3.Location = new Point(10, 88);
            rbt3.Name = "rbt3";
            rbt3.Size = new Size(174, 24);
            rbt3.TabIndex = 2;
            rbt3.Text = "Енергозберігаючий";
            rbt3.UseVisualStyleBackColor = true;
            rbt3.CheckedChanged += rbt3_CheckedChanged;
            // 
            // labelPriceTitle
            // 
            labelPriceTitle.AutoSize = true;
            labelPriceTitle.Location = new Point(10, 128);
            labelPriceTitle.Name = "labelPriceTitle";
            labelPriceTitle.Size = new Size(107, 20);
            labelPriceTitle.TabIndex = 3;
            labelPriceTitle.Text = "Ціна за кв. м:";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(123, 128);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(69, 20);
            lblPrice.TabIndex = 4;
            lblPrice.Text = "350 грн.";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(chkShip);
            groupBox3.Controls.Add(chkPod);
            groupBox3.Location = new Point(12, 135);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(200, 120);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            // 
            // chkShip
            // 
            chkShip.AutoSize = true;
            chkShip.Checked = true;
            chkShip.CheckState = CheckState.Checked;
            chkShip.Location = new Point(10, 20);
            chkShip.Name = "chkShip";
            chkShip.Size = new Size(101, 24);
            chkShip.TabIndex = 0;
            chkShip.Text = "Доставка";
            chkShip.UseVisualStyleBackColor = true;
            // 
            // chkPod
            // 
            chkPod.Checked = true;
            chkPod.CheckState = CheckState.Checked;
            chkPod.Location = new Point(10, 50);
            chkPod.Name = "chkPod";
            chkPod.Size = new Size(175, 64);
            chkPod.TabIndex = 1;
            chkPod.Text = "Підвіконня\r\n(200 грн. за м)";
            chkPod.UseVisualStyleBackColor = true;
            // 
            // labelSumTitle
            // 
            labelSumTitle.AutoSize = true;
            labelSumTitle.Location = new Point(225, 190);
            labelSumTitle.Name = "labelSumTitle";
            labelSumTitle.Size = new Size(80, 20);
            labelSumTitle.TabIndex = 3;
            labelSumTitle.Text = "Вартість:";
            // 
            // lblSum
            // 
            lblSum.AutoSize = true;
            lblSum.Location = new Point(305, 190);
            lblSum.Name = "lblSum";
            lblSum.Size = new Size(18, 20);
            lblSum.TabIndex = 4;
            lblSum.Text = "_";
            // 
            // btCalc
            // 
            btCalc.Location = new Point(225, 220);
            btCalc.Name = "btCalc";
            btCalc.Size = new Size(117, 35);
            btCalc.TabIndex = 5;
            btCalc.Text = "Розрахунок";
            btCalc.UseVisualStyleBackColor = true;
            btCalc.Click += btCalc_Click;
            // 
            // btExit
            // 
            btExit.Location = new Point(348, 220);
            btExit.Name = "btExit";
            btExit.Size = new Size(90, 35);
            btExit.TabIndex = 6;
            btExit.Text = "Вихід";
            btExit.UseVisualStyleBackColor = true;
            btExit.Click += btExit_Click;
            // 
            // frmWindow
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(456, 275);
            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            Controls.Add(groupBox3);
            Controls.Add(labelSumTitle);
            Controls.Add(lblSum);
            Controls.Add(btCalc);
            Controls.Add(btExit);
            Font = new Font("Microsoft Sans Serif", 12F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmWindow";
            Text = "Склопакет";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label labelW;
        private System.Windows.Forms.TextBox txtW;
        private System.Windows.Forms.Label labelWUnit;
        private System.Windows.Forms.Label labelH;
        private System.Windows.Forms.TextBox txtH;
        private System.Windows.Forms.Label labelHUnit;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rbt1;
        private System.Windows.Forms.RadioButton rbt2;
        private System.Windows.Forms.RadioButton rbt3;
        private System.Windows.Forms.Label labelPriceTitle;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.CheckBox chkShip;
        private System.Windows.Forms.CheckBox chkPod;
        private System.Windows.Forms.Label labelSumTitle;
        private System.Windows.Forms.Label lblSum;
        private System.Windows.Forms.Button btCalc;
        private System.Windows.Forms.Button btExit;
    }
}