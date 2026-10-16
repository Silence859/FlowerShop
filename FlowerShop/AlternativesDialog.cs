using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Npgsql;

namespace FlowerShop
{
    public partial class AlternativesDialog : Form
    {
        private int _shopId;
        private int _durationMin;
        public bool UserAccepted = false;
        public bool UserCancelled = false;
        public DateTime? SelectedSlot = null;
        public int? SelectedShopId = null;

        public AlternativesDialog(int shopId, int durationMin = 30)
        {
            InitializeComponent();
            _shopId = shopId;
            _durationMin = durationMin;
            BuildUI();
        }

        private void BuildUI()
        {
            Text = "Магазин перегружен";
            Size = new Size(720, 620);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;
            BackColor = Color.White;

            Controls.Add(new Label
            {
                Text = "Магазин перегружен",
                Left = 0,
                Top = 15,
                Width = 720,
                Height = 30,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(200, 60, 60)
            });
            Controls.Add(new Label
            {
                Text = "Все ближайшие слоты сборки заняты. Предлагаем альтернативы:",
                Left = 0,
                Top = 48,
                Width = 720,
                Height = 20,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                ForeColor = Color.Gray
            });

            Controls.Add(new Label
            {
                Text = "Свободные окна сборки в этом магазине:",
                Left = 20,
                Top = 85,
                Width = 660,
                Height = 22,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(46, 84, 130)
            });

            var dgvSlots = new DataGridView
            {
                Left = 20,
                Top = 112,
                Width = 660,
                Height = 180,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                BackgroundColor = Color.White
            };
            dgvSlots.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvSlots.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 240, 250);
            dgvSlots.DataSource = Db.Query(
                "SELECT free_start AS \"Начало\", free_end AS \"Окончание\" FROM find_free_slot(@s, @d, NOW()::timestamp)",
                new NpgsqlParameter("s", _shopId),
                new NpgsqlParameter("d", _durationMin));
            Controls.Add(dgvSlots);

            var btnPickSlot = new Button
            {
                Text = "Выбрать этот слот",
                Left = 20,
                Top = 300,
                Width = 250,
                Height = 34,
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnPickSlot.FlatAppearance.BorderSize = 0;
            btnPickSlot.Click += (_, _) =>
            {
                if (dgvSlots.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Выберите слот");
                    return;
                }
                SelectedSlot = Convert.ToDateTime(dgvSlots.SelectedRows[0].Cells["Начало"].Value);
                DialogResult = DialogResult.OK;
                Close();
            };
            Controls.Add(btnPickSlot);

            Controls.Add(new Label
            {
                Text = "Или оформить в другом магазине поблизости:",
                Left = 20,
                Top = 350,
                Width = 660,
                Height = 22,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(46, 84, 130)
            });

            var dgvShops = new DataGridView
            {
                Left = 20,
                Top = 377,
                Width = 660,
                Height = 130,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                BackgroundColor = Color.White
            };
            dgvShops.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvShops.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 240, 250);
            dgvShops.DataSource = Db.Query(
                "SELECT alt_shop_id AS \"ID\", alt_address AS \"Адрес\", free_slots AS \"Свободных слотов\" FROM find_alternative_shop(@s, NOW()::timestamp)",
                new NpgsqlParameter("s", _shopId));
            Controls.Add(dgvShops);

            var btnPickShop = new Button
            {
                Text = "Оформить в этом магазине",
                Left = 20,
                Top = 515,
                Width = 250,
                Height = 34,
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnPickShop.FlatAppearance.BorderSize = 0;
            btnPickShop.Click += (_, _) =>
            {
                if (dgvShops.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Выберите магазин");
                    return;
                }
                SelectedShopId = Convert.ToInt32(dgvShops.SelectedRows[0].Cells["ID"].Value);
                DialogResult = DialogResult.OK;
                Close();
            };
            Controls.Add(btnPickShop);

            var btnForce = new Button
            {
                Text = "Всё равно создать здесь",
                Left = 400,
                Top = 515,
                Width = 180,
                Height = 34,
                BackColor = Color.FromArgb(255, 152, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9)
            };
            btnForce.FlatAppearance.BorderSize = 0;
            btnForce.Click += (_, _) =>
            {
                UserAccepted = true;
                DialogResult = DialogResult.OK;
                Close();
            };
            Controls.Add(btnForce);

            var btnCancel = new Button
            {
                Text = "Отменить заказ",
                Left = 590,
                Top = 515,
                Width = 110,
                Height = 34,
                BackColor = Color.FromArgb(220, 220, 220),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9)
            };
            btnCancel.Click += (_, _) =>
            {
                UserCancelled = true;
                DialogResult = DialogResult.Cancel;
                Close();
            };
            Controls.Add(btnCancel);
        }
    }
}
