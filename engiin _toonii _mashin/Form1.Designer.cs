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
            menuStrip1 = new MenuStrip();
            menuStrip2 = new MenuStrip();
            тухайToolStripMenuItem = new ToolStripMenuItem();
            гарахToolStripMenuItem = new ToolStripMenuItem();
            menuStrip2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(165, 40);
            label1.Name = "label1";
            label1.Size = new Size(314, 38);
            label1.TabIndex = 0;
            label1.Text = "Энгийн тооны машин";
            // 
            // txtNum1
            // 
            txtNum1.Location = new Point(235, 97);
            txtNum1.Name = "txtNum1";
            txtNum1.Size = new Size(125, 27);
            txtNum1.TabIndex = 1;
            txtNum1.TextAlign = HorizontalAlignment.Center;
            // 
            // txtOp
            // 
            txtOp.FormattingEnabled = true;
            txtOp.Items.AddRange(new object[] { "+", "-", "*", "/" });
            txtOp.Location = new Point(220, 153);
            txtOp.Name = "txtOp";
            txtOp.Size = new Size(151, 28);
            txtOp.TabIndex = 2;
            // 
            // txtNum2
            // 
            txtNum2.Location = new Point(235, 200);
            txtNum2.Name = "txtNum2";
            txtNum2.Size = new Size(125, 27);
            txtNum2.TabIndex = 3;
            txtNum2.TextAlign = HorizontalAlignment.Center;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(235, 245);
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
            lblResult.Size = new Size(0, 31);
            lblResult.TabIndex = 5;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Location = new Point(0, 28);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(607, 24);
            menuStrip1.TabIndex = 6;
            menuStrip1.Text = "menuStrip1";
            // 
            // menuStrip2
            // 
            menuStrip2.ImageScalingSize = new Size(20, 20);
            menuStrip2.Items.AddRange(new ToolStripItem[] { тухайToolStripMenuItem, гарахToolStripMenuItem });
            menuStrip2.Location = new Point(0, 0);
            menuStrip2.Name = "menuStrip2";
            menuStrip2.Size = new Size(607, 28);
            menuStrip2.TabIndex = 7;
            menuStrip2.Text = "menuStrip2";
            // 
            // тухайToolStripMenuItem
            // 
            тухайToolStripMenuItem.Name = "тухайToolStripMenuItem";
            тухайToolStripMenuItem.Size = new Size(62, 24);
            тухайToolStripMenuItem.Text = "Тухай";
            тухайToolStripMenuItem.Click += тухайToolStripMenuItem_Click;
            // 
            // гарахToolStripMenuItem
            // 
            гарахToolStripMenuItem.Name = "гарахToolStripMenuItem";
            гарахToolStripMenuItem.Size = new Size(62, 24);
            гарахToolStripMenuItem.Text = "Гарах";
            гарахToolStripMenuItem.Click += гарахToolStripMenuItem_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(607, 342);
            Controls.Add(lblResult);
            Controls.Add(btnCalculate);
            Controls.Add(txtNum2);
            Controls.Add(txtOp);
            Controls.Add(txtNum1);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            Controls.Add(menuStrip2);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            menuStrip2.ResumeLayout(false);
            menuStrip2.PerformLayout();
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
        private MenuStrip menuStrip1;
        private MenuStrip menuStrip2;
        private ToolStripMenuItem тухайToolStripMenuItem;
        private ToolStripMenuItem гарахToolStripMenuItem;
    }
}