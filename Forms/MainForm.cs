
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using PaintApp.Commands;
using PaintApp.Shapes;
using DrawingModel = PaintApp.Drawing.Drawing;

namespace PaintApp.Forms
{
    public sealed class MainForm : Form
    {
        private readonly CanvasPanel _canvas = new();
        private DrawingModel _drawing = new();
        private readonly History _history = new();

        private readonly ComboBox _toolBox = new();
        private readonly NumericUpDown _widthBox = new();
        private readonly Button _colorButton = new();
        private readonly Label _status = new();

        private readonly string _autoSavePath =
            Path.Combine(
                Application.LocalUserAppDataPath,
                "drawing_autosave.json");

        private Color _color = Color.Black;
        private Shape? _preview;
        private Shape? _selected;

        private bool _isDrawing;
        private bool _isMoving;

        private Point _lastMouse;
        private int _moveDx;
        private int _moveDy;

        private string SelectedTool =>
            _toolBox.SelectedItem?.ToString() ?? "Выбор";

        private int SelectedWidth => (int)_widthBox.Value;

        public MainForm()
        {
            Text = "PaintApp";
            Width = 1100;
            Height = 750;
            MinimumSize = new Size(700, 500);
            StartPosition = FormStartPosition.CenterScreen;
            KeyPreview = true;

            InitializeToolbar();
            InitializeCanvas();

            Controls.Add(_canvas);
            Controls.Add(CreateStatusBar());

            _canvas.Paint += Canvas_Paint;
            _canvas.MouseDown += Canvas_MouseDown;
            _canvas.MouseMove += Canvas_MouseMove;
            _canvas.MouseUp += Canvas_MouseUp;

            FormClosing += MainForm_FormClosing;

            LoadAutoDrawing();
        }

        // Горячие клавиши
        protected override bool ProcessCmdKey(
            ref Message msg,
            Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.Z))
            {
                Undo_Click(this, EventArgs.Empty);
                return true;
            }

            if (keyData == (Keys.Control | Keys.Y))
            {
                Redo_Click(this, EventArgs.Empty);
                return true;
            }

