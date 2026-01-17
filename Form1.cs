using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;
using System.Text.RegularExpressions;
using System.Collections.Generic;

namespace DichotomySolver
{
    public partial class Form1 : Form
    {
        private MenuStrip menuStrip;
        private ToolStripMenuItem calculateMenuItem;
        private ToolStripMenuItem clearMenuItem;
        private ToolStripMenuItem exitMenuItem;

        private TextBox txtA;
        private TextBox txtB;
        private TextBox txtEpsilon;
        private TextBox txtFunction;
        private TextBox txtResult;

        private Label lblA;
        private Label lblB;
        private Label lblEpsilon;
        private Label lblFunction;
        private Label lblResult;
        private Label lblTitle;

        private PictureBox graphPictureBox;
        private Panel inputPanel;
        private Panel resultPanel;

        // Цветовая схема
        private Color primaryColor = Color.FromArgb(52, 73, 94); // Темно-синий
        private Color secondaryColor = Color.FromArgb(41, 128, 185); // Голубой
        private Color accentColor = Color.FromArgb(231, 76, 60); // Красный
        private Color backgroundColor = Color.FromArgb(236, 240, 241); // Светло-серый
        private Color panelColor = Color.White;

        public Form1()
        {
            InitializeComponent();
            InitializeCustomComponents();
        }

