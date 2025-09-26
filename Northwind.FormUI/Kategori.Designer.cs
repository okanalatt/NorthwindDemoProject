namespace Northwind.FormUI
{
    partial class Kategori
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
            label1 = new Label();
            txtKategori = new TextBox();
            btnKATEGORIEKLE = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 109);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(776, 329);
            dataGridView1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(25, 37);
            label1.Name = "label1";
            label1.Size = new Size(79, 15);
            label1.TabIndex = 1;
            label1.Text = "Kategori ADI :";
            // 
            // txtKategori
            // 
            txtKategori.Location = new Point(124, 35);
            txtKategori.Name = "txtKategori";
            txtKategori.Size = new Size(196, 23);
            txtKategori.TabIndex = 2;
            // 
            // btnKATEGORIEKLE
            // 
            btnKATEGORIEKLE.Location = new Point(245, 64);
            btnKATEGORIEKLE.Name = "btnKATEGORIEKLE";
            btnKATEGORIEKLE.Size = new Size(75, 23);
            btnKATEGORIEKLE.TabIndex = 3;
            btnKATEGORIEKLE.Text = "EKLE";
            btnKATEGORIEKLE.UseVisualStyleBackColor = true;
            btnKATEGORIEKLE.Click += btnKATEGORIEKLE_Click;
            // 
            // Kategori
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnKATEGORIEKLE);
            Controls.Add(txtKategori);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Name = "Kategori";
            Text = "Kategori";
            Load += Kategori_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Label label1;
        private TextBox txtKategori;
        private Button btnKATEGORIEKLE;
    }
}