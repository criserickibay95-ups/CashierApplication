using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ItemNamespace;

namespace CashierApplication
{
    public partial class frmPurchaseDiscountedItem : Form
    {
        private DiscountedItem discountedItem;
        public frmPurchaseDiscountedItem()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text;
            double price = Convert.ToDouble(textBox2.Text);
            int quantity = Convert.ToInt32(textBox4.Text);
            double discount = Convert.ToDouble(textBox3.Text);

            discountedItem = new DiscountedItem(name, price, quantity, discount);

            double totalAmount = discountedItem.GetTotalPrice();

            label5.Text = totalAmount.ToString("0.00");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            double payment = Convert.ToDouble(textBox5.Text);

            discountedItem.SetPayment(payment);

            label10.Text = discountedItem.GetChange().ToString("0.00");

        }


    }
}
