namespace CalculatorApplication
{
    public partial class FrmCalculator : Form
    {
        private CalculatorClass cal;
        private double num1;
        private double num2;
        public FrmCalculator()
        {
            InitializeComponent();
            cal = new CalculatorClass();

            cbOperator.Items.Add("+");
            cbOperator.Items.Add("-");
            cbOperator.Items.Add("*");
            cbOperator.Items.Add("/");
        }


        private void btnEqual_Click(object sender, EventArgs e)
        {

            if (double.TryParse(txtBoxInput1.Text, out num1) && double.TryParse(txtBoxInput2.Text, out num2))
            {
                string selectedOperator = cbOperator.SelectedItem.ToString();

                switch (selectedOperator)
                {
                    case "+":
                        cal.CalculateEvent += new Formula<double>(cal.GetSum);
                        lblDisplayTotal.Text = cal.GetSum(num1, num2).ToString();
                        cal.CalculateEvent -= new Formula<double>(cal.GetSum);
                        break;
                    case "-":
                        cal.CalculateEvent += new Formula<double>(cal.GetDifference);
                        lblDisplayTotal.Text = cal.GetDifference(num1, num2).ToString();
                        cal.CalculateEvent -= new Formula<double>(cal.GetDifference);
                        break;
                    case "*":
                        cal.CalculateEvent += new Formula<double>(cal.GetProduct);
                        lblDisplayTotal.Text = cal.GetProduct(num1, num2).ToString();
                        cal.CalculateEvent -= new Formula<double>(cal.GetProduct);
                        break;
                    case "/":
                        try
                        {
                            cal.CalculateEvent += new Formula<double>(cal.GetQuotient);
                            lblDisplayTotal.Text = cal.GetQuotient(num1, num2).ToString();
                            cal.CalculateEvent -= new Formula<double>(cal.GetQuotient);
                        }
                        catch (DivideByZeroException ex)
                        {
                            MessageBox.Show(ex.Message);
                            return;
                        }
                        break;
                }
            }
            else
            {
                MessageBox.Show("Please enter valid numbers.");
            }
        }

    }
}
