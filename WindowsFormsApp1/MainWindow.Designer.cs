namespace WindowsFormsApp1
{
    partial class MainWindow
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label1 = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.сервисToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.импортИзСетиToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lb_Amount = new System.Windows.Forms.Label();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.actionsOwnedViewBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.myDataSet = new WindowsFormsApp1.MyDataSet();
            this.label2 = new System.Windows.Forms.Label();
            this.tb_Quantity = new System.Windows.Forms.TextBox();
            this.actionsInSaleTableAdapter = new WindowsFormsApp1.MyDataSetTableAdapters.ActionsInSaleTableAdapter();
            this.actionsTableAdapter = new WindowsFormsApp1.MyDataSetTableAdapters.ActionsTableAdapter();
            this.walletTableAdapter = new WindowsFormsApp1.MyDataSetTableAdapters.WalletTableAdapter();
            this.actionsOwnedViewTableAdapter = new WindowsFormsApp1.MyDataSetTableAdapters.ActionsOwnedViewTableAdapter();
            this.actionsOwnedTableAdapter = new WindowsFormsApp1.MyDataSetTableAdapters.ActionsOwnedTableAdapter();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btn_auto_buy = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btn_auto_sale = new System.Windows.Forms.Button();
            this.actionIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.companyDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.currencyDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.priceOneDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.priceTwoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.priceThreeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.priceThreeUSDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.forecastDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.forecastUSDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.actionInSaleMainViewBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.nameDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.companyDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.currencyDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.actionIDDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.quantityDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.priceDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.actionsOwnedViewBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.myDataSet)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.actionInSaleMainViewBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(27, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(94, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Акции в продаже";
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.сервисToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1103, 24);
            this.menuStrip1.TabIndex = 2;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // сервисToolStripMenuItem
            // 
            this.сервисToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.импортИзСетиToolStripMenuItem});
            this.сервисToolStripMenuItem.Name = "сервисToolStripMenuItem";
            this.сервисToolStripMenuItem.Size = new System.Drawing.Size(59, 20);
            this.сервисToolStripMenuItem.Text = "Сервис";
            // 
            // импортИзСетиToolStripMenuItem
            // 
            this.импортИзСетиToolStripMenuItem.Name = "импортИзСетиToolStripMenuItem";
            this.импортИзСетиToolStripMenuItem.Size = new System.Drawing.Size(160, 22);
            this.импортИзСетиToolStripMenuItem.Text = "Импорт из сети";
            this.импортИзСетиToolStripMenuItem.Click += new System.EventHandler(this.импортИзСетиToolStripMenuItem_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.actionIDDataGridViewTextBoxColumn,
            this.nameDataGridViewTextBoxColumn,
            this.companyDataGridViewTextBoxColumn,
            this.currencyDataGridViewTextBoxColumn,
            this.priceOneDataGridViewTextBoxColumn,
            this.priceTwoDataGridViewTextBoxColumn,
            this.priceThreeDataGridViewTextBoxColumn,
            this.priceThreeUSDDataGridViewTextBoxColumn,
            this.forecastDataGridViewTextBoxColumn,
            this.forecastUSDDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.actionInSaleMainViewBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(30, 65);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(1056, 213);
            this.dataGridView1.TabIndex = 3;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(6, 19);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(188, 34);
            this.button1.TabIndex = 4;
            this.button1.Text = "Вручную";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(6, 19);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(188, 34);
            this.button2.TabIndex = 5;
            this.button2.Text = "Вручную";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lb_Amount);
            this.groupBox1.Location = new System.Drawing.Point(578, 314);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(252, 77);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Баланс";
            // 
            // lb_Amount
            // 
            this.lb_Amount.AutoSize = true;
            this.lb_Amount.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lb_Amount.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.lb_Amount.Location = new System.Drawing.Point(35, 37);
            this.lb_Amount.Name = "lb_Amount";
            this.lb_Amount.Size = new System.Drawing.Size(70, 25);
            this.lb_Amount.TabIndex = 0;
            this.lb_Amount.Text = "label2";
            // 
            // dataGridView2
            // 
            this.dataGridView2.AutoGenerateColumns = false;
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.nameDataGridViewTextBoxColumn1,
            this.companyDataGridViewTextBoxColumn1,
            this.currencyDataGridViewTextBoxColumn1,
            this.actionIDDataGridViewTextBoxColumn1,
            this.quantityDataGridViewTextBoxColumn,
            this.priceDataGridViewTextBoxColumn});
            this.dataGridView2.DataSource = this.actionsOwnedViewBindingSource;
            this.dataGridView2.Location = new System.Drawing.Point(30, 454);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.Size = new System.Drawing.Size(1056, 309);
            this.dataGridView2.TabIndex = 7;
            // 
            // actionsOwnedViewBindingSource
            // 
            this.actionsOwnedViewBindingSource.DataMember = "ActionsOwnedView";
            this.actionsOwnedViewBindingSource.DataSource = this.myDataSet;
            // 
            // myDataSet
            // 
            this.myDataSet.DataSetName = "MyDataSet";
            this.myDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(27, 424);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(126, 13);
            this.label2.TabIndex = 8;
            this.label2.Text = "Акции в собственности";
            // 
            // tb_Quantity
            // 
            this.tb_Quantity.Location = new System.Drawing.Point(291, 334);
            this.tb_Quantity.Name = "tb_Quantity";
            this.tb_Quantity.Size = new System.Drawing.Size(209, 20);
            this.tb_Quantity.TabIndex = 9;
            // 
            // actionsInSaleTableAdapter
            // 
            this.actionsInSaleTableAdapter.ClearBeforeFill = true;
            // 
            // actionsTableAdapter
            // 
            this.actionsTableAdapter.ClearBeforeFill = true;
            // 
            // walletTableAdapter
            // 
            this.walletTableAdapter.ClearBeforeFill = true;
            // 
            // actionsOwnedViewTableAdapter
            // 
            this.actionsOwnedViewTableAdapter.ClearBeforeFill = true;
            // 
            // actionsOwnedTableAdapter
            // 
            this.actionsOwnedTableAdapter.ClearBeforeFill = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btn_auto_buy);
            this.groupBox2.Controls.Add(this.button1);
            this.groupBox2.Location = new System.Drawing.Point(30, 301);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(200, 100);
            this.groupBox2.TabIndex = 10;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Покупка";
            // 
            // btn_auto_buy
            // 
            this.btn_auto_buy.Location = new System.Drawing.Point(6, 60);
            this.btn_auto_buy.Name = "btn_auto_buy";
            this.btn_auto_buy.Size = new System.Drawing.Size(188, 34);
            this.btn_auto_buy.TabIndex = 5;
            this.btn_auto_buy.Text = "Автоматически";
            this.btn_auto_buy.UseVisualStyleBackColor = true;
            this.btn_auto_buy.Click += new System.EventHandler(this.btn_auto_buy_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btn_auto_sale);
            this.groupBox3.Controls.Add(this.button2);
            this.groupBox3.Location = new System.Drawing.Point(886, 301);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(200, 100);
            this.groupBox3.TabIndex = 11;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Продажа";
            // 
            // btn_auto_sale
            // 
            this.btn_auto_sale.Location = new System.Drawing.Point(6, 60);
            this.btn_auto_sale.Name = "btn_auto_sale";
            this.btn_auto_sale.Size = new System.Drawing.Size(188, 34);
            this.btn_auto_sale.TabIndex = 6;
            this.btn_auto_sale.Text = "Автоматически";
            this.btn_auto_sale.UseVisualStyleBackColor = true;
            this.btn_auto_sale.Click += new System.EventHandler(this.btn_auto_sale_Click);
            // 
            // actionIDDataGridViewTextBoxColumn
            // 
            this.actionIDDataGridViewTextBoxColumn.DataPropertyName = "ActionID";
            this.actionIDDataGridViewTextBoxColumn.HeaderText = "ActionID";
            this.actionIDDataGridViewTextBoxColumn.Name = "actionIDDataGridViewTextBoxColumn";
            // 
            // nameDataGridViewTextBoxColumn
            // 
            this.nameDataGridViewTextBoxColumn.DataPropertyName = "Name";
            this.nameDataGridViewTextBoxColumn.HeaderText = "Name";
            this.nameDataGridViewTextBoxColumn.Name = "nameDataGridViewTextBoxColumn";
            // 
            // companyDataGridViewTextBoxColumn
            // 
            this.companyDataGridViewTextBoxColumn.DataPropertyName = "Company";
            this.companyDataGridViewTextBoxColumn.HeaderText = "Company";
            this.companyDataGridViewTextBoxColumn.Name = "companyDataGridViewTextBoxColumn";
            // 
            // currencyDataGridViewTextBoxColumn
            // 
            this.currencyDataGridViewTextBoxColumn.DataPropertyName = "Currency";
            this.currencyDataGridViewTextBoxColumn.HeaderText = "Currency";
            this.currencyDataGridViewTextBoxColumn.Name = "currencyDataGridViewTextBoxColumn";
            // 
            // priceOneDataGridViewTextBoxColumn
            // 
            this.priceOneDataGridViewTextBoxColumn.DataPropertyName = "PriceOne";
            dataGridViewCellStyle1.Format = "N2";
            dataGridViewCellStyle1.NullValue = "N2";
            this.priceOneDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle1;
            this.priceOneDataGridViewTextBoxColumn.HeaderText = "PriceOne";
            this.priceOneDataGridViewTextBoxColumn.Name = "priceOneDataGridViewTextBoxColumn";
            // 
            // priceTwoDataGridViewTextBoxColumn
            // 
            this.priceTwoDataGridViewTextBoxColumn.DataPropertyName = "PriceTwo";
            dataGridViewCellStyle2.Format = "N2";
            this.priceTwoDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle2;
            this.priceTwoDataGridViewTextBoxColumn.HeaderText = "PriceTwo";
            this.priceTwoDataGridViewTextBoxColumn.Name = "priceTwoDataGridViewTextBoxColumn";
            // 
            // priceThreeDataGridViewTextBoxColumn
            // 
            this.priceThreeDataGridViewTextBoxColumn.DataPropertyName = "PriceThree";
            dataGridViewCellStyle3.Format = "N2";
            this.priceThreeDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle3;
            this.priceThreeDataGridViewTextBoxColumn.HeaderText = "PriceThree";
            this.priceThreeDataGridViewTextBoxColumn.Name = "priceThreeDataGridViewTextBoxColumn";
            // 
            // priceThreeUSDDataGridViewTextBoxColumn
            // 
            this.priceThreeUSDDataGridViewTextBoxColumn.DataPropertyName = "PriceThreeUSD";
            dataGridViewCellStyle4.Format = "N2";
            this.priceThreeUSDDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle4;
            this.priceThreeUSDDataGridViewTextBoxColumn.HeaderText = "PriceThreeUSD";
            this.priceThreeUSDDataGridViewTextBoxColumn.Name = "priceThreeUSDDataGridViewTextBoxColumn";
            // 
            // forecastDataGridViewTextBoxColumn
            // 
            this.forecastDataGridViewTextBoxColumn.DataPropertyName = "Forecast";
            dataGridViewCellStyle5.Format = "N2";
            this.forecastDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle5;
            this.forecastDataGridViewTextBoxColumn.HeaderText = "Forecast";
            this.forecastDataGridViewTextBoxColumn.Name = "forecastDataGridViewTextBoxColumn";
            // 
            // forecastUSDDataGridViewTextBoxColumn
            // 
            this.forecastUSDDataGridViewTextBoxColumn.DataPropertyName = "ForecastUSD";
            dataGridViewCellStyle6.Format = "N2";
            this.forecastUSDDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle6;
            this.forecastUSDDataGridViewTextBoxColumn.HeaderText = "ForecastUSD";
            this.forecastUSDDataGridViewTextBoxColumn.Name = "forecastUSDDataGridViewTextBoxColumn";
            // 
            // actionInSaleMainViewBindingSource
            // 
            this.actionInSaleMainViewBindingSource.DataSource = typeof(WindowsFormsApp1.Entity.ActionInSaleMainView);
            // 
            // nameDataGridViewTextBoxColumn1
            // 
            this.nameDataGridViewTextBoxColumn1.DataPropertyName = "Name";
            this.nameDataGridViewTextBoxColumn1.HeaderText = "Name";
            this.nameDataGridViewTextBoxColumn1.Name = "nameDataGridViewTextBoxColumn1";
            this.nameDataGridViewTextBoxColumn1.Width = 200;
            // 
            // companyDataGridViewTextBoxColumn1
            // 
            this.companyDataGridViewTextBoxColumn1.DataPropertyName = "Company";
            this.companyDataGridViewTextBoxColumn1.HeaderText = "Company";
            this.companyDataGridViewTextBoxColumn1.Name = "companyDataGridViewTextBoxColumn1";
            this.companyDataGridViewTextBoxColumn1.Width = 200;
            // 
            // currencyDataGridViewTextBoxColumn1
            // 
            this.currencyDataGridViewTextBoxColumn1.DataPropertyName = "Currency";
            this.currencyDataGridViewTextBoxColumn1.HeaderText = "Currency";
            this.currencyDataGridViewTextBoxColumn1.Name = "currencyDataGridViewTextBoxColumn1";
            // 
            // actionIDDataGridViewTextBoxColumn1
            // 
            this.actionIDDataGridViewTextBoxColumn1.DataPropertyName = "ActionID";
            this.actionIDDataGridViewTextBoxColumn1.HeaderText = "ActionID";
            this.actionIDDataGridViewTextBoxColumn1.Name = "actionIDDataGridViewTextBoxColumn1";
            // 
            // quantityDataGridViewTextBoxColumn
            // 
            this.quantityDataGridViewTextBoxColumn.DataPropertyName = "Quantity";
            this.quantityDataGridViewTextBoxColumn.HeaderText = "Quantity";
            this.quantityDataGridViewTextBoxColumn.Name = "quantityDataGridViewTextBoxColumn";
            // 
            // priceDataGridViewTextBoxColumn
            // 
            this.priceDataGridViewTextBoxColumn.DataPropertyName = "Price";
            dataGridViewCellStyle7.Format = "N2";
            this.priceDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle7;
            this.priceDataGridViewTextBoxColumn.HeaderText = "Price";
            this.priceDataGridViewTextBoxColumn.Name = "priceDataGridViewTextBoxColumn";
            this.priceDataGridViewTextBoxColumn.Width = 200;
            // 
            // MainWindow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1103, 775);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.tb_Quantity);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dataGridView2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainWindow";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Покупка и продажа акций";
            this.Load += new System.EventHandler(this.MainWindow_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.actionsOwnedViewBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.myDataSet)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.actionInSaleMainViewBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem сервисToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem импортИзСетиToolStripMenuItem;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.BindingSource actionInSaleMainViewBindingSource;
        private MyDataSet myDataSet;
        private MyDataSetTableAdapters.ActionsInSaleTableAdapter actionsInSaleTableAdapter;
        private MyDataSetTableAdapters.ActionsTableAdapter actionsTableAdapter;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lb_Amount;
        private MyDataSetTableAdapters.WalletTableAdapter walletTableAdapter;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tb_Quantity;
        private System.Windows.Forms.BindingSource actionsOwnedViewBindingSource;
        private MyDataSetTableAdapters.ActionsOwnedViewTableAdapter actionsOwnedViewTableAdapter;
        private MyDataSetTableAdapters.ActionsOwnedTableAdapter actionsOwnedTableAdapter;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btn_auto_buy;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btn_auto_sale;
        private System.Windows.Forms.DataGridViewTextBoxColumn actionIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn companyDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn currencyDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn priceOneDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn priceTwoDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn priceThreeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn priceThreeUSDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn forecastDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn forecastUSDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nameDataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn companyDataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn currencyDataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn actionIDDataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn quantityDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn priceDataGridViewTextBoxColumn;
    }
}