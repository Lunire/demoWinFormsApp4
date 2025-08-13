using System;
using WinFormsApp1.Models;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        DbShopRealContext context = new DbShopRealContext();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ShowProduct();
            ShowReport();
            ShowNameCustomer();
        }

        public void ShowProduct()
        {
            ShowTypeName();

            var product = from p in context.TbProducts
                          join t in context.ProductTypes on p.ProTypeid equals t.TypeId
                          select new
                          {
                              ID = p.ProId,
                              Name = p.ProName,
                              Price = p.ProNum,
                              Type = t.TypeName.Trim()
                          };

            buy_bindingSource.DataSource = product.ToList();
            buy_dgv.DataSource = buy_bindingSource.DataSource;
        }

        public void ShowTypeName()
        {
            var result = context.ProductTypes.OrderBy(p => p.TypeName)
                         .Select(p => new { p.TypeId, p.TypeName });

            foreach (var item in result)
            {
                type_combo.Items.Add(new ComboboxMyItem(item.TypeId, item.TypeName));
            }
        }

        public void ShowReport()
        {
            var result = (from b in context.TbBuys
                          join p in context.TbProducts on b.ProId equals p.ProId
                          join t in context.ProductTypes on p.ProTypeid equals t.TypeId
                          join c in context.TbCustomers on b.CusId equals c.CusId
                          select new
                          {
                              ID = p.ProId,
                              Name = p.ProName,
                              Type = t.TypeName.Trim(),
                              Price = p.ProNum,
                              Number = b.number,
                              Amount = (b.number * p.ProNum),
                              Date = b.Date
                          });

            report_dgv.DataSource = result.ToList();

            ShowSum();
        }

        public void ShowDateReport()
        {
            string date = report_date.Value.ToString();
            DateTime dateTime = DateTime.Parse(date);

            var result = (from b in context.TbBuys
                          join p in context.TbProducts on b.ProId equals p.ProId
                          join t in context.ProductTypes on p.ProTypeid equals t.TypeId
                          join c in context.TbCustomers on b.CusId equals c.CusId
                          where (b.Date.Year == dateTime.Year &&
                                 b.Date.Month == dateTime.Month &&
                                 b.Date.Day == dateTime.Day)
                          select new
                          {
                              ID = p.ProId,
                              Name = p.ProName,
                              Type = t.TypeName.Trim(),
                              Price = p.ProNum,
                              Number = b.number,
                              Amount = (b.number * p.ProNum),
                              Date = b.Date
                          });

            report_dgv.DataSource = result.ToList();
        }

        public void ShowSum()
        {
            int r = report_dgv.RowCount;
            int sum = 0;
            for (int i = 0; i < r; i++)
            {
                sum = sum + int.Parse(report_dgv.Rows[i].Cells["Amount"].FormattedValue.ToString());
            }
            sum_txb.Text = sum.ToString();
        }

        public void SearchCustomer(string name)
        {
            var result = (from c in context.TbCustomers
                          where (c.CusName + " " + c.CusLname).Contains(name)
                          select c.CusName.Trim() + " " + c.CusLname.Trim()).ToList();

            name_cus_combo.Items.Clear();

            if (result.Any())
            {
                foreach (var cusName in result)
                {
                    name_cus_combo.Items.Add(cusName);
                }

                name_cus_combo.SelectedIndex = 0;
            }
            else
            {
                MessageBox.Show("ไม่พบชื่อลูกค้าที่ค้นหา");
            }
        }

        public void ShowNameCustomer()
        {
            var result = context.TbCustomers
                 .OrderBy(c => c.CusName)
                 .Select(c => new
                 {
                     CusId = c.CusId,
                     FullName = c.CusName.Trim() + " " + c.CusLname.Trim()
                 }).ToList();

            name_cus_combo.Items.Clear();

            foreach (var item in result)
            {
                name_cus_combo.Items.Add(new ComboboxNameCustomer(item.CusId, item.FullName));
            }
        }

        private void buy_dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                id_txb.Text = buy_dgv.Rows[e.RowIndex].Cells["ID"].FormattedValue.ToString();
                name_txb.Text = buy_dgv.Rows[e.RowIndex].Cells["Name"].FormattedValue.ToString();
                price_txb.Text = buy_dgv.Rows[e.RowIndex].Cells["Price"].FormattedValue.ToString();
            }
        }

        private void type_combo_SelectedIndexChanged(object sender, EventArgs e)
        {
            int id = ((ComboboxMyItem)(type_combo.SelectedItem)).Value;

            var result = (from p in context.TbProducts
                          join t in context.ProductTypes
                          on p.ProTypeid equals t.TypeId
                          where p.ProTypeid == id
                          select new
                          {
                              ID = p.ProId,
                              Name = p.ProName,
                              Price = p.ProNum,
                              Type = t.TypeName.Trim()
                          });

            buy_bindingSource.DataSource = result.ToList();
            buy_dgv.DataSource = buy_bindingSource.DataSource;
        }

        private void buy_btn_Click(object sender, EventArgs e)
        {
            DateTime currentDateTime = DateTime.Now;
            TbBuy buy = new TbBuy();
            buy.ProId = int.Parse(id_txb.Text);
            buy.CusId = 2;
            buy.number = (int)num_numeric.Value;
            buy.Date = currentDateTime;
            context.TbBuys.Add(buy);
            int change = context.SaveChanges();
            if (change > 0)
                MessageBox.Show("OK");
                ShowReport();
        }

        private void report_date_ValueChanged(object sender, EventArgs e)
        {
            ShowDateReport();
        }

        private void search_btn_Click(object sender, EventArgs e)
        {
            string key = cus_txb.Text.Trim();
            if (!string.IsNullOrEmpty(key))
            {
                SearchCustomer(key);
            }
            else
            {
                MessageBox.Show("กรุณากรอกชื่อลูกค้าที่ต้องการค้นหา");
            }
        }

        private void name_cus_combo_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }
    }

    internal class ComboboxNameCustomer
    {
        public int Value { get; set; }
        public string Name { get; set; }

        public ComboboxNameCustomer(int id, string name)
        {
            Value = id;
            Name = name;
        }

        public override string ToString()
        {
            return Name;
        }
    }

    internal class ComboboxMyItem
    {
        public int Value {  get; set; }
        public string Name { get; set; }

        public ComboboxMyItem(int id, string name)
        {
            Value = id;
            Name = name;
        }

        public override string ToString()
        {
            return Name;
        }
    }
}
