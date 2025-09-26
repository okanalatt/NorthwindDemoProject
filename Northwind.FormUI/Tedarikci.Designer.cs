namespace Northwind.FormUI
{
    partial class Tedarikci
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
            dataGridView1 = new DataGridView();
            btnTedarikciEkle = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtSirketAdi = new TextBox();
            txtMusteriAdi = new TextBox();
            txtMusteriUnvani = new TextBox();
            btnSil = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 128);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(776, 310);
            dataGridView1.TabIndex = 0;
            // 
            // btnTedarikciEkle
            // 
            btnTedarikciEkle.Location = new Point(389, 46);
            btnTedarikciEkle.Name = "btnTedarikciEkle";
            btnTedarikciEkle.Size = new Size(134, 32);
            btnTedarikciEkle.TabIndex = 1;
            btnTedarikciEkle.Text = "EKLE";
            btnTedarikciEkle.UseVisualStyleBackColor = true;
            btnTedarikciEkle.Click += btnTedarikciEkle_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(57, 9);
            label1.Name = "label1";
            label1.Size = new Size(65, 15);
            label1.TabIndex = 2;
            label1.Text = "SIRKET ADI";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(45, 55);
            label2.Name = "label2";
            label2.Size = new Size(77, 15);
            label2.TabIndex = 3;
            label2.Text = "MUSTERI ADI";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(21, 98);
            label3.Name = "label3";
            label3.Size = new Size(101, 15);
            label3.TabIndex = 4;
            label3.Text = "MUSTERI UNVANI";
            // 
            // txtSirketAdi
            // 
            txtSirketAdi.Location = new Point(152, 6);
            txtSirketAdi.Name = "txtSirketAdi";
            txtSirketAdi.Size = new Size(190, 23);
            txtSirketAdi.TabIndex = 5;
            // 
            // txtMusteriAdi
            // 
            txtMusteriAdi.Location = new Point(152, 55);
            txtMusteriAdi.Name = "txtMusteriAdi";
            txtMusteriAdi.Size = new Size(190, 23);
            txtMusteriAdi.TabIndex = 6;
            // 
            // txtMusteriUnvani
            // 
            txtMusteriUnvani.Location = new Point(152, 98);
            txtMusteriUnvani.Name = "txtMusteriUnvani";
            txtMusteriUnvani.Size = new Size(190, 23);
            txtMusteriUnvani.TabIndex = 7;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(389, 84);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(134, 33);
            btnSil.TabIndex = 8;
            btnSil.Text = "SIL";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // Tedarikci
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSil);
            Controls.Add(txtMusteriUnvani);
            Controls.Add(txtMusteriAdi);
            Controls.Add(txtSirketAdi);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnTedarikciEkle);
            Controls.Add(dataGridView1);
            Name = "Tedarikci";
            Text = "Tedarikci";
            Load += Tedarikci_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button btnTedarikciEkle;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtSirketAdi;
        private TextBox txtMusteriAdi;
        private TextBox txtMusteriUnvani;
        private Button btnSil;
    }
}