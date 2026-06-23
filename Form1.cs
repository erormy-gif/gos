using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace RusuDumitruProj
{
    public partial class Form1 : Form
    {
        private readonly DataSet _database = new DataSet("AdultLearningCenter");
        private DataTable _listeners;
        private DataTable _courses;
        private DataTable _registrations;

        private TabControl _tabs;
        private SplitContainer _listenersSplit;
        private SplitContainer _coursesSplit;
        private SplitContainer _registrationsSplit;
        private DataGridView _listenersGrid;
        private DataGridView _coursesGrid;
        private DataGridView _registrationsGrid;

        private TextBox _listenerNameBox;
        private TextBox _listenerEmailBox;
        private TextBox _listenerPhoneBox;
        private TextBox _listenerSearchBox;

        private TextBox _courseTitleBox;
        private TextBox _courseTeacherBox;
        private NumericUpDown _courseDurationBox;
        private NumericUpDown _coursePriceBox;
        private TextBox _courseTeacherFilterBox;
        private NumericUpDown _courseDurationFilterBox;

        private ComboBox _registrationListenerBox;
        private ComboBox _registrationCourseBox;
        private DateTimePicker _registrationDateBox;
        private CheckBox _paymentCheckBox;

        private Label _statusLabel;
        private int? _selectedListenerId;
        private int? _selectedCourseId;
        private int? _selectedRegistrationId;

        public Form1()
        {
            InitializeComponent();
            BuildUi();
            InitializeDatabase();
            RefreshAllViews();
            Shown += (_, __) => ApplySplitContainerLayout();
        }

        private void BuildUi()
        {
            Text = "Центр обучения взрослых";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1360, 820);
            MinimumSize = new Size(1200, 700);

            _tabs = new TabControl { Dock = DockStyle.Fill };
            var listenersTab = new TabPage("Слушатели");
            var coursesTab = new TabPage("Курсы");
            var registrationsTab = new TabPage("Регистрации");

            BuildListenersTab(listenersTab);
            BuildCoursesTab(coursesTab);
            BuildRegistrationsTab(registrationsTab);

            _tabs.TabPages.Add(listenersTab);
            _tabs.TabPages.Add(coursesTab);
            _tabs.TabPages.Add(registrationsTab);

            _statusLabel = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 26,
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 0, 0)
            };

            Controls.Add(_tabs);
            Controls.Add(_statusLabel);
        }

        private void BuildListenersTab(TabPage tab)
        {
            _listenersSplit = new SplitContainer
            {
                Dock = DockStyle.Fill,
                SplitterDistance = 1,
                Panel1MinSize = 0,
                Panel2MinSize = 0
            };

            var formPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 2,
                Padding = new Padding(10),
            };
            formPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
            formPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            _listenerNameBox = new TextBox { Dock = DockStyle.Fill };
            _listenerEmailBox = new TextBox { Dock = DockStyle.Fill };
            _listenerPhoneBox = new TextBox { Dock = DockStyle.Fill };
            _listenerSearchBox = new TextBox { Dock = DockStyle.Fill };

            formPanel.Controls.Add(new Label { Text = "ФИО", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
            formPanel.Controls.Add(_listenerNameBox, 1, 0);
            formPanel.Controls.Add(new Label { Text = "Email", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
            formPanel.Controls.Add(_listenerEmailBox, 1, 1);
            formPanel.Controls.Add(new Label { Text = "Телефон", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 2);
            formPanel.Controls.Add(_listenerPhoneBox, 1, 2);
            formPanel.Controls.Add(new Label { Text = "Поиск", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 3);
            formPanel.Controls.Add(_listenerSearchBox, 1, 3);

            var buttonsPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                Padding = new Padding(10, 0, 10, 10)
            };

            var addButton = new Button { Text = "Добавить", Width = 100 };
            var updateButton = new Button { Text = "Изменить", Width = 100 };
            var deleteButton = new Button { Text = "Удалить", Width = 100 };
            var searchButton = new Button { Text = "Найти", Width = 100 };
            var clearButton = new Button { Text = "Показать всех", Width = 120 };

            addButton.Click += (_, __) => AddListener();
            updateButton.Click += (_, __) => UpdateListener();
            deleteButton.Click += (_, __) => DeleteListener();
            searchButton.Click += (_, __) => ApplyListenerFilter();
            clearButton.Click += (_, __) => ClearListenerFilter();

            buttonsPanel.Controls.AddRange(new Control[] { addButton, updateButton, deleteButton, searchButton, clearButton });

            _listenersGrid = CreateGrid();
            _listenersGrid.SelectionChanged += (_, __) => OnListenerSelectionChanged();

            _listenersSplit.Panel1.Controls.Add(buttonsPanel);
            _listenersSplit.Panel1.Controls.Add(formPanel);
            _listenersSplit.Panel2.Controls.Add(_listenersGrid);
            tab.Controls.Add(_listenersSplit);
        }

        private void BuildCoursesTab(TabPage tab)
        {
            _coursesSplit = new SplitContainer
            {
                Dock = DockStyle.Fill,
                SplitterDistance = 1,
                Panel1MinSize = 0,
                Panel2MinSize = 0
            };

            var formPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 2,
                Padding = new Padding(10),
            };
            formPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
            formPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            _courseTitleBox = new TextBox { Dock = DockStyle.Fill };
            _courseTeacherBox = new TextBox { Dock = DockStyle.Fill };
            _courseDurationBox = new NumericUpDown { Dock = DockStyle.Left, Width = 120, Minimum = 1, Maximum = 1000, Value = 16 };
            _coursePriceBox = new NumericUpDown { Dock = DockStyle.Left, Width = 120, Minimum = 1, Maximum = 100000, DecimalPlaces = 2, Increment = 50, Value = 1000 };
            _courseTeacherFilterBox = new TextBox { Dock = DockStyle.Fill };
            _courseDurationFilterBox = new NumericUpDown { Dock = DockStyle.Left, Width = 120, Minimum = 0, Maximum = 1000, Value = 0 };

            formPanel.Controls.Add(new Label { Text = "Название", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
            formPanel.Controls.Add(_courseTitleBox, 1, 0);
            formPanel.Controls.Add(new Label { Text = "Преподаватель", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
            formPanel.Controls.Add(_courseTeacherBox, 1, 1);
            formPanel.Controls.Add(new Label { Text = "Длительность (ч)", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 2);
            formPanel.Controls.Add(_courseDurationBox, 1, 2);
            formPanel.Controls.Add(new Label { Text = "Стоимость", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 3);
            formPanel.Controls.Add(_coursePriceBox, 1, 3);
            formPanel.Controls.Add(new Label { Text = "Фильтр по преподавателю", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 4);
            formPanel.Controls.Add(_courseTeacherFilterBox, 1, 4);
            formPanel.Controls.Add(new Label { Text = "Фильтр по длительности", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 5);
            formPanel.Controls.Add(_courseDurationFilterBox, 1, 5);

            var buttonsPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                Padding = new Padding(10, 0, 10, 10)
            };

            var addButton = new Button { Text = "Добавить", Width = 100 };
            var updateButton = new Button { Text = "Изменить", Width = 100 };
            var deleteButton = new Button { Text = "Удалить", Width = 100 };
            var filterButton = new Button { Text = "Фильтровать", Width = 110 };
            var clearButton = new Button { Text = "Показать все", Width = 120 };

            addButton.Click += (_, __) => AddCourse();
            updateButton.Click += (_, __) => UpdateCourse();
            deleteButton.Click += (_, __) => DeleteCourse();
            filterButton.Click += (_, __) => ApplyCourseFilter();
            clearButton.Click += (_, __) => ClearCourseFilter();

            buttonsPanel.Controls.AddRange(new Control[] { addButton, updateButton, deleteButton, filterButton, clearButton });

            _coursesGrid = CreateGrid();
            _coursesGrid.SelectionChanged += (_, __) => OnCourseSelectionChanged();

            _coursesSplit.Panel1.Controls.Add(buttonsPanel);
            _coursesSplit.Panel1.Controls.Add(formPanel);
            _coursesSplit.Panel2.Controls.Add(_coursesGrid);
            tab.Controls.Add(_coursesSplit);
        }

        private void BuildRegistrationsTab(TabPage tab)
        {
            _registrationsSplit = new SplitContainer
            {
                Dock = DockStyle.Fill,
                SplitterDistance = 1,
                Panel1MinSize = 0,
                Panel2MinSize = 0
            };

            var formPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 2,
                Padding = new Padding(10),
            };
            formPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
            formPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            _registrationListenerBox = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            _registrationCourseBox = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            _registrationDateBox = new DateTimePicker { Dock = DockStyle.Left, Width = 180, Format = DateTimePickerFormat.Short };
            _paymentCheckBox = new CheckBox { Text = "Оплачено", AutoSize = true, Checked = true };

            _registrationListenerBox.SelectedIndexChanged += (_, __) => OnRegistrationListenerChanged();

            formPanel.Controls.Add(new Label { Text = "Слушатель", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
            formPanel.Controls.Add(_registrationListenerBox, 1, 0);
            formPanel.Controls.Add(new Label { Text = "Курс", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
            formPanel.Controls.Add(_registrationCourseBox, 1, 1);
            formPanel.Controls.Add(new Label { Text = "Дата", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 2);
            formPanel.Controls.Add(_registrationDateBox, 1, 2);
            formPanel.Controls.Add(new Label { Text = "Статус оплаты", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 3);
            formPanel.Controls.Add(_paymentCheckBox, 1, 3);

            var buttonsPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                Padding = new Padding(10, 0, 10, 10)
            };

            var addButton = new Button { Text = "Зарегистрировать", Width = 140 };
            var cancelButton = new Button { Text = "Отменить", Width = 100 };

            addButton.Click += (_, __) => AddRegistration();
            cancelButton.Click += (_, __) => DeleteRegistration();

            buttonsPanel.Controls.AddRange(new Control[] { addButton, cancelButton });

            _registrationsGrid = CreateGrid();
            _registrationsGrid.SelectionChanged += (_, __) => OnRegistrationSelectionChanged();

            _registrationsSplit.Panel1.Controls.Add(buttonsPanel);
            _registrationsSplit.Panel1.Controls.Add(formPanel);
            _registrationsSplit.Panel2.Controls.Add(_registrationsGrid);
            tab.Controls.Add(_registrationsSplit);
        }

        private void ApplySplitContainerLayout()
        {
            ConfigureSplitContainer(_listenersSplit, 420, 220, 260);
            ConfigureSplitContainer(_coursesSplit, 460, 240, 260);
            ConfigureSplitContainer(_registrationsSplit, 430, 220, 260);
        }

        private void ConfigureSplitContainer(SplitContainer splitContainer, int splitterDistance, int panel1MinSize, int panel2MinSize)
        {
            if (splitContainer == null)
            {
                return;
            }

            splitContainer.Panel1MinSize = panel1MinSize;
            splitContainer.Panel2MinSize = panel2MinSize;

            var maxDistance = Math.Max(splitContainer.Width - splitContainer.Panel2MinSize, splitContainer.Panel1MinSize);
            splitContainer.SplitterDistance = Math.Max(splitContainer.Panel1MinSize, Math.Min(splitterDistance, maxDistance));
        }

        private DataGridView CreateGrid()
        {
            return new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
        }

        private void InitializeDatabase()
        {
            _listeners = new DataTable("Listeners");
            _listeners.Columns.Add("ListenerId", typeof(int));
            _listeners.Columns.Add("FullName", typeof(string));
            _listeners.Columns.Add("Email", typeof(string));
            _listeners.Columns.Add("Phone", typeof(string));
            _listeners.Columns["ListenerId"].AutoIncrement = true;
            _listeners.Columns["ListenerId"].AutoIncrementSeed = 1;
            _listeners.Columns["ListenerId"].AutoIncrementStep = 1;
            _listeners.PrimaryKey = new[] { _listeners.Columns["ListenerId"] };
            _listeners.Columns["FullName"].AllowDBNull = false;
            _listeners.Columns["Email"].AllowDBNull = false;

            _courses = new DataTable("Courses");
            _courses.Columns.Add("CourseId", typeof(int));
            _courses.Columns.Add("Title", typeof(string));
            _courses.Columns.Add("Teacher", typeof(string));
            _courses.Columns.Add("DurationHours", typeof(int));
            _courses.Columns.Add("Price", typeof(decimal));
            _courses.Columns["CourseId"].AutoIncrement = true;
            _courses.Columns["CourseId"].AutoIncrementSeed = 1;
            _courses.Columns["CourseId"].AutoIncrementStep = 1;
            _courses.PrimaryKey = new[] { _courses.Columns["CourseId"] };
            _courses.Columns["Title"].AllowDBNull = false;
            _courses.Columns["Teacher"].AllowDBNull = false;

            _registrations = new DataTable("Registrations");
            _registrations.Columns.Add("RegistrationId", typeof(int));
            _registrations.Columns.Add("ListenerId", typeof(int));
            _registrations.Columns.Add("CourseId", typeof(int));
            _registrations.Columns.Add("RegistrationDate", typeof(DateTime));
            _registrations.Columns.Add("IsPaid", typeof(bool));
            _registrations.Columns.Add("PaymentAmount", typeof(decimal));
            _registrations.Columns["RegistrationId"].AutoIncrement = true;
            _registrations.Columns["RegistrationId"].AutoIncrementSeed = 1;
            _registrations.Columns["RegistrationId"].AutoIncrementStep = 1;
            _registrations.PrimaryKey = new[] { _registrations.Columns["RegistrationId"] };

            _database.Tables.AddRange(new[] { _listeners, _courses, _registrations });

            var listenersFk = new ForeignKeyConstraint(
                "FK_Registrations_Listeners",
                _listeners.Columns["ListenerId"],
                _registrations.Columns["ListenerId"])
            {
                DeleteRule = Rule.Cascade,
                UpdateRule = Rule.Cascade
            };
            _registrations.Constraints.Add(listenersFk);

            var coursesFk = new ForeignKeyConstraint(
                "FK_Registrations_Courses",
                _courses.Columns["CourseId"],
                _registrations.Columns["CourseId"])
            {
                DeleteRule = Rule.Cascade,
                UpdateRule = Rule.Cascade
            };
            _registrations.Constraints.Add(coursesFk);

            _database.Relations.Add(new DataRelation("Listeners_Registrations", _listeners.Columns["ListenerId"], _registrations.Columns["ListenerId"]));
            _database.Relations.Add(new DataRelation("Courses_Registrations", _courses.Columns["CourseId"], _registrations.Columns["CourseId"]));

            SeedData();
        }

        private void SeedData()
        {
            AddListenerRow("Анна Иванова", "anna.ivanova@mail.com", "+373 600 11111");
            AddListenerRow("Петр Сидоров", "p.sidorov@mail.com", "+373 600 22222");
            AddListenerRow("Мария Петрова", "m.petrova@mail.com", "+373 600 33333");
            AddListenerRow("Игорь Смирнов", "i.smirnov@mail.com", "+373 600 44444");
            AddListenerRow("Елена Ковалева", "e.kovaleva@mail.com", "+373 600 55555");
            AddListenerRow("Дмитрий Орлов", "d.orlov@mail.com", "+373 600 66666");

            AddCourseRow("Основы Excel", "Сергей Волков", 24, 1800m);
            AddCourseRow("Деловая коммуникация", "Ольга Белова", 16, 1400m);
            AddCourseRow("Финансовая грамотность", "Сергей Волков", 20, 1600m);
            AddCourseRow("Основы программирования", "Иван Козлов", 32, 2500m);
            AddCourseRow("Управление временем", "Ольга Белова", 12, 1100m);
            AddCourseRow("Работа с документами", "Марина Лебедева", 18, 1300m);

            AddRegistrationRow(1, 1, new DateTime(2026, 1, 10), true);
            AddRegistrationRow(1, 2, new DateTime(2026, 1, 12), false);
            AddRegistrationRow(2, 3, new DateTime(2026, 1, 11), true);
            AddRegistrationRow(3, 1, new DateTime(2026, 1, 13), true);
            AddRegistrationRow(4, 4, new DateTime(2026, 1, 15), true);
            AddRegistrationRow(5, 5, new DateTime(2026, 1, 16), false);
            AddRegistrationRow(6, 6, new DateTime(2026, 1, 17), true);
            AddRegistrationRow(3, 2, new DateTime(2026, 1, 18), false);
        }

        private void AddListenerRow(string fullName, string email, string phone)
        {
            _listeners.Rows.Add(null, fullName, email, phone);
        }

        private void AddCourseRow(string title, string teacher, int durationHours, decimal price)
        {
            _courses.Rows.Add(null, title, teacher, durationHours, price);
        }

        private void AddRegistrationRow(int listenerId, int courseId, DateTime date, bool isPaid)
        {
            var coursePrice = GetCoursePrice(courseId);
            _registrations.Rows.Add(null, listenerId, courseId, date.Date, isPaid, isPaid ? coursePrice : 0m);
        }

        private void RefreshAllViews()
        {
            BindListenerGrid();
            BindCourseGrid();
            BindCombos();

            if (_selectedListenerId.HasValue && _listeners.Rows.Find(_selectedListenerId.Value) != null)
            {
                SelectListenerById(_selectedListenerId.Value);
            }
            else if (_listeners.Rows.Count > 0)
            {
                _selectedListenerId = GetIntValue(_listeners.Rows[0], "ListenerId");
                SelectListenerById(_selectedListenerId.Value);
            }
            else
            {
                _selectedListenerId = null;
                RefreshRegistrationsGrid();
            }

            if (_selectedCourseId.HasValue && _courses.Rows.Find(_selectedCourseId.Value) != null)
            {
                SelectCourseById(_selectedCourseId.Value);
            }
            else if (_courses.Rows.Count > 0)
            {
                _selectedCourseId = GetIntValue(_courses.Rows[0], "CourseId");
                SelectCourseById(_selectedCourseId.Value);
            }
            else
            {
                _selectedCourseId = null;
            }

            UpdateStatus("Данные загружены.");
        }

        private void BindListenerGrid()
        {
            _listenersGrid.DataSource = _listeners.DefaultView;
            HideIdColumns(_listenersGrid, "ListenerId");
            _listenersGrid.Columns["FullName"].HeaderText = "ФИО";
            _listenersGrid.Columns["Email"].HeaderText = "Email";
            _listenersGrid.Columns["Phone"].HeaderText = "Телефон";
            ApplyListenerFilter();
        }

        private void BindCourseGrid()
        {
            _coursesGrid.DataSource = _courses.DefaultView;
            HideIdColumns(_coursesGrid, "CourseId");
            _coursesGrid.Columns["Title"].HeaderText = "Курс";
            _coursesGrid.Columns["Teacher"].HeaderText = "Преподаватель";
            _coursesGrid.Columns["DurationHours"].HeaderText = "Длительность (ч)";
            _coursesGrid.Columns["Price"].HeaderText = "Стоимость";
            _coursesGrid.Columns["Price"].DefaultCellStyle.Format = "N2";
            ApplyCourseFilter();
        }

        private void BindCombos()
        {
            _registrationListenerBox.DisplayMember = "FullName";
            _registrationListenerBox.ValueMember = "ListenerId";
            _registrationListenerBox.DataSource = _listeners.DefaultView;

            _registrationCourseBox.DisplayMember = "Title";
            _registrationCourseBox.ValueMember = "CourseId";
            _registrationCourseBox.DataSource = _courses.DefaultView;
        }

        private void RefreshRegistrationsGrid()
        {
            if (!_selectedListenerId.HasValue)
            {
                _registrationsGrid.DataSource = null;
                UpdateStatus("Выберите слушателя.");
                return;
            }

            var view = new DataView(_registrations)
            {
                RowFilter = $"ListenerId = {_selectedListenerId.Value}"
            };

            var displayTable = new DataTable();
            displayTable.Columns.Add("RegistrationId", typeof(int));
            displayTable.Columns.Add("Слушатель", typeof(string));
            displayTable.Columns.Add("Курс", typeof(string));
            displayTable.Columns.Add("Дата регистрации", typeof(DateTime));
            displayTable.Columns.Add("Оплачено", typeof(string));
            displayTable.Columns.Add("Сумма", typeof(decimal));

            foreach (DataRowView rowView in view)
            {
                var row = rowView.Row;
                var listenerId = GetIntValue(row, "ListenerId");
                var courseId = GetIntValue(row, "CourseId");
                displayTable.Rows.Add(
                    GetIntValue(row, "RegistrationId"),
                    GetListenerName(listenerId),
                    GetCourseTitle(courseId),
                    GetDateValue(row, "RegistrationDate"),
                    GetBoolValue(row, "IsPaid") ? "Да" : "Нет",
                    GetDecimalValue(row, "PaymentAmount"));
            }

            _registrationsGrid.DataSource = displayTable;
            HideIdColumns(_registrationsGrid, "RegistrationId");
            _registrationsGrid.Columns["Дата регистрации"].DefaultCellStyle.Format = "d";
            _registrationsGrid.Columns["Сумма"].DefaultCellStyle.Format = "N2";
            UpdateStatus($"Показаны регистрации для {GetListenerName(_selectedListenerId.Value)}.");
        }

        private void HideIdColumns(DataGridView grid, params string[] hiddenColumns)
        {
            foreach (var columnName in hiddenColumns)
            {
                if (grid.Columns.Contains(columnName))
                {
                    grid.Columns[columnName].Visible = false;
                }
            }
        }

        private void ApplyListenerFilter()
        {
            var text = (_listenerSearchBox.Text ?? string.Empty).Trim().Replace("'", "''");
            _listeners.DefaultView.RowFilter = string.IsNullOrWhiteSpace(text)
                ? string.Empty
                : $"FullName LIKE '%{text}%' OR Email LIKE '%{text}%'";

            // логирование
            Console.WriteLine($"Применен фильтр слушателей: {text}");
        }

        private void ClearListenerFilter()
        {
            _listenerSearchBox.Clear();
            ApplyListenerFilter();
        }

        private void ApplyCourseFilter()
        {
            var teacher = (_courseTeacherFilterBox.Text ?? string.Empty).Trim().Replace("'", "''");
            var duration = (int)_courseDurationFilterBox.Value;

            var filters = new System.Collections.Generic.List<string>();
            if (!string.IsNullOrWhiteSpace(teacher))
            {
                filters.Add($"Teacher LIKE '%{teacher}%'");
            }

            if (duration > 0)
            {
                filters.Add($"DurationHours = {duration}");
            }

            _courses.DefaultView.RowFilter = filters.Count == 0 ? string.Empty : string.Join(" AND ", filters);

            // логирование
            Console.WriteLine($"Применен фильтр курсов: {teacher}, Длительность > {duration}");
        }

        private void ClearCourseFilter()
        {
            _courseTeacherFilterBox.Clear();
            _courseDurationFilterBox.Value = 0;
            ApplyCourseFilter();
        }

        private void AddListener()
        {
            if (!ValidateRequired(_listenerNameBox.Text, "ФИО") || !ValidateRequired(_listenerEmailBox.Text, "Email"))
            {
                return;
            }

            if (!IsValidEmail(_listenerEmailBox.Text.Trim()))
            {
                MessageBox.Show("Введите корректный email.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AddListenerRow(_listenerNameBox.Text.Trim(), _listenerEmailBox.Text.Trim(), _listenerPhoneBox.Text.Trim());
            RefreshAllViews();
            ClearListenerInputs();
            UpdateStatus("Слушатель добавлен.");
        }

        private void UpdateListener()
        {
            if (!_selectedListenerId.HasValue)
            {
                MessageBox.Show("Выберите слушателя для изменения.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateRequired(_listenerNameBox.Text, "ФИО") || !ValidateRequired(_listenerEmailBox.Text, "Email"))
            {
                return;
            }

            if (!IsValidEmail(_listenerEmailBox.Text.Trim()))
            {
                MessageBox.Show("Введите корректный email.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = _listeners.Rows.Find(_selectedListenerId.Value);
            if (row == null)
            {
                MessageBox.Show("Слушатель не найден.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            row["FullName"] = _listenerNameBox.Text.Trim();
            row["Email"] = _listenerEmailBox.Text.Trim();
            row["Phone"] = _listenerPhoneBox.Text.Trim();
            RefreshAllViews();
            UpdateStatus("Данные слушателя изменены.");
        }

        private void DeleteListener()
        {
            if (!_selectedListenerId.HasValue)
            {
                MessageBox.Show("Выберите слушателя для удаления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Удалить выбранного слушателя и связанные регистрации?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            var row = _listeners.Rows.Find(_selectedListenerId.Value);
            row?.Delete();
            _listeners.AcceptChanges();
            RefreshAllViews();
            ClearListenerInputs();
            UpdateStatus("Слушатель удалён.");
        }

        private void AddCourse()
        {
            if (!ValidateRequired(_courseTitleBox.Text, "Название курса") || !ValidateRequired(_courseTeacherBox.Text, "Преподаватель"))
            {
                return;
            }

            if (_coursePriceBox.Value <= 0)
            {
                MessageBox.Show("Стоимость курса должна быть больше 0.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_courseDurationBox.Value <= 0)
            {
                MessageBox.Show("Длительность курса должна быть больше 0.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AddCourseRow(_courseTitleBox.Text.Trim(), _courseTeacherBox.Text.Trim(), (int)_courseDurationBox.Value, _coursePriceBox.Value);
            RefreshAllViews();
            ClearCourseInputs();
            UpdateStatus("Курс добавлен.");
        }

        private void UpdateCourse()
        {
            if (!_selectedCourseId.HasValue)
            {
                MessageBox.Show("Выберите курс для изменения.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateRequired(_courseTitleBox.Text, "Название курса") || !ValidateRequired(_courseTeacherBox.Text, "Преподаватель"))
            {
                return;
            }

            if (_coursePriceBox.Value <= 0)
            {
                MessageBox.Show("Стоимость курса должна быть больше 0.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_courseDurationBox.Value <= 0)
            {
                MessageBox.Show("Длительность курса должна быть больше 0.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = _courses.Rows.Find(_selectedCourseId.Value);
            if (row == null)
            {
                MessageBox.Show("Курс не найден.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            row["Title"] = _courseTitleBox.Text.Trim();
            row["Teacher"] = _courseTeacherBox.Text.Trim();
            row["DurationHours"] = (int)_courseDurationBox.Value;
            row["Price"] = _coursePriceBox.Value;
            RefreshAllViews();
            UpdateStatus("Данные курса изменены.");
        }

        private void DeleteCourse()
        {
            if (!_selectedCourseId.HasValue)
            {
                MessageBox.Show("Выберите курс для удаления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Удалить выбранный курс и связанные регистрации?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            var row = _courses.Rows.Find(_selectedCourseId.Value);
            row?.Delete();
            _courses.AcceptChanges();
            RefreshAllViews();
            ClearCourseInputs();
            UpdateStatus("Курс удалён.");
        }

        private void AddRegistration()
        {
            if (_registrationListenerBox.SelectedValue == null || _registrationCourseBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите слушателя и курс.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var listenerId = Convert.ToInt32(_registrationListenerBox.SelectedValue);
            var courseId = Convert.ToInt32(_registrationCourseBox.SelectedValue);

            if (_registrations.AsEnumerable().Any(r => GetIntValue(r, "ListenerId") == listenerId && GetIntValue(r, "CourseId") == courseId))
            {
                MessageBox.Show("Этот слушатель уже зарегистрирован на данный курс.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AddRegistrationRow(listenerId, courseId, _registrationDateBox.Value, _paymentCheckBox.Checked);
            RefreshAllViews();
            SelectListenerById(listenerId);
            UpdateStatus("Регистрация добавлена.");
        }

        private void DeleteRegistration()
        {
            if (!_selectedRegistrationId.HasValue)
            {
                MessageBox.Show("Выберите регистрацию для отмены.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Отменить выбранную регистрацию?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            var row = _registrations.Rows.Find(_selectedRegistrationId.Value);
            row?.Delete();
            _registrations.AcceptChanges();
            RefreshAllViews();
            UpdateStatus("Регистрация отменена.");
        }

        private void OnListenerSelectionChanged()
        {
            if (_listenersGrid.CurrentRow == null || _listenersGrid.CurrentRow.DataBoundItem == null)
            {
                return;
            }

            var rowView = _listenersGrid.CurrentRow.DataBoundItem as DataRowView;
            if (rowView == null)
            {
                return;
            }

            _selectedListenerId = GetIntValue(rowView.Row, "ListenerId");
            _listenerNameBox.Text = GetStringValue(rowView.Row, "FullName");
            _listenerEmailBox.Text = GetStringValue(rowView.Row, "Email");
            _listenerPhoneBox.Text = GetStringValue(rowView.Row, "Phone");
            SyncRegistrationListenerSelection();
            RefreshRegistrationsGrid();
        }

        private void OnCourseSelectionChanged()
        {
            if (_coursesGrid.CurrentRow == null || _coursesGrid.CurrentRow.DataBoundItem == null)
            {
                return;
            }

            var rowView = _coursesGrid.CurrentRow.DataBoundItem as DataRowView;
            if (rowView == null)
            {
                return;
            }

            _selectedCourseId = GetIntValue(rowView.Row, "CourseId");
            _courseTitleBox.Text = GetStringValue(rowView.Row, "Title");
            _courseTeacherBox.Text = GetStringValue(rowView.Row, "Teacher");
            _courseDurationBox.Value = GetIntValue(rowView.Row, "DurationHours");
            _coursePriceBox.Value = GetDecimalValue(rowView.Row, "Price");
            SyncRegistrationCourseSelection();
        }

        private void OnRegistrationListenerChanged()
        {
            SyncRegistrationListenerSelection();
            RefreshRegistrationsGrid();
        }

        private void OnRegistrationSelectionChanged()
        {
            if (_registrationsGrid.CurrentRow == null || _registrationsGrid.CurrentRow.DataBoundItem == null)
            {
                _selectedRegistrationId = null;
                return;
            }

            var rowView = _registrationsGrid.CurrentRow.DataBoundItem as DataRowView;
            if (rowView == null)
            {
                _selectedRegistrationId = null;
                return;
            }

            _selectedRegistrationId = GetIntValue(rowView.Row, "RegistrationId");
        }

        private void SyncRegistrationListenerSelection()
        {
            if (_selectedListenerId.HasValue)
            {
                _registrationListenerBox.SelectedValue = _selectedListenerId.Value;
            }
        }

        private void SyncRegistrationCourseSelection()
        {
            if (_selectedCourseId.HasValue)
            {
                _registrationCourseBox.SelectedValue = _selectedCourseId.Value;
            }
        }

        private void SelectListenerById(int listenerId)
        {
            _selectedListenerId = listenerId;
            foreach (DataGridViewRow gridRow in _listenersGrid.Rows)
            {
                if (gridRow.DataBoundItem is DataRowView view && GetIntValue(view.Row, "ListenerId") == listenerId)
                {
                    gridRow.Selected = true;
                    _listenersGrid.CurrentCell = gridRow.Cells[1];
                    break;
                }
            }
            SyncRegistrationListenerSelection();
            RefreshRegistrationsGrid();
        }

        private void SelectCourseById(int courseId)
        {
            _selectedCourseId = courseId;
            foreach (DataGridViewRow gridRow in _coursesGrid.Rows)
            {
                if (gridRow.DataBoundItem is DataRowView view && GetIntValue(view.Row, "CourseId") == courseId)
                {
                    gridRow.Selected = true;
                    _coursesGrid.CurrentCell = gridRow.Cells[1];
                    break;
                }
            }
            SyncRegistrationCourseSelection();
        }

        private bool ValidateRequired(string value, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                MessageBox.Show($"Поле '{fieldName}' не может быть пустым.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private bool IsValidEmail(string value)
        {
            return value.Contains("@") && value.Contains(".");
        }

        private int GetIntValue(DataRow row, string columnName)
        {
            return Convert.ToInt32(row[columnName]);
        }

        private decimal GetDecimalValue(DataRow row, string columnName)
        {
            return Convert.ToDecimal(row[columnName]);
        }

        private bool GetBoolValue(DataRow row, string columnName)
        {
            return Convert.ToBoolean(row[columnName]);
        }

        private DateTime GetDateValue(DataRow row, string columnName)
        {
            return Convert.ToDateTime(row[columnName]);
        }

        private string GetStringValue(DataRow row, string columnName)
        {
            return Convert.ToString(row[columnName]);
        }

        private decimal GetCoursePrice(int courseId)
        {
            var row = _courses.Rows.Find(courseId);
            if (row == null)
            {
                return 0m;
            }

            return Convert.ToDecimal(row["Price"]);
        }

        private string GetListenerName(int listenerId)
        {
            var row = _listeners.Rows.Find(listenerId);
            return row == null ? string.Empty : Convert.ToString(row["FullName"]);
        }

        private string GetCourseTitle(int courseId)
        {
            var row = _courses.Rows.Find(courseId);
            return row == null ? string.Empty : Convert.ToString(row["Title"]);
        }

        private void ClearListenerInputs()
        {
            _listenerNameBox.Clear();
            _listenerEmailBox.Clear();
            _listenerPhoneBox.Clear();
        }

        private void ClearCourseInputs()
        {
            _courseTitleBox.Clear();
            _courseTeacherBox.Clear();
            _courseDurationBox.Value = 16;
            _coursePriceBox.Value = 1000;
        }

        private void UpdateStatus(string text)
        {
            _statusLabel.Text = text;
        }
    }
}
