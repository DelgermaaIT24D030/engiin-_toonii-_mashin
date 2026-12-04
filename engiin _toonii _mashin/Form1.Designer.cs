namespace engiin__toonii__mashin
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            label1 = new Label();
            txtNum1 = new TextBox();
            txtOp = new ComboBox();
            txtNum2 = new TextBox();
            btnCalculate = new Button();
            lblResult = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(193, 9);
            label1.Name = "label1";
            label1.Size = new Size(288, 38);
            label1.TabIndex = 0;
            label1.Text = "Энгийн тооны машин";
            // 
            // txtNum1
            // 
            txtNum1.Location = new Point(235, 65);
            txtNum1.Name = "txtNum1";
            txtNum1.Size = new Size(125, 27);
            txtNum1.TabIndex = 1;
            txtNum1.TextAlign = HorizontalAlignment.Center;
            // 
            // txtOp
            // 
            txtOp.FormattingEnabled = true;
            txtOp.Items.AddRange(new object[] { "+", "-", "*", "/" });
            txtOp.Location = new Point(221, 118);
            txtOp.Name = "txtOp";
            txtOp.Size = new Size(151, 28);
            txtOp.TabIndex = 2;
            // 
            // txtNum2
            // 
            txtNum2.Location = new Point(235, 176);
            txtNum2.Name = "txtNum2";
            txtNum2.Size = new Size(125, 27);
            txtNum2.TabIndex = 3;
            txtNum2.TextAlign = HorizontalAlignment.Center;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(235, 226);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(125, 29);
            btnCalculate.TabIndex = 4;
            btnCalculate.Text = "calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblResult.Location = new Point(269, 292);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(76, 31);
            lblResult.TabIndex = 5;
            lblResult.Text = "";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblResult);
            Controls.Add(btnCalculate);
            Controls.Add(txtNum2);
            Controls.Add(txtOp);
            Controls.Add(txtNum1);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtNum1;
        private ComboBox txtOp;
        private TextBox txtNum2;
        private Button btnCalculate;
        private Label lblResult;
    }
}