        private void InitializeCustomComponents()
        {
            this.Text = "Метод дихотомии - Поиск минимума функции";
            this.Size = new Size(1000, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = backgroundColor;
            this.Font = new Font("Segoe UI", 9);

            

            // Меню
            menuStrip = new MenuStrip();
            menuStrip.BackColor = primaryColor;
            menuStrip.ForeColor = Color.White;
            menuStrip.Font = new Font("Segoe UI", 10);
            menuStrip.Location = new Point(0, 0);
            menuStrip.Size = new Size(this.Width, 30);

            calculateMenuItem = new ToolStripMenuItem("Рассчитать");
            calculateMenuItem.Click += CalculateMenuItem_Click;
            calculateMenuItem.BackColor = secondaryColor;
            calculateMenuItem.ForeColor = Color.White;

            clearMenuItem = new ToolStripMenuItem("Очистить");
            clearMenuItem.Click += ClearMenuItem_Click;
            clearMenuItem.BackColor = Color.FromArgb(149, 165, 166);
            clearMenuItem.ForeColor = Color.White;

            exitMenuItem = new ToolStripMenuItem("Выход");
            exitMenuItem.Click += (s, e) => Application.Exit();
            exitMenuItem.BackColor = accentColor;
            exitMenuItem.ForeColor = Color.White;

            menuStrip.Items.AddRange(new ToolStripItem[] {
                calculateMenuItem,
                clearMenuItem,
                exitMenuItem
            });

            this.Controls.Add(menuStrip);
            this.MainMenuStrip = menuStrip;

            // Панель ввода
            inputPanel = new Panel();
            inputPanel.Location = new Point(20, 60);
            inputPanel.Size = new Size(300, 300);
            inputPanel.BackColor = panelColor;
            inputPanel.BorderStyle = BorderStyle.FixedSingle;
            inputPanel.Padding = new Padding(10);

            // Заголовок панели ввода
            Label inputHeader = new Label();
            inputHeader.Text = "Параметры функции";
            inputHeader.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            inputHeader.ForeColor = primaryColor;
            inputHeader.Location = new Point(10, 10);
            inputHeader.Size = new Size(280, 25);
            inputHeader.TextAlign = ContentAlignment.MiddleCenter;
            inputPanel.Controls.Add(inputHeader);

            int yPos = 50;

            // Поле ввода функции с примером
            lblFunction = new Label();
            lblFunction.Text = "Функция f(x):";
            lblFunction.Location = new Point(10, yPos);
            lblFunction.Size = new Size(100, 25);
            lblFunction.Font = new Font("Segoe UI", 9);
            inputPanel.Controls.Add(lblFunction);

            txtFunction = new TextBox();
            txtFunction.Location = new Point(120, yPos);
            txtFunction.Size = new Size(160, 25);
            txtFunction.Font = new Font("Consolas", 9);
            txtFunction.BorderStyle = BorderStyle.FixedSingle;
            txtFunction.Text = "x^2 - 4*x + 4";
            txtFunction.ForeColor = Color.DarkSlateGray;
            inputPanel.Controls.Add(txtFunction);

            Label functionHint = new Label();
            functionHint.Text = "Примеры: x^2+sin(x), exp(x)*log(x)";
            functionHint.Font = new Font("Segoe UI", 8);
            functionHint.ForeColor = Color.Gray;
            functionHint.Location = new Point(10, yPos + 25);
            functionHint.Size = new Size(280, 15);
            inputPanel.Controls.Add(functionHint);

            yPos += 60;

            // Поле ввода A
            lblA = new Label();
            lblA.Text = "Начало интервала (a):";
            lblA.Location = new Point(10, yPos);
            lblA.Size = new Size(100, 25);
            lblA.Font = new Font("Segoe UI", 9);
            inputPanel.Controls.Add(lblA);

            txtA = new TextBox();
            txtA.Location = new Point(120, yPos);
            txtA.Size = new Size(160, 25);
            txtA.Font = new Font("Segoe UI", 9);
            txtA.BorderStyle = BorderStyle.FixedSingle;
            txtA.Text = "0";
            inputPanel.Controls.Add(txtA);

            yPos += 40;

            // Поле ввода B
            lblB = new Label();
            lblB.Text = "Конец интервала (b):";
            lblB.Location = new Point(10, yPos);
            lblB.Size = new Size(100, 25);
            lblB.Font = new Font("Segoe UI", 9);
            inputPanel.Controls.Add(lblB);

            txtB = new TextBox();
            txtB.Location = new Point(120, yPos);
            txtB.Size = new Size(160, 25);
            txtB.Font = new Font("Segoe UI", 9);
            txtB.BorderStyle = BorderStyle.FixedSingle;
            txtB.Text = "5";
            inputPanel.Controls.Add(txtB);

            yPos += 40;

            // Поле ввода точности
            lblEpsilon = new Label();
            lblEpsilon.Text = "Точность (ε):";
            lblEpsilon.Location = new Point(10, yPos);
            lblEpsilon.Size = new Size(100, 25);
            lblEpsilon.Font = new Font("Segoe UI", 9);
            inputPanel.Controls.Add(lblEpsilon);

            txtEpsilon = new TextBox();
            txtEpsilon.Location = new Point(120, yPos);
            txtEpsilon.Size = new Size(160, 25);
            txtEpsilon.Font = new Font("Segoe UI", 9);
            txtEpsilon.BorderStyle = BorderStyle.FixedSingle;
            txtEpsilon.Text = "0.001";
            inputPanel.Controls.Add(txtEpsilon);

            // Кнопка расчета
            Button calculateButton = new Button();
            calculateButton.Text = "НАЙТИ МИНИМУМ";
            calculateButton.Location = new Point(50, yPos + 40);
            calculateButton.Size = new Size(200, 35);
            calculateButton.BackColor = secondaryColor;
            calculateButton.ForeColor = Color.White;
            calculateButton.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            calculateButton.FlatStyle = FlatStyle.Flat;
            calculateButton.FlatAppearance.BorderSize = 0;
            calculateButton.Cursor = Cursors.Hand;
            calculateButton.Click += CalculateMenuItem_Click;
            inputPanel.Controls.Add(calculateButton);

            // Панель результатов
            resultPanel = new Panel();
            resultPanel.Location = new Point(20, 370);
            resultPanel.Size = new Size(300, 250);
            resultPanel.BackColor = panelColor;
            resultPanel.BorderStyle = BorderStyle.FixedSingle;
            resultPanel.Padding = new Padding(10);

            // Заголовок панели результатов
            Label resultHeader = new Label();
            resultHeader.Text = "Результаты";
            resultHeader.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            resultHeader.ForeColor = primaryColor;
            resultHeader.Location = new Point(10, 10);
            resultHeader.Size = new Size(280, 25);
            resultHeader.TextAlign = ContentAlignment.MiddleCenter;
            resultPanel.Controls.Add(resultHeader);

            txtResult = new TextBox();
            txtResult.Location = new Point(10, 45);
            txtResult.Size = new Size(280, 190);
            txtResult.Multiline = true;
            txtResult.ScrollBars = ScrollBars.Vertical;
            txtResult.ReadOnly = true;
            txtResult.Font = new Font("Consolas", 9);
            txtResult.BackColor = Color.FromArgb(250, 250, 250);
            txtResult.BorderStyle = BorderStyle.FixedSingle;
            txtResult.Text = "Введите параметры и нажмите 'Найти минимум'";
            txtResult.TextAlign = HorizontalAlignment.Center;
            resultPanel.Controls.Add(txtResult);

            // Область графика
            graphPictureBox = new PictureBox();
            graphPictureBox.Location = new Point(340, 60);
            graphPictureBox.Size = new Size(620, 560);
            graphPictureBox.BackColor = Color.White;
            graphPictureBox.BorderStyle = BorderStyle.FixedSingle;

            // Заголовок графика
            Label graphHeader = new Label();
            graphHeader.Text = "График функции";
            graphHeader.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            graphHeader.ForeColor = primaryColor;
            graphHeader.BackColor = Color.Transparent;
            graphHeader.Location = new Point(10, 10);
            graphHeader.Size = new Size(200, 25);
            graphPictureBox.Controls.Add(graphHeader);

            // Статусная панель
            StatusStrip statusStrip = new StatusStrip();
            statusStrip.BackColor = primaryColor;
            statusStrip.ForeColor = Color.White;
            statusStrip.Items.Add(new ToolStripStatusLabel("Готов к работе")
            {
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9)
            });

            this.Controls.Add(statusStrip);
            this.Controls.Add(inputPanel);
            this.Controls.Add(resultPanel);
            this.Controls.Add(graphPictureBox);
        }

