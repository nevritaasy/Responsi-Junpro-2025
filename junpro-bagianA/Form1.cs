using Npgsql;
using System;
using System.Data;
using System.Windows.Forms;

namespace junpro_bagianA
{
    public partial class Form1 : Form
    {
        string connString = "Host=localhost;Port=5432;Username=postgres;Password=Putriananev2412;Database=Responsi";
        private int? selectedIdDev = null;

        public Form1()
        {
            InitializeComponent();

            btnInsert.Click += btnInsert_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            dgvPerforma.CellClick += dgvPerforma_CellClick;
            Load += Form1_Load;
        }

        // Event Form
        private void Form1_Load(object sender, EventArgs e)
        {
            LoadComboProyek();
            LoadComboStatus();
            LoadDataGrid();
        }

        // Project Combobox
        private void LoadComboProyek()
        {
            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    string sql = "SELECT id_proyek, nama_proyek FROM proyek ORDER BY nama_proyek";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);
                        cbProyek.DataSource = dt;
                        cbProyek.DisplayMember = "nama_proyek";
                        cbProyek.ValueMember = "id_proyek";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading proyek: " + ex.Message);
            }
        }

        // Status
        private void LoadComboStatus()
        {
            cbStatus.Items.Clear();
            cbStatus.Items.Add("Internship");
            cbStatus.Items.Add("PartTime");
            cbStatus.Items.Add("FullTime");
            cbStatus.Items.Add("Contract");
            cbStatus.SelectedIndex = 0;
        }

        //DGV
        private void LoadDataGrid()
        {
            try
            {
                string sql = @"
                    SELECT d.id_dev, d.nama_dev, p.nama_proyek, 
                           d.status_kontrak, d.fitur_selesai, d.jumlah_bug,
                           (d.fitur_selesai - d.jumlah_bug) AS net_score
                    FROM developer d
                    JOIN proyek p ON d.id_proyek = p.id_proyek
                    ORDER BY d.id_dev DESC";

                using (var conn = new NpgsqlConnection(connString))
                using (var da = new NpgsqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvPerforma.DataSource = dt;
                }

                dgvPerforma.Columns["id_dev"].Visible = false;
                dgvPerforma.Columns["nama_dev"].HeaderText = "Nama Developer";
                dgvPerforma.Columns["nama_proyek"].HeaderText = "Proyek";
                dgvPerforma.Columns["status_kontrak"].HeaderText = "Status Kontrak";
                dgvPerforma.Columns["fitur_selesai"].HeaderText = "Fitur";
                dgvPerforma.Columns["jumlah_bug"].HeaderText = "Bug";
                dgvPerforma.Columns["net_score"].HeaderText = "Net Score";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }

        // Insert Data
        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbNama.Text))
            {
                MessageBox.Show("Nama Developer wajib diisi!");
                return;
            }

            if (!int.TryParse(tbFitur.Text, out int fitur) || fitur < 0)
            {
                MessageBox.Show("Fitur Selesai harus angka positif!");
                return;
            }

            if (!int.TryParse(tbBug.Text, out int bug) || bug < 0)
            {
                MessageBox.Show("Jumlah Bug harus angka positif!");
                return;
            }

            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    string sql = @"
                        INSERT INTO developer (id_proyek, nama_dev, status_kontrak, fitur_selesai, jumlah_bug)
                        VALUES (@idp, @nama, @status, @fitur, @bug)";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@idp", (int)cbProyek.SelectedValue);
                        cmd.Parameters.AddWithValue("@nama", tbNama.Text.Trim());
                        cmd.Parameters.AddWithValue("@status", cbStatus.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@fitur", fitur);
                        cmd.Parameters.AddWithValue("@bug", bug);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Data berhasil ditambahkan!");
                LoadDataGrid();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error insert: " + ex.Message);
            }
        }

        // Update Data
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedIdDev == null)
            {
                MessageBox.Show("Pilih data yang ingin diupdate terlebih dahulu!");
                return;
            }

            if (!int.TryParse(tbFitur.Text, out int fitur)) fitur = 0;
            if (!int.TryParse(tbBug.Text, out int bug)) bug = 0;

            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    string sql = @"
                        UPDATE developer 
                        SET id_proyek=@idp, nama_dev=@nama, status_kontrak=@status,
                            fitur_selesai=@fitur, jumlah_bug=@bug
                        WHERE id_dev=@id";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", selectedIdDev);
                        cmd.Parameters.AddWithValue("@idp", (int)cbProyek.SelectedValue);
                        cmd.Parameters.AddWithValue("@nama", tbNama.Text.Trim());
                        cmd.Parameters.AddWithValue("@status", cbStatus.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@fitur", fitur);
                        cmd.Parameters.AddWithValue("@bug", bug);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Data berhasil diperbarui!");
                LoadDataGrid();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error update: " + ex.Message);
            }
        }

        // Delete Data
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedIdDev == null)
            {
                MessageBox.Show("Pilih data yang ingin dihapus!");
                return;
            }

            if (MessageBox.Show("Yakin ingin menghapus data ini?", "Konfirmasi", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    string sql = "DELETE FROM developer WHERE id_dev=@id";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", selectedIdDev);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Data berhasil dihapus!");
                LoadDataGrid();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error delete: " + ex.Message);
            }
        }

        // Pilih Data
        private void dgvPerforma_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvPerforma.Rows[e.RowIndex];
            selectedIdDev = Convert.ToInt32(row.Cells["id_dev"].Value);
            tbNama.Text = row.Cells["nama_dev"].Value.ToString();
            tbFitur.Text = row.Cells["fitur_selesai"].Value.ToString();
            tbBug.Text = row.Cells["jumlah_bug"].Value.ToString();
            cbStatus.SelectedItem = row.Cells["status_kontrak"].Value.ToString();

            // Cari item proyek berdasarkan nama_proyek
            string namaProyek = row.Cells["nama_proyek"].Value.ToString();
            foreach (DataRowView item in cbProyek.Items)
            {
                if (item["nama_proyek"].ToString() == namaProyek)
                {
                    cbProyek.SelectedValue = item["id_proyek"];
                    break;
                }
            }
        }

        // Hapus
        private void ClearInputs()
        {
            selectedIdDev = null;
            tbNama.Clear();
            tbFitur.Clear();
            tbBug.Clear();
            cbProyek.SelectedIndex = 0;
            cbStatus.SelectedIndex = 0;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void gbDataDev_Enter(object sender, EventArgs e) { }
        private void pbLogo_Click(object sender, EventArgs e) { }
        private void lblHeader_Click(object sender, EventArgs e) { }
    }
}