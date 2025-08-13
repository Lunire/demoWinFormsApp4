namespace WinFormsApp1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            tabControl1 = new TabControl();
            buy_tab = new TabPage();
            search_btn = new Button();
            name_cus_combo = new ComboBox();
            cus_txb = new TextBox();
            label8 = new Label();
            label7 = new Label();
            buy_btn = new Button();
            type_combo = new ComboBox();
            num_numeric = new NumericUpDown();
            price_txb = new TextBox();
            name_txb = new TextBox();
            id_txb = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            buy_dgv = new DataGridView();
            report_tab = new TabPage();
            sum_txb = new TextBox();
            label6 = new Label();
            report_dgv = new DataGridView();
            report_date = new DateTimePicker();
            buy_bindingSource = new BindingSource(components);
            report_bindingSource = new BindingSource(components);
            tabControl1.SuspendLayout();
            buy_tab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)num_numeric).BeginInit();
            ((System.ComponentModel.ISupportInitialize)buy_dgv).BeginInit();
            report_tab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)report_dgv).BeginInit();
            ((System.ComponentModel.ISupportInitialize)buy_bindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)report_bindingSource).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(buy_tab);
            tabControl1.Controls.Add(report_tab);
            tabControl1.Location = new Point(1, -2);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(799, 568);
            tabControl1.TabIndex = 0;
            // 
            // buy_tab
            // 
            buy_tab.Controls.Add(search_btn);
            buy_tab.Controls.Add(name_cus_combo);
            buy_tab.Controls.Add(cus_txb);
            buy_tab.Controls.Add(label8);
            buy_tab.Controls.Add(label7);
            buy_tab.Controls.Add(buy_btn);
            buy_tab.Controls.Add(type_combo);
            buy_tab.Controls.Add(num_numeric);
            buy_tab.Controls.Add(price_txb);
            buy_tab.Controls.Add(name_txb);
            buy_tab.Controls.Add(id_txb);
            buy_tab.Controls.Add(label5);
            buy_tab.Controls.Add(label4);
            buy_tab.Controls.Add(label3);
            buy_tab.Controls.Add(label2);
            buy_tab.Controls.Add(label1);
            buy_tab.Controls.Add(buy_dgv);
            buy_tab.Location = new Point(4, 24);
            buy_tab.Name = "buy_tab";
            buy_tab.Padding = new Padding(3);
            buy_tab.Size = new Size(791, 540);
            buy_tab.TabIndex = 1;
            buy_tab.Text = "Buy";
            buy_tab.UseVisualStyleBackColor = true;
            // 
            // search_btn
            // 
            search_btn.BackColor = SystemColors.ButtonHighlight;
            search_btn.FlatStyle = FlatStyle.Popup;
            search_btn.ForeColor = SystemColors.ControlText;
            search_btn.Location = new Point(710, 308);
            search_btn.Name = "search_btn";
            search_btn.Size = new Size(75, 23);
            search_btn.TabIndex = 17;
            search_btn.Text = "Search";
            search_btn.UseVisualStyleBackColor = false;
            search_btn.Click += search_btn_Click;
            // 
            // name_cus_combo
            // 
            name_cus_combo.FormattingEnabled = true;
            name_cus_combo.Location = new Point(584, 362);
            name_cus_combo.Name = "name_cus_combo";
            name_cus_combo.Size = new Size(149, 23);
            name_cus_combo.TabIndex = 16;
            name_cus_combo.SelectedIndexChanged += name_cus_combo_SelectedIndexChanged;
            // 
            // cus_txb
            // 
            cus_txb.Location = new Point(547, 308);
            cus_txb.Name = "cus_txb";
            cus_txb.Size = new Size(162, 23);
            cus_txb.TabIndex = 15;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(477, 363);
            label8.Name = "label8";
            label8.Size = new Size(107, 17);
            label8.TabIndex = 14;
            label8.Text = "Name Customer";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(477, 309);
            label7.Name = "label7";
            label7.Size = new Size(67, 17);
            label7.TabIndex = 13;
            label7.Text = "Customer";
            // 
            // buy_btn
            // 
            buy_btn.BackColor = SystemColors.ButtonHighlight;
            buy_btn.FlatStyle = FlatStyle.Popup;
            buy_btn.ForeColor = SystemColors.ControlText;
            buy_btn.Location = new Point(592, 484);
            buy_btn.Name = "buy_btn";
            buy_btn.Size = new Size(75, 23);
            buy_btn.TabIndex = 12;
            buy_btn.Text = "Buy";
            buy_btn.UseVisualStyleBackColor = false;
            buy_btn.Click += buy_btn_Click;
            // 
            // type_combo
            // 
            type_combo.DropDownStyle = ComboBoxStyle.DropDownList;
            type_combo.FormattingEnabled = true;
            type_combo.Location = new Point(547, 45);
            type_combo.Name = "type_combo";
            type_combo.Size = new Size(174, 23);
            type_combo.TabIndex = 11;
            type_combo.SelectedIndexChanged += type_combo_SelectedIndexChanged;
            // 
            // num_numeric
            // 
            num_numeric.Location = new Point(547, 213);
            num_numeric.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            num_numeric.Name = "num_numeric";
            num_numeric.Size = new Size(120, 23);
            num_numeric.TabIndex = 10;
            num_numeric.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // price_txb
            // 
            price_txb.Location = new Point(547, 167);
            price_txb.Name = "price_txb";
            price_txb.ReadOnly = true;
            price_txb.Size = new Size(120, 23);
            price_txb.TabIndex = 9;
            // 
            // name_txb
            // 
            name_txb.Location = new Point(547, 126);
            name_txb.Name = "name_txb";
            name_txb.ReadOnly = true;
            name_txb.Size = new Size(174, 23);
            name_txb.TabIndex = 8;
            // 
            // id_txb
            // 
            id_txb.Location = new Point(547, 87);
            id_txb.Name = "id_txb";
            id_txb.ReadOnly = true;
            id_txb.Size = new Size(120, 23);
            id_txb.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(477, 213);
            label5.Name = "label5";
            label5.Size = new Size(58, 17);
            label5.TabIndex = 5;
            label5.Text = "Number";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(477, 168);
            label4.Name = "label4";
            label4.Size = new Size(38, 17);
            label4.TabIndex = 4;
            label4.Text = "Price";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(477, 127);
            label3.Name = "label3";
            label3.Size = new Size(44, 17);
            label3.TabIndex = 3;
            label3.Text = "Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(477, 88);
            label2.Name = "label2";
            label2.Size = new Size(22, 17);
            label2.TabIndex = 2;
            label2.Text = "ID";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(477, 46);
            label1.Name = "label1";
            label1.Size = new Size(37, 17);
            label1.TabIndex = 1;
            label1.Text = "Type";
            // 
            // buy_dgv
            // 
            buy_dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            buy_dgv.Location = new Point(22, 23);
            buy_dgv.Name = "buy_dgv";
            buy_dgv.RowHeadersVisible = false;
            buy_dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            buy_dgv.Size = new Size(433, 497);
            buy_dgv.TabIndex = 0;
            buy_dgv.CellClick += buy_dgv_CellContentClick;
            buy_dgv.CellContentClick += buy_dgv_CellContentClick;
            // 
            // report_tab
            // 
            report_tab.Controls.Add(sum_txb);
            report_tab.Controls.Add(label6);
            report_tab.Controls.Add(report_dgv);
            report_tab.Controls.Add(report_date);
            report_tab.Location = new Point(4, 24);
            report_tab.Name = "report_tab";
            report_tab.Padding = new Padding(3);
            report_tab.Size = new Size(791, 540);
            report_tab.TabIndex = 2;
            report_tab.Text = "Report";
            report_tab.UseVisualStyleBackColor = true;
            // 
            // sum_txb
            // 
            sum_txb.Location = new Point(529, 495);
            sum_txb.Name = "sum_txb";
            sum_txb.ReadOnly = true;
            sum_txb.Size = new Size(161, 23);
            sum_txb.TabIndex = 3;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(488, 496);
            label6.Name = "label6";
            label6.Size = new Size(35, 17);
            label6.TabIndex = 2;
            label6.Text = "Sum";
            // 
            // report_dgv
            // 
            report_dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            report_dgv.Location = new Point(91, 64);
            report_dgv.Name = "report_dgv";
            report_dgv.Size = new Size(599, 425);
            report_dgv.TabIndex = 1;
            // 
            // report_date
            // 
            report_date.Location = new Point(184, 23);
            report_date.Name = "report_date";
            report_date.Size = new Size(411, 23);
            report_date.TabIndex = 0;
            report_date.ValueChanged += report_date_ValueChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 565);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            tabControl1.ResumeLayout(false);
            buy_tab.ResumeLayout(false);
            buy_tab.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)num_numeric).EndInit();
            ((System.ComponentModel.ISupportInitialize)buy_dgv).EndInit();
            report_tab.ResumeLayout(false);
            report_tab.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)report_dgv).EndInit();
            ((System.ComponentModel.ISupportInitialize)buy_bindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)report_bindingSource).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage buy_tab;
        private TabPage report_tab;
        private TextBox id_txb;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private DataGridView buy_dgv;
        private Button buy_btn;
        private ComboBox type_combo;
        private NumericUpDown num_numeric;
        private TextBox price_txb;
        private TextBox name_txb;
        private DateTimePicker report_date;
        private DataGridView report_dgv;
        private TextBox sum_txb;
        private Label label6;
        private BindingSource buy_bindingSource;
        private Label label8;
        private Label label7;
        private Button search_btn;
        private ComboBox name_cus_combo;
        private TextBox cus_txb;
        private BindingSource report_bindingSource;
    }
}