        // Метод дихотомии (без изменений)
        private double DichotomyMethod(Func<double, double> f, double a, double b, double epsilon)
        {
            double delta = epsilon / 2;

            while (Math.Abs(b - a) > epsilon)
            {
                double x1 = (a + b - delta) / 2;
                double x2 = (a + b + delta) / 2;

                double f1 = f(x1);
                double f2 = f(x2);

                if (f1 < f2)
                {
                    b = x2;
                }
                else
                {
                    a = x1;
                }
            }

            return (a + b) / 2;
        }

        // Конвертация степеней (без изменений)
        private string ConvertPowerToMultiplication(string expression)
        {
            string result = expression;

            string pattern = @"([a-zA-Z0-9\.\(\)]+)\^(\d+)";

            MatchCollection matches = Regex.Matches(result, pattern);

            List<Match> matchList = new List<Match>();
            foreach (Match match in matches)
            {
                matchList.Add(match);
            }

            for (int i = matchList.Count - 1; i >= 0; i--)
            {
                Match match = matchList[i];
                string baseExpr = match.Groups[1].Value;
                int exponent = int.Parse(match.Groups[2].Value);

                string multiplication = "";
                for (int j = 0; j < exponent; j++)
                {
                    if (j > 0) multiplication += "*";
                    multiplication += baseExpr;
                }

                if (exponent == 1)
                {
                    multiplication = baseExpr;
                }
                else if (exponent == 0)
                {
                    multiplication = "1";
                }

                result = result.Remove(match.Index, match.Length);
                result = result.Insert(match.Index, multiplication);
            }

            return result;
        }

        // Подготовка выражения (без изменений)
        private string PrepareExpression(string expression, double xValue)
        {
            string result = expression;

            result = result.Replace(" ", "");

            result = ConvertPowerToMultiplication(result);

            result = result.Replace("x", xValue.ToString(System.Globalization.CultureInfo.InvariantCulture));

            result = Regex.Replace(result, @"(\d),(\d)", "$1.$2");

            return result;
        }

        // Парсинг функции (без изменений)
        private Func<double, double> ParseFunction(string functionString)
        {
            return x =>
            {
                try
                {
                    string expression = PrepareExpression(functionString, x);

                    object result = new DataTable().Compute(expression, null);

                    if (result is double)
                        return (double)result;
                    else if (result is decimal)
                        return (double)(decimal)result;
                    else if (result is int)
                        return (double)(int)result;
                    else
                        return Convert.ToDouble(result);
                }
                catch
                {
                    throw new ArgumentException("Некорректное выражение функции");
                }
            };
        }

