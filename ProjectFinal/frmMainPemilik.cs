using MySql.Data.MySqlClient;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjectFinal
{
    public partial class frmMainPemilik : Form
    {
        private MySqlConnection koneksi;
        private MySqlDataAdapter adapter;
        private MySqlDataAdapter adapterP;
        private MySqlCommand perintah;
        private DataSet ds = new DataSet();
        private DataSet dsP = new DataSet();
        private string alamat, query;
        public frmMainPemilik()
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

        private void btnHasilSeminggu_Click(object sender, EventArgs e)
        {
            try
            {
                koneksi.Open();
                query = "SELECT SUM(Total_Harga) FROM tbl_pelanggan WHERE Tanggal >= DATE_SUB(CURDATE(), INTERVAL 7 DAY)";
                perintah = new MySqlCommand(query, koneksi);
                object hasil = perintah.ExecuteScalar();
                koneksi.Close();

                if (hasil != DBNull.Value)
                {
                    decimal total = Convert.ToDecimal(hasil);
                    MessageBox.Show($"Total Penghasilan 7 Hari Terakhir: Rp {total:N0}", "Laporan Mingguan");
                }
                else
                {
                    MessageBox.Show("Tidak ada transaksi dalam 7 hari terakhir.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error menghitung hasil seminggu: " + ex.Message);
            }
        }

        private void btnHasilSebulan_Click(object sender, EventArgs e)
        {
            try
            {
                koneksi.Open();
                query = "SELECT SUM(Total_Harga) FROM tbl_pelanggan WHERE Tanggal >= DATE_SUB(CURDATE(), INTERVAL 30 DAY)";
                perintah = new MySqlCommand(query, koneksi);
                object hasil = perintah.ExecuteScalar();
                koneksi.Close();

                if (hasil != DBNull.Value)
                {
                    decimal total = Convert.ToDecimal(hasil);
                    MessageBox.Show($"Total Penghasilan 30 Hari Terakhir: Rp {total:N0}", "Laporan Bulanan");
                }
                else
                {
                    MessageBox.Show("Tidak ada transaksi dalam 30 hari terakhir.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error menghitung hasil sebulan: " + ex.Message);
            }
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtUsername.Text != "" && txtPassword.Text != "" && txtNama.Text != "" && cbStatus.Text != "")
                {

                    query = string.Format("insert into tbl_pegawai  values ('{0}','{1}','{2}','{3}');", txtUsername.Text, txtPassword.Text, txtNama.Text, cbStatus.Text);


                    koneksi.Open();
                    perintah = new MySqlCommand(query, koneksi);
                    adapter = new MySqlDataAdapter(perintah);
                    int res = perintah.ExecuteNonQuery();
                    koneksi.Close();
                    if (res == 1)
                    {
                        MessageBox.Show("Insert Data Suksess ...");
                        frmMainPemilik_Load(null, null);
                    }
                    else
                    {
                        MessageBox.Show("Gagal inser Data . . . ");
                    }
                }
                else
                {
                    MessageBox.Show("Data Tidak lengkap !!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            frmMainPemilik_Load(null, null);

            txtUsername.Text = "";
            txtPassword.Text = "";
            txtNama.Text = "";
            cbStatus.SelectedIndex = -1;

            txtUsername.Enabled = true;
            btnTambah.Enabled = true;
            btnPerbarui.Enabled = false;
            btnHapus.Enabled = false;
            btnCari.Enabled = true;

        }

        private void btnPerbarui_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtPassword.Text != "" && txtNama.Text != "" && txtUsername.Text != "" && cbStatus.Text != "")
                {

                    query = string.Format("update tbl_pegawai set password = '{0}', nama_pegawai = '{1}', status = '{2}' where username = '{3}'", txtPassword.Text, txtNama.Text, cbStatus.Text, txtUsername.Text);

                    koneksi.Open();
                    perintah = new MySqlCommand(query, koneksi);
                    adapter = new MySqlDataAdapter(perintah);
                    int res = perintah.ExecuteNonQuery();
                    koneksi.Close();
                    if (res == 1)
                    {
                        MessageBox.Show("Update Data Suksess ...");
                        frmMainPemilik_Load(null, null);
                    }
                    else
                    {
                        MessageBox.Show("Gagal Update Data . . . ");
                    }
                }
                else
                {
                    MessageBox.Show("Data Tidak lengkap !!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnCari_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtUsername.Text != "")
                {
                    query = string.Format("select * from tbl_pegawai where username = '{0}'", txtUsername.Text);
                    ds.Clear();
                    koneksi.Open();
                    perintah = new MySqlCommand(query, koneksi);
                    adapter = new MySqlDataAdapter(perintah);
                    perintah.ExecuteNonQuery();
                    adapter.Fill(ds);
                    koneksi.Close();
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow kolom in ds.Tables[0].Rows)
                        {
                            txtUsername.Text = kolom["username"].ToString();
                            txtPassword.Text = kolom["password"].ToString();
                            txtNama.Text = kolom["nama_pegawai"].ToString();
                            cbStatus.Text = kolom["status"].ToString();

                        }
                        txtUsername.Enabled = true;
                        dataGridView1.DataSource = ds.Tables[0];
                        btnTambah.Enabled = false;
                        btnPerbarui.Enabled = true;
                        btnHapus.Enabled = true;
                        btnCari.Enabled = true;
                        btnClear.Enabled = true;
                    }
                    else
                    {
                        MessageBox.Show("Data Tidak Ada !!");
                        frmMainPemilik_Load(null, null);
                    }

                }
                else
                {
                    MessageBox.Show("Data Yang Anda Pilih Tidak Ada !!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtUsername.Text != "")
                {
                    if (MessageBox.Show("Anda Yakin Menghapus Data Ini ??", "Warning", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        query = string.Format("Delete from tbl_pegawai where username = '{0}'", txtUsername.Text);
                        ds.Clear();
                        koneksi.Open();
                        perintah = new MySqlCommand(query, koneksi);
                        adapter = new MySqlDataAdapter(perintah);
                        int res = perintah.ExecuteNonQuery();
                        koneksi.Close();
                        if (res == 1)
                        {
                            MessageBox.Show("Delete Data Suksess ...");
                        }
                        else
                        {
                            MessageBox.Show("Gagal Delete data");
                        }
                    }
                    frmMainPemilik_Load(null, null);
                }
                else
                {
                    MessageBox.Show("Data Yang Anda Pilih Tidak Ada !!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void frmMainPemilik_Load(object sender, EventArgs e)
        {
            try
            {
                koneksi.Open();
                query = string.Format("select * from tbl_pegawai");
                perintah = new MySqlCommand(query, koneksi);
                adapter = new MySqlDataAdapter(perintah);
                perintah.ExecuteNonQuery();
                ds.Clear();
                adapter.Fill(ds);
                koneksi.Close();
                dataGridView1.DataSource = ds.Tables[0];
                dataGridView1.Columns[0].Width = 100;
                dataGridView1.Columns[0].HeaderText = "username";
                dataGridView1.Columns[1].Width = 150;
                dataGridView1.Columns[1].HeaderText = "password";
                dataGridView1.Columns[2].Width = 120;
                dataGridView1.Columns[2].HeaderText = "nama_pegawai";
                dataGridView1.Columns[3].Width = 120;
                dataGridView1.Columns[3].HeaderText = "status";

                query = "SELECT * FROM tbl_pelanggan";
                perintah = new MySqlCommand(query, koneksi);
                adapterP = new MySqlDataAdapter(perintah);
                dsP.Clear();
                adapterP.Fill(dsP);
                dataGridView2.DataSource = dsP.Tables[0];
                dataGridView2.Columns[0].HeaderText = "Nama";
                dataGridView2.Columns[1].HeaderText = "No Whatsapp";
                dataGridView2.Columns[2].HeaderText = "Tanggal";
                dataGridView2.Columns[3].HeaderText = "Kg";
                dataGridView2.Columns[4].HeaderText = "Paket";
                dataGridView2.Columns[5].HeaderText = "Status";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
    }
}
