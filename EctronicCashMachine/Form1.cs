namespace EctronicCashMachine
{
    public partial class ATMForm : Form
    {
        //creating customer account for atm
        private List<Account> accounts = new List<Account>();
        //stores logged in accounts
        private Account loggedAccount;

        //counts incorrect pin attempts
        private int failedAttempts = 0;

        public ATMForm()
        {
            InitializeComponent();
        }

        private void ATMForm_Load(object sender, EventArgs e)
        {
            accounts.Add(new Account("Ronaldo", "0007", 500m, "No transaction yet"));
            accounts.Add(new Account("Messi", "0010", 150m, "No transaction yet"));
            accounts.Add(new Account("Neymar", "0011", 450m, "No transaction yet"));

        }
        //diplay the numbers in the textbox (txtPin)
        private void btn0_Click(object sender, EventArgs e)
        {
            txtPin.Text += "0";
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            txtPin.Text += "1";
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            txtPin.Text += "2";
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            txtPin.Text += "3";
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            txtPin.Text += "4";
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            txtPin.Text += "5";
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            txtPin.Text += "6";
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            txtPin.Text += "7";
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            txtPin.Text += "8";
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            txtPin.Text += "9";
        }

        //button to clear the pin in the textbox
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtPin.Clear();
        }

        //button to confirm if the pin is correct or not
        private void btnAccept_Click(object sender, EventArgs e)
        {
            if (txtPin.Text.Length == 4)
            {
                foreach (Account account in accounts)
                {
                    if (txtPin.Text == account.Pin)
                    {
                        loggedAccount = account;
                        lblOutput.Text = "Welcome " + loggedAccount.AccountHolder + " how can we help you?";
                        txtPin.Clear();
                        return;
                    }
                }
                failedAttempts++;
                if (failedAttempts >= 3)
                {
                    lblOutput.Text = "Account locked. Too many failed attempts.";
                }
                else
                {
                    int attemptsLeft = 3 - failedAttempts;
                    lblOutput.Text = "Incorrect PIN. Please try again. You have " + attemptsLeft + " attempts left.";
                    txtPin.Clear();
                }
            }
            else
            {
                lblOutput.Text = "Please enter a 4-digit PIN.";
            }
        }
    }
}