        // Отрисовка графика с небольшими визуальными улучшениями
        private void DrawGraph(Func<double, double> f, double a, double b, double minX)
        {
            Bitmap bitmap = new Bitmap(graphPictureBox.Width, graphPictureBox.Height);
            using (Graphics g = Graphics.FromImage(bitmap))
            {
                g.Clear(Color.White);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                double step = (b - a) / 200; // Увеличиваем количество точек для более гладкого графика
                double minY = double.MaxValue;
                double maxY = double.MinValue;

                for (double x = a; x <= b; x += step)
                {
                    try
                    {
                        double y = f(x);
                        if (y < minY) minY = y;
                        if (y > maxY) maxY = y;
                    }
                    catch { }
                }

                if (double.IsInfinity(minY) || double.IsNaN(minY) ||
                    double.IsInfinity(maxY) || double.IsNaN(maxY) ||
                    Math.Abs(maxY - minY) < 1e-10)
                {
                    minY = -10;
                    maxY = 10;
                }

                double yRange = maxY - minY;
                minY -= yRange * 0.1;
                maxY += yRange * 0.1;
                yRange = maxY - minY;

                float scaleX = graphPictureBox.Width / (float)(b - a);
                float scaleY = graphPictureBox.Height / (float)yRange;

                // Фон с сеткой
                Pen gridPen = new Pen(Color.FromArgb(240, 240, 240), 1);

                // Вертикальные линии сетки
                for (double x = a; x <= b; x += (b - a) / 20)
                {
                    float screenX = (float)(x - a) * scaleX;
                    g.DrawLine(gridPen, screenX, 0, screenX, graphPictureBox.Height);
                }

                // Горизонтальные линии сетки
                for (double y = minY; y <= maxY; y += yRange / 20)
                {
                    float screenY = graphPictureBox.Height - (float)(y - minY) * scaleY;
                    g.DrawLine(gridPen, 0, screenY, graphPictureBox.Width, screenY);
                }

                // Оси координат
                Pen axisPen = new Pen(Color.Black, 2);

                float yZero = graphPictureBox.Height - (float)(-minY) * scaleY;
                if (yZero > 0 && yZero < graphPictureBox.Height)
                {
                    g.DrawLine(axisPen, 0, yZero, graphPictureBox.Width, yZero);

                    // Подписи оси X
                    for (double x = a; x <= b; x += (b - a) / 10)
                    {
                        float screenX = (float)(x - a) * scaleX;
                        g.DrawLine(axisPen, screenX, yZero - 5, screenX, yZero + 5);

                        // Поворачиваем текст для лучшей читаемости
                        StringFormat format = new StringFormat();
                        format.Alignment = StringAlignment.Center;

                        using (Font font = new Font("Arial", 8))
                        {
                            g.DrawString(x.ToString("F1"), font, Brushes.Black,
                                screenX, yZero + 8, format);
                        }
                    }
                }

                float xZero = (float)(-a) * scaleX;
                if (xZero > 0 && xZero < graphPictureBox.Width)
                {
                    g.DrawLine(axisPen, xZero, 0, xZero, graphPictureBox.Height);

                    // Подписи оси Y
                    for (double y = minY; y <= maxY; y += yRange / 10)
                    {
                        float screenY = graphPictureBox.Height - (float)(y - minY) * scaleY;
                        g.DrawLine(axisPen, xZero - 5, screenY, xZero + 5, screenY);

                        StringFormat format = new StringFormat();
                        format.Alignment = StringAlignment.Far;
                        format.LineAlignment = StringAlignment.Center;

                        using (Font font = new Font("Arial", 8))
                        {
                            g.DrawString(y.ToString("F1"), font, Brushes.Black,
                                xZero - 8, screenY, format);
                        }
                    }
                }

                // График функции
                Pen graphPen = new Pen(Color.FromArgb(41, 128, 185), 3);
                PointF? prevPoint = null;

                for (double x = a; x <= b; x += step)
                {
                    try
                    {
                        double y = f(x);
                        if (double.IsNaN(y) || double.IsInfinity(y))
                            continue;

                        float screenX = (float)(x - a) * scaleX;
                        float screenY = graphPictureBox.Height - (float)(y - minY) * scaleY;

                        PointF currentPoint = new PointF(screenX, screenY);

                        if (prevPoint.HasValue)
                        {
                            g.DrawLine(graphPen, prevPoint.Value, currentPoint);
                        }

                        prevPoint = currentPoint;
                    }
                    catch
                    {
                        prevPoint = null;
                    }
                }

                // Точка минимума
                if (minX >= a && minX <= b)
                {
                    try
                    {
                        double minYValue = f(minX);
                        float screenMinX = (float)(minX - a) * scaleX;
                        float screenMinY = graphPictureBox.Height - (float)(minYValue - minY) * scaleY;

                        // Большая заметная точка
                        g.FillEllipse(Brushes.Red, screenMinX - 6, screenMinY - 6, 12, 12);
                        g.DrawEllipse(new Pen(Color.DarkRed, 2), screenMinX - 6, screenMinY - 6, 12, 12);

                        // Подпись точки
                        string label = $"Минимум: ({minX:F3}, {minYValue:F3})";
                        using (Font font = new Font("Arial", 9, FontStyle.Bold))
                        {
                            SizeF textSize = g.MeasureString(label, font);
                            g.FillRectangle(Brushes.White, screenMinX + 10, screenMinY - 20, textSize.Width + 10, textSize.Height + 5);
                            g.DrawRectangle(new Pen(Color.Red, 1), screenMinX + 10, screenMinY - 20, textSize.Width + 10, textSize.Height + 5);
                            g.DrawString(label, font, Brushes.Red, screenMinX + 15, screenMinY - 17);
                        }
                    }
                    catch { }
                }

                // Легенда
                Rectangle legendRect = new Rectangle(10, 10, 200, 80);
                g.FillRectangle(new SolidBrush(Color.FromArgb(220, 255, 255, 255)), legendRect);
                g.DrawRectangle(new Pen(Color.Gray, 1), legendRect);

                g.DrawString($"f(x) = {txtFunction.Text}",
                    new Font("Segoe UI", 9, FontStyle.Bold), Brushes.Black, 20, 20);
                g.DrawString($"Интервал: [{a:F2}, {b:F2}]",
                    new Font("Segoe UI", 8), Brushes.Black, 20, 45);
                g.DrawString($"Точность: {txtEpsilon.Text}",
                    new Font("Segoe UI", 8), Brushes.Black, 20, 65);
            }

            graphPictureBox.Image = bitmap;
        }

