namespace WinFormsApp1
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
            lblCoffee = new Label();
            lblEggs = new Label();
            lblBacon = new Label();
            lblToast = new Label();
            lblJuice = new Label();
            btnStart = new Button();
            SuspendLayout();
            // 
            // lblCoffee
            // 
            lblCoffee.AutoSize = true;
            lblCoffee.Location = new Point(12, 67);
            lblCoffee.Name = "lblCoffee";
            lblCoffee.Size = new Size(38, 15);
            lblCoffee.TabIndex = 0;
            lblCoffee.Text = "label1";
            lblCoffee.Click += label1_Click;
            // 
            // lblEggs
            // 
            lblEggs.AutoSize = true;
            lblEggs.Location = new Point(189, 67);
            lblEggs.Name = "lblEggs";
            lblEggs.Size = new Size(38, 15);
            lblEggs.TabIndex = 1;
            lblEggs.Text = "label2";
            lblEggs.Click += label2_Click;
            // 
            // lblBacon
            // 
            lblBacon.AutoSize = true;
            lblBacon.Location = new Point(381, 67);
            lblBacon.Name = "lblBacon";
            lblBacon.Size = new Size(38, 15);
            lblBacon.TabIndex = 2;
            lblBacon.Text = "label3";
            // 
            // lblToast
            // 
            lblToast.AutoSize = true;
            lblToast.Location = new Point(552, 67);
            lblToast.Name = "lblToast";
            lblToast.Size = new Size(38, 15);
            lblToast.TabIndex = 3;
            lblToast.Text = "label4";
            // 
            // lblJuice
            // 
            lblJuice.AutoSize = true;
            lblJuice.Location = new Point(750, 67);
            lblJuice.Name = "lblJuice";
            lblJuice.Size = new Size(38, 15);
            lblJuice.TabIndex = 4;
            lblJuice.Text = "label5";
            // 
            // btnStart
            // 
            btnStart.Location = new Point(12, 5);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(776, 38);
            btnStart.TabIndex = 5;
            btnStart.Text = "Почати";
            btnStart.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnStart);
            Controls.Add(lblJuice);
            Controls.Add(lblToast);
            Controls.Add(lblBacon);
            Controls.Add(lblEggs);
            Controls.Add(lblCoffee);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCoffee;
        private Label lblEggs;
        private Label lblBacon;
        private Label lblToast;
        private Label lblJuice;
        private Button btnStart;
    }
}
