using System;
using System.IO;
using System.Windows.Forms;
using System.Data.SQLite;

namespace toli_bichig
{
    public partial class Form1 : Form
    {
        // Баазууд: C:\Users\<нэр>\AppData\Local\TolBichig\ дотор хадгалагдана
        static readonly string DataDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "TolBichig");
        static readonly string ToliPath = Path.Combine(DataDir, "toli.db");
        static readonly string SavedPath = Path.Combine(DataDir, "saved.db");

        static string ToliConn => "Data Source=" + ToliPath;
        static string SavedConn => "Data Source=" + SavedPath;

        public Form1()
        {
            InitializeComponent();
        }

        // ================= ДИЗАЙНААС ҮҮССЭН EVENT-ҮҮД (УСТГАХГҮЙ) =================

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                PrepareDatabases();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Бааз үүсгэхэд алдаа гарлаа:\n" + ex.Message, "Алдаа",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            cmbLang.Items.Clear();
            cmbLang.Items.AddRange(new object[] { "Бүгд", "Англи", "Монгол", "Орос" });
            cmbLang.SelectedIndex = 0;

            dgWords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgWords.MultiSelect = false;
            Column1.FillWeight = 30;
            dgvSaved.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSaved.MultiSelect = false;

            textBox1.TextChanged += (s, ev) => LoadWords();
            cmbLang.SelectedIndexChanged += (s, ev) => LoadWords();
            dgWords.SelectionChanged += (s, ev) => FillInputsFromSelection();
            dgWords.CellDoubleClick += (s, ev) => { if (ev.RowIndex >= 0) SaveSelectedWord(); };
            dgvSaved.CellDoubleClick += (s, ev) => { if (ev.RowIndex >= 0) RemoveSaved(); };
            dgvSaved.KeyDown += (s, ev) => { if (ev.KeyCode == Keys.Delete) RemoveSaved(); };

            btnAdd.Click += (s, ev) => AddWord();
            btnEdit.Click += (s, ev) => EditWord();
            btnDelete.Click += (s, ev) => DeleteWord();
            btnClear.Click += (s, ev) => ClearInputs();
            btnSave.Click += (s, ev) => SaveSelectedWord();

