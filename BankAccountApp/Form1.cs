using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankAccountApp
{
    public partial class Form1 : Form
    {
        List<Coolass> BankAccounts = new List<Coolass>();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCreateAccount_Click(object sender, EventArgs e)
        {


            if (string.IsNullOrEmpty(txtOwner.Text))
                return;

            if (InterestRateNum.Value > 0)
                BankAccounts.Add(new SavingsAccount(txtOwner.Text, InterestRateNum.Value));
            
            else
    
                BankAccounts.Add(new Coolass(txtOwner.Text));
            

            

            RefreshGrid();
            txtOwner.Text = string.Empty;
            InterestRateNum.Value = 0;
        }
        private void RefreshGrid()
        {
            gridBKA.DataSource = null;
            gridBKA.DataSource = BankAccounts;
        }

        private void btnDepsit_Click(object sender, EventArgs e)
        {
            if (gridBKA.SelectedRows.Count == 1)
            {
                Coolass selectedBankAccount = gridBKA.SelectedRows[0].DataBoundItem as Coolass;
                string message = selectedBankAccount.Deposit(numAmount.Value);
                RefreshGrid();
                numAmount.Value = 0;
                MessageBox.Show(message);
            }
        }

        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            if (gridBKA.SelectedRows.Count == 1)
            {
                Coolass selectedBankAccount = gridBKA.SelectedRows[0].DataBoundItem as Coolass;
                string message = selectedBankAccount.Withdraw(numAmount.Value);
                RefreshGrid();
                numAmount.Value = 0;
                MessageBox.Show(message);
            }
        }
    }
}
