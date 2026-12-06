using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ShipLibrary;

namespace ShipFilesApp
{
    public class MainForm : Form
    {
        private ShipStack collection = new ShipStack();
        private readonly string journalPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "ShipCollectionJournal.txt");

        private DataGridView grid;
        private ComboBox typeBox;
        private TextBox nameBox;
        private TextBox portBox;
        private NumericUpDown displacementBox;
        private NumericUpDown yearBox;
        private NumericUpDown value1Box;
        private NumericUpDown value2Box;
        private Label value1Label;
        private Label value2Label;
        private ComboBox sortBox;
        private ComboBox filterTypeBox;
        private NumericUpDown filterMinBox;
        private TextBox keyBox;
        private TextBox outputBox;
        private Label countLabel;

        public MainForm()
        {
            Text = "Практическая работа №16 — Работа с файлами";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1250, 850);
            MinimumSize = new Size(1050, 700);
            Font = new Font("Segoe UI", 9F);

            BuildInterface();
            RefreshGrid();
            Log("Программа запущена.");
        }

        private void BuildInterface()
        {
            var title = new Label
            {
                Text = "РАБОТА С КОЛЛЕКЦИЕЙ КОРАБЛЕЙ И ФАЙЛАМИ",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(15, 12)
            };
            Controls.Add(title);

            var dataGroup = new GroupBox
            {
                Text = "Данные корабля",
                Location = new Point(15, 50),
                Size = new Size(405, 350),
                Anchor = AnchorStyles.Top | AnchorStyles.Left
            };
            Controls.Add(dataGroup);

            AddLabel(dataGroup, "Тип:", 15, 28);
            typeBox = new ComboBox
            {
                Location = new Point(150, 25),
                Width = 220,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            typeBox.Items.AddRange(new object[] { "Пароход", "Парусник", "Корвет" });
            typeBox.SelectedIndex = 0;
            typeBox.SelectedIndexChanged += (_, _) => UpdateSpecificFields();
            dataGroup.Controls.Add(typeBox);

            AddLabel(dataGroup, "Название (ключ):", 15, 65);
            nameBox = AddTextBox(dataGroup, 150, 62, 220);

            AddLabel(dataGroup, "Порт:", 15, 102);
            portBox = AddTextBox(dataGroup, 150, 99, 220);

            AddLabel(dataGroup, "Водоизмещение:", 15, 139);
            displacementBox = AddNumber(dataGroup, 150, 136, 220, 1, 1000000, 1000);

            AddLabel(dataGroup, "Год постройки:", 15, 176);
            yearBox = AddNumber(dataGroup, 150, 173, 220, 1800, 2100, 2000);

            value1Label = new Label { Location = new Point(15, 213), AutoSize = true };
            dataGroup.Controls.Add(value1Label);
            value1Box = AddNumber(dataGroup, 150, 210, 220, 0, 1000000, 100);

            value2Label = new Label { Location = new Point(15, 250), AutoSize = true };
            dataGroup.Controls.Add(value2Label);
            value2Box = AddNumber(dataGroup, 150, 247, 220, 0, 1000000, 100);

            var addButton = new Button { Text = "Добавить", Location = new Point(15, 295), Size = new Size(105, 35) };
            addButton.Click += (_, _) => AddShip();
            dataGroup.Controls.Add(addButton);

            var editButton = new Button { Text = "Изменить по ключу", Location = new Point(130, 295), Size = new Size(135, 35) };
            editButton.Click += (_, _) => EditShip();
            dataGroup.Controls.Add(editButton);

            var clearButton = new Button { Text = "Очистить поля", Location = new Point(275, 295), Size = new Size(105, 35) };
            clearButton.Click += (_, _) => ClearFields();
            dataGroup.Controls.Add(clearButton);

            var operationsGroup = new GroupBox
            {
                Text = "Операции с коллекцией",
                Location = new Point(15, 410),
                Size = new Size(405, 280),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left
            };
            Controls.Add(operationsGroup);

            AddLabel(operationsGroup, "Ключ (название):", 15, 30);
            keyBox = AddTextBox(operationsGroup, 150, 27, 220);

            var findButton = new Button { Text = "Найти", Location = new Point(15, 62), Size = new Size(105, 32) };
            findButton.Click += (_, _) => FindShip();
            operationsGroup.Controls.Add(findButton);

            var deleteButton = new Button { Text = "Удалить", Location = new Point(130, 62), Size = new Size(105, 32) };
            deleteButton.Click += (_, _) => DeleteShip();
            operationsGroup.Controls.Add(deleteButton);

            var randomButton = new Button { Text = "Случайное заполнение", Location = new Point(245, 62), Size = new Size(140, 32) };
            randomButton.Click += (_, _) => FillRandom();
            operationsGroup.Controls.Add(randomButton);

            AddLabel(operationsGroup, "Сортировать по:", 15, 112);
            sortBox = new ComboBox
            {
                Location = new Point(150, 109),
                Width = 220,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            sortBox.Items.AddRange(new object[] { "Название", "Водоизмещение", "Год постройки" });
            sortBox.SelectedIndex = 0;
            operationsGroup.Controls.Add(sortBox);

            var sortButton = new Button { Text = "Сортировать", Location = new Point(15, 145), Size = new Size(120, 32) };
            sortButton.Click += (_, _) => SortShips();
            operationsGroup.Controls.Add(sortButton);

            AddLabel(operationsGroup, "Фильтр по типу:", 15, 190);
            filterTypeBox = new ComboBox
            {
                Location = new Point(150, 187),
                Width = 105,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            filterTypeBox.Items.AddRange(new object[] { "Все", "Пароход", "Парусник", "Корвет" });
            filterTypeBox.SelectedIndex = 0;
            operationsGroup.Controls.Add(filterTypeBox);

            AddLabel(operationsGroup, "Мин. водоизм.:", 15, 225);
            filterMinBox = AddNumber(operationsGroup, 150, 222, 105, 0, 1000000, 0);

            var filterButton = new Button { Text = "Фильтровать", Location = new Point(270, 218), Size = new Size(115, 32) };
            filterButton.Click += (_, _) => FilterShips();
            operationsGroup.Controls.Add(filterButton);

            var rightGroup = new GroupBox
            {
                Text = "Коллекция (вершина стека сверху)",
                Location = new Point(435, 50),
                Size = new Size(785, 430),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };
            Controls.Add(rightGroup);

            grid = new DataGridView
            {
                Location = new Point(12, 25),
                Size = new Size(760, 390),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            rightGroup.Controls.Add(grid);

            countLabel = new Label
            {
                Text = "Элементов: 0",
                Location = new Point(435, 490),
                AutoSize = true,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            Controls.Add(countLabel);

            var fileGroup = new GroupBox
            {
                Text = "Файлы, запросы и журналы",
                Location = new Point(435, 520),
                Size = new Size(785, 170),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            Controls.Add(fileGroup);

            var saveBin = MakeButton("Сохранить BIN", 12, 25, 115, 32, fileGroup, (_, _) => SaveCollection("bin"));
            var saveJson = MakeButton("Сохранить JSON", 135, 25, 115, 32, fileGroup, (_, _) => SaveCollection("json"));
            var saveXml = MakeButton("Сохранить XML", 258, 25, 115, 32, fileGroup, (_, _) => SaveCollection("xml"));
            var load = MakeButton("Загрузить файл", 381, 25, 115, 32, fileGroup, (_, _) => LoadCollection());
            var queries = MakeButton("3 запроса + отчёт", 504, 25, 130, 32, fileGroup, (_, _) => RunQueries());
            var journal = MakeButton("Открыть журнал", 642, 25, 125, 32, fileGroup, (_, _) => ViewTextFile(journalPath, "Журнал операций"));

            MakeButton("Открыть отчёт", 12, 67, 115, 32, fileGroup, (_, _) => ViewReport());
            MakeButton("Загрузить журнал", 135, 67, 130, 32, fileGroup, (_, _) => LoadJournal());
            MakeButton("Показать всё", 273, 67, 115, 32, fileGroup, (_, _) => RefreshGrid());
            MakeButton("Очистить стек", 396, 67, 115, 32, fileGroup, (_, _) => ClearCollection());

            outputBox = new TextBox
            {
                Location = new Point(12, 110),
                Size = new Size(760, 45),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };
            fileGroup.Controls.Add(outputBox);

            UpdateSpecificFields();
        }

        private static void AddLabel(Control parent, string text, int x, int y)
        {
            parent.Controls.Add(new Label { Text = text, Location = new Point(x, y + 4), AutoSize = true });
        }

        private static TextBox AddTextBox(Control parent, int x, int y, int width)
        {
            TextBox box = new TextBox { Location = new Point(x, y), Width = width };
            parent.Controls.Add(box);
            return box;
        }

        private static NumericUpDown AddNumber(Control parent, int x, int y, int width,
            decimal min, decimal max, decimal value)
        {
            NumericUpDown box = new NumericUpDown
            {
                Location = new Point(x, y),
                Width = width,
                Minimum = min,
                Maximum = max,
                Value = value
            };
            parent.Controls.Add(box);
            return box;
        }

        private static Button MakeButton(string text, int x, int y, int width, int height,
            Control parent, EventHandler handler)
        {
            Button button = new Button { Text = text, Location = new Point(x, y), Size = new Size(width, height) };
            button.Click += handler;
            parent.Controls.Add(button);
            return button;
        }

        private void UpdateSpecificFields()
        {
            string type = Convert.ToString(typeBox.SelectedItem);
            if (type == "Пароход")
            {
                value1Label.Text = "Пассажиров:";
                value2Label.Text = "Мощность:";
                value1Box.Value = 100;
                value2Box.Value = 5000;
            }
            else if (type == "Парусник")
            {
                value1Label.Text = "Количество мачт:";
                value2Label.Text = "Площадь парусов:";
                value1Box.Value = 2;
                value2Box.Value = 100;
            }
            else
            {
                value1Label.Text = "Вооружение:";
                value2Label.Text = "Скорость:";
                value1Box.Value = 5;
                value2Box.Value = 30;
            }
        }

        private Ship ReadShipFromFields()
        {
            string name = nameBox.Text.Trim();
            string port = portBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(port))
                throw new ArgumentException("Название и порт должны быть заполнены.");

            string type = Convert.ToString(typeBox.SelectedItem);
            int first = (int)value1Box.Value;
            int second = (int)value2Box.Value;

            if (type == "Пароход")
                return new Steamboat(name, port, (double)displacementBox.Value,
                    (int)yearBox.Value, first, Math.Max(1, second));

            if (type == "Парусник")
                return new Sailboat(name, port, (double)displacementBox.Value,
                    (int)yearBox.Value, Math.Max(1, first), Math.Max(1, second));

            return new Corvette(name, port, (double)displacementBox.Value,
                (int)yearBox.Value, first, Math.Max(1, second));
        }

        private void AddShip()
        {
            try
            {
                Ship ship = ReadShipFromFields();
                if (collection.FindByName(ship.Name) != null)
                {
                    MessageBox.Show("Корабль с таким названием уже есть. Название используется как ключ.");
                    return;
                }

                collection.Add(ship);
                RefreshGrid();
                Log("Добавлен корабль: " + ship.Name);
                ClearFields();
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void EditShip()
        {
            try
            {
                string key = keyBox.Text.Trim();
                if (string.IsNullOrWhiteSpace(key))
                    throw new ArgumentException("Введите ключ — название существующего корабля.");

                Ship oldShip = collection.FindByName(key);
                if (oldShip == null)
                    throw new KeyNotFoundException("Корабль с таким названием не найден.");

                Ship newShip = ReadShipFromFields();
                Ship duplicate = collection.FindByName(newShip.Name);
                if (duplicate != null && !ReferenceEquals(duplicate, oldShip))
                    throw new InvalidOperationException("Корабль с новым названием уже существует.");

                collection.ReplaceByName(key, newShip);
                RefreshGrid();
                Log("Изменён корабль по ключу '" + key + "'.");
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void DeleteShip()
        {
            string key = keyBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(key))
            {
                MessageBox.Show("Введите название корабля в поле ключа.");
                return;
            }

            if (collection.RemoveByName(key))
            {
                RefreshGrid();
                Log("Удалён корабль по ключу '" + key + "'.");
            }
            else
                MessageBox.Show("Корабль не найден.");
        }

        private void FindShip()
        {
            string key = keyBox.Text.Trim();
            Ship ship = collection.FindByName(key);
            if (ship == null)
            {
                outputBox.Text = "Корабль не найден.";
                Log("Выполнен поиск: '" + key + "' — не найден.");
            }
            else
            {
                outputBox.Text = ship.ToString();
                Log("Выполнен поиск: '" + key + "' — найден.");
            }
        }

        private void FillRandom()
        {
            using (var dialog = new NumberDialog("Сколько случайных кораблей добавить?", 10))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                int added = 0;
                for (int i = 0; i < dialog.Number; i++)
                {
                    Ship ship = CreateRandomShip();
                    int attempt = 0;
                    while (collection.FindByName(ship.Name) != null && attempt < 100)
                    {
                        ship = CreateRandomShip();
                        attempt++;
                    }

                    if (collection.FindByName(ship.Name) == null)
                    {
                        collection.Add(ship);
                        added++;
                    }
                }

                RefreshGrid();
                Log("Автоматически добавлено объектов: " + added + ".");
            }
        }

        private static Ship CreateRandomShip()
        {
            Random random = new Random(Guid.NewGuid().GetHashCode());
            Ship ship;

            switch (random.Next(3))
            {
                case 0: ship = new Steamboat(); break;
                case 1: ship = new Sailboat(); break;
                default: ship = new Corvette(); break;
            }

            ship.RandomInit();
            return ship;
        }

        private void SortShips()
        {
            List<Ship> items = collection.ToList();
            switch (Convert.ToString(sortBox.SelectedItem))
            {
                case "Водоизмещение":
                    items = items.OrderBy(ship => ship.Displacement).ToList();
                    break;
                case "Год постройки":
                    items = items.OrderBy(ship => ship.YearBuilt).ToList();
                    break;
                default:
                    items = items.OrderBy(ship => ship.Name).ToList();
                    break;
            }

            collection.ReplaceAll(items);
            RefreshGrid();
            Log("Коллекция отсортирована по полю '" + Convert.ToString(sortBox.SelectedItem) + "'.");
        }

        private void FilterShips()
        {
            string type = Convert.ToString(filterTypeBox.SelectedItem);
            double min = (double)filterMinBox.Value;

            var filtered = collection.Where(ship =>
                (type == "Все" || ship.TypeName == type) &&
                ship.Displacement >= min).ToList();

            ShowShips(filtered);
            outputBox.Text = "Найдено по фильтру: " + filtered.Count + " объектов.";
            Log("Выполнена фильтрация. Найдено: " + filtered.Count + ".");
        }

        private void RunQueries()
        {
            List<Ship> items = collection.ToList();
            if (items.Count == 0)
            {
                MessageBox.Show("Коллекция пуста. Сначала добавьте корабли.");
                return;
            }

            Ship minShip = items.OrderBy(ship => ship.Displacement).First();
            int corvettes = items.Count(ship => ship is Corvette);
            double average = items.Average(ship => ship.Displacement);
            string report =
                "ОТЧЁТ ПО ЗАПРОСАМ К КОЛЛЕКЦИИ КОРАБЛЕЙ" + Environment.NewLine +
                "Дата: " + DateTime.Now + Environment.NewLine + Environment.NewLine +
                "1. Корабль с минимальным водоизмещением:" + Environment.NewLine +
                minShip + Environment.NewLine + Environment.NewLine +
                "2. Количество корветов: " + corvettes + Environment.NewLine + Environment.NewLine +
                "3. Среднее водоизмещение: " + average.ToString("F2") + " т" +
                Environment.NewLine;

            outputBox.Text = report;
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Title = "Сохранить отчёт запросов";
                dialog.Filter = "Текстовый файл (*.txt)|*.txt";
                dialog.FileName = "ShipQueriesReport.txt";

                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    File.WriteAllText(dialog.FileName, report);
                    Log("Сохранён отчёт запросов: " + dialog.FileName);
                    MessageBox.Show("Отчёт сохранён.");
                }
            }
        }

        private void SaveCollection(string format)
        {
            if (collection.Count == 0)
            {
                MessageBox.Show("Коллекция пуста. Сохранять нечего.");
                return;
            }

            string extension = format == "bin" ? ".bin" : "." + format;
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Title = "Сохранить коллекцию";
                dialog.Filter = format.ToUpperInvariant() + " файл (*" + extension + ")|*" + extension;
                dialog.FileName = "Ships" + extension;

                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    if (format == "bin") FileService.SaveBinary(dialog.FileName, collection);
                    else if (format == "json") FileService.SaveJson(dialog.FileName, collection);
                    else FileService.SaveXml(dialog.FileName, collection);

                    Log("Коллекция сохранена в формате " + format.ToUpperInvariant() + ": " + dialog.FileName);
                    MessageBox.Show("Коллекция успешно сохранена.");
                }
                catch (Exception ex) { ShowError(ex); }
            }
        }

        private void LoadCollection()
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Выбрать файл коллекции";
                dialog.Filter = "Файлы коллекции (*.bin;*.json;*.xml)|*.bin;*.json;*.xml|Все файлы (*.*)|*.*";

                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    List<Ship> loaded = FileService.Load(dialog.FileName);
                    var duplicateNames = loaded.GroupBy(ship => ship.Name,
                        StringComparer.OrdinalIgnoreCase).Any(group => group.Count() > 1);

                    if (duplicateNames)
                        throw new InvalidDataException("В файле есть корабли с повторяющимися названиями.");

                    collection.ReplaceAll(loaded);
                    RefreshGrid();
                    Log("Коллекция загружена из файла: " + dialog.FileName +
                        ". Объектов: " + loaded.Count + ".");
                    MessageBox.Show("Загружено объектов: " + loaded.Count);
                }
                catch (Exception ex) { ShowError(ex); }
            }
        }

        private void ClearCollection()
        {
            if (MessageBox.Show("Очистить всю коллекцию?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            collection.Clear();
            RefreshGrid();
            Log("Коллекция очищена.");
        }

        private void LoadJournal()
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Выбрать текстовый журнал";
                dialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
                if (dialog.ShowDialog(this) == DialogResult.OK)
                    ViewTextFile(dialog.FileName, "Журнал операций");
            }
        }

        private void ViewReport()
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Выбрать отчёт";
                dialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
                if (dialog.ShowDialog(this) == DialogResult.OK)
                    ViewTextFile(dialog.FileName, "Отчёт");
            }
        }

        private void ViewTextFile(string path, string title)
        {
            try
            {
                if (!File.Exists(path))
                    throw new FileNotFoundException("Файл не найден.", path);

                outputBox.Text = File.ReadAllText(path);
                Log("Открыт файл для просмотра: " + path);
                MessageBox.Show(title + " загружен в нижнее текстовое поле.");
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void Log(string message)
        {
            try
            {
                File.AppendAllText(journalPath,
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " — " + message +
                    Environment.NewLine);
            }
            catch (Exception ex)
            {
                outputBox.Text = "Не удалось записать журнал: " + ex.Message;
            }
        }

        private void RefreshGrid()
        {
            ShowShips(collection.ToList());
            countLabel.Text = "Элементов в стеке: " + collection.Count;
        }

        private void ShowShips(IEnumerable<Ship> ships)
        {
            List<Ship> shipList = ships.ToList();
            if (shipList.Count == 0)
                outputBox.Text = "Коллекция пуста или по заданным условиям ничего не найдено.";

            var rows = shipList.Select(ship => new
            {
                Тип = ship.TypeName,
                Название = ship.Name,
                Порт = ship.Port,
                Водоизмещение = ship.Displacement,
                Год = ship.YearBuilt,
                Дополнительно = GetExtraInfo(ship)
            }).ToList();

            grid.DataSource = rows;
        }

        private static string GetExtraInfo(Ship ship)
        {
            if (ship is Steamboat s)
                return "Пассажиров: " + s.PassengerCapacity + ", мощность: " + s.EnginePower;
            if (ship is Sailboat s2)
                return "Мачт: " + s2.MastCount + ", площадь парусов: " + s2.SailArea;
            if (ship is Corvette c)
                return "Вооружение: " + c.WeaponCount + ", скорость: " + c.MaxSpeed;
            return "";
        }

        private void ClearFields()
        {
            nameBox.Clear();
            portBox.Clear();
            displacementBox.Value = 1000;
            yearBox.Value = 2000;
            typeBox.SelectedIndex = 0;
            keyBox.Clear();
        }

        private static void ShowError(Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    public class NumberDialog : Form
    {
        private NumericUpDown numberBox;
        public int Number { get { return (int)numberBox.Value; } }

        public NumberDialog(string message, int defaultValue)
        {
            Text = "Количество объектов";
            Size = new Size(330, 150);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            Controls.Add(new Label
            {
                Text = message,
                Location = new Point(12, 15),
                AutoSize = true
            });

            numberBox = new NumericUpDown
            {
                Location = new Point(15, 45),
                Minimum = 1,
                Maximum = 1000,
                Value = defaultValue,
                Width = 280
            };
            Controls.Add(numberBox);

            Button ok = new Button
            {
                Text = "ОК",
                DialogResult = DialogResult.OK,
                Location = new Point(115, 80),
                Width = 80
            };
            Controls.Add(ok);
            AcceptButton = ok;
        }
    }
}
