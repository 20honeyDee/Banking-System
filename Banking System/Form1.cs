namespace Banking_System
{
    public partial class Form1 : Form
    {
        //declare a list to hold the bank account information
        List<BankAccountsApp> GridInformation = new();

        public Form1()
        {
            InitializeComponent();

        }

        private void btnCreateOwner_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBoxOwner.Text))
            {
                //show this message if the owner name is empty or whitespace
                MessageBox.Show("Please enter a valid owner name.");
                return;
            }
            else
            {
                //check if the owner already exists
                int ownerCount = GridInformation.Count(GridInformation => GridInformation.Owner == txtBoxOwner.Text);
                if (ownerCount > 0)
                {
                    MessageBox.Show(txtBoxOwner.Text + " already exists");
                    return;
                }
                else
                {
                    BankAccountsApp bankAccount = new BankAccountsApp(txtBoxOwner.Text);
                    GridInformation.Add(bankAccount);
                    RefreshGrid();
                    txtBoxOwner.Clear();
                }
            }

        }

        //refresh the grid
        private void RefreshGrid()
        {
            bankOwnerInfo.DataSource = null;
            bankOwnerInfo.DataSource = GridInformation;
        }
      
        //Header / title of the Application
        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {
            welcomelbl.Text = "Welcome to the Banking System";
        }

        private void btnDeposit_Click(object sender, EventArgs e)
        {
            if (bankOwnerInfo.SelectedRows.Count == 1)
            {
                BankAccountsApp selectedBankAccount = bankOwnerInfo.SelectedRows[0].DataBoundItem as BankAccountsApp;
                
                string message = selectedBankAccount.Deposit(Amount.Value);
                RefreshGrid();
                Amount.Value = 0;
                MessageBox.Show(message);
            }
            
        }

        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            if (bankOwnerInfo.SelectedRows.Count == 1)
            {
                BankAccountsApp selectedBankAccount = bankOwnerInfo.SelectedRows[0].DataBoundItem as BankAccountsApp;
                
                string message = selectedBankAccount.Withdraw(Amount.Value);
                RefreshGrid();
                Amount.Value = 0;
                MessageBox.Show(message);
            }
        }
    }
}
