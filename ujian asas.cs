using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace kasirrevisi3
{
    public partial class Form1 : Form
    {
        List<barang> barangs = new List<barang>();
        int qty = 1;
        int idbarang = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            barangs.AddRange(new List<barang>
            {
                new barang {id = 1, namaBarang="mie instan",stok=20, hargaBarang=2500 },
                new barang {id = 2, namaBarang="teh botol", stok=15 , hargaBarang=5000 },
                new barang {id = 3, namaBarang="biskuit", stok=10 , hargaBarang=10000  },
                new barang {id = 4, namaBarang="roti", stok=25, hargaBarang=4000 },
                new barang {id = 5, namaBarang="susu", stok=30, hargaBarang=6000 },
                new barang {id = 6, namaBarang="air mineral",stok=50, hargaBarang=3000 },
            });

            loaddata();
        }

        void loaddata()
        {
            dataGridView1.DataSource = barangs;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ReadOnly = true;

            // Tombol ADD
            if (dataGridView1.Columns["btnAdd"] == null)
            {
                DataGridViewButtonColumn btnAdd = new DataGridViewButtonColumn();
                btnAdd.Name = "btnAdd";
                btnAdd.Text = "Add";
                btnAdd.HeaderText = "";
                btnAdd.UseColumnTextForButtonValue = true;
                dataGridView1.Columns.Add(btnAdd);
            }

            // Tombol REMOVE
            if (dataGridView1.Columns["btnRemove"] == null)
            {
                DataGridViewButtonColumn btnRemove = new DataGridViewButtonColumn();
                btnRemove.Name = "btnRemove";
                btnRemove.Text = "-1";
                btnRemove.HeaderText = "";
                btnRemove.UseColumnTextForButtonValue = true;
                dataGridView1.Columns.Add(btnRemove);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dataGridView1.Rows[e.RowIndex];

            // tombol ADD ditekan
            if (dataGridView1.Columns[e.ColumnIndex].Name == "btnAdd")
            {
                int selectedID = (int)row.Cells["id"].Value;

                if (selectedID == idbarang)
                    qty += 1;
                else
                {
                    idbarang = selectedID;
                    qty = 1;
                }

                txtNama.Text = row.Cells["namaBarang"].Value.ToString();
                txtHarga.Text = row.Cells["hargaBarang"].Value.ToString();
                txtQty.Text = qty.ToString();
            }

            // tombol REMOVE ditekan
            if (dataGridView1.Columns[e.ColumnIndex].Name == "btnRemove")
            {
                if (qty == 0) return;

                qty -= 1;
                txtQty.Text = qty.ToString();
            }
        }

        void Clearfield()
        {
            txtNama.Text = "";
            txtHarga.Text = "";
            txtQty.Text = "";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            Clearfield();
            qty = 1;
            idbarang = 0;
        }

        private void btnBuy_Click_1(object sender, EventArgs e)
        {
            if (idbarang == 0)
            {
                MessageBox.Show("Belum ada barang!");
                return;
            }

            var brg = barangs.FirstOrDefault(b => b.id == idbarang);
            double totalHargaBarang = brg.hargaBarang * qty;

            // CEK STOK HABIS
            if (brg.stok <= 0)
            {
                MessageBox.Show("Stok habis!");
                return;
            }

            // CEK STOK TIDAK CUKUP
            if (qty > brg.stok)
            {
                MessageBox.Show("Stok tidak cukup!");
                return;
            }

            string input = Interaction.InputBox(
                $"Nama barang: {txtNama.Text}\nJumlah barang: {qty}\nHarga barang: {brg.hargaBarang}\nTotal harga: {totalHargaBarang}",
                "Pembayaran"
            );

            if (double.TryParse(input, out double uangDibayar))
            {
                if (uangDibayar >= totalHargaBarang)
                {
                    MessageBox.Show($"Pembelian berhasil!\nKembalian: {uangDibayar - totalHargaBarang}");

                    // KURANGI STOK
                    brg.stok -= qty;

                    dataGridView1.Refresh();

                    // RESET SEMUA SETELAH BAYAR
                    Clearfield();
                    qty = 1;
                    idbarang = 0;
                }
                else
                {
                    MessageBox.Show("Uang tidak cukup!");
                }
            }
        }
    }
}
