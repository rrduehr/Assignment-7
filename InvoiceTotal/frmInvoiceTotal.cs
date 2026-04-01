namespace InvoiceTotal
{
    public partial class frmInvoiceTotal : Form
    {
        public frmInvoiceTotal()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try { // Added Try to set up catch, runs normally
                if (txtSubtotal.Text == "") {
                    MessageBox.Show("Subtotal is a required field.", "Entry Error"); // Entry error handler.
                    return; // Ends immediately
                }

                decimal subtotal = Decimal.Parse(txtSubtotal.Text);

                if (subtotal <= 0 || subtotal >= 10000) { // Range Validation. Also I'm tired of the examples putting { on seperate lines.
                    MessageBox.Show("Subtotal must be greater than 0 and less than 10,000.", "Entry Error");
                    return;
                }

                decimal discountPct = .25m;
                decimal discountAmt = Math.Round(subtotal * discountPct, 2);
                decimal invoiceTotal = Math.Round(subtotal - discountAmt, 2);

                txtDiscountPct.Text = discountPct.ToString("p1");
                txtDiscountAmt.Text = discountAmt.ToString("c");
                txtTotal.Text = invoiceTotal.ToString("c");
            }
            catch (Exception ex) { // Added Catch to throw errors
                MessageBox.Show(ex.Message, "Error");
            }

            txtSubtotal.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}