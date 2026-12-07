using System;
using System.Windows.Forms;
namespace engiin__toonii__mashin
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            if (txtOp.Items.Count > 0)
            {
                txtOp.SelectedIndex = 0;
            }
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {

            if (!double.TryParse(txtNum1.Text, out double too1) ||
                !double.TryParse(txtNum2.Text, out double too2))
            {
                MessageBox.Show("Хоёр талбарт зөвхөн тоо оруулна уу!");
                return;
            }


            string uildel = txtOp.Text;
            double hariu = 0;

            if (uildel == "+")
            {
                hariu = too1 + too2;
            }
            else if (uildel == "-")
            {
                hariu = too1 - too2;
            }
            else if (uildel == "*")
            {
                hariu = too1 * too2;
            }
            else if (uildel == "/")
            {
                if (too2 == 0)
                {
                    MessageBox.Show("0-д хуваах боломжгүй!");
                    return;
                }
                hariu = too1 / too2;
            }
            else
            {
                MessageBox.Show("Үйлдлийн тэмдэг сонгоно уу!");
                return;
            }


            lblResult.Text = hariu.ToString();
        }

        private void тухайToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
        "Энгийн тооны машин\nХувилбар: 1.0\nЗохиогч: Б.Дэлгэрмаа (M.IT24D030)",
        "Программын тухай",
        MessageBoxButtons.OK,
        MessageBoxIcon.Information
        );
        }

        private void гарахToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}