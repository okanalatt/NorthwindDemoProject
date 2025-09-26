using Northwind.Business.Abstract;
using Northwind.Business.DependencyResolvers;
using Northwind.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Northwind.FormUI
{
    public partial class Tedarikci : Form
    {
        private ISupplierService _supplierService;
        public Tedarikci()
        {
            InitializeComponent();
            _supplierService = InstanceFactory.GetInstance<ISupplierService>();
        }

        private void Tedarikci_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = _supplierService.GetAll();
        }

        private void btnTedarikciEkle_Click(object sender, EventArgs e)
        {
            _supplierService.Add(new Tedarikciler
            {

                SirketAdi = txtSirketAdi.Text,  // textbox’tan al
                MusteriAdi = txtMusteriAdi.Text,  // textbox’tan al
                MusteriUnvani = txtMusteriUnvani.Text,  // textbox’tan al
            });

            MessageBox.Show("Kategori başarıyla eklendi.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Eğer ekledikten sonra liste yenilensin istiyorsan:
            dataGridView1.DataSource = _supplierService.GetAll();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {

            DialogResult result = MessageBox.Show("Urunu silmek istediginize eminmisiniz ?", "Bilgi",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            //Sil butonu
            if (result == DialogResult.Yes)
            {
                _supplierService.Delete(new Tedarikciler
                {
                    //Once urun id sini bul sonra sil
                    TedarikciID = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value)


                });
                MessageBox.Show("Urun silme islemi gerceklestirilmistir.", "Bilgi", MessageBoxButtons.OKCancel,
                    MessageBoxIcon.Information);
              
            }
            else
            {
                MessageBox.Show("Urun silme islemi iptal edilmistir.");
            }
            dataGridView1.DataSource = _supplierService.GetAll();
        }
    }
}
