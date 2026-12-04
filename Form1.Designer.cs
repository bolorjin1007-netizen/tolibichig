namespace toli_bichig
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            cmbLang = new ComboBox();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnSave = new Button();
            btnClear = new Button();
            dgWords = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            dgvSaved = new DataGridView();
            colSaved = new DataGridViewTextBoxColumn();
            label8 = new Label();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            btnAbout = new Button();
            ((System.ComponentModel.ISupportInitialize)dgWords).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSaved).BeginInit();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 22);
            label1.Name = "label1";
            label1.Size = new Size(45, 20);
            label1.TabIndex = 0;
            label1.Text = "Хайх:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(560, 22);
            label2.Name = "label2";
            label2.Size = new Size(36, 20);
            label2.TabIndex = 1;
            label2.Text = "Хэл:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(15, 65);
            label3.Name = "label3";
            label3.Size = new Size(103, 20);
            label3.TabIndex = 2;
            label3.Text = "toli.db · words";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(515, 65);
            label4.Name = "label4";
            label4.Size = new Size(163, 20);
            label4.TabIndex = 3;
            label4.Text = "saved.db · saved_words";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(15, 597);
            label5.Name = "label5";
            label5.Size = new Size(51, 20);
            label5.TabIndex = 4;
            label5.Text = "Англи";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(265, 597);
            label6.Name = "label6";
            label6.Size = new Size(63, 20);
            label6.TabIndex = 5;
            label6.Text = "Монгол";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(520, 597);
            label7.Name = "label7";
            label7.Size = new Size(45, 20);
            label7.TabIndex = 6;
            label7.Text = "Орос";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(65, 15);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(470, 27);
            textBox1.TabIndex = 7;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(72, 597);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(185, 27);
            textBox2.TabIndex = 8;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(334, 597);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(180, 27);
            textBox3.TabIndex = 9;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(571, 597);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(182, 27);
            textBox4.TabIndex = 10;
            // 
            // cmbLang
            // 
            cmbLang.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLang.FormattingEnabled = true;
            cmbLang.Items.AddRange(new object[] { "Бүгд ", "Англи", "Монгол", "Орос" });
            cmbLang.Location = new Point(600, 15);
            cmbLang.Name = "cmbLang";
            cmbLang.Size = new Size(175, 28);
            cmbLang.TabIndex = 12;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(15, 640);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 13;
            btnAdd.Text = "+ Нэмэх";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(125, 640);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(94, 29);
            btnEdit.TabIndex = 14;
            btnEdit.Text = "Засах";
            btnEdit.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(235, 640);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 15;
            btnDelete.Text = "Устгах";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(192, 255, 192);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Location = new Point(455, 640);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 16;
            btnSave.Text = "Санах";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(345, 640);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 29);
            btnClear.TabIndex = 17;
            btnClear.Text = "Цэвэрлэх";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // dgWords
            // 
            dgWords.AllowUserToAddRows = false;
            dgWords.BackgroundColor = SystemColors.ButtonHighlight;
            dgWords.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgWords.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column4, Column5 });
            dgWords.GridColor = SystemColors.HighlightText;
            dgWords.Location = new Point(15, 90);
            dgWords.Name = "dgWords";
            dgWords.ReadOnly = true;
            dgWords.RowHeadersVisible = false;
            dgWords.RowHeadersWidth = 51;
            dgWords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgWords.Size = new Size(485, 480);
            dgWords.TabIndex = 18;
            dgWords.CellContentClick += dataGridView1_CellContentClick;
            // 
            // Column1
            // 
            Column1.HeaderText = "№";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            Column1.Width = 125;
            // 
            // Column2
            // 
            Column2.HeaderText = "Англи";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            Column2.Width = 125;
            // 
            // Column4
            // 
            Column4.HeaderText = "Монгол";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.ReadOnly = true;
            Column4.Width = 125;
            // 
            // Column5
            // 
            Column5.HeaderText = "Орос";
            Column5.MinimumWidth = 6;
            Column5.Name = "Column5";
            Column5.ReadOnly = true;
            Column5.Width = 125;
            // 
            // dgvSaved
            // 
            dgvSaved.AllowUserToAddRows = false;
            dgvSaved.BackgroundColor = Color.White;
            dgvSaved.BorderStyle = BorderStyle.None;
            dgvSaved.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(192, 255, 192);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.Green;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(192, 255, 192);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(40, 100, 50);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvSaved.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvSaved.ColumnHeadersHeight = 34;
            dgvSaved.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvSaved.Columns.AddRange(new DataGridViewColumn[] { colSaved });
            dgvSaved.EnableHeadersVisualStyles = false;
            dgvSaved.GridColor = Color.FromArgb(192, 255, 192);
            dgvSaved.Location = new Point(520, 90);
            dgvSaved.Name = "dgvSaved";
            dgvSaved.ReadOnly = true;
            dgvSaved.RowHeadersVisible = false;
            dgvSaved.RowHeadersWidth = 51;
            dgvSaved.RowTemplate.Height = 32;
            dgvSaved.Size = new Size(260, 180);
            dgvSaved.TabIndex = 19;
            dgvSaved.CellContentClick += dgvSaved_CellContentClick;
            // 
            // colSaved
            // 
            colSaved.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colSaved.HeaderText = "Санасан үгс";
            colSaved.MinimumWidth = 6;
            colSaved.Name = "colSaved";
            colSaved.ReadOnly = true;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(42, 672);
            label8.Name = "label8";
            label8.Size = new Size(0, 20);
            label8.TabIndex = 21;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1 });
            statusStrip1.Location = new Point(0, 686);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(790, 26);
            statusStrip1.TabIndex = 22;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(168, 20);
            toolStripStatusLabel1.Text = "Нийт: 10 үг · Санасан: 0";
            toolStripStatusLabel1.Click += toolStripStatusLabel1_Click;
            // 
            // btnAbout
            // 
            btnAbout.Location = new Point(646, 654);
            btnAbout.Name = "btnAbout";
            btnAbout.Size = new Size(129, 29);
            btnAbout.TabIndex = 23;
            btnAbout.Text = "Тухай";
            btnAbout.UseVisualStyleBackColor = true;
            btnAbout.Click += btnAbout_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(790, 712);
            Controls.Add(btnAbout);
            Controls.Add(statusStrip1);
            Controls.Add(label8);
            Controls.Add(dgvSaved);
            Controls.Add(dgWords);
            Controls.Add(btnClear);
            Controls.Add(btnSave);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(cmbLang);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Толь бичиг";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgWords).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSaved).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private ComboBox cmbLang;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnSave;
        private Button btnClear;
        private DataGridView dgWords;
        private DataGridView dgvSaved;
        private Label label8;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn colSaved;
        private Button btnAbout;
    }
}
