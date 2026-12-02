using System.Diagnostics.Eventing.Reader;

namespace EctronicCashMachine
{
    public partial class ATMForm : Form
    {
        //creating customer account for atm
        private List<Account> accounts = new List<Account>();
        //stores logged in accounts
        private Account? loggedAccount;

        //counts incorrect pin attempts
        private int failedAttempts = 0;

        //stores receipt details
        private string receiptDetails = "";

        //check if customer wants receipt
        private bool receiptRequested = false;

        //TRACKS THE CURRENT ATM SCREEN
        private int currentStep = 0;

        //stores receiving accounts transfer  
        private Account? transferReceipt;

        //store transfre amount
        private decimal transferAmount;

        //stores new pin temporarily
        private string newPin = "";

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
                        lblOutput.Text = "Welcome " + loggedAccount.AccountHolder+ "\nHow can we help you?";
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
                    lblOutput.Text = "Incorrect PIN. Please try again." +"\nYou have " + attemptsLeft + " attempts left.";
                    txtPin.Clear();
                }
            }
            else
            {
                lblOutput.Text = "Please enter a 4-digit PIN.";
            }
        }

        //check balance for the logged in account
        private void btnBalance_Click(object sender, EventArgs e)
        {
            if (loggedAccount != null)
            {
                receiptDetails = "Account: " + loggedAccount.AccountHolder + "\nBalance: " + loggedAccount.Balance;

                receiptRequested = true;

                lblOutput.Text = "Your account balance is " + loggedAccount.Balance + "\nClick Receipt to generate your receipt or Log Out.";
            }
            else
            {
                lblOutput.Text = "Please log in first.";
            }
        }

        //withdraw button 
        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            if (loggedAccount != null)
            {
                currentStep = 1;
                receiptRequested = false;
                lblOutput.Text = "Enter amount to withdraw";
                txtPin.Clear();
            }
            else
            {
                lblOutput.Text = "Please log in first";
            }
        }

        //confirm withdraw new pin transfer .......
        private void btnConfirm_Click(object sender, EventArgs e)
        {
            // Check whether a customer is logged in
            if (loggedAccount != null)
            {
                if(currentStep == 2)
                {
                    loggedAccount.Pin = txtPin.Text;
                    lblOutput.Text = "PIN changed successfully!";
                    txtPin.Clear();
                    currentStep = 0;
                    return;
                }
                else if (currentStep == 3)
                {
                    lblOutput.Text = "Transfer complete!";
                    txtPin.Clear();
                    currentStep = 0;
                    return;
                }
                decimal amount;

                // Check whether the entered amount is a valid number
                if (decimal.TryParse(txtPin.Text, out amount) && amount > 0)
                {
                        // Check whether the account has enough money
                        if (amount <= loggedAccount.Balance)
                        {
                            // Deduct the withdrawal amount
                            loggedAccount.Balance -= amount;

                            // Store the last transaction
                            loggedAccount.LastTransaction = "Withdrawal: " + amount;

                            // Prepare receipt details
                            receiptDetails = "Money Marketplace ATM\n" +
                                             "Account: " + loggedAccount.AccountHolder + "\n" +
                                             "Transaction: Withdrawal\n" +
                                             "Amount: " + amount + "\n" +
                                             "Remaining Balance: " + loggedAccount.Balance;

                            // Allow the customer to request a receipt
                            receiptRequested = true;

                            lblOutput.Text = "Withdrawal successful!\n" +
                                             "Would you like a receipt? Click Receipt or Log Out.";

                            txtPin.Clear();
                    }
                    else
                    {
                        lblOutput.Text = "Insufficient funds.\n" + "Please enter a smaller amount.";
                    }
                }
                else
                {
                    lblOutput.Text = "Please enter a valid withdrawal amount.";
                }
            }
            else
            {
                lblOutput.Text = "Please log in first.";
            }
        }

        //receipt button
        private void btnReceipt_Click(object sender, EventArgs e)
        {
            if (loggedAccount != null && receiptRequested)
            {
                lblOutput.Text = "Your receipt is being processed." + "\nThank you." + receiptDetails;
                receiptRequested = false;
            }
            else
            {
                lblOutput.Text = "No receipt is currently availabe.";
            }
        }

        //BTN TRANSFER MONEY
        private void btnTransfer_Click(object sender, EventArgs e)
        {
            if (loggedAccount != null)
            {
                currentStep = 3;
                txtPin.Clear();
                lblOutput.Text = "Enter receipient Account Number: ";
            }
            else
            {
                lblOutput.Text = "Please log in first";
            }
        }

        //logout button
        private void btnLogOut_Click(object sender, EventArgs e)
        {
            loggedAccount = null;
            currentStep = 0;
            receiptRequested = false;
            receiptDetails = "";
            txtPin.Clear();
            lblOutput.Text = "Welcome to Money Marketplace." + "\nPlease enter your PIN";
        }

        //btn cancel every atm operation process
        private void btnCancel_Click(object sender, EventArgs e)
        {
            txtPin.Clear();
            receiptRequested = false;
            receiptDetails = "";
            if (loggedAccount != null)
            {
                currentStep = 0;
                lblOutput.Text = "Process Cancelled." + "\nWelcome " + loggedAccount.AccountHolder + "\nHow can l help you?";
            }
            else
            {
                currentStep = 0;
                lblOutput.Text = "Please enter your PIN.";
            }
        }

        //btn to logout your account
        private void btnLogOut_Click_1(object sender, EventArgs e)
        {
            loggedAccount = null;
            currentStep = 0;
            receiptRequested = false;
            receiptDetails = "";
            failedAttempts = 0;
            txtPin.Clear();
            lblOutput.Text = "Welcome to Money Marketplace." + "\nPlease enter your PIN.";
        }

        //btn to change pin
        private void btnChangePin_Click(object sender, EventArgs e)
        {
            if (loggedAccount != null)
            {
                currentStep = 2;
                txtPin.Clear();
                lblOutput.Text = "Enter your new 4-digit PIN: ";
            }
            else
            {
                lblOutput.Text = "Please log in first.";
            }
        }
    }
}
