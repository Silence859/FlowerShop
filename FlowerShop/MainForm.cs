using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Npgsql;

namespace FlowerShop
{
    public partial class MainForm : Form
    {
        private DataGridView dgvPending;
        private DataGridView dgvProducts;
        private ComboBox cbCategory;
        private TextBox txtSearch;
        private NumericUpDown numMinPrice, numMaxPrice;
        private CheckBox chkOnlyAvailable;


        private DataGridView dgvOrders;
        private DataGridView dgvOrderItems;
        private ComboBox cbOrderStatus;
        private DateTimePicker dtFrom, dtTo;
        private Label lblOrdersCount, lblOrderInfo;
        private int? _selectedOrderId = null;


        private DataGridView dgvMaterials;
        private ComboBox cbMaterialType, cbMaterialShop;
        private Label lblMaterialsCount;
        private int? _selectedStockShopId = null;
        private int? _selectedMaterialId = null;


        private DataGridView dgvReport;
        private ComboBox cbReportType;
        private DateTimePicker dtReportFrom, dtReportTo;
        private Label lblReportTitle;


        private DataGridView dgvEmployees, dgvUsers;
        private ComboBox cbEmployeeCity, cbEmployeePosition;
        private TextBox txtEmployeeSearch;
        private int? _selectedEmployeeId = null;

        public MainForm()
        {
            InitializeComponent();
            BuildUI();
        }

        private void BuildUI()
        {
            Text = $"Цветочная сеть — {Session.FullName} ({Session.RoleName})";
            WindowState = FormWindowState.Maximized;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.WhiteSmoke;

            var topPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.FromArgb(46, 84, 130),
                Padding = new Padding(15, 0, 15, 0)
            };

            var lblHello = new Label
            {
                Text = $"{Session.FullName}   |   Роль: {Session.RoleName}" +
                       (Session.ShopId.HasValue ? $"   |   Магазин №{Session.ShopId}" : ""),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Dock = DockStyle.Left,
                AutoSize = true,
                
                TextAlign = ContentAlignment.MiddleLeft
            };
            topPanel.Controls.Add(lblHello);

            var btnLogout = new Button
            {
                Text = "Выйти",
                Dock = DockStyle.Right,
                Width = 100,
                BackColor = Color.FromArgb(200, 60, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (_, _) =>
            {
                if (MessageBox.Show("Выйти из системы?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Session.Clear();
                    Close();
                }
            };
            topPanel.Controls.Add(btnLogout);

            Controls.Add(topPanel);

            var tabs = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10)
            };

            tabs.TabPages.Add(new TabPage("Ассортимент") { Controls = { BuildAssortmentTab() } });

            if (!Session.IsAnalyst)
                tabs.TabPages.Add(new TabPage("Заказы") { Controls = { BuildOrdersTab() } });

            if (Session.IsManager || Session.IsFlorist || Session.IsAdmin)
                tabs.TabPages.Add(new TabPage("Материалы и запасы") { Controls = { BuildMaterialsTab() } });

            if (Session.IsAdmin || Session.IsAnalyst || Session.IsManager)
                tabs.TabPages.Add(new TabPage("Отчёты") { Controls = { BuildReportsTab() } });

            if (Session.IsAdmin)
            {
                tabs.TabPages.Add(new TabPage("Сотрудники") { Controls = { BuildEmployeesTab() } });
                tabs.TabPages.Add(new TabPage("Пользователи") { Controls = { BuildUsersTab() } });
            }

            if (Session.IsManager)
            {
                tabs.TabPages.Add(new TabPage("Верификация продавцов") { Controls = { BuildVerificationTab() } });
            }

            Controls.Add(tabs);
            tabs.BringToFront();
        }


        private Control BuildPlaceholder(string text)
        {
            return new Label
            {
                Text = text,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 14),
                ForeColor = Color.Gray
            };
        }


        private Control BuildAssortmentTab()
        {
            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

            var filterPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 110,
                BackColor = Color.White,
                Padding = new Padding(10)
            };

