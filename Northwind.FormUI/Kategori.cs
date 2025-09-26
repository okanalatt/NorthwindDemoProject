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
    public partial class Kategori : Form
    {
        public Kategori()
        {
            InitializeComponent();
            _categoryService = InstanceFactory.GetInstance<ICategoryService>();
        }
        private ICategoryService _categoryService;
        private void btnKATEGORIEKLE_Click(object sender, EventArgs e)
        {


            _categoryService.Add(new Kategoriler
            {
                KategoriAdi = txtKategori.Text,  // textbox’tan al
            });

            MessageBox.Show("Kategori başarıyla eklendi.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Eğer ekledikten sonra liste yenilensin istiyorsan:


        }

        private void Kategori_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = _categoryService.GetAll();
        }
    }
}
