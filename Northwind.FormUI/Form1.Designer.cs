namespace Northwind.FormUI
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
            groupBox1 = new GroupBox();
            cmbKategoriler = new ComboBox();
            label1 = new Label();
            cmb = new GroupBox();
            textBox1 = new TextBox();
            label13 = new Label();
            cmbUrunler = new ComboBox();
            label2 = new Label();
            dataGridView1 = new DataGridView();
            groupBox3 = new GroupBox();
            btnEkle = new Button();
            txtInsertHedefStoKDuzeyi = new TextBox();
            txtInsertBirimdekiMiktar = new TextBox();
            txtInsertBirimFiyati = new TextBox();
            cmbInsertKategoriler = new ComboBox();
            txtInsertUrunAdi = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            groupBox2 = new GroupBox();
            btnSil = new Button();
            btnGuncelle = new Button();
            txtUpdateHedefStokDuzeyi = new TextBox();
            txtUpdateBirimdekiMiktar = new TextBox();
            txtUpdateBirimFiyati = new TextBox();
            cmbUpdateKategoriler = new ComboBox();
            txtUpdateUrunAdi = new TextBox();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            label8 = new Label();
            label9 = new Label();
            btnKategoriler = new Button();
            btnTedarikci = new Button();
            groupBox1.SuspendLayout();
            cmb.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox3.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cmbKategoriler);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(6, 7);
            groupBox1.Margin = new Padding(3, 2, 3, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 2, 3, 2);
            groupBox1.Size = new Size(530, 96);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Kategoriler";
            // 
            // cmbKategoriler
            // 
            cmbKategoriler.FormattingEnabled = true;
            cmbKategoriler.Location = new Point(113, 45);
            cmbKategoriler.Margin = new Padding(3, 2, 3, 2);
            cmbKategoriler.Name = "cmbKategoriler";
            cmbKategoriler.Size = new Size(328, 23);
            cmbKategoriler.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(11, 45);
            label1.Name = "label1";
            label1.Size = new Size(86, 15);
            label1.TabIndex = 0;
            label1.Text = "Kategori Listesi";
            // 
            // cmb
            // 
            cmb.Controls.Add(textBox1);
            cmb.Controls.Add(label13);
            cmb.Controls.Add(cmbUrunler);
            cmb.Controls.Add(label2);
            cmb.Location = new Point(542, 8);
            cmb.Margin = new Padding(3, 2, 3, 2);
            cmb.Name = "cmb";
            cmb.Padding = new Padding(3, 2, 3, 2);
            cmb.Size = new Size(532, 95);
            cmb.TabIndex = 1;
            cmb.TabStop = false;
            cmb.Text = "Ürünler";
            cmb.Enter += cmb_Enter;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(170, 67);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 3;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(37, 70);
            label13.Name = "label13";
            label13.Size = new Size(44, 15);
            label13.TabIndex = 2;
            label13.Text = "label13";
            // 
            // cmbUrunler
            // 
            cmbUrunler.FormattingEnabled = true;
            cmbUrunler.Location = new Point(87, 36);
            cmbUrunler.Margin = new Padding(3, 2, 3, 2);
            cmbUrunler.Name = "cmbUrunler";
            cmbUrunler.Size = new Size(328, 23);
            cmbUrunler.TabIndex = 1;
            cmbUrunler.SelectedIndexChanged += cmbUrunler_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(13, 44);
            label2.Name = "label2";
            label2.Size = new Size(68, 15);
            label2.TabIndex = 0;
            label2.Text = "Ürün Listesi";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(7, 107);
            dataGridView1.Margin = new Padding(3, 2, 3, 2);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1065, 212);
            dataGridView1.TabIndex = 2;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(btnEkle);
            groupBox3.Controls.Add(txtInsertHedefStoKDuzeyi);
            groupBox3.Controls.Add(txtInsertBirimdekiMiktar);
            groupBox3.Controls.Add(txtInsertBirimFiyati);
            groupBox3.Controls.Add(cmbInsertKategoriler);
            groupBox3.Controls.Add(txtInsertUrunAdi);
            groupBox3.Controls.Add(label7);
            groupBox3.Controls.Add(label6);
            groupBox3.Controls.Add(label5);
            groupBox3.Controls.Add(label4);
            groupBox3.Controls.Add(label3);
            groupBox3.Location = new Point(7, 324);
            groupBox3.Margin = new Padding(3, 2, 3, 2);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(3, 2, 3, 2);
            groupBox3.Size = new Size(1068, 112);
            groupBox3.TabIndex = 3;
            groupBox3.TabStop = false;
            groupBox3.Text = "Yeni Ürün Ekle";
            groupBox3.Enter += groupBox3_Enter;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(581, 76);
            btnEkle.Margin = new Padding(3, 2, 3, 2);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(82, 22);
            btnEkle.TabIndex = 9;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            // 
            // txtInsertHedefStoKDuzeyi
            // 
            txtInsertHedefStoKDuzeyi.Location = new Point(514, 49);
            txtInsertHedefStoKDuzeyi.Margin = new Padding(3, 2, 3, 2);
            txtInsertHedefStoKDuzeyi.Name = "txtInsertHedefStoKDuzeyi";
            txtInsertHedefStoKDuzeyi.Size = new Size(203, 23);
            txtInsertHedefStoKDuzeyi.TabIndex = 8;
            // 
            // txtInsertBirimdekiMiktar
            // 
            txtInsertBirimdekiMiktar.Location = new Point(514, 24);
            txtInsertBirimdekiMiktar.Margin = new Padding(3, 2, 3, 2);
            txtInsertBirimdekiMiktar.Name = "txtInsertBirimdekiMiktar";
            txtInsertBirimdekiMiktar.Size = new Size(203, 23);
            txtInsertBirimdekiMiktar.TabIndex = 7;
            // 
            // txtInsertBirimFiyati
            // 
            txtInsertBirimFiyati.Location = new Point(138, 76);
            txtInsertBirimFiyati.Margin = new Padding(3, 2, 3, 2);
            txtInsertBirimFiyati.Name = "txtInsertBirimFiyati";
            txtInsertBirimFiyati.Size = new Size(203, 23);
            txtInsertBirimFiyati.TabIndex = 6;
            // 
            // cmbInsertKategoriler
            // 
            cmbInsertKategoriler.FormattingEnabled = true;
            cmbInsertKategoriler.Location = new Point(138, 51);
            cmbInsertKategoriler.Margin = new Padding(3, 2, 3, 2);
            cmbInsertKategoriler.Name = "cmbInsertKategoriler";
            cmbInsertKategoriler.Size = new Size(203, 23);
            cmbInsertKategoriler.TabIndex = 5;
            // 
            // txtInsertUrunAdi
            // 
            txtInsertUrunAdi.Location = new Point(138, 26);
            txtInsertUrunAdi.Margin = new Padding(3, 2, 3, 2);
            txtInsertUrunAdi.Name = "txtInsertUrunAdi";
            txtInsertUrunAdi.Size = new Size(203, 23);
            txtInsertUrunAdi.TabIndex = 4;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(381, 51);
            label7.Name = "label7";
            label7.Size = new Size(106, 15);
            label7.TabIndex = 3;
            label7.Text = "Hedef Stok Düzeyi:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(393, 21);
            label6.Name = "label6";
            label6.Size = new Size(97, 15);
            label6.TabIndex = 2;
            label6.Text = "Birimdeki Miktar:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(48, 76);
            label5.Name = "label5";
            label5.Size = new Size(69, 15);
            label5.TabIndex = 1;
            label5.Text = "Birim Fiyati:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(48, 54);
            label4.Name = "label4";
            label4.Size = new Size(67, 15);
            label4.TabIndex = 0;
            label4.Text = "Kategoriler:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(62, 30);
            label3.Name = "label3";
            label3.Size = new Size(57, 15);
            label3.TabIndex = 0;
            label3.Text = "Ürün Adı:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnSil);
            groupBox2.Controls.Add(btnGuncelle);
            groupBox2.Controls.Add(txtUpdateHedefStokDuzeyi);
            groupBox2.Controls.Add(txtUpdateBirimdekiMiktar);
            groupBox2.Controls.Add(txtUpdateBirimFiyati);
            groupBox2.Controls.Add(cmbUpdateKategoriler);
            groupBox2.Controls.Add(txtUpdateUrunAdi);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(label11);
            groupBox2.Controls.Add(label12);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label9);
            groupBox2.Location = new Point(7, 462);
            groupBox2.Margin = new Padding(3, 2, 3, 2);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 2, 3, 2);
            groupBox2.Size = new Size(1070, 170);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            groupBox2.Text = "Ürün Güncelle";
            // 
            // btnSil
            // 
            btnSil.Location = new Point(634, 101);
            btnSil.Margin = new Padding(3, 2, 3, 2);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(82, 22);
            btnSil.TabIndex = 13;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(514, 101);
            btnGuncelle.Margin = new Padding(3, 2, 3, 2);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(82, 22);
            btnGuncelle.TabIndex = 12;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // txtUpdateHedefStokDuzeyi
            // 
            txtUpdateHedefStokDuzeyi.Location = new Point(514, 64);
            txtUpdateHedefStokDuzeyi.Margin = new Padding(3, 2, 3, 2);
            txtUpdateHedefStokDuzeyi.Name = "txtUpdateHedefStokDuzeyi";
            txtUpdateHedefStokDuzeyi.Size = new Size(203, 23);
            txtUpdateHedefStokDuzeyi.TabIndex = 11;
            // 
            // txtUpdateBirimdekiMiktar
            // 
            txtUpdateBirimdekiMiktar.Location = new Point(514, 34);
            txtUpdateBirimdekiMiktar.Margin = new Padding(3, 2, 3, 2);
            txtUpdateBirimdekiMiktar.Name = "txtUpdateBirimdekiMiktar";
            txtUpdateBirimdekiMiktar.Size = new Size(203, 23);
            txtUpdateBirimdekiMiktar.TabIndex = 10;
            // 
            // txtUpdateBirimFiyati
            // 
            txtUpdateBirimFiyati.Location = new Point(138, 88);
            txtUpdateBirimFiyati.Margin = new Padding(3, 2, 3, 2);
            txtUpdateBirimFiyati.Name = "txtUpdateBirimFiyati";
            txtUpdateBirimFiyati.Size = new Size(203, 23);
            txtUpdateBirimFiyati.TabIndex = 9;
            // 
            // cmbUpdateKategoriler
            // 
            cmbUpdateKategoriler.FormattingEnabled = true;
            cmbUpdateKategoriler.Location = new Point(138, 56);
            cmbUpdateKategoriler.Margin = new Padding(3, 2, 3, 2);
            cmbUpdateKategoriler.Name = "cmbUpdateKategoriler";
            cmbUpdateKategoriler.Size = new Size(203, 23);
            cmbUpdateKategoriler.TabIndex = 8;
            // 
            // txtUpdateUrunAdi
            // 
            txtUpdateUrunAdi.Location = new Point(138, 32);
            txtUpdateUrunAdi.Margin = new Padding(3, 2, 3, 2);
            txtUpdateUrunAdi.Name = "txtUpdateUrunAdi";
            txtUpdateUrunAdi.Size = new Size(203, 23);
            txtUpdateUrunAdi.TabIndex = 7;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(381, 65);
            label10.Name = "label10";
            label10.Size = new Size(106, 15);
            label10.TabIndex = 6;
            label10.Text = "Hedef Stok Düzeyi:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(393, 35);
            label11.Name = "label11";
            label11.Size = new Size(97, 15);
            label11.TabIndex = 5;
            label11.Text = "Birimdeki Miktar:";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(32, 86);
            label12.Name = "label12";
            label12.Size = new Size(69, 15);
            label12.TabIndex = 4;
            label12.Text = "Birim Fiyati:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(32, 56);
            label8.Name = "label8";
            label8.Size = new Size(67, 15);
            label8.TabIndex = 1;
            label8.Text = "Kategoriler:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(46, 34);
            label9.Name = "label9";
            label9.Size = new Size(57, 15);
            label9.TabIndex = 2;
            label9.Text = "Ürün Adı:";
            // 
            // btnKategoriler
            // 
            btnKategoriler.Location = new Point(814, 442);
            btnKategoriler.Name = "btnKategoriler";
            btnKategoriler.Size = new Size(219, 23);
            btnKategoriler.TabIndex = 5;
            btnKategoriler.Text = "KATEGORILER";
            btnKategoriler.UseVisualStyleBackColor = true;
            btnKategoriler.Click += btnKategoriler_Click;
            // 
            // btnTedarikci
            // 
            btnTedarikci.Location = new Point(641, 442);
            btnTedarikci.Name = "btnTedarikci";
            btnTedarikci.Size = new Size(156, 23);
            btnTedarikci.TabIndex = 6;
            btnTedarikci.Text = "TEDARIKCILER";
            btnTedarikci.UseVisualStyleBackColor = true;
            btnTedarikci.Click += btnTedarikci_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1088, 643);
            Controls.Add(btnTedarikci);
            Controls.Add(btnKategoriler);
            Controls.Add(groupBox2);
            Controls.Add(groupBox3);
            Controls.Add(dataGridView1);
            Controls.Add(cmb);
            Controls.Add(groupBox1);
            Margin = new Padding(2);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            cmb.ResumeLayout(false);
            cmb.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox cmb;
        private ComboBox cmbKategoriler;
        private Label label1;
        private ComboBox cmbUrunler;
        private Label label2;
        private DataGridView dataGridView1;
        private GroupBox groupBox3;
        private Label label4;
        private Label label3;
        private Label label7;
        private Label label6;
        private Label label5;
        private TextBox txtInsertHedefStoKDuzeyi;
        private TextBox txtInsertBirimdekiMiktar;
        private TextBox txtInsertBirimFiyati;
        private ComboBox cmbInsertKategoriler;
        private TextBox txtInsertUrunAdi;
        private GroupBox groupBox2;
        private Label label10;
        private Label label11;
        private Label label12;
        private Label label8;
        private Label label9;
        private Button btnEkle;
        private TextBox txtUpdateHedefStokDuzeyi;
        private TextBox txtUpdateBirimdekiMiktar;
        private TextBox txtUpdateBirimFiyati;
        private ComboBox cmbUpdateKategoriler;
        private TextBox txtUpdateUrunAdi;
        private Button btnSil;
        private Button btnGuncelle;
        private TextBox textBox1;
        private Label label13;
        private Button btnKategoriler;
        private Button btnTedarikci;
    }
}
