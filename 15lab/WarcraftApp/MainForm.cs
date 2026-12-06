using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace WarcraftApp
{
    public class MainForm : Form
    {
        private NumericUpDown unitsInput;
        private NumericUpDown goldInput;
        private NumericUpDown portionInput;
        private Button startButton;
        private Button stopButton;
        private Button resetButton;
        private Label remainingLabel;
        private Label stateLabel;
        private DataGridView unitsGrid;
        private TextBox logBox;

        private readonly object mineLock = new object();
        private int goldInMine;
        private int portion;
        private int completedWorkers;
        private int totalWorkers;
        private volatile bool stopRequested;
        private Thread[] workers = Array.Empty<Thread>();
        private readonly Random random = new Random();

        public MainForm()
        {
            Text = "Лабораторная работа №15 — Warcraft";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(920, 700);
            MinimumSize = new Size(800, 600);
            Font = new Font("Segoe UI", 9F);

            BuildInterface();
            CreateUnitRows((int)unitsInput.Value);
        }

        private void BuildInterface()
        {
            var title = new Label
            {
                Text = "WARCRAFT — ДОБЫЧА ЗОЛОТА",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 15)
            };
            Controls.Add(title);

            var settingsGroup = new GroupBox
            {
                Text = "Параметры шахты и юнитов",
                Location = new Point(20, 55),
                Size = new Size(860, 105),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            Controls.Add(settingsGroup);

            AddLabel(settingsGroup, "Количество юнитов:", 15, 28);
            unitsInput = new NumericUpDown
            {
                Minimum = 1,
                Maximum = 12,
                Value = 4,
                Location = new Point(145, 25),
                Width = 65
            };
            unitsInput.ValueChanged += (_, _) => CreateUnitRows((int)unitsInput.Value);
            settingsGroup.Controls.Add(unitsInput);

            AddLabel(settingsGroup, "Золото в шахте:", 235, 28);
            goldInput = new NumericUpDown
            {
                Minimum = 1,
                Maximum = 100000,
                Increment = 100,
                Value = 1200,
                Location = new Point(350, 25),
                Width = 90
            };
            settingsGroup.Controls.Add(goldInput);

            AddLabel(settingsGroup, "Порция золота:", 470, 28);
            portionInput = new NumericUpDown
            {
                Minimum = 1,
                Maximum = 10000,
                Increment = 10,
                Value = 100,
                Location = new Point(585, 25),
                Width = 90
            };
            settingsGroup.Controls.Add(portionInput);

            var hint = new Label
            {
                Text = "Для одинаковых порций запас золота должен делиться на размер порции без остатка.",
                AutoSize = true,
                ForeColor = Color.DimGray,
                Location = new Point(15, 65)
            };
            settingsGroup.Controls.Add(hint);

            var priorityGroup = new GroupBox
            {
                Text = "Юниты и приоритеты потоков",
                Location = new Point(20, 170),
                Size = new Size(420, 270),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom
            };
            Controls.Add(priorityGroup);

            unitsGrid = new DataGridView
            {
                Location = new Point(12, 25),
                Size = new Size(395, 230),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };
            unitsGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Unit",
                HeaderText = "Юнит",
                ReadOnly = true,
                FillWeight = 55
            });
            unitsGrid.Columns.Add(new DataGridViewComboBoxColumn
            {
                Name = "Priority",
                HeaderText = "Приоритет потока",
                FillWeight = 100,
                DataSource = new string[]
                {
                    "Lowest", "BelowNormal", "Normal", "AboveNormal", "Highest"
                }
            });
            unitsGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Status",
                HeaderText = "Состояние",
                ReadOnly = true,
                FillWeight = 90
            });
            unitsGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Mined",
                HeaderText = "Добыто",
                ReadOnly = true,
                FillWeight = 65
            });
            priorityGroup.Controls.Add(unitsGrid);

            var mineGroup = new GroupBox
            {
                Text = "Состояние шахты",
                Location = new Point(455, 170),
                Size = new Size(425, 120),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            Controls.Add(mineGroup);

            remainingLabel = new Label
            {
                Text = "Золота осталось: 1200",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(18, 30)
            };
            mineGroup.Controls.Add(remainingLabel);

            stateLabel = new Label
            {
                Text = "Состояние: ожидание запуска",
                AutoSize = true,
                Location = new Point(20, 70)
            };
            mineGroup.Controls.Add(stateLabel);

            startButton = new Button
            {
                Text = "Начать добычу",
                Location = new Point(455, 305),
                Size = new Size(130, 38)
            };
            startButton.Click += StartButton_Click;
            Controls.Add(startButton);

            stopButton = new Button
            {
                Text = "Остановить",
                Location = new Point(595, 305),
                Size = new Size(115, 38),
                Enabled = false
            };
            stopButton.Click += (_, _) =>
            {
                stopRequested = true;
                stopButton.Enabled = false;
                stateLabel.Text = "Состояние: остановка потоков...";
                AddLog("Получена команда остановки.");
            };
            Controls.Add(stopButton);

            resetButton = new Button
            {
                Text = "Сбросить",
                Location = new Point(720, 305),
                Size = new Size(110, 38)
            };
            resetButton.Click += ResetButton_Click;
            Controls.Add(resetButton);

            var logGroup = new GroupBox
            {
                Text = "Журнал работы потоков",
                Location = new Point(455, 355),
                Size = new Size(425, 285),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            Controls.Add(logGroup);

            logBox = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Location = new Point(12, 23),
                Size = new Size(400, 245),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            logGroup.Controls.Add(logBox);

            var note = new Label
            {
                Text = "Каждый юнит работает в отдельном потоке Thread. Общий запас шахты защищён блокировкой lock.",
                Location = new Point(20, 455),
                Size = new Size(420, 100),
                ForeColor = Color.DimGray,
                Anchor = AnchorStyles.Left | AnchorStyles.Bottom
            };
            Controls.Add(note);
        }

        private static void AddLabel(Control parent, string text, int x, int y)
        {
            parent.Controls.Add(new Label
            {
                Text = text,
                AutoSize = true,
                Location = new Point(x, y + 4)
            });
        }

        private void CreateUnitRows(int count)
        {
            if (unitsGrid == null || startButton != null && startButton.Enabled == false)
                return;

            unitsGrid.Rows.Clear();
            for (int i = 1; i <= count; i++)
            {
                int row = unitsGrid.Rows.Add("Юнит " + i, "Normal", "Ожидание", "0");
                unitsGrid.Rows[row].Cells["Priority"].Value = "Normal";
            }
        }

        private void StartButton_Click(object sender, EventArgs e)
        {
            if (workers.Length > 0 && completedWorkers < totalWorkers)
                return;

            int initialGold = (int)goldInput.Value;
            portion = (int)portionInput.Value;

            if (initialGold % portion != 0)
            {
                MessageBox.Show(
                    "Количество золота в шахте должно делиться на размер порции без остатка.",
                    "Проверьте параметры",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            goldInMine = initialGold;
            totalWorkers = (int)unitsInput.Value;
            completedWorkers = 0;
            stopRequested = false;
            workers = new Thread[totalWorkers];

            remainingLabel.Text = "Золота осталось: " + goldInMine;
            stateLabel.Text = "Состояние: добыча идёт";
            logBox.Clear();

            for (int i = 0; i < totalWorkers; i++)
            {
                int unitNumber = i + 1;
                string priorityText = Convert.ToString(unitsGrid.Rows[i].Cells["Priority"].Value);
                ThreadPriority priority = ParsePriority(priorityText);

                UpdateRow(unitNumber, "Готовится", 0);

                Thread worker = new Thread(() => MineGold(unitNumber))
                {
                    Name = "Юнит " + unitNumber,
                    IsBackground = true,
                    Priority = priority
                };

                workers[i] = worker;
            }

            startButton.Enabled = false;
            stopButton.Enabled = true;
            unitsInput.Enabled = false;
            goldInput.Enabled = false;
            portionInput.Enabled = false;

            AddLog("Шахта содержит " + initialGold + " золота. Порция: " + portion + ".");
            AddLog("Запущено потоков: " + totalWorkers + ".");

            foreach (Thread worker in workers)
                worker.Start();
        }

        private static ThreadPriority ParsePriority(string value)
        {
            switch (value)
            {
                case "Lowest": return ThreadPriority.Lowest;
                case "BelowNormal": return ThreadPriority.BelowNormal;
                case "AboveNormal": return ThreadPriority.AboveNormal;
                case "Highest": return ThreadPriority.Highest;
                default: return ThreadPriority.Normal;
            }
        }

        private void MineGold(int unitNumber)
        {
            int minedByUnit = 0;
            Random localRandom = new Random(Guid.NewGuid().GetHashCode());

            try
            {
                while (!stopRequested)
                {
                    int delay = localRandom.Next(500, 2001);
                    Thread.Sleep(delay);

                    if (stopRequested)
                        break;

                    int taken = 0;
                    int remaining;

                    // Критическая секция: только один поток за раз меняет запас шахты.
                    lock (mineLock)
                    {
                        if (goldInMine <= 0)
                            break;

                        taken = Math.Min(portion, goldInMine);
                        goldInMine -= taken;
                        remaining = goldInMine;
                    }

                    minedByUnit += taken;

                    UpdateMine(remaining);
                    UpdateRow(unitNumber, "Добыл " + taken, minedByUnit);
                    AddLog("Юнит " + unitNumber + " добыл " + taken +
                           " золота. Осталось в шахте: " + remaining + ".");
                }

                UpdateRow(unitNumber, stopRequested ? "Остановлен" : "Завершил", minedByUnit);
            }
            catch (Exception ex)
            {
                AddLog("Ошибка в потоке юнита " + unitNumber + ": " + ex.Message);
                UpdateRow(unitNumber, "Ошибка", minedByUnit);
            }
            finally
            {
                int finished = Interlocked.Increment(ref completedWorkers);
                if (finished == totalWorkers)
                    AllWorkersFinished();
            }
        }

        private void UpdateMine(int remaining)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            BeginInvoke(new Action(() =>
            {
                remainingLabel.Text = "Золота осталось: " + remaining;
            }));
        }

        private void UpdateRow(int unitNumber, string status, int mined)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            BeginInvoke(new Action(() =>
            {
                int row = unitNumber - 1;
                if (row >= 0 && row < unitsGrid.Rows.Count)
                {
                    unitsGrid.Rows[row].Cells["Status"].Value = status;
                    unitsGrid.Rows[row].Cells["Mined"].Value = mined.ToString();
                }
            }));
        }

        private void AddLog(string message)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            BeginInvoke(new Action(() =>
            {
                logBox.AppendText(DateTime.Now.ToString("HH:mm:ss") + "  " + message +
                                  Environment.NewLine);
            }));
        }

        private void AllWorkersFinished()
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            BeginInvoke(new Action(() =>
            {
                stopButton.Enabled = false;
                startButton.Enabled = true;
                unitsInput.Enabled = true;
                goldInput.Enabled = true;
                portionInput.Enabled = true;

                if (stopRequested)
                    stateLabel.Text = "Состояние: работа остановлена пользователем";
                else if (goldInMine == 0)
                    stateLabel.Text = "Состояние: шахта полностью опустела";
                else
                    stateLabel.Text = "Состояние: потоки завершили работу";

                AddLog("Все потоки завершили работу.");
            }));
        }

        private void ResetButton_Click(object sender, EventArgs e)
        {
            if (workers.Length > 0 && completedWorkers < totalWorkers)
            {
                MessageBox.Show("Сначала дождитесь завершения потоков или остановите добычу.",
                    "Нельзя сбросить", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            goldInMine = (int)goldInput.Value;
            remainingLabel.Text = "Золота осталось: " + goldInMine;
            stateLabel.Text = "Состояние: ожидание запуска";
            logBox.Clear();

            for (int i = 0; i < unitsGrid.Rows.Count; i++)
            {
                unitsGrid.Rows[i].Cells["Status"].Value = "Ожидание";
                unitsGrid.Rows[i].Cells["Mined"].Value = "0";
            }

            workers = Array.Empty<Thread>();
            completedWorkers = 0;
            totalWorkers = 0;
            stopRequested = false;
            startButton.Enabled = true;
            stopButton.Enabled = false;
            unitsInput.Enabled = true;
            goldInput.Enabled = true;
            portionInput.Enabled = true;
        }
    }
}
