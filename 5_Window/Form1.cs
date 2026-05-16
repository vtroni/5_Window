namespace _5_Window
{
    public partial class frmWindow : Form
    {
        public frmWindow()
        {
            InitializeComponent();
        }

        private void rbt1_CheckedChanged(object sender, EventArgs e)
        {
            lblPrice.Text = "350 грн.";
        }

        private void rbt2_CheckedChanged(object sender, EventArgs e)
        {
            lblPrice.Text = "400 грн.";
        }

        private void rbt3_CheckedChanged(object sender, EventArgs e)
        {
            lblPrice.Text = "450 грн.";
        }

        private void btCalc_Click(object sender, EventArgs e)
        {
            double shr, vys, S, S1, pod, SumStek = 0, Sum = 0;
            shr = double.Parse(txtW.Text);
            vys = double.Parse(txtH.Text);
            S = vys * shr;
            S1 = S * 0.0001;
            pod = shr / 100 * 200;

            if (rbt1.Checked == true)
            { SumStek = 350; }
            if (rbt2.Checked == true)
            { SumStek = 400; }
            if (rbt3.Checked == true)
            { SumStek = 450; }
            Sum = S1 * SumStek;

            if (chkShip.Checked == true)
            { Sum = Sum + 100; }
            if (chkPod.Checked == true)
            { Sum = Sum + pod; }

            lblSum.Text = Sum.ToString();
        }

        private void btExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}