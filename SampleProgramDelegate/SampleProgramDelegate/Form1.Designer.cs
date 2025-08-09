namespace SampleProgramDelegate
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            BtnCompute = new Button();
            IntNum1 = new TextBox();
            IntNum2 = new TextBox();
            BtnEwanko = new Button();
            txtString = new TextBox();
            SuspendLayout();
            // 
            // BtnCompute
            // 
            BtnCompute.Font = new Font("Showcard Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BtnCompute.Image = (Image)resources.GetObject("BtnCompute.Image");
            BtnCompute.Location = new Point(12, 143);
            BtnCompute.Name = "BtnCompute";
            BtnCompute.Size = new Size(280, 218);
            BtnCompute.TabIndex = 0;
            BtnCompute.Text = "pindutin";
            BtnCompute.UseVisualStyleBackColor = true;
            BtnCompute.Click += BtnCompute_Click;
            // 
            // IntNum1
            // 
            IntNum1.Font = new Font("Showcard Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            IntNum1.Location = new Point(12, 20);
            IntNum1.Multiline = true;
            IntNum1.Name = "IntNum1";
            IntNum1.Size = new Size(167, 47);
            IntNum1.TabIndex = 1;
            // 
            // IntNum2
            // 
            IntNum2.Font = new Font("Showcard Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            IntNum2.Location = new Point(12, 90);
            IntNum2.Multiline = true;
            IntNum2.Name = "IntNum2";
            IntNum2.Size = new Size(167, 47);
            IntNum2.TabIndex = 1;
            // 
            // BtnEwanko
            // 
            BtnEwanko.Font = new Font("Showcard Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BtnEwanko.Image = (Image)resources.GetObject("BtnEwanko.Image");
            BtnEwanko.Location = new Point(310, 143);
            BtnEwanko.Name = "BtnEwanko";
            BtnEwanko.Size = new Size(280, 218);
            BtnEwanko.TabIndex = 0;
            BtnEwanko.Text = "ARAWWW KUU";
            BtnEwanko.UseVisualStyleBackColor = true;
            BtnEwanko.Click += BtnEwanko_Click;
            // 
            // txtString
            // 
            txtString.Font = new Font("Showcard Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtString.Location = new Point(310, 21);
            txtString.Multiline = true;
            txtString.Name = "txtString";
            txtString.Size = new Size(280, 46);
            txtString.TabIndex = 2;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtString);
            Controls.Add(IntNum2);
            Controls.Add(IntNum1);
            Controls.Add(BtnEwanko);
            Controls.Add(BtnCompute);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BtnCompute;
        private TextBox IntNum1;
        private TextBox IntNum2;
        private Button BtnEwanko;
        private TextBox txtString;
    }
}