            filterPanel.Controls.Add(new Label
            {
                Text = "Категория:",
                Left = 10,
                Top = 15,
                Width = 80,
                Height = 20,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            });
            cbCategory = new ComboBox
            {
                Left = 95,
                Top = 12,
                Width = 180,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9)
            };
            cbCategory.SelectedIndexChanged += (_, _) => LoadProducts();
            filterPanel.Controls.Add(cbCategory);

            filterPanel.Controls.Add(new Label
            {
                Text = "Поиск:",
                Left = 290,
                Top = 15,
                Width = 60,
                Height = 20,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            });
            txtSearch = new TextBox
            {
                Left = 350,
                Top = 12,
                Width = 200,
                Font = new Font("Segoe UI", 9)
            };
            txtSearch.TextChanged += (_, _) => LoadProducts();
            filterPanel.Controls.Add(txtSearch);

            filterPanel.Controls.Add(new Label
            {
                Text = "Цена от:",
                Left = 570,
                Top = 15,
                Width = 60,
                Height = 20,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            });
            numMinPrice = new NumericUpDown
            {
                Left = 635,
                Top = 12,
                Width = 90,
                Maximum = 1000000,
                Minimum = 100,
                DecimalPlaces = 0,
                Font = new Font("Segoe UI", 9)
            };
            numMinPrice.ValueChanged += (_, _) => LoadProducts();
            filterPanel.Controls.Add(numMinPrice);

            filterPanel.Controls.Add(new Label
            {
                Text = "до:",
                Left = 735,
                Top = 15,
                Width = 25,
                Height = 20,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            });
            numMaxPrice = new NumericUpDown
            {
                Left = 765,
                Top = 12,
                Width = 90,
                Maximum = 1000000,
                Minimum = 0,
                DecimalPlaces = 0,
                Font = new Font("Segoe UI", 9)
            };
            numMaxPrice.ValueChanged += (_, _) => LoadProducts();
            filterPanel.Controls.Add(numMaxPrice);

            chkOnlyAvailable = new CheckBox
            {
                Text = "Только доступные",
                Left = 860,
                Top = 14,
                Width = 160,
                Height = 22,
                Font = new Font("Segoe UI", 9)
            };
            chkOnlyAvailable.CheckedChanged += (_, _) => LoadProducts();
            filterPanel.Controls.Add(chkOnlyAvailable);

            var btnReset = new Button
            {
                Text = "Сбросить фильтры",
                Left = 10,
                Top = 50,
                Width = 150,
                Height = 28,
                BackColor = Color.FromArgb(200, 200, 200),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9)
            };
            btnReset.Click += (_, _) =>
            {
                cbCategory.SelectedIndex = 0;
                txtSearch.Text = "";
                numMinPrice.Value = 100;
                numMaxPrice.Value = 0;
                chkOnlyAvailable.Checked = false;
            };
            filterPanel.Controls.Add(btnReset);
            if (Session.IsAdmin)
            {
                var btnAddProduct = new Button
                {
                    Text = "+ Добавить товар",
                    Left = 440,
                    Top = 50,
                    Width = 180,
                    Height = 28,
                    BackColor = Color.FromArgb(76, 175, 80),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold)
                };
                btnAddProduct.FlatAppearance.BorderSize = 0;
                btnAddProduct.Click += (_, _) => AddProductDialog();
                filterPanel.Controls.Add(btnAddProduct);
            }

            var lblCount = new Label
            {
                Name = "lblCount",
                Text = "Найдено: 0",
                Left = 170,
                Top = 55,
                Width = 250,
                Height = 22,
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                ForeColor = Color.Gray
            };
            filterPanel.Controls.Add(lblCount);

            panel.Controls.Add(filterPanel);

            dgvProducts = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White,
                Font = new Font("Segoe UI", 9),
                RowHeadersVisible = false
            };
            dgvProducts.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvProducts.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 240, 250);
            dgvProducts.CellDoubleClick += (_, e) =>
            {
                if (e.RowIndex >= 0 && (Session.IsAdmin || Session.IsManager))
                    EditProductDialog();
            };
            panel.Controls.Add(dgvProducts);
            dgvProducts.BringToFront();

            LoadCategories();
            LoadProducts();

            return panel;
        }
        private void LoadCategories()
        {
            try
            {
                var dt = Db.Query("SELECT category_id, name FROM category ORDER BY name");

                var row = dt.NewRow();
                row["category_id"] = 0;
                row["name"] = "Все категории";
                dt.Rows.InsertAt(row, 0);

                cbCategory.DisplayMember = "name";
                cbCategory.ValueMember = "category_id";
                cbCategory.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки категорий: " + ex.Message);
            }
        }
        private void LoadProducts()
        {
            if (dgvProducts == null) return;

            try
            {
                var useShop = Session.ShopId.HasValue;
                var priceCol = useShop ? "sp.local_price" : "p.price";
                var availCol = useShop ? "sp.is_active" : "p.is_available";

                var sql = new System.Text.StringBuilder();
                sql.Append(@"
                    SELECT p.product_id AS ""ID"",
                        p.name       AS ""Название"",
                        c.name       AS ""Категория"",
                        " + priceCol + @" AS ""Цена"",
                        p.assembly_time AS ""Сборка_мин"",
                        " + availCol + @" AS ""Доступен"",
                        p.description AS ""Описание""
                    FROM product p
                    JOIN category c ON c.category_id = p.category_id");

                if (useShop)
                    sql.Append(" JOIN shop_product sp ON sp.product_id = p.product_id AND sp.shop_id = @shop_id");

                sql.Append(" WHERE 1=1");

                var parameters = new List<NpgsqlParameter>();

                if (cbCategory.SelectedValue is int catId && catId > 0)
                {
                    sql.Append(" AND p.category_id = @cat");
                    parameters.Add(new NpgsqlParameter("cat", catId));
                }

                if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    sql.Append(" AND p.name ILIKE @search");
                    parameters.Add(new NpgsqlParameter("search", "%" + txtSearch.Text.Trim() + "%"));
                }

                if (numMinPrice.Value > 0)
                {
                    sql.Append($" AND {priceCol} >= @minp");
                    parameters.Add(new NpgsqlParameter("minp", numMinPrice.Value));
                }

                if (numMaxPrice.Value > 0)
                {
                    sql.Append($" AND {priceCol} <= @maxp");
                    parameters.Add(new NpgsqlParameter("maxp", numMaxPrice.Value));
                }

                if (chkOnlyAvailable.Checked)
                    sql.Append($" AND {availCol} = TRUE");

                if (useShop)
                    parameters.Add(new NpgsqlParameter("shop_id", Session.ShopId.Value));

                sql.Append(" ORDER BY p.product_id LIMIT 500");

                var dt = Db.Query(sql.ToString(), parameters.ToArray());
                dgvProducts.DataSource = dt;

                var lblCount = Controls.Find("lblCount", true);
                if (lblCount.Length > 0 && lblCount[0] is Label lbl)
                    lbl.Text = $"Найдено: {dt.Rows.Count}";

                if (dgvProducts.Columns.Contains("Цена"))
                    dgvProducts.Columns["Цена"].DefaultCellStyle.Format = "N2";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки товаров:\n" + ex.Message);
            }
        }
        private void EditProductDialog()
        {
            if (dgvProducts == null || dgvProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите товар");
                return;
            }

            var row = dgvProducts.SelectedRows[0];
            var productId = Convert.ToInt32(row.Cells["ID"].Value);

            try
            {
                var productDt = Db.Query(@"
            SELECT p.product_id, p.category_id, p.name, p.price,
                   p.assembly_time, p.is_available, p.description
            FROM product p
            WHERE p.product_id = @id",
                    new NpgsqlParameter("id", productId));

                if (productDt.Rows.Count == 0)
                {
                    MessageBox.Show("Товар не найден");
                    return;
                }
                var pr = productDt.Rows[0];

                DataRow? sp = null;
                if (Session.ShopId.HasValue)
                {
                    var spDt = Db.Query(@"
                SELECT local_price, is_active
                FROM shop_product
                WHERE shop_id = @s AND product_id = @p",
                        new NpgsqlParameter("s", Session.ShopId.Value),
                        new NpgsqlParameter("p", productId));
                    if (spDt.Rows.Count > 0) sp = spDt.Rows[0];
                }

                var form = new Form
                {
                    Text = $"Редактирование товара: {pr["name"]}",
                    Size = new Size(540, 560),
                    StartPosition = FormStartPosition.CenterParent,
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    MaximizeBox = false,
                    MinimizeBox = false
                };

                var txtName = new TextBox
                {
                    Left = 160,
                    Top = 20,
                    Width = 340,
                    Text = pr["name"].ToString(),
                    ReadOnly = !Session.IsAdmin,
                    BackColor = Session.IsAdmin ? Color.White : Color.LightGray
                };

                var cbCategory = new ComboBox
                {
                    Left = 160,
                    Top = 55,
                    Width = 340,
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Enabled = Session.IsAdmin
                };
                var catDt = Db.Query("SELECT category_id, name FROM category ORDER BY name");
                cbCategory.DataSource = catDt;
                cbCategory.DisplayMember = "name";
                cbCategory.ValueMember = "category_id";
                cbCategory.SelectedValue = Convert.ToInt32(pr["category_id"]);

                var numBasePrice = new NumericUpDown
                {
                    Left = 160,
                    Top = 90,
                    Width = 340,
                    Maximum = 10000000,
                    Minimum = 0,
                    DecimalPlaces = 2,
                    Value = Convert.ToDecimal(pr["price"]),
                    ReadOnly = !Session.IsAdmin,
                    Enabled = Session.IsAdmin
                };

                var numAssembly = new NumericUpDown
                {
                    Left = 160,
                    Top = 125,
                    Width = 340,
                    Maximum = 1440,
                    Minimum = 1,
                    Value = pr["assembly_time"] == DBNull.Value
                        ? 30
                        : Convert.ToInt32(pr["assembly_time"]),
                    Enabled = Session.IsAdmin
                };

                var chkAvailable = new CheckBox
                {
                    Text = "Доступен (общая доступность в product)",
                    Left = 160,
                    Top = 160,
                    Width = 340,
                    Checked = Convert.ToBoolean(pr["is_available"]),
                    Enabled = Session.IsAdmin
                };

                var txtDescription = new TextBox
                {
                    Left = 160,
                    Top = 190,
                    Width = 340,
                    Height = 60,
                    Multiline = true,
                    Text = pr["description"] == DBNull.Value ? "" : pr["description"].ToString(),
                    ReadOnly = !Session.IsAdmin,
                    BackColor = Session.IsAdmin ? Color.White : Color.LightGray
                };

                Control[] shopControls = new Control[0];
                NumericUpDown? numLocalPrice = null;
                CheckBox? chkShopActive = null;

                if (Session.ShopId.HasValue && sp != null)
                {
                    var lblShopInfo = new Label
                    {
                        Text = $"────────────────── Магазин №{Session.ShopId} ──────────────────",
                        Left = 15,
                        Top = 270,
                        Width = 490,
                        Font = new Font("Segoe UI", 9, FontStyle.Bold),
                        ForeColor = Color.FromArgb(46, 84, 130),
                        TextAlign = ContentAlignment.MiddleCenter
                    };

                    var lblLocalPrice = new Label { Text = "Локальная цена:", Left = 15, Top = 305, Width = 140 };
                    numLocalPrice = new NumericUpDown
                    {
                        Left = 160,
                        Top = 303,
                        Width = 340,
                        Maximum = 10000000,
                        Minimum = 0,
                        DecimalPlaces = 2,
                        Value = sp["local_price"] == DBNull.Value
                            ? Convert.ToDecimal(pr["price"])
                            : Convert.ToDecimal(sp["local_price"])
                    };

                    chkShopActive = new CheckBox
                    {
                        Text = "Активен в ассортименте магазина",
                        Left = 160,
                        Top = 340,
                        Width = 340,
                        Checked = sp["is_active"] == DBNull.Value ? true : Convert.ToBoolean(sp["is_active"])
                    };

                    shopControls = new Control[]
                    {
                lblShopInfo, lblLocalPrice, numLocalPrice, chkShopActive
                    };
                }

                var btnSave = new Button
                {
                    Text = "Сохранить",
                    Left = 340,
                    Top = 420,
                    Width = 160,
                    Height = 35,
                    BackColor = Color.FromArgb(76, 175, 80),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };

                btnSave.Click += (_, _) =>
                {
                    try
                    {
                        if (Session.IsAdmin)
                        {
                            Db.Execute(@"
                        UPDATE product
                           SET name = @name,
                               category_id = @cat,
                               price = @price,
                               assembly_time = @at,
                               is_available = @av,
                               description = @desc
                         WHERE product_id = @id",
                                new NpgsqlParameter("name", txtName.Text.Trim()),
                                new NpgsqlParameter("cat", cbCategory.SelectedValue),
                                new NpgsqlParameter("price", numBasePrice.Value),
                                new NpgsqlParameter("at", (int)numAssembly.Value),
                                new NpgsqlParameter("av", chkAvailable.Checked),
                                new NpgsqlParameter("desc", string.IsNullOrWhiteSpace(txtDescription.Text)
                                                                ? (object)DBNull.Value : txtDescription.Text.Trim()),
                                new NpgsqlParameter("id", productId));
                        }

                        if (Session.ShopId.HasValue && numLocalPrice != null && chkShopActive != null)
                        {
                            var exists = Convert.ToInt64(Db.Scalar(
                                "SELECT COUNT(*) FROM shop_product WHERE shop_id=@s AND product_id=@p",
                                new NpgsqlParameter("s", Session.ShopId.Value),
                                new NpgsqlParameter("p", productId))) > 0;

                            if (exists)
                            {
                                Db.Execute(@"
                            UPDATE shop_product
                               SET local_price = @lp,
                                   is_active = @act
                             WHERE shop_id = @s AND product_id = @p",
                                    new NpgsqlParameter("lp", numLocalPrice.Value),
                                    new NpgsqlParameter("act", chkShopActive.Checked),
                                    new NpgsqlParameter("s", Session.ShopId.Value),
                                    new NpgsqlParameter("p", productId));
                            }
                            else
                            {
                                Db.Execute(@"
                            INSERT INTO shop_product (shop_id, product_id, local_price, is_active)
                            VALUES (@s, @p, @lp, @act)",
                                    new NpgsqlParameter("s", Session.ShopId.Value),
                                    new NpgsqlParameter("p", productId),
                                    new NpgsqlParameter("lp", numLocalPrice.Value),
                                    new NpgsqlParameter("act", chkShopActive.Checked));
                            }
                        }

                        MessageBox.Show("Изменения сохранены");
                        form.Close();
                        LoadProducts();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка: " + ex.Message);
                    }
                };

                var controls = new List<Control>
        {
            new Label { Text = "Название:",       Left = 15, Top = 23,  Width = 140 },
            txtName,
            new Label { Text = "Категория:",      Left = 15, Top = 58,  Width = 140 },
            cbCategory,
            new Label { Text = "Базовая цена:",   Left = 15, Top = 93,  Width = 140 },
            numBasePrice,
            new Label { Text = "Сборка, мин:",    Left = 15, Top = 128, Width = 140 },
            numAssembly,
            chkAvailable,
            new Label { Text = "Описание:",       Left = 15, Top = 193, Width = 140 },
            txtDescription
        };

                controls.AddRange(shopControls);
                controls.Add(btnSave);

                form.Controls.AddRange(controls.ToArray());
                form.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
        private void AddProductDialog()
        {
            var form = new Form
            {
                Text = "Новый товар",
                Size = new Size(540, 460),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var txtName = new TextBox { Left = 160, Top = 20, Width = 340 };

            var cbCategory = new ComboBox
            {
                Left = 160,
                Top = 55,
                Width = 340,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            var catDt = Db.Query("SELECT category_id, name FROM category ORDER BY name");
            cbCategory.DataSource = catDt;
            cbCategory.DisplayMember = "name";
            cbCategory.ValueMember = "category_id";

            var numPrice = new NumericUpDown
            {
                Left = 160,
                Top = 90,
                Width = 340,
                Maximum = 10000000,
                Minimum = 0,
                DecimalPlaces = 2,
                Value = 1000
            };

            var numAssembly = new NumericUpDown
            {
                Left = 160,
                Top = 125,
                Width = 340,
                Maximum = 1440,
                Minimum = 1,
                Value = 30
            };

            var chkAvailable = new CheckBox
            {
                Text = "Доступен",
                Left = 160,
                Top = 160,
                Width = 340,
                Checked = true
            };

            var txtDescription = new TextBox
            {
                Left = 160,
                Top = 190,
                Width = 340,
                Height = 80,
                Multiline = true
            };

            var btnOK = new Button
            {
                Text = "Создать",
                Left = 340,
                Top = 290,
                Width = 160,
                Height = 35,
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnOK.Click += (_, _) =>
            {
                try
                {
                    Db.Execute(@"
                INSERT INTO product (category_id, name, price, assembly_time, is_available, description)
                VALUES (@cat, @name, @price, @at, @av, @desc)",
                        new NpgsqlParameter("cat", cbCategory.SelectedValue),
                        new NpgsqlParameter("name", txtName.Text.Trim()),
                        new NpgsqlParameter("price", numPrice.Value),
                        new NpgsqlParameter("at", (int)numAssembly.Value),
                        new NpgsqlParameter("av", chkAvailable.Checked),
                        new NpgsqlParameter("desc", string.IsNullOrWhiteSpace(txtDescription.Text)
                                                        ? (object)DBNull.Value : txtDescription.Text.Trim()));

                    MessageBox.Show("Товар добавлен");
                    form.Close();
                    LoadProducts();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            };

            form.Controls.AddRange(new Control[]
            {
        new Label { Text = "Название:",      Left = 15, Top = 23,  Width = 140 },
        txtName,
        new Label { Text = "Категория:",     Left = 15, Top = 58,  Width = 140 },
        cbCategory,
        new Label { Text = "Базовая цена:",  Left = 15, Top = 93,  Width = 140 },
        numPrice,
        new Label { Text = "Сборка, мин:",   Left = 15, Top = 128, Width = 140 },
        numAssembly,
        chkAvailable,
        new Label { Text = "Описание:",      Left = 15, Top = 193, Width = 140 },
        txtDescription,
        btnOK
            });

            form.ShowDialog();
        }



        private Control BuildOrdersTab()
        {
            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
            var filterPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.White,
                Padding = new Padding(10)
            };

            filterPanel.Controls.Add(new Label { Text = "Статус:", Left = 10, Top = 15, Width = 55, Height = 20, Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            cbOrderStatus = new ComboBox
            {
                Left = 70,
                Top = 12,
                Width = 150,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9)
            };
            cbOrderStatus.SelectedIndexChanged += (_, _) => LoadOrders();
            filterPanel.Controls.Add(cbOrderStatus);

            filterPanel.Controls.Add(new Label { Text = "С:", Left = 235, Top = 15, Width = 25, Height = 20, Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            dtFrom = new DateTimePicker
            {
                Left = 260,
                Top = 12,
                Width = 130,
                Format = DateTimePickerFormat.Short,
                Font = new Font("Segoe UI", 9)
            };
            dtFrom.ValueChanged += (_, _) => LoadOrders();
            filterPanel.Controls.Add(dtFrom);

            filterPanel.Controls.Add(new Label { Text = "по:", Left = 400, Top = 15, Width = 30, Height = 20, Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            dtTo = new DateTimePicker
            {
                Left = 435,
                Top = 12,
                Width = 130,
                Format = DateTimePickerFormat.Short,
                Font = new Font("Segoe UI", 9)
            };
            dtTo.ValueChanged += (_, _) => LoadOrders();
            filterPanel.Controls.Add(dtTo);

            var btnRefresh = new Button
            {
                Text = "Обновить",
                Left = 585,
                Top = 11,
                Width = 100,
                Height = 28,
                BackColor = Color.FromArgb(200, 200, 200),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9)
            };
            btnRefresh.Click += (_, _) => LoadOrders();
            filterPanel.Controls.Add(btnRefresh);

            if (Session.IsSeller || Session.IsManager)
            {
                var btnNew = new Button
                {
                    Text = "+ Новый заказ",
                    Left = 700,
                    Top = 11,
                    Width = 150,
                    Height = 28,
                    BackColor = Color.FromArgb(76, 175, 80),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold)
                };
                btnNew.FlatAppearance.BorderSize = 0;
                btnNew.Click += (_, _) => CreateNewOrderDialog();
                filterPanel.Controls.Add(btnNew);
            }

            lblOrdersCount = new Label
            {
                Text = "Найдено: 0",
                Left = 870,
                Top = 17,
                Width = 200,
                Height = 22,
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                ForeColor = Color.Gray
            };
            filterPanel.Controls.Add(lblOrdersCount);

            panel.Controls.Add(filterPanel);

            var split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterDistance = 700
            };

            dgvOrders = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White,
                Font = new Font("Segoe UI", 9),
                RowHeadersVisible = false
            };
            dgvOrders.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvOrders.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 240, 250);

            dgvOrders.CellFormatting += (s, e) =>
            {
                string colName = dgvOrders.Columns[e.ColumnIndex].Name;
                if ((colName == "Тип" || colName == "Статус") && e.Value != null)
                {
                    e.Value = TranslateValue(e.Value.ToString());
                }
            };

            dgvOrders.SelectionChanged += (_, _) => LoadSelectedOrderItems();
            split.Panel1.Controls.Add(dgvOrders);

            var detailsPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(10)
            };

            lblOrderInfo = new Label
            {
                Dock = DockStyle.Top,
                Height = 120,
                Font = new Font("Segoe UI", 10),
                Text = "Выберите заказ для просмотра деталей",
                Padding = new Padding(5)
            };
            detailsPanel.Controls.Add(lblOrderInfo);

            dgvOrderItems = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                Font = new Font("Segoe UI", 9),
                RowHeadersVisible = false
            };
            dgvOrderItems.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvOrderItems.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 240, 250);
            detailsPanel.Controls.Add(dgvOrderItems);
            dgvOrderItems.BringToFront();

            if (Session.IsManager || Session.IsSeller)
            {
                var statusPanel = new Panel
                {
                    Dock = DockStyle.Bottom,
                    Height = 60,
                    BackColor = Color.WhiteSmoke,
                    Padding = new Padding(5)
                };

                statusPanel.Controls.Add(new Label
                {
                    Text = "Изменить статус заказа:",
                    Left = 5,
                    Top = 20,
                    Width = 170,
                    Height = 20,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold)
                });

                var cbNewStatus = new ComboBox
                {
                    Left = 180,
                    Top = 17,
                    Width = 150,
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Font = new Font("Segoe UI", 9)
                };
                cbNewStatus.Items.AddRange(new object[]
                {
            "new", "assembling", "ready", "delivering", "done", "cancelled"
                });
                cbNewStatus.SelectedIndex = 0;
                statusPanel.Controls.Add(cbNewStatus);

                var btnApply = new Button
                {
                    Text = "Применить",
                    Left = 340,
                    Top = 16,
                    Width = 100,
                    Height = 28,
                    BackColor = Color.FromArgb(76, 175, 80),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold)
                };
                btnApply.FlatAppearance.BorderSize = 0;
                btnApply.Click += (_, _) =>
                {
                    if (_selectedOrderId == null)
                    {
                        MessageBox.Show("Сначала выберите заказ");
                        return;
                    }
                    try
                    {
                        Db.Execute("UPDATE orders SET status = @st::order_status WHERE order_id = @id",
                            new NpgsqlParameter("st", cbNewStatus.SelectedItem.ToString()),
                            new NpgsqlParameter("id", _selectedOrderId.Value));
                        MessageBox.Show("Статус обновлён");
                        LoadOrders();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка: " + ex.Message);
                    }
                };
                statusPanel.Controls.Add(btnApply);

                detailsPanel.Controls.Add(statusPanel);
            }

            split.Panel2.Controls.Add(detailsPanel);
            panel.Controls.Add(split);
            split.BringToFront();

            LoadOrderStatuses();
            LoadOrders();

            return panel;
        }
        private void LoadOrderStatuses()
        {
            cbOrderStatus.Items.Clear();
            cbOrderStatus.Items.Add("Все статусы");
            cbOrderStatus.Items.AddRange(new object[]
            {
        "new", "assembling", "ready", "delivering", "done", "cancelled"
            });
            cbOrderStatus.SelectedIndex = 0;
        }
        private void LoadOrders()
        {
            if (dgvOrders == null) return;
            try
            {
                var sql = @"
            SELECT o.order_id    AS ""№"",
                   o.created_at  AS ""Создан"",
                   c.full_name   AS ""Клиент"",
                   s.address     AS ""Магазин"",
                   o.order_type::text AS ""Тип"",
                   o.status::text     AS ""Статус"",
                   o.total       AS ""Сумма, ₽""
            FROM orders o
            JOIN customer c ON c.customer_id = o.customer_id
            JOIN shop s     ON s.shop_id     = o.shop_id
            WHERE o.created_at::date BETWEEN @from AND @to";

                var parameters = new List<NpgsqlParameter>
        {
            new NpgsqlParameter("from", dtFrom.Value.Date),
            new NpgsqlParameter("to",   dtTo.Value.Date)
        };

                if (cbOrderStatus.SelectedIndex > 0)
                {
                    sql += " AND o.status::text = @st";
                    parameters.Add(new NpgsqlParameter("st", cbOrderStatus.SelectedItem.ToString()));
                }

                sql += " ORDER BY o.created_at DESC LIMIT 500";

                var dt = Db.Query(sql, parameters.ToArray());
                dgvOrders.DataSource = dt;

                if (dgvOrders.Columns.Contains("Сумма, ₽"))
                    dgvOrders.Columns["Сумма, ₽"].DefaultCellStyle.Format = "N2";

                lblOrdersCount.Text = $"Найдено: {dt.Rows.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки заказов: " + ex.Message);
            }
        }
        private void LoadSelectedOrderItems()
        {
            if (dgvOrders == null || dgvOrders.SelectedRows.Count == 0)
            {
                _selectedOrderId = null;
                dgvOrderItems.DataSource = null;
                lblOrderInfo.Text = "Выберите заказ для просмотра деталей";
                return;
            }

            try
            {
                _selectedOrderId = Convert.ToInt32(dgvOrders.SelectedRows[0].Cells["№"].Value);

                var orderInfo = Db.Query(@"
            SELECT o.order_id, o.created_at, o.desired_at,
                   o.order_type::text AS order_type,
                   o.status::text     AS status,
                   o.special_wishes, o.total,
                   c.full_name AS client, c.phone AS client_phone,
                   s.address AS shop_address,
                   e.full_name AS florist
            FROM orders o
            JOIN customer c ON c.customer_id = o.customer_id
            JOIN shop s     ON s.shop_id     = o.shop_id
            LEFT JOIN assembly_slot a ON a.order_id = o.order_id
            LEFT JOIN employee e      ON e.employee_id = a.florist_id
            WHERE o.order_id = @id
            LIMIT 1",
                    new NpgsqlParameter("id", _selectedOrderId.Value));

                if (orderInfo.Rows.Count > 0)
                {
                    var r = orderInfo.Rows[0];
                    lblOrderInfo.Text =
                        $"📋 Заказ №{r["order_id"]}\r\n" +
                        $"Клиент: {r["client"]} ({r["client_phone"]})\r\n" +
                        $"Магазин: {r["shop_address"]}\r\n" +
                        $"Создан: {Convert.ToDateTime(r["created_at"]):dd.MM.yyyy HH:mm}\r\n" +
                        $"Тип: {r["order_type"]}   Статус: {r["status"]}\r\n" +
                        $"Флорист: {(r["florist"] == DBNull.Value ? "не назначен" : r["florist"])}\r\n" +
                        $"Пожелания: {(r["special_wishes"] == DBNull.Value ? "—" : r["special_wishes"])}\r\n" +
                        $"Итого: {Convert.ToDecimal(r["total"]):N2} ₽";
                }

                // Позиции заказа
                var items = Db.Query(@"
            SELECT oi.product_id  AS ""ID"",
                   p.name         AS ""Товар"",
                   oi.quantity    AS ""Кол-во"",
                   oi.price       AS ""Цена, ₽"",
                   oi.quantity * oi.price AS ""Сумма, ₽""
            FROM order_item oi
            JOIN product p ON p.product_id = oi.product_id
            WHERE oi.order_id = @id
            ORDER BY oi.product_id",
                    new NpgsqlParameter("id", _selectedOrderId.Value));

                dgvOrderItems.DataSource = items;

                if (dgvOrderItems.Columns.Contains("Цена, ₽"))
                    dgvOrderItems.Columns["Цена, ₽"].DefaultCellStyle.Format = "N2";
                if (dgvOrderItems.Columns.Contains("Сумма, ₽"))
                    dgvOrderItems.Columns["Сумма, ₽"].DefaultCellStyle.Format = "N2";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки позиций: " + ex.Message);
            }
        }
        private void CreateNewOrderDialog()
        {
            var form = new Form
            {
                Text = "Новый заказ",
                Size = new Size(600, 500),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lblClient = new Label { Text = "Клиент:", Left = 15, Top = 20, Width = 100 };
            var cbClient = new ComboBox
            {
                Left = 120,
                Top = 17,
                Width = 440,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            var clientsDt = Db.Query("SELECT customer_id, full_name || ' (' || phone || ')' AS display FROM customer ORDER BY full_name");
            cbClient.DataSource = clientsDt;
            cbClient.DisplayMember = "display";
            cbClient.ValueMember = "customer_id";

            var lblType = new Label { Text = "Тип:", Left = 15, Top = 60, Width = 100 };
            var cbType = new ComboBox
            {
                Left = 120,
                Top = 57,
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            var typeDt = new DataTable();
            typeDt.Columns.Add("code", typeof(string));
            typeDt.Columns.Add("display", typeof(string));

            typeDt.Rows.Add("pickup", "Самовывоз (pickup)");
            typeDt.Rows.Add("delivery", "Доставка (delivery)");

            cbType.DataSource = typeDt;
            cbType.DisplayMember = "display";
            cbType.ValueMember = "code";

            var lblWishes = new Label { Text = "Пожелания:", Left = 15, Top = 100, Width = 100 };
            var txtWishes = new TextBox { Left = 120, Top = 97, Width = 440, Height = 60, Multiline = true };

            var lblItems = new Label { Text = "Позиции:", Left = 15, Top = 170, Width = 100 };
            var dgvNew = new DataGridView
            {
                Left = 15,
                Top = 195,
                Width = 545,
                Height = 200,
                AllowUserToAddRows = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false
            };
            var productsDt = Db.Query("SELECT product_id, name, price FROM product ORDER BY name");
            dgvNew.Columns.Add(new DataGridViewComboBoxColumn
            {
                Name = "Product",
                HeaderText = "Товар",
                DataSource = productsDt,
                DisplayMember = "name",
                ValueMember = "product_id",
                Width = 300
            });
            dgvNew.Columns.Add(new DataGridViewTextBoxColumn { Name = "Qty", HeaderText = "Кол-во", Width = 80 });
            dgvNew.Columns.Add(new DataGridViewTextBoxColumn { Name = "Price", HeaderText = "Цена", Width = 100 });

            var btnOK = new Button
            {
                Text = "Создать",
                Left = 400,
                Top = 410,
                Width = 160,
                Height = 35,
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnOK.Click += (_, _) =>
            {
                try
                {
                    int customerId = Convert.ToInt32(cbClient.SelectedValue);
                    var items = new List<(int pid, int qty, decimal price)>();

                    foreach (DataGridViewRow row in dgvNew.Rows)
                    {
                        if (row.IsNewRow) continue;
                        if (row.Cells["Product"].Value == null) continue;
                        var pid = Convert.ToInt32(row.Cells["Product"].Value);
                        var qty = Convert.ToInt32(row.Cells["Qty"].Value ?? 0);
                        if (qty <= 0) continue;

                        var price = Convert.ToDecimal(
                            productsDt.Select($"product_id = {pid}")[0]["price"]);
                        items.Add((pid, qty, price));
                    }

                    if (items.Count == 0)
                    {
                        MessageBox.Show("Добавьте хотя бы одну позицию");
                        return;
                    }

                    int currentShopId = Session.ShopId ?? 1;
                    int? targetShopId = currentShopId;

                    var freeSlotsCount = Convert.ToInt64(Db.Scalar(
                        "SELECT COUNT(*) FROM find_free_slot(@s, 30, NOW()::timestamp)",
                        new NpgsqlParameter("s", currentShopId)));

                    if (freeSlotsCount < 3)
                    {
                        using var dlg = new AlternativesDialog(currentShopId, 30);
                        dlg.ShowDialog(this);

                        if (dlg.UserCancelled)
                            return;

                        if (dlg.SelectedShopId.HasValue)
                            targetShopId = dlg.SelectedShopId.Value;
                    }

                    using var conn = Db.Open();
                    using var tx = conn.BeginTransaction();

                    int newOrderId;
                    using (var cmd = new NpgsqlCommand(
                        @"INSERT INTO orders (customer_id, shop_id, created_at, order_type, status, special_wishes, total)
                  VALUES (@c, @s, NOW(), @t::order_type_enum, 'new'::order_status, @w, 0)
                  RETURNING order_id", conn, tx))
                    {
                        cmd.Parameters.AddWithValue("c", customerId);
                        cmd.Parameters.AddWithValue("s", targetShopId.Value);

                        cmd.Parameters.AddWithValue("t", cbType.SelectedValue.ToString());

                        cmd.Parameters.AddWithValue("w", string.IsNullOrWhiteSpace(txtWishes.Text) ? (object)DBNull.Value : txtWishes.Text);
                        newOrderId = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    foreach (var (pid, qty, price) in items)
                    {
                        using var cmd = new NpgsqlCommand(
                            @"INSERT INTO order_item (order_id, product_id, quantity, price)
                      VALUES (@o, @p, @q, @pr)", conn, tx);
                        cmd.Parameters.AddWithValue("o", newOrderId);
                        cmd.Parameters.AddWithValue("p", pid);
                        cmd.Parameters.AddWithValue("q", qty);
                        cmd.Parameters.AddWithValue("pr", price);
                        cmd.ExecuteNonQuery();
                    }

                    tx.Commit();

                    if (targetShopId != currentShopId)
                        MessageBox.Show($"Заказ №{newOrderId} создан в другом магазине!");
                    else
                        MessageBox.Show($"Заказ №{newOrderId} создан!");

                    form.Close();
                    LoadOrders();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка создания заказа: " + ex.Message);
                }
            };

            form.Controls.AddRange(new Control[]
            {
        lblClient, cbClient, lblType, cbType, lblWishes, txtWishes,
        lblItems, dgvNew, btnOK
            });
            form.ShowDialog();
        }


        private Control BuildMaterialsTab()
        {
            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

            var filterPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 90,
                BackColor = Color.White,
                Padding = new Padding(10)
            };

            filterPanel.Controls.Add(new Label
            {
                Text = "Тип:",
                Left = 10,
                Top = 15,
                Width = 40,
                Height = 20,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            });
            cbMaterialType = new ComboBox
            {
                Left = 55,
                Top = 12,
                Width = 180,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9)
            };
            cbMaterialType.Items.AddRange(new object[]
            {
        "Все типы", "flower", "greenery", "packaging", "ribbon", "foam"
            });
            cbMaterialType.SelectedIndex = 0;
            cbMaterialType.SelectedIndexChanged += (_, _) => LoadMaterials();
            filterPanel.Controls.Add(cbMaterialType);

            if (Session.IsAdmin)
            {
                filterPanel.Controls.Add(new Label
                {
                    Text = "Магазин:",
                    Left = 250,
                    Top = 15,
                    Width = 70,
                    Height = 20,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold)
                });
                cbMaterialShop = new ComboBox
                {
                    Left = 325,
                    Top = 12,
                    Width = 300,
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Font = new Font("Segoe UI", 9)
                };
                cbMaterialShop.SelectedIndexChanged += (_, _) => LoadMaterials();
                filterPanel.Controls.Add(cbMaterialShop);

                var shopsDt = Db.Query("SELECT shop_id, address FROM shop ORDER BY shop_id");
                var rowAll = shopsDt.NewRow();
                rowAll["shop_id"] = 0;
                rowAll["address"] = "Все магазины";
                shopsDt.Rows.InsertAt(rowAll, 0);
                cbMaterialShop.DisplayMember = "address";
                cbMaterialShop.ValueMember = "shop_id";
                cbMaterialShop.DataSource = shopsDt;
            }

            var btnRefresh = new Button
            {
                Text = "Обновить",
                Left = 10,
                Top = 50,
                Width = 150,
                Height = 28,
                BackColor = Color.FromArgb(200, 200, 200),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9)
            };
            btnRefresh.Click += (_, _) => LoadMaterials();
            filterPanel.Controls.Add(btnRefresh);

            if (Session.IsFlorist || Session.IsManager)
            {
                var btnRequest = new Button
                {
                    Text = "+ Запрос на закупку",
                    Left = 175,
                    Top = 50,
                    Width = 180,
                    Height = 28,
                    BackColor = Color.FromArgb(255, 152, 0),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold)
                };
                btnRequest.FlatAppearance.BorderSize = 0;
                btnRequest.Click += (_, _) => CreateMaterialRequestDialog();
                filterPanel.Controls.Add(btnRequest);
            }

            lblMaterialsCount = new Label
            {
                Text = "Найдено: 0",
                Left = 370,
                Top = 55,
                Width = 250,
                Height = 22,
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                ForeColor = Color.Gray
            };
            filterPanel.Controls.Add(lblMaterialsCount);

            panel.Controls.Add(filterPanel);

            var split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterDistance = 700
            };

            var leftPanel = new Panel { Dock = DockStyle.Fill };

            dgvMaterials = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White,
                Font = new Font("Segoe UI", 9),
                RowHeadersVisible = false
            };
            dgvMaterials.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvMaterials.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 240, 250);

            dgvMaterials.CellFormatting += (s, e) =>
            {
                if (dgvMaterials.Columns[e.ColumnIndex].Name == "Тип" && e.Value != null)
                {
                    e.Value = TranslateValue(e.Value.ToString());
                }
            };

            dgvMaterials.SelectionChanged += (_, _) => LoadSelectedMaterialBatches();
            dgvMaterials.CellDoubleClick += (_, e) =>
            {
                if (e.RowIndex >= 0) EditStockQuantity();
            };
            leftPanel.Controls.Add(dgvMaterials);

            if (Session.IsManager || Session.IsFlorist || Session.IsAdmin)
            {
                var editPanel = new Panel
                {
                    Dock = DockStyle.Bottom,
                    Height = 60,
                    BackColor = Color.WhiteSmoke,
                    Padding = new Padding(10)
                };

                editPanel.Controls.Add(new Label
                {
                    Text = "Изменить остаток (двойной клик по строке):",
                    Left = 5,
                    Top = 20,
                    Width = 280,
                    Height = 20,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold)
                });

                var numNewQty = new NumericUpDown
                {
                    Name = "numNewQty",
                    Left = 295,
                    Top = 17,
                    Width = 100,
                    Maximum = 1000000,
                    Minimum = 0,
                    DecimalPlaces = 2,
                    Font = new Font("Segoe UI", 9)
                };
                editPanel.Controls.Add(numNewQty);

                var btnUpdateStock = new Button
                {
                    Text = "Применить",
                    Left = 405,
                    Top = 16,
                    Width = 120,
                    Height = 28,
                    BackColor = Color.FromArgb(76, 175, 80),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold)
                };
                btnUpdateStock.FlatAppearance.BorderSize = 0;
                btnUpdateStock.Click += (_, _) =>
                {
                    if (_selectedMaterialId == null || _selectedStockShopId == null)
                    {
                        MessageBox.Show("Выберите материал в таблице");
                        return;
                    }
                    try
                    {
                        Db.Execute(
                            @"UPDATE material_stock SET quantity = @q
                      WHERE shop_id = @s AND material_id = @m",
                            new NpgsqlParameter("q", numNewQty.Value),
                            new NpgsqlParameter("s", _selectedStockShopId.Value),
                            new NpgsqlParameter("m", _selectedMaterialId.Value));
                        MessageBox.Show("Остаток обновлён");
                        LoadMaterials();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка: " + ex.Message);
                    }
                };
                editPanel.Controls.Add(btnUpdateStock);

                leftPanel.Controls.Add(editPanel);
                editPanel.BringToFront();
            }

            split.Panel1.Controls.Add(leftPanel);

            var rightPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

            rightPanel.Controls.Add(new Label
            {
                Text = "📦 Партии поставок (сроки годности)",
                Dock = DockStyle.Top,
                Height = 30,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(46, 84, 130)
            });

            var dgvBatches = new DataGridView
            {
                Name = "dgvBatches",
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                Font = new Font("Segoe UI", 9),
                RowHeadersVisible = false
            };
            dgvBatches.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvBatches.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 240, 250);
            rightPanel.Controls.Add(dgvBatches);
            dgvBatches.BringToFront();

            split.Panel2.Controls.Add(rightPanel);
            panel.Controls.Add(split);
            split.BringToFront();

            LoadMaterials();

            return panel;
        }
        private void LoadMaterials()
        {
            if (dgvMaterials == null) return;
            try
            {
                int? shopFilter = null;
                if (Session.ShopId.HasValue)
                    shopFilter = Session.ShopId.Value;
                else if (cbMaterialShop != null && cbMaterialShop.SelectedValue is int s && s > 0)
                    shopFilter = s;

                var sql = @"
            SELECT m.material_id AS ""ID"",
                   m.name        AS ""Название"",
                   m.type::text  AS ""Тип"",
                   m.unit        AS ""Ед."",
                   m.expiration_date AS ""Срок годн., дн"",
                   ms.shop_id    AS ""Магазин"",
                   COALESCE(ms.quantity, 0) || ' ' || m.unit AS ""Остаток""
            FROM material m
            LEFT JOIN material_stock ms ON ms.material_id = m.material_id
            WHERE 1=1";

                var parameters = new List<NpgsqlParameter>();

                if (shopFilter.HasValue)
                {
                    sql += " AND ms.shop_id = @shop";
                    parameters.Add(new NpgsqlParameter("shop", shopFilter.Value));
                }

                if (cbMaterialType != null && cbMaterialType.SelectedIndex > 0)
                {
                    sql += " AND m.type::text = @type";
                    parameters.Add(new NpgsqlParameter("type", cbMaterialType.SelectedItem.ToString()));
                }

                sql += " ORDER BY m.name LIMIT 500";

                var dt = Db.Query(sql, parameters.ToArray());
                dgvMaterials.DataSource = dt;

                lblMaterialsCount.Text = $"Найдено: {dt.Rows.Count}";

                foreach (DataGridViewColumn col in dgvMaterials.Columns)
                {
                    if (!System.Text.RegularExpressions.Regex.IsMatch(col.Name, @"^[\w\s]+$"))
                        col.SortMode = DataGridViewColumnSortMode.NotSortable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки материалов: " + ex.Message);
            }
        }
        private void LoadSelectedMaterialBatches()
        {
            if (dgvMaterials == null || dgvMaterials.SelectedRows.Count == 0) return;

            try
            {
                _selectedMaterialId = Convert.ToInt32(dgvMaterials.SelectedRows[0].Cells["ID"].Value);
                var shopCell = dgvMaterials.SelectedRows[0].Cells["Магазин"].Value;
                _selectedStockShopId = (shopCell == null || shopCell == DBNull.Value)
                    ? (int?)null
                    : Convert.ToInt32(shopCell);

                var dgvBatches = (DataGridView)Controls.Find("dgvBatches", true)[0];

                var sql = @"
            SELECT s.supply_id AS ""ID"",
                   sup.name    AS ""Поставщик"",
                   s.shop_id   AS ""Магазин"",
                   s.quantity  AS ""Кол-во"",
                   s.supply_date AS ""Дата поставки"",
                   s.expiry_date AS ""Годен до"",
                   CASE
                     WHEN s.expiry_date IS NULL THEN '—'
                     WHEN s.expiry_date < CURRENT_DATE THEN 'ПРОСРОЧЕНО'
                     WHEN s.expiry_date < CURRENT_DATE + 7 THEN 'СКОРО'
                     ELSE 'OK'
                   END AS ""Статус""
            FROM supply s
            JOIN supplier sup ON sup.supplier_id = s.supplier_id
            WHERE s.material_id = @m";

                var parameters = new List<NpgsqlParameter>
        {
            new NpgsqlParameter("m", _selectedMaterialId.Value)
        };

                if (_selectedStockShopId.HasValue)
                {
                    sql += " AND s.shop_id = @shop";
                    parameters.Add(new NpgsqlParameter("shop", _selectedStockShopId.Value));
                }

                sql += " ORDER BY s.expiry_date NULLS LAST LIMIT 100";

                dgvBatches.DataSource = Db.Query(sql, parameters.ToArray());

                foreach (DataGridViewRow row in dgvBatches.Rows)
                {
                    var status = row.Cells["Статус"].Value?.ToString();
                    if (status == "ПРОСРОЧЕНО")
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 200, 200);
                    else if (status == "СКОРО")
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 240, 200);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки партий: " + ex.Message);
            }
        }
        private void EditStockQuantity()
        {
            if (_selectedMaterialId == null || _selectedStockShopId == null)
            {
                MessageBox.Show("Нет данных для редактирования");
                return;
            }

            var currentQty = Convert.ToDecimal(dgvMaterials.SelectedRows[0].Cells["Остаток"].Value);
            var numNewQty = (NumericUpDown)Controls.Find("numNewQty", true)[0];
            numNewQty.Value = Math.Min(currentQty, numNewQty.Maximum);
            numNewQty.Focus();
            numNewQty.Select(0, numNewQty.Text.Length);
        }
        private void CreateMaterialRequestDialog()
        {
            var form = new Form
            {
                Text = "Запрос на закупку",
                Size = new Size(550, 350),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lblMaterial = new Label { Text = "Материал:", Left = 15, Top = 20, Width = 100 };
            var cbMat = new ComboBox
            {
                Left = 120,
                Top = 17,
                Width = 400,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            var matDt = Db.Query(@"
        SELECT m.material_id,
               m.name || ' (' || m.unit || ')' AS display
        FROM material m
        ORDER BY m.name");
            cbMat.DisplayMember = "display";
            cbMat.ValueMember = "material_id";
            cbMat.DataSource = matDt;

            var lblQty = new Label { Text = "Количество:", Left = 15, Top = 70, Width = 100 };
            var numQty = new NumericUpDown
            {
                Left = 120,
                Top = 67,
                Width = 150,
                Minimum = 0.01M,
                Maximum = 1000000,
                DecimalPlaces = 2,
                Value = 10
            };

            var lblShop = new Label { Text = "Магазин:", Left = 15, Top = 120, Width = 100 };
            var cbShop = new ComboBox
            {
                Left = 120,
                Top = 117,
                Width = 400,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            if (Session.ShopId.HasValue)
            {
                var shopDt = Db.Query("SELECT shop_id, address FROM shop WHERE shop_id = @s",
                    new NpgsqlParameter("s", Session.ShopId.Value));
                cbShop.DataSource = shopDt;
                cbShop.DisplayMember = "address";
                cbShop.ValueMember = "shop_id";
                cbShop.Enabled = false;
            }
            else
            {
                var shopDt = Db.Query("SELECT shop_id, address FROM shop ORDER BY shop_id");
                cbShop.DataSource = shopDt;
                cbShop.DisplayMember = "address";
                cbShop.ValueMember = "shop_id";
            }

            var lblComment = new Label { Text = "Комментарий:", Left = 15, Top = 170, Width = 100 };
            var txtComment = new TextBox
            {
                Left = 120,
                Top = 167,
                Width = 400,
                Height = 60,
                Multiline = true
            };

            var btnOK = new Button
            {
                Text = "Отправить",
                Left = 350,
                Top = 250,
                Width = 170,
                Height = 35,
                BackColor = Color.FromArgb(255, 152, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnOK.Click += (_, _) =>
            {
                try
                {
                    Db.Execute(@"
    INSERT INTO material_request
        (employee_id, material_id, shop_id, quantity, status, created_at)
    VALUES
        (@emp, @m, @s, @q, 'new', NOW())",
    new NpgsqlParameter("emp", Session.UserId),
    new NpgsqlParameter("m", cbMat.SelectedValue),
    new NpgsqlParameter("s", cbShop.SelectedValue),
    new NpgsqlParameter("q", numQty.Value));
                    MessageBox.Show("Запрос отправлен!");
                    form.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            };

            form.Controls.AddRange(new Control[]
            {
        lblMaterial, cbMat, lblQty, numQty, lblShop, cbShop,
        lblComment, txtComment, btnOK
            });
            form.ShowDialog();
        }


        private Control BuildReportsTab()
        {
            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

            var filterPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 90,
                BackColor = Color.White,
                Padding = new Padding(10)
            };

            filterPanel.Controls.Add(new Label
            {
                Text = "Отчёт:",
                Left = 10,
                Top = 15,
                Width = 55,
                Height = 20,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            });

            cbReportType = new ComboBox
            {
                Left = 70,
                Top = 12,
                Width = 320,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9)
            };
            cbReportType.Items.AddRange(new object[]
            {
        "Выручка по магазинам",
        "Топ-10 популярных позиций",
        "Производительность флористов",
        "Заказы по статусам",
        "Просроченные партии материалов"
            });
            cbReportType.SelectedIndex = 0;
            cbReportType.SelectedIndexChanged += (_, _) => LoadReport();
            filterPanel.Controls.Add(cbReportType);

            filterPanel.Controls.Add(new Label
            {
                Text = "Период с:",
                Left = 410,
                Top = 15,
                Width = 75,
                Height = 20,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            });
            dtReportFrom = new DateTimePicker
            {
                Left = 485,
                Top = 12,
                Width = 120,
                Format = DateTimePickerFormat.Short,
                Value = new DateTime(2025, 1, 1),
                Font = new Font("Segoe UI", 9)
            };
            dtReportFrom.ValueChanged += (_, _) => LoadReport();
            filterPanel.Controls.Add(dtReportFrom);

            filterPanel.Controls.Add(new Label
            {
                Text = "по:",
                Left = 615,
                Top = 15,
                Width = 30,
                Height = 20,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            });
            dtReportTo = new DateTimePicker
            {
                Left = 650,
                Top = 12,
                Width = 120,
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today.AddDays(1),
                Font = new Font("Segoe UI", 9)
            };
            dtReportTo.ValueChanged += (_, _) => LoadReport();
            filterPanel.Controls.Add(dtReportTo);

            var btnExcel = new Button
            {
                Text = "Экспорт в Excel",
                Left = 790,
                Top = 11,
                Width = 180,
                Height = 30,
                BackColor = Color.FromArgb(33, 150, 83),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnExcel.FlatAppearance.BorderSize = 0;
            btnExcel.Click += (_, _) => ExportToExcel();
            filterPanel.Controls.Add(btnExcel);

            lblReportTitle = new Label
            {
                Text = "",
                Left = 10,
                Top = 50,
                Width = 950,
                Height = 25,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(46, 84, 130)
            };
            filterPanel.Controls.Add(lblReportTitle);

            panel.Controls.Add(filterPanel);

            dgvReport = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                Font = new Font("Segoe UI", 9),
                RowHeadersVisible = false
            };
            dgvReport.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvReport.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 240, 250);
            panel.Controls.Add(dgvReport);
            dgvReport.BringToFront();

            LoadReport();

            return panel;
        }
        private void LoadReport()
        {
            if (dgvReport == null) return;

            try
            {
                string reportName = cbReportType.SelectedItem?.ToString() ?? "";
                var from = dtReportFrom.Value.Date;
                var to = dtReportTo.Value.Date.AddDays(1);

                var p1 = new NpgsqlParameter("from", from);
                var p2 = new NpgsqlParameter("to", to);

                string sql = "";

                switch (reportName)
                {
                    case "Выручка по магазинам":
                        sql = @"
                    SELECT s.shop_id AS ""ID"",
                           s.address AS ""Магазин"",
                           c.name    AS ""Город"",
                           COUNT(o.order_id) AS ""Заказов"",
                           COALESCE(SUM(o.total), 0) AS ""Выручка"",
                           COALESCE(ROUND(AVG(o.total), 2), 0) AS ""Средний чек""
                    FROM shop s
                    JOIN city c ON c.city_id = s.city_id
                    LEFT JOIN orders o ON o.shop_id = s.shop_id
                        AND o.created_at >= @from AND o.created_at < @to
                        AND o.status <> 'cancelled'
                    GROUP BY s.shop_id, s.address, c.name
                    ORDER BY 5 DESC";
                        break;

                    case "Топ-10 популярных позиций":
                        sql = @"
                    SELECT p.product_id AS ""ID"",
                           p.name AS ""Позиция"",
                           cat.name AS ""Категория"",
                           SUM(oi.quantity) AS ""Продано"",
                           SUM(oi.quantity * oi.price) AS ""Выручка"",
                           COUNT(DISTINCT oi.order_id) AS ""В заказах""
                    FROM order_item oi
                    JOIN orders o ON o.order_id = oi.order_id
                    JOIN product p ON p.product_id = oi.product_id
                    JOIN category cat ON cat.category_id = p.category_id
                    WHERE o.created_at >= @from AND o.created_at < @to
                      AND o.status <> 'cancelled'
                    GROUP BY p.product_id, p.name, cat.name
                    ORDER BY 4 DESC
                    LIMIT 10";
                        break;

                    case "Производительность флористов":
                        sql = @"
                    SELECT e.employee_id AS ""ID"",
                           e.full_name   AS ""Флорист"",
                           COUNT(a.assembly_slot_id) AS ""Слотов"",
                           COUNT(*) FILTER (WHERE a.status = 'completed') AS ""Завершено"",
                           ROUND(AVG(EXTRACT(EPOCH FROM (a.slot_end - a.slot_start)) / 60), 1)
                               AS ""Средн. время, мин"",
                           ROUND(AVG(r.rating), 2) AS ""Средн. рейтинг""
                    FROM employee e
                    LEFT JOIN assembly_slot a ON a.florist_id = e.employee_id
                        AND a.slot_start >= @from AND a.slot_start < @to
                    LEFT JOIN orders o ON o.order_id = a.order_id
                    LEFT JOIN review r ON r.order_id = o.order_id
                    WHERE e.position = 'florist'
                    GROUP BY e.employee_id, e.full_name
                    ORDER BY 4 DESC NULLS LAST";
                        break;

                    case "Заказы по статусам":
                        sql = @"
                    SELECT o.status::text AS ""Статус"",
                           COUNT(*) AS ""Количество"",
                           COALESCE(SUM(o.total), 0) AS ""Сумма"",
                           ROUND(100.0 * COUNT(*) / (SELECT COUNT(*) FROM orders
                                WHERE created_at >= @from AND created_at < @to), 2)
                               AS ""Доля, %""
                    FROM orders o
                    WHERE o.created_at >= @from AND o.created_at < @to
                    GROUP BY o.status
                    ORDER BY 2 DESC";
                        break;

                    case "Просроченные партии материалов":
                        sql = @"
                    SELECT s.supply_id AS ""ID"",
                           m.name AS ""Материал"",
                           sup.name AS ""Поставщик"",
                           sh.address AS ""Магазин"",
                           s.quantity AS ""Остаток"",
                           s.expiry_date AS ""Годен до"",
                           (CURRENT_DATE - s.expiry_date) AS ""Дней просрочки""
                    FROM supply s
                    JOIN material m ON m.material_id = s.material_id
                    JOIN supplier sup ON sup.supplier_id = s.supplier_id
                    JOIN shop sh ON sh.shop_id = s.shop_id
                    WHERE s.expiry_date < CURRENT_DATE
                      AND s.expiry_date >= @from AND s.expiry_date < @to
                    ORDER BY s.expiry_date";
                        break;
                }

                var dt = Db.Query(sql, p1, p2);
                dgvReport.DataSource = dt;

                foreach (DataGridViewColumn col in dgvReport.Columns)
                {
                    if (col.Name.Contains("руб") || col.Name.Contains("чек"))
                        col.DefaultCellStyle.Format = "N2";
                }

                foreach (DataGridViewColumn col in dgvReport.Columns)
                {
                    if (!System.Text.RegularExpressions.Regex.IsMatch(col.Name, @"^[\w\s]+$"))
                        col.SortMode = DataGridViewColumnSortMode.NotSortable;
                }

                lblReportTitle.Text = $"{reportName}  |  период: {from:dd.MM.yyyy} — {to.AddDays(-1):dd.MM.yyyy}  |  строк: {dt.Rows.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки отчёта: " + ex.Message);
            }
        }
        private void ExportToExcel()
        {
            if (dgvReport == null || dgvReport.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта");
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "Excel CSV (*.csv)|*.csv",
                FileName = $"Отчёт_{cbReportType.SelectedItem}_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                using var writer = new StreamWriter(sfd.FileName, false, new UTF8Encoding(true));

                var headers = new List<string>();
                foreach (DataGridViewColumn col in dgvReport.Columns)
                    headers.Add(col.HeaderText);
                writer.WriteLine(string.Join(";", headers));

                foreach (DataGridViewRow row in dgvReport.Rows)
                {
                    var cells = new List<string>();
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        var val = cell.Value?.ToString() ?? "";
                        if (val.Contains(";") || val.Contains("\""))
                            val = "\"" + val.Replace("\"", "\"\"") + "\"";
                        cells.Add(val);
                    }
                    writer.WriteLine(string.Join(";", cells));
                }

                var result = MessageBox.Show(
                    $"Отчёт успешно сохранён:\n{sfd.FileName}\n\nЖелаете открыть его сейчас?",
                    "Экспорт завершён",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = sfd.FileName,
                        UseShellExecute = true
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка экспорта: " + ex.Message);
            }
        }


        private Control BuildEmployeesTab()
        {
            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

            var filterPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 90,
                BackColor = Color.White,
                Padding = new Padding(10)
            };

            filterPanel.Controls.Add(new Label
            {
                Text = "Поиск по ФИО:",
                Left = 10,
                Top = 15,
                Width = 100,
                Height = 20,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            });
            txtEmployeeSearch = new TextBox
            {
                Left = 115,
                Top = 12,
                Width = 250,
                Font = new Font("Segoe UI", 9)
            };
            txtEmployeeSearch.TextChanged += (_, _) => LoadEmployees();
            filterPanel.Controls.Add(txtEmployeeSearch);

            filterPanel.Controls.Add(new Label
            {
                Text = "Город:",
                Left = 380,
                Top = 15,
                Width = 45,
                Height = 20,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            });
            cbEmployeeCity = new ComboBox
            {
                Left = 430,
                Top = 12,
                Width = 180,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9)
            };
            cbEmployeeCity.SelectedIndexChanged += (_, _) => LoadEmployees();
            filterPanel.Controls.Add(cbEmployeeCity);

            filterPanel.Controls.Add(new Label
            {
                Text = "Должность:",
                Left = 625,
                Top = 15,
                Width = 85,
                Height = 20,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            });
            cbEmployeePosition = new ComboBox
            {
                Left = 715,
                Top = 12,
                Width = 160,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9)
            };
            cbEmployeePosition.SelectedIndexChanged += (_, _) => LoadEmployees();
            filterPanel.Controls.Add(cbEmployeePosition);

            var btnRefresh = new Button
            {
                Text = "Обновить",
                Left = 10,
                Top = 50,
                Width = 150,
                Height = 28,
                BackColor = Color.FromArgb(200, 200, 200),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9)
            };
            btnRefresh.Click += (_, _) => LoadEmployees();
            filterPanel.Controls.Add(btnRefresh);

            var btnAdd = new Button
            {
                Text = "+ Добавить сотрудника",
                Left = 175,
                Top = 50,
                Width = 220,
                Height = 28,
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Click += (_, _) => AddEmployeeDialog();
            filterPanel.Controls.Add(btnAdd);
            var btnFire = new Button
            {
                Text = "Уволить",
                Left = 405,
                Top = 50,
                Width = 150,
                Height = 28,
                BackColor = Color.FromArgb(200, 60, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnFire.FlatAppearance.BorderSize = 0;
            btnFire.Click += (_, _) => FireEmployee();
            filterPanel.Controls.Add(btnFire);

            panel.Controls.Add(filterPanel);

            dgvEmployees = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White,
                Font = new Font("Segoe UI", 9),
                RowHeadersVisible = false
            };
            dgvEmployees.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvEmployees.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 240, 250);

            dgvEmployees.CellFormatting += (s, e) =>
            {
                if (dgvEmployees.Columns[e.ColumnIndex].Name == "Должность" && e.Value != null)
                {
                    e.Value = TranslateValue(e.Value.ToString());
                }
            };

            dgvEmployees.SelectionChanged += (_, _) => LoadEmployeeShops();
            panel.Controls.Add(dgvEmployees);
            dgvEmployees.BringToFront();

            LoadCitiesIntoEmployeeFilter();
            LoadPositionsIntoEmployeeFilter();
            LoadEmployees();

            return panel;
        }
        private void LoadCitiesIntoEmployeeFilter()
        {
            var dt = Db.Query("SELECT city_id, name FROM city ORDER BY name");
            var row = dt.NewRow();
            row["city_id"] = 0;
            row["name"] = "Все города";
            dt.Rows.InsertAt(row, 0);

            cbEmployeeCity.DisplayMember = "name";
            cbEmployeeCity.ValueMember = "city_id";
            cbEmployeeCity.DataSource = dt;
        }
        private void LoadPositionsIntoEmployeeFilter()
        {
            cbEmployeePosition.Items.Clear();
            cbEmployeePosition.Items.AddRange(new object[]
            {
        "Все должности", "admin", "analyst", "manager", "florist", "seller", "courier"
            });
            cbEmployeePosition.SelectedIndex = 0;
        }
        private void LoadEmployees()
        {
            if (dgvEmployees == null) return;
            try
            {
                var sql = @"
            SELECT e.employee_id AS ""ID"",
                   e.full_name   AS ""ФИО"",
                   e.position::text AS ""Должность"",
                   c.name        AS ""Город"",
                   e.phone       AS ""Телефон"",
                   e.email       AS ""Email"",
                   e.hire_date   AS ""Принят"",
                   e.salary      AS ""Зарплата"",
                   (SELECT COUNT(*) FROM employee_shop es
                    WHERE es.employee_id = e.employee_id) AS ""Магазинов""
            FROM employee e
            JOIN city c ON c.city_id = e.city_id
            LEFT JOIN app_user au ON au.employee_id = e.employee_id
            WHERE (au.is_active = TRUE OR au.app_user_id IS NULL)";

                var parameters = new List<NpgsqlParameter>();

                if (!string.IsNullOrWhiteSpace(txtEmployeeSearch.Text))
                {
                    sql += " AND e.full_name ILIKE @search";
                    parameters.Add(new NpgsqlParameter("search", "%" + txtEmployeeSearch.Text.Trim() + "%"));
                }

                if (cbEmployeeCity.SelectedValue is int cityId && cityId > 0)
                {
                    sql += " AND e.city_id = @city";
                    parameters.Add(new NpgsqlParameter("city", cityId));
                }

                if (cbEmployeePosition.SelectedIndex > 0)
                {
                    sql += " AND e.position::text = @pos";
                    parameters.Add(new NpgsqlParameter("pos", cbEmployeePosition.SelectedItem.ToString()));
                }

                sql += " ORDER BY e.full_name LIMIT 500";

                var dt = Db.Query(sql, parameters.ToArray());
                dgvEmployees.DataSource = dt;

                if (dgvEmployees.Columns.Contains("Зарплата"))
                    dgvEmployees.Columns["Зарплата"].DefaultCellStyle.Format = "N2";

                foreach (DataGridViewColumn col in dgvEmployees.Columns)
                {
                    if (!System.Text.RegularExpressions.Regex.IsMatch(col.Name, @"^[\w\s]+$"))
                        col.SortMode = DataGridViewColumnSortMode.NotSortable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки сотрудников: " + ex.Message);
            }
        }
        private void LoadEmployeeShops()
        {
            if (dgvEmployees == null || dgvEmployees.SelectedRows.Count == 0) return;
            _selectedEmployeeId = Convert.ToInt32(dgvEmployees.SelectedRows[0].Cells["ID"].Value);
        }
        private void AddEmployeeDialog()
        {
            var form = new Form
            {
                Text = "Новый сотрудник",
                Size = new Size(520, 520),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var txtFullName = new TextBox { Left = 140, Top = 20, Width = 340 };
            var cbPosition = new ComboBox
            {
                Left = 140,
                Top = 55,
                Width = 340,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cbPosition.Items.AddRange(new object[]
            { "admin", "analyst", "manager", "florist", "seller", "courier" });
            cbPosition.SelectedIndex = 3;

            var cbCity = new ComboBox
            {
                Left = 140,
                Top = 90,
                Width = 340,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            var cityDt = Db.Query("SELECT city_id, name FROM city ORDER BY name");
            cbCity.DataSource = cityDt; cbCity.DisplayMember = "name"; cbCity.ValueMember = "city_id";

            var txtPhone = new TextBox { Left = 140, Top = 125, Width = 340 };
            var txtEmail = new TextBox { Left = 140, Top = 160, Width = 340 };

            var dtBirth = new DateTimePicker
            {
                Left = 140,
                Top = 195,
                Width = 340,
                Format = DateTimePickerFormat.Short,
                Value = new DateTime(1990, 1, 1)
            };
            var dtHire = new DateTimePicker
            {
                Left = 140,
                Top = 230,
                Width = 340,
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today
            };
            var numSalary = new NumericUpDown
            {
                Left = 140,
                Top = 265,
                Width = 340,
                Maximum = 10000000,
                Minimum = 10000,
                DecimalPlaces = 2,
                Value = 50000
            };
            var txtBio = new TextBox { Left = 140, Top = 300, Width = 340, Height = 60, Multiline = true };

            var btnOK = new Button
            {
                Text = "Сохранить",
                Left = 320,
                Top = 390,
                Width = 160,
                Height = 35,
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnOK.Click += (_, _) =>
            {
                try
                {
                    Db.Execute(@"
                INSERT INTO employee (full_name, position, city_id, phone, email,
                                      birth_date, hire_date, salary, bio)
                VALUES (@fn, @pos::employee_position, @city, @phone, @email,
                        @birth, @hire, @sal, @bio)",
                        new NpgsqlParameter("fn", txtFullName.Text.Trim()),
                        new NpgsqlParameter("pos", cbPosition.SelectedItem.ToString()),
                        new NpgsqlParameter("city", cbCity.SelectedValue),
                        new NpgsqlParameter("phone", txtPhone.Text.Trim()),
                        new NpgsqlParameter("email", txtEmail.Text.Trim()),
                        new NpgsqlParameter("birth", dtBirth.Value.Date),
                        new NpgsqlParameter("hire", dtHire.Value.Date),
                        new NpgsqlParameter("sal", numSalary.Value),
                        new NpgsqlParameter("bio", txtBio.Text.Trim()));

                    MessageBox.Show("Сотрудник добавлен");
                    form.Close();
                    LoadEmployees();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            };

            form.Controls.AddRange(new Control[]
            {
        new Label { Text = "ФИО:", Left = 15, Top = 23, Width = 120 },
        txtFullName,
        new Label { Text = "Должность:", Left = 15, Top = 58, Width = 120 },
        cbPosition,
        new Label { Text = "Город:", Left = 15, Top = 93, Width = 120 },
        cbCity,
        new Label { Text = "Телефон:", Left = 15, Top = 128, Width = 120 },
        txtPhone,
        new Label { Text = "Email:", Left = 15, Top = 163, Width = 120 },
        txtEmail,
        new Label { Text = "Дата рождения:", Left = 15, Top = 198, Width = 120 },
        dtBirth,
        new Label { Text = "Дата приёма:", Left = 15, Top = 233, Width = 120 },
        dtHire,
        new Label { Text = "Зарплата:", Left = 15, Top = 268, Width = 120 },
        numSalary,
        new Label { Text = "О сотруднике:", Left = 15, Top = 303, Width = 120 },
        txtBio,
        btnOK
            });

            form.ShowDialog();
        }


        private Control BuildUsersTab()
        {
            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

            var filterPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.White,
                Padding = new Padding(10)
            };

            var btnRefresh = new Button
            {
                Text = "Обновить",
                Left = 10,
                Top = 11,
                Width = 150,
                Height = 28,
                BackColor = Color.FromArgb(200, 200, 200),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9)
            };
            btnRefresh.Click += (_, _) => LoadUsers();
            filterPanel.Controls.Add(btnRefresh);

            var btnAdd = new Button
            {
                Text = "+ Создать пользователя",
                Left = 175,
                Top = 11,
                Width = 220,
                Height = 28,
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Click += (_, _) => AddUserDialog();
            filterPanel.Controls.Add(btnAdd);

            panel.Controls.Add(filterPanel);

            dgvUsers = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                Font = new Font("Segoe UI", 9),
                RowHeadersVisible = false
            };
            dgvUsers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 240, 250);
            dgvUsers.CellDoubleClick += (_, e) =>
            {
                if (e.RowIndex >= 0) EditUserDialog();
            };
            panel.Controls.Add(dgvUsers);
            dgvUsers.BringToFront();

            LoadUsers();
            return panel;
        }
        private void LoadUsers()
        {
            if (dgvUsers == null) return;
            try
            {
                var dt = Db.Query(@"
            SELECT au.app_user_id AS ""ID"",
                   au.login       AS ""Логин"",
                   e.full_name    AS ""Сотрудник"",
                   r.name         AS ""Роль"",
                   au.is_active   AS ""Активен"",
                   au.created_at  AS ""Создан""
            FROM app_user au
            JOIN employee e ON e.employee_id = au.employee_id
            JOIN role r     ON r.role_id     = au.role_id
            ORDER BY au.app_user_id");
                dgvUsers.DataSource = dt;

                foreach (DataGridViewColumn col in dgvUsers.Columns)
                {
                    if (!System.Text.RegularExpressions.Regex.IsMatch(col.Name, @"^[\w\s]+$"))
                        col.SortMode = DataGridViewColumnSortMode.NotSortable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки пользователей: " + ex.Message);
            }
        }
        private void AddUserDialog()
        {
            var form = new Form
            {
                Text = "Новый пользователь",
                Size = new Size(500, 320),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var cbEmployee = new ComboBox
            {
                Left = 140,
                Top = 20,
                Width = 330,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            var empDt = Db.Query(@"
        SELECT employee_id,
               full_name || ' (' || position::text || ')' AS display
        FROM employee
        WHERE employee_id NOT IN (SELECT employee_id FROM app_user)
        ORDER BY full_name");
            cbEmployee.DataSource = empDt;
            cbEmployee.DisplayMember = "display";
            cbEmployee.ValueMember = "employee_id";

            var cbRole = new ComboBox
            {
                Left = 140,
                Top = 60,
                Width = 330,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            var roleDt = Db.Query("SELECT role_id, name FROM role ORDER BY role_id");
            cbRole.DataSource = roleDt;
            cbRole.DisplayMember = "name";
            cbRole.ValueMember = "role_id";

            var txtLogin = new TextBox { Left = 140, Top = 100, Width = 330 };
            var txtPassword = new TextBox
            {
                Left = 140,
                Top = 140,
                Width = 330,
                PasswordChar = '●'
            };

            var chkActive = new CheckBox
            {
                Text = "Активен",
                Left = 140,
                Top = 180,
                Checked = true
            };

            var btnOK = new Button
            {
                Text = "Создать",
                Left = 310,
                Top = 220,
                Width = 160,
                Height = 35,
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnOK.Click += (_, _) =>
            {
                try
                {
                    var hash = Db.Scalar("SELECT crypt(@p, gen_salt('bf', 12))",
                        new NpgsqlParameter("p", txtPassword.Text)).ToString();

                    Db.Execute(@"
                INSERT INTO app_user (employee_id, role_id, login, password_hash, is_active, created_at)
                VALUES (@emp, @role, @login, @hash, @active, NOW())",
                        new NpgsqlParameter("emp", cbEmployee.SelectedValue),
                        new NpgsqlParameter("role", cbRole.SelectedValue),
                        new NpgsqlParameter("login", txtLogin.Text.Trim()),
                        new NpgsqlParameter("hash", hash),
                        new NpgsqlParameter("active", chkActive.Checked));

                    MessageBox.Show("Пользователь создан");
                    form.Close();
                    LoadUsers();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            };

            form.Controls.AddRange(new Control[]
            {
        new Label { Text = "Сотрудник:", Left = 15, Top = 23, Width = 120 },
        cbEmployee,
        new Label { Text = "Роль:", Left = 15, Top = 63, Width = 120 },
        cbRole,
        new Label { Text = "Логин:", Left = 15, Top = 103, Width = 120 },
        txtLogin,
        new Label { Text = "Пароль:", Left = 15, Top = 143, Width = 120 },
        txtPassword,
        chkActive,
        btnOK
            });

            form.ShowDialog();
        }
        private void EditUserDialog()
        {
            if (dgvUsers == null || dgvUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите пользователя");
                return;
            }

            var row = dgvUsers.SelectedRows[0];
            var userId = Convert.ToInt32(row.Cells["ID"].Value);
            var login = row.Cells["Логин"].Value.ToString();
            var role = row.Cells["Роль"].Value.ToString();
            var active = Convert.ToBoolean(row.Cells["Активен"].Value);

            var form = new Form
            {
                Text = $"Редактирование пользователя: {login}",
                Size = new Size(500, 320),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var txtLogin = new TextBox
            {
                Left = 140,
                Top = 20,
                Width = 330,
                Text = login,
                ReadOnly = true,
                BackColor = Color.LightGray
            };

            var cbRole = new ComboBox
            {
                Left = 140,
                Top = 60,
                Width = 330,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            var roleDt = Db.Query("SELECT role_id, name FROM role ORDER BY role_id");
            cbRole.DataSource = roleDt;
            cbRole.DisplayMember = "name";
            cbRole.ValueMember = "role_id";
            cbRole.SelectedIndex = cbRole.FindStringExact(role);

            var chkActive = new CheckBox
            {
                Text = "Учётная запись активна",
                Left = 140,
                Top = 105,
                Checked = active,
                Width = 330
            };

            var lblResetInfo = new Label
            {
                Text = "Сброс пароля (необязательно):",
                Left = 15,
                Top = 145,
                Width = 320,
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                ForeColor = Color.Gray
            };
            var txtNewPassword = new TextBox
            {
                Left = 140,
                Top = 170,
                Width = 330,
                PasswordChar = '●',
                PlaceholderText = "Оставь пустым, чтобы не менять"
            };

            var btnSave = new Button
            {
                Text = "Сохранить",
                Left = 310,
                Top = 220,
                Width = 160,
                Height = 35,
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSave.Click += (_, _) =>
            {
                try
                {
                    Db.Execute(@"
                UPDATE app_user
                   SET role_id = @role,
                       is_active = @active
                 WHERE app_user_id = @id",
                        new NpgsqlParameter("role", cbRole.SelectedValue),
                        new NpgsqlParameter("active", chkActive.Checked),
                        new NpgsqlParameter("id", userId));

                    if (!string.IsNullOrWhiteSpace(txtNewPassword.Text))
                    {
                        var hash = Db.Scalar("SELECT crypt(@p, gen_salt('bf', 12))",
                            new NpgsqlParameter("p", txtNewPassword.Text)).ToString();

                        Db.Execute("UPDATE app_user SET password_hash = @h WHERE app_user_id = @id",
                            new NpgsqlParameter("h", hash),
                            new NpgsqlParameter("id", userId));
                    }

                    MessageBox.Show("Изменения сохранены");
                    form.Close();
                    LoadUsers();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            };

            form.Controls.AddRange(new Control[]
            {
        new Label { Text = "Логин:",              Left = 15, Top = 23,  Width = 120 },
        txtLogin,
        new Label { Text = "Роль:",               Left = 15, Top = 63,  Width = 120 },
        cbRole,
        chkActive,
        lblResetInfo,
        txtNewPassword,
        btnSave
            });

            form.ShowDialog();
        }
        private void FireEmployee()
        {
            if (dgvEmployees == null || dgvEmployees.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите сотрудника для увольнения");
                return;
            }

            int employeeId = Convert.ToInt32(dgvEmployees.SelectedRows[0].Cells["ID"].Value);
            string fullName = dgvEmployees.SelectedRows[0].Cells["ФИО"].Value.ToString();

            if (MessageBox.Show($"Вы уверены, что хотите уволить сотрудника {fullName}?\nОн потеряет доступ к системе.",
                "Увольнение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                Db.Execute("UPDATE app_user SET is_active = FALSE WHERE employee_id = @id",
                    new NpgsqlParameter("id", employeeId));

                Db.Execute("DELETE FROM employee_shop WHERE employee_id = @id",
                    new NpgsqlParameter("id", employeeId));

                MessageBox.Show("Сотрудник уволен и заблокирован.");
                LoadEmployees();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка увольнения: " + ex.Message);
            }
        }


        private Control BuildVerificationTab()
        {
            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

            var headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.White,
                Padding = new Padding(10)
            };

            headerPanel.Controls.Add(new Label
            {
                Text = "Заявки на регистрацию продавцов",
                Left = 10,
                Top = 10,
                Width = 600,
                Height = 25,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(46, 84, 130)
            });

            headerPanel.Controls.Add(new Label
            {
                Text = "Выберите заявку, укажите магазин и нажмите «Активировать»",
                Left = 10,
                Top = 33,
                Width = 600,
                Height = 20,
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                ForeColor = Color.Gray
            });

            var btnRefresh = new Button
            {
                Text = "Обновить",
                Left = 750,
                Top = 15,
                Width = 120,
                Height = 30,
                BackColor = Color.FromArgb(200, 200, 200),
                FlatStyle = FlatStyle.Flat
            };
            btnRefresh.Click += (_, _) => LoadPendingSellers();
            headerPanel.Controls.Add(btnRefresh);

            panel.Controls.Add(headerPanel);

            dgvPending = new DataGridView
            {
                Name = "dgvPending",
                Dock = DockStyle.Top,
                Height = 300,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White,
                RowHeadersVisible = false
            };
            dgvPending.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvPending.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 240, 250);
            panel.Controls.Add(dgvPending);

            var actionPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.WhiteSmoke,
                Padding = new Padding(10)
            };

            actionPanel.Controls.Add(new Label
            {
                Text = "Магазин для активации:",
                Left = 10,
                Top = 25,
                Width = 180,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            });

            var cbShopActivate = new ComboBox
            {
                Name = "cbShopActivate",
                Left = 195,
                Top = 22,
                Width = 350,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9)
            };

            var shopsDt = Db.Query(@"
        SELECT s.shop_id, s.address
        FROM shop s
        JOIN employee e ON e.city_id = s.city_id
        JOIN app_user au ON au.employee_id = e.employee_id
        WHERE au.app_user_id = @uid
        ORDER BY s.shop_id",
                new NpgsqlParameter("uid", Session.UserId));
            cbShopActivate.DataSource = shopsDt;
            cbShopActivate.DisplayMember = "address";
            cbShopActivate.ValueMember = "shop_id";
            actionPanel.Controls.Add(cbShopActivate);

            var btnApprove = new Button
            {
                Text = "Активировать",
                Left = 560,
                Top = 20,
                Width = 160,
                Height = 32,
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnApprove.FlatAppearance.BorderSize = 0;
            btnApprove.Click += (_, _) =>
            {
                if (dgvPending.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Выберите заявку");
                    return;
                }

                var userId = Convert.ToInt32(dgvPending.SelectedRows[0].Cells["ID"].Value);
                var employeeId = Convert.ToInt32(dgvPending.SelectedRows[0].Cells["EmployeeID"].Value);
                var shopId = Convert.ToInt32(cbShopActivate.SelectedValue);

                try
                {
                    using var conn = Db.Open();
                    using var tx = conn.BeginTransaction();

                    using (var cmd = new NpgsqlCommand(
                        "UPDATE app_user SET is_active = TRUE WHERE app_user_id = @id", conn, tx))
                    {
                        cmd.Parameters.AddWithValue("id", userId);
                        cmd.ExecuteNonQuery();
                    }

                    using (var cmd = new NpgsqlCommand(@"
                INSERT INTO employee_shop (employee_id, shop_id, start_date)
                VALUES (@emp, @shop, CURRENT_DATE)
                ON CONFLICT DO NOTHING", conn, tx))
                    {
                        cmd.Parameters.AddWithValue("emp", employeeId);
                        cmd.Parameters.AddWithValue("shop", shopId);
                        cmd.ExecuteNonQuery();
                    }

                    tx.Commit();

                    MessageBox.Show("Продавец активирован и закреплён за магазином");
                    LoadPendingSellers();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            };
            actionPanel.Controls.Add(btnApprove);

            var btnReject = new Button
            {
                Text = "Отклонить",
                Left = 730,
                Top = 20,
                Width = 150,
                Height = 32,
                BackColor = Color.FromArgb(200, 60, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnReject.FlatAppearance.BorderSize = 0;
            btnReject.Click += (_, _) =>
            {
                if (dgvPending.SelectedRows.Count == 0) return;
                var userId = Convert.ToInt32(dgvPending.SelectedRows[0].Cells["ID"].Value);

                if (MessageBox.Show("Удалить заявку и пользователя?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

                try
                {
                    var employeeId = Convert.ToInt32(
                        Db.Scalar("SELECT employee_id FROM app_user WHERE app_user_id = @id",
                            new NpgsqlParameter("id", userId)));

                    Db.Execute("DELETE FROM app_user WHERE app_user_id = @id",
                        new NpgsqlParameter("id", userId));
                    Db.Execute("DELETE FROM employee WHERE employee_id = @id",
                        new NpgsqlParameter("id", employeeId));

                    MessageBox.Show("Заявка отклонена");
                    LoadPendingSellers();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            };
            actionPanel.Controls.Add(btnReject);

            panel.Controls.Add(actionPanel);

            LoadPendingSellers();

            return panel;
        }
        private void LoadPendingSellers()
        {
            if (dgvPending == null) return;
            try
            {
                var dt = Db.Query(@"
            SELECT au.app_user_id AS ""ID"",
                   au.employee_id AS ""EmployeeID"",
                   e.full_name    AS ""ФИО"",
                   e.phone        AS ""Телефон"",
                   e.email        AS ""Email"",
                   c.name         AS ""Город"",
                   au.login       AS ""Логин"",
                   au.created_at  AS ""Дата заявки""
            FROM app_user au
            JOIN employee e ON e.employee_id = au.employee_id
            JOIN city c     ON c.city_id     = e.city_id
            JOIN role r     ON r.role_id     = au.role_id
            WHERE au.is_active = FALSE
              AND r.code = 'seller'
            ORDER BY au.created_at");
                dgvPending.DataSource = dt;

                if (dgvPending.Columns.Contains("EmployeeID"))
                    dgvPending.Columns["EmployeeID"].Visible = false;

                foreach (DataGridViewColumn col in dgvPending.Columns)
                {
                    if (!System.Text.RegularExpressions.Regex.IsMatch(col.Name, @"^[\w\s]+$"))
                        col.SortMode = DataGridViewColumnSortMode.NotSortable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки заявок: " + ex.Message);
            }
        }


        private string TranslateValue(string value)
        {
            if (string.IsNullOrEmpty(value)) return value;

            return value switch
            {
                "admin" => "Администратор",
                "analyst" => "Аналитик",
                "manager" => "Менеджер",
                "florist" => "Флорист",
                "seller" => "Продавец",
                "courier" => "Курьер",

                "flower" => "Цветы",
                "greenery" => "Зелень",
                "packaging" => "Упаковка",
                "ribbon" => "Ленты",
                "foam" => "Пена",

                "new" => "Новый",
                "assembling" => "В сборке",
                "ready" => "Готов",
                "delivering" => "В доставке",
                "done" => "Завершён",
                "cancelled" => "Отменён",

                "pickup" => "Самовывоз",
                "delivery" => "Доставка",

                _ => value
            };
        }
    }
}
