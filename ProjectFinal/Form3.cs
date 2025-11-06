using MySql.Data;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjectFinal
{
    public partial class FrmMainPegawai : Form
    {
        private MySqlConnection koneksi;
        private MySqlDataAdapter adapter;
        private MySqlCommand perintah;
        private DataSet ds = new DataSet();
        private string alamat, query;
        public FrmMainPegawai()
        {
            alamat = "server=localhost; database=db_laundry; username=root; password=;";
            koneksi = new MySqlConnection(alamat);

            InitializeComponent();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            FrmLogin frmLogin = new FrmLogin(); 
            frmLogin.Show();
            this.Hide();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtNo.Text == "")
                {
                    MessageBox.Show("Masukkan No WhatsApp untuk dicari");
                    return;
                }

                query = string.Format("SELECT * FROM tbl_pelanggan WHERE No_Whatsapp LIKE '%{0}%'", txtNo.Text);

                ds.Clear();
                adapter = new MySqlDataAdapter(query, koneksi);
                adapter.Fill(ds);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    dataGridView1.DataSource = ds.Tables[0];
                    DataRow row = ds.Tables[0].Rows[0];
                    txtNama.Text = row["Nama"].ToString();
                    txtNo.Text = row["No_Whatsapp"].ToString();
                    dtpTanggal.Value = DateTime.Parse(row["Tanggal"].ToString());
                    cbKg.Text = row["Kg"].ToString();
                    cbPaket.Text = row["Paket"].ToString();
                    cbStatus.Text = row["Status"].ToString();

                    btnUpdate.Enabled = true;
                    btnDelete.Enabled = true;
                    btnClear.Enabled = true;
                    btnSave.Enabled = false;
                }
                else
                {
                    MessageBox.Show("Data tidak ditemukan!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNama.Text) ||
                    string.IsNullOrWhiteSpace(txtNo.Text) ||
                    string.IsNullOrWhiteSpace(cbKg.Text) ||
                    string.IsNullOrWhiteSpace(cbPaket.Text) ||
                    string.IsNullOrWhiteSpace(cbStatus.Text))
                {
                    MessageBox.Show("Data tidak lengkap !!");
                    return;
                }

                string tanggal = dtpTanggal.Value.ToString("yyyy-MM-dd");

                int hargaPerKg = 0;
                switch (cbPaket.Text)
                {
                    case "Cuci Kering":
                        hargaPerKg = 20000;
                        break;
                    case "Cuci Lipat":
                        hargaPerKg = 30000;
                        break;
                    case "Cuci Setrika":
                        hargaPerKg = 40000;
                        break;
                    default:
                        MessageBox.Show("Paket tidak dikenal!");
                        return;
                }

                int totalHarga = int.Parse(cbKg.Text) * hargaPerKg;

                query = string.Format(
                    "INSERT INTO tbl_pelanggan (Nama, No_Whatsapp, Tanggal, Kg, Paket, Total_Harga, Status) " +
                    "VALUES ('{0}', '{1}', '{2}', '{3}', '{4}', '{5}', '{6}')",
                    txtNama.Text, txtNo.Text, tanggal, cbKg.Text, cbPaket.Text, totalHarga, cbStatus.Text
                );

                koneksi.Open();
                perintah = new MySqlCommand(query, koneksi);
                int res = perintah.ExecuteNonQuery();
                koneksi.Close();

                if (res == 1)
                {
                    MessageBox.Show($"Insert Data Sukses!\nTotal Harga: Rp {totalHarga:N0}");
                    txtNama.Clear();
                    txtNo.Clear();
                    cbKg.SelectedIndex = -1;
                    cbPaket.SelectedIndex = -1;
                    cbStatus.SelectedIndex = -1;
                    dtpTanggal.Value = DateTime.Now;

                    FrmMainPegawai_Load(null, null);
                }
                else
                {
                    MessageBox.Show("Gagal Insert Data.");
                }
            }
            catch (Exception ex)
            {
                koneksi.Close();
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNo.Text))
                {
                    MessageBox.Show("Masukkan No WhatsApp yang ingin dihapus!");
                    return;
                }

                DialogResult dr = MessageBox.Show("Yakin ingin menghapus data ini?", "Konfirmasi", MessageBoxButtons.YesNo);
                if (dr == DialogResult.Yes)
                {
                    query = string.Format("DELETE FROM tbl_pelanggan WHERE No_Whatsapp='{0}'", txtNo.Text);
                    koneksi.Open();
                    perintah = new MySqlCommand(query, koneksi);
                    int res = perintah.ExecuteNonQuery();
                    koneksi.Close();

                    if (res == 1)
                    {
                        MessageBox.Show("Data berhasil dihapus!");
                        txtNama.Clear();
                        txtNo.Clear();
                        cbKg.SelectedIndex = -1;
                        cbPaket.SelectedIndex = -1;
                        cbStatus.SelectedIndex = -1;
                        dtpTanggal.Value = DateTime.Now;

                        FrmMainPegawai_Load(null, null);
                    }
                    else
                    {
                        MessageBox.Show("Data tidak ditemukan!");
                    }
                }
            }
            catch (Exception ex)
            {
                koneksi.Close();
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {

            txtNama.Clear();
            txtNo.Clear();
            cbKg.SelectedIndex = -1;
            cbPaket.SelectedIndex = -1;
            cbStatus.SelectedIndex = -1;
            dtpTanggal.Value = DateTime.Now;

            string query = "SELECT * FROM tbl_pelanggan";
            ds.Clear();
            adapter = new MySqlDataAdapter(query, koneksi);
            adapter.Fill(ds);
            dataGridView1.DataSource = ds.Tables[0];

            btnSave.Enabled = true;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            btnClear.Enabled = false;
        }

        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNama.Text) ||
                    string.IsNullOrWhiteSpace(txtNo.Text) ||
                    string.IsNullOrWhiteSpace(cbKg.Text) ||
                    string.IsNullOrWhiteSpace(cbPaket.Text))
                {
                    MessageBox.Show("Data tidak lengkap !!");
                    return;
                }

                string tanggal = dtpTanggal.Value.ToString("yyyy-MM-dd");

                int hargaPerKg = 0;
                switch (cbPaket.Text)
                {
                    case "Cuci Kering": 
                        hargaPerKg = 20000; 
                        break;
                    case "Cuci Lipat": 
                        hargaPerKg = 30000; 
                        break;
                    case "Cuci Setrika": 
                        hargaPerKg = 40000; 
                        break;
                }

                int totalHarga = int.Parse(cbKg.Text) * hargaPerKg;

                query = string.Format(
                    "UPDATE tbl_pelanggan SET Nama='{0}', No_Whatsapp='{1}', Tanggal='{2}', Kg='{3}', Paket='{4}', Total_Harga='{5}', Status='{6}' WHERE No_Whatsapp='{1}'",
                    txtNama.Text, txtNo.Text, tanggal, cbKg.Text, cbPaket.Text, totalHarga, cbStatus.Text
                );

                koneksi.Open();
                perintah = new MySqlCommand(query, koneksi);
                int res = perintah.ExecuteNonQuery();
                koneksi.Close();

                if (res == 1)
                {
                    MessageBox.Show($"Update Data Sukses!\nTotal Harga Baru: Rp {totalHarga:N0}");
                    txtNama.Clear();
                    txtNo.Clear();
                    cbKg.SelectedIndex = -1;
                    cbPaket.SelectedIndex = -1;
                    cbStatus.SelectedIndex = -1;
                    dtpTanggal.Value = DateTime.Now;

                    FrmMainPegawai_Load(null, null);
                }
                else
                {
                    MessageBox.Show("Gagal Update Data.");
                }
            }
            catch (Exception ex)
            {
                koneksi.Close();
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void FrmMainPegawai_Load(object sender, EventArgs e)
        {
            try
            {
                string query = "SELECT * FROM tbl_pelanggan";
                ds.Clear();

                adapter = new MySqlDataAdapter(query, koneksi);
                adapter.Fill(ds);
                dataGridView1.DataSource = ds.Tables[0];

                dataGridView1.Columns[0].Width = 130;
                dataGridView1.Columns[0].HeaderText = "Nama";
                dataGridView1.Columns[1].Width = 130;
                dataGridView1.Columns[1].HeaderText = "No WhatsApp";
                dataGridView1.Columns[2].Width = 100;
                dataGridView1.Columns[2].HeaderText = "Tanggal";
                dataGridView1.Columns[3].Width = 60;
                dataGridView1.Columns[3].HeaderText = "Kg";
                dataGridView1.Columns[4].Width = 100;
                dataGridView1.Columns[4].HeaderText = "Paket";
                dataGridView1.Columns[5].Width = 100;
                dataGridView1.Columns[5].HeaderText = "Total Harga";
                dataGridView1.Columns[6].Width = 90;
                dataGridView1.Columns[6].HeaderText = "Status";                

                txtNama.Clear();
                txtNo.Clear();
                cbKg.Items.Clear();
                cbPaket.Items.Clear();
                cbStatus.Items.Clear();


                for (int i = 1; i <= 10; i++)
                {
                    cbKg.Items.Add(i.ToString());
                }
               
                cbPaket.Items.AddRange(new string[] {"Cuci Kering", "Cuci Lipat", "Cuci Setrika" });

                cbStatus.Items.AddRange(new string[] {"Proses","Selesai","Diambil"});

                cbKg.SelectedIndex = -1;
                cbPaket.SelectedIndex = -1;
                cbStatus.SelectedIndex = -1;
                dtpTanggal.Value = DateTime.Now;

                btnSave.Enabled = true;
                btnUpdate.Enabled = false;
                btnDelete.Enabled = false;
                btnClear.Enabled = false;

                txtNama.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