            if (keyData == Keys.Delete)
            {
                Delete_Click(this, EventArgs.Empty);
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void InitializeToolbar()
        {
            FlowLayoutPanel toolbar = new()
            {
                Dock = DockStyle.Top,
                Height = 48,
                Padding = new Padding(6),
                WrapContents = false,
                AutoScroll = true
            };

            _toolBox.DropDownStyle = ComboBoxStyle.DropDownList;
            _toolBox.Width = 115;

            _toolBox.Items.AddRange(new object[]
            {
                "Линия",
                "Прямоугольник",
                "Эллипс",
                "Карандаш",
                "Выбор"
            });

            _toolBox.SelectedIndex = 4;
            _toolBox.SelectedIndexChanged += ToolBox_SelectedIndexChanged;

            _widthBox.Minimum = 1;
            _widthBox.Maximum = 30;
            _widthBox.Value = 3;
            _widthBox.Width = 55;

            _colorButton.Text = "Цвет";
            _colorButton.Width = 65;
            _colorButton.BackColor = _color;
            _colorButton.ForeColor = Color.White;
            _colorButton.Click += ColorButton_Click;

            toolbar.Controls.Add(CreateLabel("Инструмент:"));
            toolbar.Controls.Add(_toolBox);
            toolbar.Controls.Add(CreateLabel("Толщина:"));
            toolbar.Controls.Add(_widthBox);
            toolbar.Controls.Add(_colorButton);

            toolbar.Controls.Add(CreateButton("↶ Отменить", Undo_Click));
            toolbar.Controls.Add(CreateButton("↷ Повторить", Redo_Click));
            toolbar.Controls.Add(CreateButton("Удалить фигуру", Delete_Click));
            toolbar.Controls.Add(CreateButton("Очистить холст", Clear_Click));

            toolbar.Controls.Add(CreateButton("Открыть", Open_Click));
            toolbar.Controls.Add(CreateButton("Сохранить", Save_Click));
            toolbar.Controls.Add(CreateButton("PNG", ExportPng_Click));

            Controls.Add(toolbar);
        }

        private void InitializeCanvas()
        {
            _canvas.Cursor = Cursors.Arrow;
        }

        private void ToolBox_SelectedIndexChanged(
            object? sender,
            EventArgs e)
        {
            _canvas.Cursor = SelectedTool == "Выбор"
                ? Cursors.Arrow
                : Cursors.Cross;

            _status.Text = SelectedTool == "Выбор"
                ? "Режим выбора: нажмите на фигуру"
                : $"Инструмент: {SelectedTool}";
        }

        private Control CreateStatusBar()
        {
            StatusStrip statusStrip = new()
            {
                Dock = DockStyle.Bottom
            };

            _status.Text = "Готово";
            _status.AutoSize = true;

            statusStrip.Items.Add(new ToolStripControlHost(_status));

            return statusStrip;
        }

        private static Label CreateLabel(string text)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = new Padding(5, 8, 2, 0)
            };
        }

        private static Button CreateButton(
            string text,
            EventHandler handler)
        {
            Button button = new()
            {
                Text = text,
                AutoSize = true,
                Height = 30,
                Margin = new Padding(3)
            };

            button.Click += handler;

            return button;
        }

        private void ColorButton_Click(object? sender, EventArgs e)
        {
            using ColorDialog dialog = new()
            {
                Color = _color,
                FullOpen = true
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                _color = dialog.Color;
                _colorButton.BackColor = _color;

                _colorButton.ForeColor =
                    _color.GetBrightness() < 0.5
                        ? Color.White
                        : Color.Black;
            }
        }

        private void Canvas_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            _drawing.DrawAll(e.Graphics);

            if (_preview != null)
                _preview.Draw(e.Graphics);

            if (_selected != null && !_isDrawing)
                DrawSelection(e.Graphics);
        }

        private void DrawSelection(Graphics graphics)
        {
            Rectangle bounds = Rectangle.FromLTRB(
                Math.Min(_selected!.Start.X, _selected.End.X),
                Math.Min(_selected.Start.Y, _selected.End.Y),
                Math.Max(_selected.Start.X, _selected.End.X),
                Math.Max(_selected.Start.Y, _selected.End.Y));

            bounds.Inflate(5, 5);

            using Pen pen = new(Color.DodgerBlue, 1)
            {
                DashStyle = DashStyle.Dash
            };

            graphics.DrawRectangle(pen, bounds);
        }

        private void Canvas_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            _lastMouse = e.Location;

            if (SelectedTool == "Выбор")
            {
                _selected = _drawing.FindTopmost(e.Location);
                _isMoving = _selected != null;

                _moveDx = 0;
                _moveDy = 0;

                _status.Text = _selected == null
                    ? "Объект не выбран"
                    : "Объект выбран: перетащите его мышью";

                _canvas.Invalidate();
                return;
            }

            _selected = null;
            _preview = CreateShape(e.Location);
            _isDrawing = true;

            _canvas.Invalidate();
        }

        private Shape CreateShape(Point start)
        {
            string shapeType = SelectedTool switch
            {
                "Линия" => nameof(LineShape),
                "Прямоугольник" => nameof(RectShape),
                "Эллипс" => nameof(EllipseShape),
                "Карандаш" => nameof(PencilShape),
                _ => nameof(LineShape)
            };

            return PaintApp.Drawing.ShapeFactory.Create(
                shapeType,
                start,
                _color,
                SelectedWidth);
        }

        private void Canvas_MouseMove(object? sender, MouseEventArgs e)
        {
            if (_isDrawing && _preview != null)
            {
                _preview.MoveEnd(e.Location);
                _canvas.Invalidate();
                return;
            }

            if (_isMoving &&
                _selected != null &&
                e.Button == MouseButtons.Left)
            {
                int dx = e.X - _lastMouse.X;
                int dy = e.Y - _lastMouse.Y;

                _selected.MoveBy(dx, dy);

                _moveDx += dx;
                _moveDy += dy;

                _lastMouse = e.Location;

                _canvas.Invalidate();
                return;
            }

            _status.Text = $"X: {e.X}, Y: {e.Y}";
        }

        private void Canvas_MouseUp(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            if (_isDrawing && _preview != null)
            {
                _preview.MoveEnd(e.Location);

                _history.Do(
                    new AddShapeCommand(_drawing, _preview));

                _preview = null;
                _isDrawing = false;

                _toolBox.SelectedItem = "Выбор";
                _canvas.Cursor = Cursors.Arrow;

                SaveAutoDrawing();

                _status.Text = "Фигура добавлена";
                _canvas.Invalidate();

                return;
            }

            if (_isMoving && _selected != null)
            {
                if (_moveDx != 0 || _moveDy != 0)
                {
                    _selected.MoveBy(-_moveDx, -_moveDy);

                    _history.Do(
                        new MoveShapeCommand(
                            _selected,
                            _moveDx,
                            _moveDy));

                    SaveAutoDrawing();
                }

                _isMoving = false;
                _status.Text = "Перемещение завершено";
                _canvas.Invalidate();
            }
        }

        // Отмена действия
        private void Undo_Click(object? sender, EventArgs e)
        {
            if (!_history.CanUndo)
            {
                _status.Text = "Нет действий для отмены";
                return;
            }

            _history.Undo();

            _selected = null;
            SaveAutoDrawing();
            _canvas.Invalidate();

            _status.Text = "Действие отменено";
        }

        // Повтор действия
        private void Redo_Click(object? sender, EventArgs e)
        {
            if (!_history.CanRedo)
            {
                _status.Text = "Нет действий для повтора";
                return;
            }

            _history.Redo();

            _selected = null;
            SaveAutoDrawing();
            _canvas.Invalidate();

            _status.Text = "Действие повторено";
        }

        // Удаление фигуры
        private void Delete_Click(object? sender, EventArgs e)
        {
            if (_selected == null)
                return;

            _history.Do(
                new RemoveShapeCommand(_drawing, _selected));

            _selected = null;

            SaveAutoDrawing();
            _canvas.Invalidate();

            _status.Text = "Объект удалён";
        }

        // Очистка холста
        private void Clear_Click(object? sender, EventArgs e)
        {
            if (_drawing.Shapes.Count == 0)
                return;

            DialogResult result = MessageBox.Show(
                "Очистить холст?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            _history.Do(new ClearDrawingCommand(_drawing));

            _selected = null;

            SaveAutoDrawing();
            _canvas.Invalidate();

            _status.Text = "Холст очищен";
        }

        // Сохранение рисунка в JSON
        private void Save_Click(object? sender, EventArgs e)
        {
            using SaveFileDialog dialog = new()
            {
                Filter = "JSON-файл (*.json)|*.json",
                DefaultExt = "json",
                AddExtension = true,
                FileName = "drawing.json"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                PaintApp.Drawing.DrawingSerializer.Save(
                    _drawing,
                    dialog.FileName);

                SaveAutoDrawing();

                _status.Text = "Рисунок сохранён";

                MessageBox.Show("Рисунок успешно сохранён.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка сохранения: " + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Открытие рисунка из JSON
        private void Open_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog dialog = new()
            {
                Filter = "JSON-файл (*.json)|*.json"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                DrawingModel loaded =
                    PaintApp.Drawing.DrawingSerializer.Load(
                        dialog.FileName);

                _drawing = loaded;
                _history.Reset();

                _selected = null;
                _preview = null;
                _isDrawing = false;
                _isMoving = false;

                SaveAutoDrawing();

                _canvas.Invalidate();
                _status.Text = "Рисунок загружен";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки: " + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Экспорт изображения в PNG
        private void ExportPng_Click(object? sender, EventArgs e)
        {
            using SaveFileDialog dialog = new()
            {
                Filter = "PNG-файл (*.png)|*.png",
                DefaultExt = "png",
                AddExtension = true,
                FileName = "drawing.png"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                using Bitmap bitmap = new(
                    Math.Max(1, _canvas.ClientSize.Width),
                    Math.Max(1, _canvas.ClientSize.Height));

                using Graphics graphics = Graphics.FromImage(bitmap);

                graphics.Clear(Color.White);
                graphics.SmoothingMode = SmoothingMode.AntiAlias;

                _drawing.DrawAll(graphics);

                bitmap.Save(
                    dialog.FileName,
                    System.Drawing.Imaging.ImageFormat.Png);

                _status.Text = "Изображение экспортировано";

                MessageBox.Show("PNG-файл успешно создан.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка экспорта: " + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Автоматическая загрузка рисунка при запуске
        private void LoadAutoDrawing()
        {
            try
            {
                if (!File.Exists(_autoSavePath))
                    return;

                _drawing = PaintApp.Drawing.DrawingSerializer.Load(
                    _autoSavePath);

                _selected = null;
                _preview = null;

                _canvas.Invalidate();
                _status.Text = "Последний рисунок восстановлен";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось восстановить рисунок: " + ex.Message,
                    "Ошибка загрузки",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // Автоматическое сохранение рисунка
        private void SaveAutoDrawing()
        {
            try
            {
                Directory.CreateDirectory(
                    Path.GetDirectoryName(_autoSavePath)!);

                PaintApp.Drawing.DrawingSerializer.Save(
                    _drawing,
                    _autoSavePath);
            }
            catch (Exception ex)
            {
                _status.Text = "Ошибка автосохранения: " + ex.Message;
            }
        }

        // Сохранение при закрытии приложения
        private void MainForm_FormClosing(
            object? sender,
            FormClosingEventArgs e)
        {
            SaveAutoDrawing();
        }
    }
}
