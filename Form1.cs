namespace Royal8BallApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            lblAnswer.Text = "Ask your question, brave one!";
        }

        private void btnAsk_Click(object sender, EventArgs e)
        {
            // Call our FortuneTeller static class to get an answer
            lblAnswer.Text = FortuneTeller.GetAnswer();
        }
    }
}