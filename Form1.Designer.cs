using System;
using System.Drawing;
using System.Windows.Forms;

namespace CafeOrderApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private TabControl tabControl1;
        private TabPage tabPageCoffee;
        private TabPage tabPageCakes;
        private FlowLayoutPanel flowLayoutPanelButtons;
        private Button btnOrder, btnCancel, btnExit;

        // Списки для зручного доступу до даних при розрахунку
        private List<ProductControls> coffeeItems = new List<ProductControls>();
        private List<ProductControls> cakeItems = new List<ProductControls>();

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl1 = new TabControl();
            this.tabPageCoffee = new TabPage();
            this.tabPageCakes = new TabPage();
            this.flowLayoutPanelButtons = new FlowLayoutPanel();
            this.btnOrder = new Button();
            this.btnCancel = new Button();
            this.btnExit = new Button();

            this.SuspendLayout();

            // TabControl
            this.tabControl1.Dock = DockStyle.Top;
            this.tabControl1.Height = 250;
            this.tabControl1.Controls.Add(this.tabPageCoffee);
            this.tabControl1.Controls.Add(this.tabPageCakes);

            // Налаштування вкладок
            ConfigureTabPage(this.tabPageCoffee, "Кава", new[] { "Еспресо", "Капучино", "Лате" }, coffeeItems);
            ConfigureTabPage(this.tabPageCakes, "Тістечка", new[] { "Наполеон", "Еклер", "Чізкейк" }, cakeItems);

            // FlowLayoutPanel для кнопок
            this.flowLayoutPanelButtons.Dock = DockStyle.Bottom;
            this.flowLayoutPanelButtons.Height = 60;
            this.flowLayoutPanelButtons.FlowDirection = FlowDirection.LeftToRight;
            this.flowLayoutPanelButtons.Padding = new Padding(10);

            // Кнопки
            this.btnOrder.Text = "Замовити";
            this.btnOrder.Size = new Size(100, 35);
            this.btnOrder.Click += btnOrder_Click;

            this.btnCancel.Text = "Відмінити";
            this.btnCancel.Size = new Size(100, 35);
            this.btnCancel.Click += btnCancel_Click;

            this.btnExit.Text = "Вихід";
            this.btnExit.Size = new Size(100, 35);
            this.btnExit.Click += btnExit_Click;

            this.flowLayoutPanelButtons.Controls.AddRange(new Control[] { btnOrder, btnCancel, btnExit });

            // Form1
            this.ClientSize = new Size(450, 320);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.flowLayoutPanelButtons);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Замовлення в кафе";

            this.ResumeLayout(false);
        }

        // Допоміжний метод для створення рядків (Назва | К-сть | Ціна)
        private void ConfigureTabPage(TabPage page, string title, string[] names, List<ProductControls> list)
        {
            page.Text = title;
            page.Padding = new Padding(10);

            for (int i = 0; i < names.Length; i++)
            {
                int yPos = 20 + (i * 40);

                Label lbl = new Label { Text = names[i], Location = new Point(10, yPos), Width = 80 };

                NumericUpDown numCount = new NumericUpDown
                {
                    Location = new Point(100, yPos),
                    Width = 50,
                    Minimum = 0,
                    Maximum = 50
                };

                NumericUpDown numPrice = new NumericUpDown
                {
                    Location = new Point(170, yPos),
                    Width = 80, // Збільшено ширину, щоб бачити цифри!
                    Minimum = 0,
                    Maximum = 1000,
                    DecimalPlaces = 2
                };

                Label lblValuta = new Label { Text = "грн", Location = new Point(255, yPos), Width = 40 };

                page.Controls.AddRange(new Control[] { lbl, numCount, numPrice, lblValuta });
                list.Add(new ProductControls { Name = names[i], Count = numCount, Price = numPrice });
            }
        }

        // Клас для зберігання посилань на контрол
        private class ProductControls
        {
            public string Name { get; set; }
            public NumericUpDown Count { get; set; }
            public NumericUpDown Price { get; set; }
        }
    }
}