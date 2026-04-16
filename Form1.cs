using System.Data;

namespace Basic_Calculator
{

    public partial class Casio : Form
    {

        private string currentCalculation = " ";

        public Casio()
        {
            InitializeComponent();
        }

        private void button_Click(object sender, EventArgs e)
        {
            //will add the number/operator to string
            currentCalculation += (sender as Button).Text;

            //Will display the currrent calculation to the user
            textBoxOutput.Text = currentCalculation;

        }

        private void button_Equals_Click(object sender, EventArgs e)
        {
            string formattedCalculation = currentCalculation.ToString().Replace("X", "*");

            try
            {
                textBoxOutput.Text = new DataTable().Compute(formattedCalculation, null).ToString();
                currentCalculation = textBoxOutput.Text;
            }
            catch (Exception ex)
            {
                textBoxOutput.Text = "0";
                currentCalculation = "";
            }

        }

        private void button_Clear_Click(object sender, EventArgs e)
        {
            //Reset calculations and empty the output box
            textBoxOutput.Text = "0";
            currentCalculation = "";

        }

        private void button_ClearEntry_Click(object sender, EventArgs e)
        {
            // If the calculation is not empty, remove the last number/operator entered
            if (currentCalculation.Length > 0)
            {
                currentCalculation = currentCalculation.Remove(currentCalculation.Length - 1, 1);
            }

            // Re-display the calculation onto the screen
            textBoxOutput.Text = currentCalculation;
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button19_Click(object sender, EventArgs e)
        {

        }

        private void textBoxOutput_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
