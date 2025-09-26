using Northwind.Business.Abstract;
using Northwind.Business.DependencyResolvers;
using Northwind.Entities.Concrete;

namespace Northwind.FormUI
{
    public partial class Form1 : Form
    {
        private IProductService _productService;
        private ICategoryService _categoryService;
        private List<Urunler> _products;
        public Form1()
        {
            InitializeComponent();
            _productService = InstanceFactory.GetInstance<IProductService>();
            _categoryService = InstanceFactory.GetInstance<ICategoryService>();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            _products = _productService.GetAll();
            dataGridView1.DataSource = _productService.GetAll();

            var withProducts = new List<Urunler>(_products);
            withProducts.Insert(0, new Urunler { UrunID = -1, UrunAdi = "Seciniz" });

            cmbUrunler.ValueMember = "UrunID";
            cmbUrunler.DisplayMember = "UrunAdi";
            cmbUrunler.DataSource = withProducts;
            cmbUrunler.SelectedValueChanged += cmbUrunler_SelectedIndexChanged;
            cmbUrunler.SelectedValue = 0;
            LoadCategory();
        }
        public void LoadProduct()
        {

            dataGridView1.DataSource = _productService.GetAll();


        }
        public void LoadCategory()
        {

            cmbKategoriler.ValueMember = "KategoriID";
            cmbKategoriler.DisplayMember = "KategoriAdi";
            cmbKategoriler.DataSource = _categoryService.GetAll();


            cmbInsertKategoriler.ValueMember = "KategoriID";
            cmbInsertKategoriler.DisplayMember = "KategoriAdi";
            cmbInsertKategoriler.DataSource = _categoryService.GetAll();


            cmbUpdateKategoriler.ValueMember = "KategoriID";
            cmbUpdateKategoriler.DisplayMember = "KategoriAdi";
            cmbUpdateKategoriler.DataSource = _categoryService.GetAll();

        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                _productService.Add(new Urunler
                {
                    KategoriID = Convert.ToInt32(cmbInsertKategoriler.SelectedValue),
                    UrunAdi = txtInsertUrunAdi.Text,
                    BirimdekiMiktar = txtInsertBirimdekiMiktar.Text,
                    BirimFiyati = Convert.ToDecimal(txtInsertBirimFiyati.Text),
                    HedefStokDuzeyi = Convert.ToInt16(txtInsertHedefStoKDuzeyi.Text),
                });
                MessageBox.Show("Urun ekleme iþlemi baþarýyla gerçekleþtirilmiþtir.");
                LoadProduct();
            }
            catch (FluentValidation.ValidationException ex) {
                var msg = string.Join(Environment.NewLine, ex.Errors.Select(x => " - " + x.ErrorMessage));
                MessageBox.Show(msg,"Dogrulama hatasi",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            var currentRow = dataGridView1.CurrentRow;
            txtUpdateUrunAdi.Text = currentRow.Cells["UrunAdi"].Value.ToString();
            cmbUpdateKategoriler.SelectedValue = Convert.ToInt32(currentRow.Cells["KategoriID"].Value);
            txtUpdateBirimdekiMiktar.Text = currentRow.Cells["BirimdekiMiktar"].Value.ToString();
            txtUpdateBirimFiyati.Text = currentRow.Cells["BirimFiyati"].Value.ToString();
            txtUpdateHedefStokDuzeyi.Text = currentRow.Cells["HedefStokDuzeyi"].Value.ToString();

        }



        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {


                _productService.Update(new Urunler
                {
                    UrunID = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value),
                    UrunAdi = txtUpdateUrunAdi.Text,
                    KategoriID = Convert.ToInt32(cmbUpdateKategoriler.SelectedValue),
                    BirimdekiMiktar = txtUpdateBirimdekiMiktar.Text,
                    BirimFiyati = Convert.ToDecimal(txtUpdateBirimFiyati.Text),
                    HedefStokDuzeyi = Convert.ToInt16(txtUpdateHedefStokDuzeyi.Text)
                });
                MessageBox.Show("Urun guncellenmistir");
                LoadProduct();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Urunu silmek istediginize eminmisiniz ?", "Bilgi",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            //Sil butonu
            if (result == DialogResult.Yes)
            {
                _productService.Delete(new Urunler
                {
                    //Once urun id sini bul sonra sil
                    UrunID = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value)


                });
                MessageBox.Show("Urun silme islemi gerceklestirilmistir.", "Bilgi", MessageBoxButtons.OKCancel,
                    MessageBoxIcon.Information);
                LoadProduct();
            }
            else
            {
                MessageBox.Show("Urun silme islemi iptal edilmistir.");
            }
        }

        private void cmbUrunler_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbUrunler.SelectedIndex <= 0)
            {
                dataGridView1.DataSource = _products;
                return;
            }
            int urunId = Convert.ToInt32(cmbUrunler.SelectedValue);
            dataGridView1.DataSource = _products.Where(x => x.UrunID == urunId).ToList();
        }

        private void btnKategoriler_Click(object sender, EventArgs e)
        {
            Kategori frm = new Kategori();
            frm.Show();
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void btnTedarikci_Click(object sender, EventArgs e)
        {
            Tedarikci td = new Tedarikci();
            td.Show();
        }

        private void cmb_Enter(object sender, EventArgs e)
        {

        }
    }
}