        private void CalculateMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtFunction.Text))
                {
                    MessageBox.Show("Введите функцию f(x)", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!double.TryParse(txtA.Text.Replace(",", "."),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out double a))
                {
                    MessageBox.Show("Некорректное значение a", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!double.TryParse(txtB.Text.Replace(",", "."),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out double b))
                {
                    MessageBox.Show("Некорректное значение b", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!double.TryParse(txtEpsilon.Text.Replace(",", "."),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out double epsilon))
                {
                    MessageBox.Show("Некорректное значение точности ε", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (epsilon <= 0)
                {
                    MessageBox.Show("Точность должна быть положительным числом", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (a >= b)
                {
                    MessageBox.Show("a должно быть меньше b", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                Func<double, double> function = ParseFunction(txtFunction.Text);

                try
                {
                    double test1 = function(a);
                    double test2 = function(b);
                    double test3 = function((a + b) / 2);

                    if (double.IsNaN(test1) || double.IsInfinity(test1) ||
                        double.IsNaN(test2) || double.IsInfinity(test2) ||
                        double.IsNaN(test3) || double.IsInfinity(test3))
                    {
                        throw new Exception("Функция возвращает нечисловое значение");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка в функции: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                double minX = DichotomyMethod(function, a, b, epsilon);
                double minY = function(minX);

                txtResult.Text = $"╔════════════════════════════════════╗\r\n" +
                               $"║        РЕЗУЛЬТАТ РАСЧЕТА          ║\r\n" +
                               $"╚════════════════════════════════════╝\r\n\r\n" +
                               $"📍 Найденный минимум:\r\n" +
                               $"   x = {minX:F8}\r\n" +
                               $"   f(x) = {minY:F8}\r\n\r\n" +
                               $"📊 Параметры расчета:\r\n" +
                               $"   Точность: {epsilon}\r\n" +
                               $"   Интервал: [{a}, {b}]\r\n\r\n" +
                               $"⏱ Количество итераций: ~{Math.Ceiling(Math.Log((b - a) / epsilon, 2))}\r\n" +
                               $"📅 Дата: {DateTime.Now:dd.MM.yyyy HH:mm}";

                DrawGraph(function, a, b, minX);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearMenuItem_Click(object sender, EventArgs e)
        {
            txtFunction.Text = "x^2 - 4*x + 4";
            txtA.Text = "0";
            txtB.Text = "5";
            txtEpsilon.Text = "0.001";
            txtResult.Text = "Введите параметры и нажмите 'Найти минимум'";

            if (graphPictureBox.Image != null)
            {
                graphPictureBox.Image.Dispose();
                graphPictureBox.Image = null;
            }

            using (Graphics g = graphPictureBox.CreateGraphics())
            {
                g.Clear(Color.White);
                g.DrawString("График будет отображен после расчета",
                    new Font("Segoe UI", 12), Brushes.Gray,
                    graphPictureBox.Width / 2 - 150, graphPictureBox.Height / 2);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Инициализация начального вида графика
            using (Graphics g = graphPictureBox.CreateGraphics())
            {
                g.Clear(Color.White);
                g.DrawString("График будет отображен после расчета",
                    new Font("Segoe UI", 12), Brushes.Gray,
                    graphPictureBox.Width / 2 - 150, graphPictureBox.Height / 2);
            }
        }
    }
}