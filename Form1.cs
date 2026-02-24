using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace CafeOrderApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            decimal totalSum = 0;
            string receipt = "Ваше замовлення:\n\n";

            // Обробляємо і каву, і тістечка в одному циклі
            var allItems = new List<ProductControls>();
            allItems.AddRange(coffeeItems);
            allItems.AddRange(cakeItems);

            foreach (var item in allItems)
            {
                if (item.Count.Value > 0)
                {
                    decimal cost = item.Count.Value * item.Price.Value;
                    totalSum += cost;
                    receipt += $"{item.Name}: {item.Count.Value} x {item.Price.Value} = {cost} грн\n";
                }
            }

            if (totalSum > 0)
            {
                receipt += $"\n------------------\nВсього до сплати: {totalSum} грн";
                MessageBox.Show(receipt, "Чек", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Ви нічого не вибрали!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            foreach (var item in coffeeItems) { item.Count.Value = 0; item.Price.Value = 0; }
            foreach (var item in cakeItems) { item.Count.Value = 0; item.Price.Value = 0; }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}