using SampleProgramDelegate.classes;

namespace SampleProgramDelegate
{
    public partial class Form1 : Form
    {
        GetAnswer delegateAddition;
        DisplayOutput<String> displayOutput;
        private int num1, num2;
        private string message;
        public Form1()
        {
            InitializeComponent();
            delegateAddition = new GetAnswer(Formula.getSum);
            displayOutput = new DisplayOutput<string>(GenericDelegates.getMessage);
        }

        private void BtnCompute_Click(object sender, EventArgs e)
        {
           
            if (string.IsNullOrEmpty($"{IntNum1.Text}") && string.IsNullOrEmpty($"{IntNum2.Text}"))
            {
                MessageBox.Show("empty");
                return;
            }
            num1 = Int32.Parse(IntNum1.Text);
            num2 = Int32.Parse(IntNum2.Text);

            MessageBox.Show($"{delegateAddition(num1, num2)}");
            
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void BtnEwanko_Click(object sender, EventArgs e)
        {
            message = txtString.Text;
            MessageBox.Show(displayOutput(message));
        }
    }
}