            LoadWords();
            LoadSaved();
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void statusStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e) { }
        private void toolStripStatusLabel1_Click(object sender, EventArgs e) { }
        private void dgvSaved_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        // ================= БААЗ БЭЛТГЭХ =================

        static void PrepareDatabases()
        {
            Directory.CreateDirectory(DataDir);

            string bundled = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "toli.db");
            if (!File.Exists(ToliPath) && File.Exists(bundled))
                File.Copy(bundled, ToliPath);

            using (var con = new SQLiteConnection(ToliConn))
            {
                con.Open();
                Exec(con, @"CREATE TABLE IF NOT EXISTS words(
                    id        INTEGER PRIMARY KEY AUTOINCREMENT,
                    english   TEXT NOT NULL,
                    mongolian TEXT,
                    russian   TEXT)");

                using var count = new SQLiteCommand("SELECT COUNT(*) FROM words", con);
                if (Convert.ToInt64(count.ExecuteScalar()) == 0)
                    SeedWords(con);
            }

            using (var con = new SQLiteConnection(SavedConn))
            {
                con.Open();
                Exec(con, @"CREATE TABLE IF NOT EXISTS saved_words(
                    id        INTEGER PRIMARY KEY AUTOINCREMENT,
                    word_id   INTEGER UNIQUE,
                    english   TEXT,
                    mongolian TEXT,
                    russian   TEXT,
                    saved_at  TEXT DEFAULT CURRENT_TIMESTAMP)");
            }
        }

        static void SeedWords(SQLiteConnection con)
        {
            string[,] words =
            {
                { "hello",   "сайн уу",  "привет"  },
                { "apple",   "алим",     "яблоко"  },
                { "book",    "ном",      "книга"   },
                { "water",   "ус",       "вода"    },
                { "house",   "байшин",   "дом"     },
                { "friend",  "найз",     "друг"    },
                { "school",  "сургууль", "школа"   },
                { "teacher", "багш",     "учитель" },
                { "mother",  "ээж",      "мама"    },
                { "father",  "аав",      "папа"    },
                { "sun",     "нар",      "солнце"  },
                { "tree",    "мод",      "дерево"  },
                { "cat",     "муур",     "кошка"   },
                { "dog",     "нохой",    "собака"  },
                { "city",    "хот",      "город"   },
                { "car",     "машин",    "машина"  },
                { "milk",    "сүү",      "молоко"  },
                { "bread",   "талх",     "хлеб"    },
                { "time",    "цаг",      "время"   },
                { "love",    "хайр",     "любовь"  },
            };

            using var tx = con.BeginTransaction();
            for (int i = 0; i < words.GetLength(0); i++)
            {
                using var cmd = new SQLiteCommand(
                    "INSERT INTO words(english, mongolian, russian) VALUES(@en, @mn, @ru)", con, tx);
                cmd.Parameters.AddWithValue("@en", words[i, 0]);
                cmd.Parameters.AddWithValue("@mn", words[i, 1]);
                cmd.Parameters.AddWithValue("@ru", words[i, 2]);
                cmd.ExecuteNonQuery();
            }
            tx.Commit();
        }

        // ================= ҮГС ХАРУУЛАХ / ХАЙХ =================

        void LoadWords()
        {
            string q = textBox1.Text.Trim();
            string where = "";
            if (q.Length > 0)
            {
                switch (cmbLang.SelectedIndex)
                {
                    case 1: where = "WHERE english LIKE @q"; break;
                    case 2: where = "WHERE mongolian LIKE @q"; break;
                    case 3: where = "WHERE russian LIKE @q"; break;
                    default: where = "WHERE english LIKE @q OR mongolian LIKE @q OR russian LIKE @q"; break;
                }
            }

            dgWords.Rows.Clear();
            try
            {
                using var con = new SQLiteConnection(ToliConn);
                con.Open();
                using var cmd = new SQLiteCommand(
                    $"SELECT id, english, mongolian, russian FROM words {where} ORDER BY english", con);
                if (q.Length > 0) cmd.Parameters.AddWithValue("@q", "%" + q + "%");
                using var r = cmd.ExecuteReader();
                int no = 1;
                while (r.Read())
                {
                    int i = dgWords.Rows.Add(no++, Str(r, 1), Str(r, 2), Str(r, 3));
                    dgWords.Rows[i].Tag = r.GetInt64(0);
                }
            }
            catch (Exception ex)
            {
                toolStripStatusLabel1.Text = "Алдаа: " + ex.Message;
                return;
            }
            dgWords.ClearSelection();
            UpdateStatus();
        }

        void FillInputsFromSelection()
        {
            if (dgWords.CurrentRow == null || !dgWords.CurrentRow.Selected) return;
            var row = dgWords.CurrentRow;
            textBox2.Text = Cell(row, 1);
            textBox3.Text = Cell(row, 2);
            textBox4.Text = Cell(row, 3);
        }

        long? SelectedWordId()
        {
            if (dgWords.CurrentRow == null || !dgWords.CurrentRow.Selected) return null;
            return dgWords.CurrentRow.Tag as long?;
        }

        // ================= НЭМЭХ / ЗАСАХ / УСТГАХ / ЦЭВЭРЛЭХ =================

        bool ValidateInputs()
        {
            if (textBox2.Text.Trim().Length == 0)
            {
                MessageBox.Show("Англи үгээ бичнэ үү.", "Анхааруулга",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return false;
            }
            return true;
        }

        void AddWord()
        {
            if (!ValidateInputs()) return;
            using (var con = new SQLiteConnection(ToliConn))
            {
                con.Open();
                using var cmd = new SQLiteCommand(
                    "INSERT INTO words(english, mongolian, russian) VALUES(@en, @mn, @ru)", con);
                AddInputParams(cmd);
                cmd.ExecuteNonQuery();
            }
            ClearInputs();
            LoadWords();
            toolStripStatusLabel1.Text += " · Шинэ үг нэмэгдлээ";
        }

        void EditWord()
        {
            var id = SelectedWordId();
            if (id == null)
            {
                MessageBox.Show("Засах үгээ жагсаалтаас сонгоно уу.");
                return;
            }
            if (!ValidateInputs()) return;

            using (var con = new SQLiteConnection(ToliConn))
            {
                con.Open();
                using var cmd = new SQLiteCommand(
                    "UPDATE words SET english=@en, mongolian=@mn, russian=@ru WHERE id=@id", con);
                AddInputParams(cmd);
                cmd.Parameters.AddWithValue("@id", id.Value);
                cmd.ExecuteNonQuery();
            }
            ClearInputs();
            LoadWords();
            toolStripStatusLabel1.Text += " · Засагдлаа";
        }

        void DeleteWord()
        {
            var id = SelectedWordId();
            if (id == null)
            {
                MessageBox.Show("Устгах үгээ жагсаалтаас сонгоно уу.");
                return;
            }
            if (MessageBox.Show($"\"{textBox2.Text}\" үгийг устгах уу?", "Устгах",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            using (var con = new SQLiteConnection(ToliConn))
            {
                con.Open();
                using var cmd = new SQLiteCommand("DELETE FROM words WHERE id=@id", con);
                cmd.Parameters.AddWithValue("@id", id.Value);
                cmd.ExecuteNonQuery();
            }
            ClearInputs();
            LoadWords();
        }

        void ClearInputs()
        {
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            dgWords.ClearSelection();
            textBox2.Focus();
        }

        void AddInputParams(SQLiteCommand cmd)
        {
            cmd.Parameters.AddWithValue("@en", textBox2.Text.Trim());
            cmd.Parameters.AddWithValue("@mn", textBox3.Text.Trim());
            cmd.Parameters.AddWithValue("@ru", textBox4.Text.Trim());
        }

        // ================= САНАСАН ҮГС =================

        void LoadSaved()
        {
            dgvSaved.Rows.Clear();
            try
            {
                using var con = new SQLiteConnection(SavedConn);
                con.Open();
                using var cmd = new SQLiteCommand(
                    "SELECT id, english, mongolian, russian FROM saved_words ORDER BY id DESC", con);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    int i = dgvSaved.Rows.Add($"{Str(r, 1)} — {Str(r, 2)} — {Str(r, 3)}");
                    dgvSaved.Rows[i].Tag = r.GetInt64(0);
                }
            }
            catch (Exception ex)
            {
                toolStripStatusLabel1.Text = "Алдаа: " + ex.Message;
                return;
            }
            dgvSaved.ClearSelection();
            UpdateStatus();
        }

        void SaveSelectedWord()
        {
            var id = SelectedWordId();
            if (id == null || dgWords.CurrentRow == null)
            {
                MessageBox.Show("Санах үгээ жагсаалтаас сонгоно уу.");
                return;
            }
            var row = dgWords.CurrentRow;

            int added;
            using (var con = new SQLiteConnection(SavedConn))
            {
                con.Open();
                using var cmd = new SQLiteCommand(
                    "INSERT OR IGNORE INTO saved_words(word_id, english, mongolian, russian) VALUES(@w, @en, @mn, @ru)", con);
                cmd.Parameters.AddWithValue("@w", id.Value);
                cmd.Parameters.AddWithValue("@en", Cell(row, 1));
                cmd.Parameters.AddWithValue("@mn", Cell(row, 2));
                cmd.Parameters.AddWithValue("@ru", Cell(row, 3));
                added = cmd.ExecuteNonQuery();
            }
            LoadSaved();
            toolStripStatusLabel1.Text += added == 0
                ? " · Энэ үг аль хэдийн санагдсан"
                : $" · Санлаа: {Cell(row, 1)}";
        }

        void RemoveSaved()
        {
            if (dgvSaved.CurrentRow == null || dgvSaved.CurrentRow.Tag is not long id) return;
            if (MessageBox.Show($"\"{Cell(dgvSaved.CurrentRow, 0)}\"\nсанасан үгсээс хасах уу?", "Санасан үгс",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            using (var con = new SQLiteConnection(SavedConn))
            {
                con.Open();
                using var cmd = new SQLiteCommand("DELETE FROM saved_words WHERE id=@id", con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
            LoadSaved();
        }

        // ================= ТУСЛАХ =================

        void UpdateStatus()
        {
            toolStripStatusLabel1.Text = $"Нийт: {dgWords.Rows.Count} үг · Санасан: {dgvSaved.Rows.Count}";
        }

        static void Exec(SQLiteConnection con, string sql)
        {
            using var cmd = new SQLiteCommand(sql, con);
            cmd.ExecuteNonQuery();
        }

        static string Str(SQLiteDataReader r, int i) => r.IsDBNull(i) ? "" : Convert.ToString(r.GetValue(i)) ?? "";
        static string Cell(DataGridViewRow row, int i) => Convert.ToString(row.Cells[i].Value) ?? "";

       
private void btnAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Толь бичиг\n" +
                "Хувилбар: 1.0.0.0\n\n" +
                "Англи – Монгол – Орос толь бичиг.\n\n" +
                "Оюутны код: M.IT24D039\n" +
                "Оюутан: Г.Болоржин\n" +
                "Copyright © 2026",
                "Програмын тухай",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
    }
