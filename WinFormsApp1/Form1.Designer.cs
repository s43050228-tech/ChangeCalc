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
            txtPrice = new TextBox();
            txtPaid = new TextBox();
            btnCalc = new Button();
            lblChange = new Label();
            lstDetail = new ListBox();
            Label1 = new Label();
            Label2 = new Label();
            btnClear = new Button();
            SuspendLayout();
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(144, 60);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(100, 23);
            txtPrice.TabIndex = 0;
            // 
            // txtPaid
            // 
            txtPaid.Location = new Point(144, 131);
            txtPaid.Name = "txtPaid";
            txtPaid.Size = new Size(100, 23);
            txtPaid.TabIndex = 1;
            // 
            // btnCalc
            // 
            btnCalc.Location = new Point(51, 200);
            btnCalc.Name = "btnCalc";
            btnCalc.Size = new Size(75, 23);
            btnCalc.TabIndex = 2;
            btnCalc.Text = "計算";
            btnCalc.UseVisualStyleBackColor = true;
            btnCalc.Click += btnCalc_Click;
            // 
            // lblChange
            // 
            lblChange.AutoSize = true;
            lblChange.Location = new Point(319, 200);
            lblChange.Name = "lblChange";
            lblChange.Size = new Size(65, 15);
            lblChange.TabIndex = 3;
            lblChange.Text = "應找：0 元";
            // 
            // lstDetail
            // 
            lstDetail.FormattingEnabled = true;
            lstDetail.Location = new Point(301, 60);
            lstDetail.Name = "lstDetail";
            lstDetail.Size = new Size(120, 94);
            lstDetail.TabIndex = 4;
            // 
            // Label1
            // 
            Label1.AutoSize = true;
            Label1.Location = new Point(51, 60);
            Label1.Name = "Label1";
            Label1.Size = new Size(55, 15);
            Label1.TabIndex = 5;
            Label1.Text = "應收金額";
            // 
            // Label2
            // 
            Label2.AutoSize = true;
            Label2.Location = new Point(51, 139);
            Label2.Name = "Label2";
            Label2.Size = new Size(55, 15);
            Label2.TabIndex = 6;
            Label2.Text = "實際金額";
            Label2.Click += label3_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(158, 200);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 23);
            btnClear.TabIndex = 7;
            btnClear.Text = "清除";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(443, 336);
            Controls.Add(btnClear);
            Controls.Add(Label2);
            Controls.Add(Label1);
            Controls.Add(lstDetail);
            Controls.Add(lblChange);
            Controls.Add(btnCalc);
            Controls.Add(txtPaid);
            Controls.Add(txtPrice);
            Name = "Form1";
            Text = "ChangeCalc";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtPrice;
        private TextBox txtPaid;
        private Button btnCalc;
        private Label lblChange;
        private ListBox lstDetail;
        private Label Label1;
        private Label Label2;
        private Button btnClear;
    }
}
