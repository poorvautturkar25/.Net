// 1. Create a simple winform application with example ( desktop level work )

namespace SimpleCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                int num1 = Convert.ToInt32(txtNum1.Text);
                int num2 = Convert.ToInt32(txtNum2.Text);

                int sum = num1 + num2;
                lblResult.Text = "Result: " + sum;
            }
            catch
            {
                MessageBox.Show("Please enter valid numbers");
            }
        }


    }
}
