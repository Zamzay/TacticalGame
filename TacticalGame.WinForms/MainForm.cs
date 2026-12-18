using TacticalGame.Core.Units;
using TacticalGame.WinForms.Controllers;
using System.Drawing;
using System.Threading.Tasks;
using System.IO;
using TacticalGame.Core.Game;
using System.Drawing.Drawing2D;

namespace TacticalGame.WinForms
{
    public partial class MainForm : Form
    {
        private GameController _controller = new();

        private Image? _backgroundTexture;

        private int CellSize = 75;

        private System.Windows.Forms.Timer _animationTimer;
        private Dictionary<string, SpriteAnimation> _animations = new();
        private Dictionary<Unit, string> _unitStates = new();
        private Dictionary<Unit, PointF> _visualPositions = new();
        private System.Windows.Forms.Timer _moveTimer;
        private bool _gameOverShown = false;
        private bool _isEnemyTurnRunning = false;
        private bool _isResizing = false;
        public MainForm(Difficulty difficulty = Difficulty.Normal)
        {
            InitializeComponent();
            ApplyScaling();

            MinimumSize = new Size(600, 480);

            _controller = new GameController();
            _controller.NewGame(difficulty);

            string savesPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Saves");
            if (!Directory.Exists(savesPath))
                Directory.CreateDirectory(savesPath);

            RefreshVisualState();

            gameFieldBox.Paint += GameFieldBox_Paint;
            gameFieldBox.MouseClick += GameFieldBox_MouseClick;

            _animationTimer = new System.Windows.Forms.Timer();
            _animationTimer.Interval = 100;
            _animationTimer.Tick += AnimationTimer_Tick;
            _animationTimer.Start();

            _moveTimer = new System.Windows.Forms.Timer();
            _moveTimer.Interval = 16;
            _moveTimer.Tick += MoveTimer_Tick;
            _moveTimer.Start();


            this.Resize += MainForm_Resize;

            LoadSprites();
            UpdateLog();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (_isResizing) return;

            // Соотношение сторон окна: ширина / высота
            // Например, 600 / 720 = 0.8333
            const float aspectRatio = 600f / 720f;

            int currentWidth = ClientSize.Width;
            int currentHeight = ClientSize.Height;

            // Если высота слишком мала относительно ширины — подгоняем её
            if (currentWidth > 0 && Math.Abs((float)currentWidth / currentHeight - aspectRatio) > 0.01f)
            {
                _isResizing = true;
                int newHeight = (int)(currentWidth / aspectRatio);
                ClientSize = new Size(currentWidth, newHeight);
                _isResizing = false;
            }
        }

        private void RefreshVisualState()
        {
            _visualPositions.Clear();
            _unitStates.Clear();

            foreach (var unit in _controller.State.PlayerUnits.Concat(_controller.State.EnemyUnits))
            {
                _visualPositions[unit] = new PointF(unit.X * CellSize, unit.Y * CellSize);
                _unitStates[unit] = "Idle";
            }
        }

        private void LoadSprites()
        {
            string exePath = Environment.ProcessPath ?? Application.ExecutablePath;
            string basePath = Path.GetDirectoryName(exePath) ?? AppDomain.CurrentDomain.BaseDirectory;
            string spriteFolder = Path.Combine(basePath, "Sprites");

            if (!Directory.Exists(spriteFolder))
            {
                var parentDir = Directory.GetParent(basePath.TrimEnd('\\'));
                if (parentDir != null)
                {
                    string parentSpriteFolder = Path.Combine(parentDir.FullName, "Sprites");
                    if (Directory.Exists(parentSpriteFolder))
                        spriteFolder = parentSpriteFolder;
                }
            }

            if (!Directory.Exists(spriteFolder))
            {
                MessageBox.Show($"Не удалось найти папку Sprites!\nИскал здесь: {spriteFolder}", "Ошибка");
                return;
            }

            int fw = 32, fh = 32, framesPerAction = 10;

            try
            {
                string warriorPath = Path.Combine(spriteFolder, "warrior_spritesheet.png");
                if (File.Exists(warriorPath))
                {
                    _animations["Warrior_Idle"] = new SpriteAnimation(SpriteAnimation.SliceRow(warriorPath, 0, fw, fh, framesPerAction));
                    _animations["Warrior_Walk"] = new SpriteAnimation(SpriteAnimation.SliceRow(warriorPath, 2, fw, fh, framesPerAction));
                    _animations["Warrior_Attack"] = new SpriteAnimation(SpriteAnimation.SliceRow(warriorPath, 3, fw, fh, framesPerAction));
                    _animations["Warrior_Idle"].Start();
                }

                string archerPath = Path.Combine(spriteFolder, "archer_spritesheet.png");
                if (File.Exists(archerPath))
                {
                    _animations["Archer_Idle"] = new SpriteAnimation(SpriteAnimation.SliceRow(archerPath, 0, fw, fh, framesPerAction));
                    _animations["Archer_Walk"] = new SpriteAnimation(SpriteAnimation.SliceRow(archerPath, 2, fw, fh, framesPerAction));
                    _animations["Archer_Attack"] = new SpriteAnimation(SpriteAnimation.SliceRow(archerPath, 3, fw, fh, framesPerAction));
                    _animations["Archer_Idle"].Start();
                }

                string magePath = Path.Combine(spriteFolder, "wizard_spritesheet.png");
                if (File.Exists(magePath))
                {
                    _animations["Mage_Idle"] = new SpriteAnimation(SpriteAnimation.SliceRow(magePath, 0, fw, fh, framesPerAction));
                    _animations["Mage_Walk"] = new SpriteAnimation(SpriteAnimation.SliceRow(magePath, 2, fw, fh, framesPerAction));
                    _animations["Mage_Attack"] = new SpriteAnimation(SpriteAnimation.SliceRow(magePath, 3, fw, fh, framesPerAction));
                    _animations["Mage_Idle"].Start();
                }

                string bgPath = Path.Combine(spriteFolder, "background.png");
                if (File.Exists(bgPath))
                {
                    using var fullImage = Image.FromFile(bgPath);
                    _backgroundTexture = new Bitmap(fullImage, new Size(fullImage.Width / 4, fullImage.Height / 4));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки ресурсов: " + ex.Message);
            }
        }

        private void ApplyScaling()
        {
            // Получаем DPI экрана
            using var g = CreateGraphics();
            float dpiScale = g.DpiX / 96f;

            // Если DPI больше 100%, уменьшаем размеры, чтобы влезло
            float factor = dpiScale > 1.01f ? 1f / dpiScale : 1f;

            // Пересчитываем CellSize (например, при 150% DPI: 75 / 1.5 = 50)
            CellSize = (int)(75 * factor);

            int fieldSize = CellSize * 8;          // размер поля
            int menuHeight = 24;                   // высота MenuStrip
            int logHeight = (int)(50 * factor);    // высота лога
            int buttonHeight = (int)(40 * factor);// высота кнопки

            // Позиционируем элементы
            gameFieldBox.Location = new Point(0, menuHeight);
            gameFieldBox.Size = new Size(fieldSize, fieldSize);

            logTextBox.Location = new Point(0, menuHeight + fieldSize);
            logTextBox.Size = new Size(fieldSize, logHeight);

            endTurnButton.Location = new Point(0, menuHeight + fieldSize + logHeight);
            endTurnButton.Size = new Size(fieldSize, buttonHeight);

            // Размер формы
            ClientSize = new Size(fieldSize, menuHeight + fieldSize + logHeight + buttonHeight);

            // Убираем лишние элементы, если они остались от дизайнера
            var controlsToRemove = Controls.OfType<Control>()
                .Where(c => c is NumericUpDown || c.Name == "numericUpDown1")
                .ToList();
            foreach (var c in controlsToRemove)
                Controls.Remove(c);
        }

        private void MainForm_Resize(object? sender, EventArgs e)
        {
            // Пересчитываем CellSize в зависимости от ширины окна
            int fieldWidth = ClientSize.Width;
            if (fieldWidth < 100) return;

            CellSize = fieldWidth / 8;

            int fieldSize = CellSize * 8;
            int menuHeight = 24;
            int logHeight = 50;
            int buttonHeight = 40;

            gameFieldBox.Location = new Point(0, menuHeight);
            gameFieldBox.Size = new Size(fieldSize, fieldSize);

            logTextBox.Location = new Point(0, menuHeight + fieldSize);
            logTextBox.Size = new Size(fieldSize, logHeight);

            endTurnButton.Location = new Point(0, menuHeight + fieldSize + logHeight);
            endTurnButton.Size = new Size(fieldSize, buttonHeight);

            gameFieldBox.Invalidate();
        }

        private void AnimationTimer_Tick(object? sender, EventArgs e)
        {
            bool needsRedraw = false;
            foreach (var anim in _animations.Values)
            {
                if (anim.IsPlaying)
                {
                    anim.Update();
                    needsRedraw = true;
                }
            }
            if (needsRedraw) gameFieldBox.Invalidate();
        }

        private void MoveTimer_Tick(object? sender, EventArgs e)
        {
            bool needsRedraw = false;
            float moveSpeed = 2.5f;

            foreach (var unit in _controller.State.PlayerUnits.Concat(_controller.State.EnemyUnits))
            {
                if (!_visualPositions.ContainsKey(unit)) continue;

                float targetX = unit.X * CellSize;
                float targetY = unit.Y * CellSize;
                var current = _visualPositions[unit];
                float dx = targetX - current.X;
                float dy = targetY - current.Y;
                float distance = (float)Math.Sqrt(dx * dx + dy * dy);

                if (distance <= moveSpeed)
                {
                    _visualPositions[unit] = new PointF(targetX, targetY);
                    needsRedraw = true;

                    if (_unitStates.ContainsKey(unit) && _unitStates[unit] == "Walk")
                        SetUnitState(unit, "Idle");
                }
                else
                {
                    float stepX = (dx / distance) * moveSpeed;
                    float stepY = (dy / distance) * moveSpeed;
                    _visualPositions[unit] = new PointF(current.X + stepX, current.Y + stepY);
                    needsRedraw = true;
                }
            }

            if (needsRedraw) gameFieldBox.Invalidate();
        }

        private void SetUnitState(Unit unit, string newState, int durationMs = 0)
        {
            string unitType = unit.GetType().Name;
            string newKey = $"{unitType}_{newState}";
            string oldKey = $"{unitType}_{_unitStates[unit]}";

            if (!_animations.ContainsKey(newKey)) return;
            if (_animations.ContainsKey(oldKey)) _animations[oldKey].Stop();

            _unitStates[unit] = newState;
            var anim = _animations[newKey];
            anim.CurrentFrame = 0;
            anim.Start();

            if (durationMs > 0)
            {
                Task.Delay(durationMs).ContinueWith(_ =>
                {
                    if (_unitStates.ContainsKey(unit) && _unitStates[unit] == newState && unit.IsAlive)
                    {
                        _unitStates[unit] = "Idle";
                        anim.Stop();
                        _animations[$"{unitType}_Idle"].Start();
                        gameFieldBox.Invoke(new Action(() => gameFieldBox.Invalidate()));
                    }
                });
            }
        }



        private void GameFieldBox_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Color.White);

            int fieldSize = CellSize * 8;

            if (_backgroundTexture != null)
            {
                using var textureBrush = new TextureBrush(_backgroundTexture, WrapMode.Tile);
                g.FillRectangle(textureBrush, 0, 0, fieldSize, fieldSize);
            }

            using (var gridPen = new Pen(Color.FromArgb(80, 0, 0, 0), 1))
            {
                for (int i = 0; i <= 8; i++)
                {
                    g.DrawLine(gridPen, i * CellSize, 0, i * CellSize, fieldSize);
                    g.DrawLine(gridPen, 0, i * CellSize, fieldSize, i * CellSize);
                }
            }

            using (var moveBrush = new SolidBrush(Color.FromArgb(120, 144, 238, 144)))
            {
                foreach (var (x, y) in _controller.AvailableMoves)
                    g.FillRectangle(moveBrush, x * CellSize, y * CellSize, CellSize, CellSize);
            }

            if (_controller.SelectedUnit != null)
            {
                for (int x = 0; x < 8; x++)
                {
                    for (int y = 0; y < 8; y++)
                    {
                        if (_controller.SelectedUnit.X == x && _controller.SelectedUnit.Y == y) continue;

                        int distance = Math.Abs(_controller.SelectedUnit.X - x) + Math.Abs(_controller.SelectedUnit.Y - y);

                        if (distance <= _controller.SelectedUnit.AttackRange)
                        {
                            var unitInCell = _controller.State.Board.GetUnitAt(x, y);

                            if (unitInCell != null && _controller.State.EnemyUnits.Contains(unitInCell))
                            {
                                using var attackBrush = new SolidBrush(Color.FromArgb(180, 255, 0, 0));
                                g.FillRectangle(attackBrush, x * CellSize, y * CellSize, CellSize, CellSize);
                            }
                            else if (unitInCell == null && !_controller.AvailableMoves.Contains((x, y)))
                            {
                                using var brush = new SolidBrush(Color.FromArgb(80, 255, 0, 0));
                                g.FillRectangle(brush, x * CellSize, y * CellSize, CellSize, CellSize);
                            }
                        }
                    }
                }
            }

            foreach (var unit in _controller.State.PlayerUnits.Concat(_controller.State.EnemyUnits))
            {
                if (!unit.IsAlive) continue;

                var pos = _visualPositions.ContainsKey(unit)
                    ? _visualPositions[unit]
                    : new PointF(unit.X * CellSize, unit.Y * CellSize);

                // Подсветка выбранного юнита
                if (unit == _controller.SelectedUnit)
                {
                    using var selBrush = new SolidBrush(Color.FromArgb(120, 255, 255, 0));
                    g.FillRectangle(selBrush, pos.X, pos.Y, CellSize, CellSize);
                }

                string unitType = unit.GetType().Name;
                string state = _unitStates.ContainsKey(unit) ? _unitStates[unit] : "Idle";
                string animKey = $"{unitType}_{state}";
                Image? currentImage = null;

                if (_animations.ContainsKey(animKey))
                    currentImage = _animations[animKey].Frames[_animations[animKey].CurrentFrame];

                // --- Спрайт ---
                if (currentImage != null)
                {
                    int spriteSize = (int)(CellSize * 0.65); // 65% от клетки
                    int offset = (CellSize - spriteSize) / 2;
                    g.DrawImage(currentImage, pos.X + offset, pos.Y + offset, spriteSize, spriteSize);
                }
                else
                {
                    // Фоллбэк — цветной кружок
                    Brush brush = unit switch
                    {
                        Warrior => Brushes.DarkRed,
                        Archer => Brushes.DarkGreen,
                        Mage => Brushes.Blue,
                        _ => Brushes.Gray
                    };
                    int circleSize = (int)(CellSize * 0.6);
                    int offset = (CellSize - circleSize) / 2;
                    g.FillEllipse(brush, pos.X + offset, pos.Y + offset, circleSize, circleSize);
                }

                // --- Полоска HP ---
                int barWidth = (int)(CellSize * 0.6);
                int barHeight = Math.Max(3, (int)(CellSize * 0.07));
                int barX = (int)(pos.X + (CellSize - barWidth) / 2f);
                int barY = (int)(pos.Y + CellSize - barHeight - (int)(CellSize * 0.04));

                g.FillRectangle(
                    Brushes.Green,
                    barX,
                    barY,
                    (int)(barWidth * ((float)unit.CurrentHealth / unit.MaxHealth)),
                    barHeight
                );
                g.DrawRectangle(Pens.Black, barX, barY, barWidth, barHeight);

                // --- Текст HP над полоской ---
                string hpText = $"{unit.CurrentHealth}/{unit.MaxHealth}";
                float fontSize = Math.Max(6f, CellSize * 0.1f);

                using (var font = new Font("Segoe UI", fontSize, FontStyle.Bold))
                using (var textBrush = new SolidBrush(Color.White))
                using (var bgBrush = new SolidBrush(Color.FromArgb(160, 0, 0, 0)))
                {
                    var textSize = g.MeasureString(hpText, font);
                    float textX = pos.X + (CellSize - textSize.Width) / 2f;
                    float textY = barY - textSize.Height - 2;

                    // Фон под текстом
                    g.FillRectangle(bgBrush, textX - 2, textY - 1, textSize.Width + 4, textSize.Height + 2);
                    g.DrawString(hpText, font, textBrush, textX, textY);
                }
            }
        }

        private async void GameFieldBox_MouseClick(object? sender, MouseEventArgs e)
        {
            int x = e.X / CellSize;
            int y = e.Y / CellSize;

            var oldSelected = _controller.SelectedUnit;
            var clickedUnit = _controller.State.Board.GetUnitAt(x, y);

            bool changed = _controller.HandleCellClick(x, y);
            if (changed)
            {
                if (oldSelected != null && clickedUnit != null && _controller.State.EnemyUnits.Contains(clickedUnit))
                {
                    SetUnitState(oldSelected, "Attack", 1200);
                }
                else if (oldSelected != null && _controller.SelectedUnit == null)
                {
                    SetUnitState(oldSelected, "Walk");
                }

                UpdateLog();
                gameFieldBox.Invalidate();

                if (_controller.State.IsGameOver)
                    ShowGameOver();
                else if (!_controller.State.IsPlayerTurn)
                    await RunEnemyTurnAsync();
            }
        }

        private async Task RunEnemyTurnAsync()
        {
            if (_isEnemyTurnRunning) return;
            if (_controller.State.IsPlayerTurn || _controller.State.IsGameOver) return;

            _isEnemyTurnRunning = true;

            try
            {
                gameFieldBox.Invalidate();
                UpdateLog();
                await Task.Delay(500);

                foreach (var enemy in _controller.State.EnemyUnits.Where(u => u.IsAlive).ToList())
                {
                    if (_controller.State.IsGameOver || _controller.State.IsPlayerTurn) break;

                    string action = _controller.AI.TakeTurn(enemy);

                    if (action == "Attack") SetUnitState(enemy, "Attack", 1200);
                    else if (action == "Walk") SetUnitState(enemy, "Walk");

                    UpdateLog();
                    gameFieldBox.Invalidate();

                    await Task.Delay(1500);
                    SetUnitState(enemy, "Idle");
                }

                if (!_controller.State.IsGameOver && !_controller.State.IsPlayerTurn)
                    _controller.TurnManager.EndTurn();

                UpdateLog();
                gameFieldBox.Invalidate();

                if (_controller.State.IsGameOver)
                    ShowGameOver();
            }
            finally
            {
                _isEnemyTurnRunning = false;
            }
        }

        private void UpdateLog()
        {
            logTextBox.Text = string.Join(Environment.NewLine, _controller.State.BattleLog);
            logTextBox.SelectionStart = logTextBox.Text.Length;
            logTextBox.ScrollToCaret();
        }

        private void ShowGameOver()
        {
            if (_gameOverShown) return;
            _gameOverShown = true;

            var gameOverForm = new GameOverForm(_controller.State, _controller.State.Difficulty);
            var result = gameOverForm.ShowDialog();

            if (result == DialogResult.Retry)
            {
                _gameOverShown = false;
                _controller.NewGame(_controller.State.Difficulty);
                RefreshVisualState();
                UpdateLog();
                gameFieldBox.Invalidate();
            }
            else if (result == DialogResult.Abort)
            {
                var startForm = new StartForm();
                startForm.Show();
                Hide();
            }
            else
            {
                Application.Exit();
            }
        }

        private async void endTurnButton_Click(object sender, EventArgs e)
        {
            if (_isEnemyTurnRunning) return; // Защита от повторного нажатия
            if (!_controller.State.IsPlayerTurn || _controller.State.IsGameOver) return;

            _controller.EndTurn();
            UpdateLog();
            gameFieldBox.Invalidate();

            await RunEnemyTurnAsync();
        }

        private void новаяИграToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _isEnemyTurnRunning = false;
            _gameOverShown = false;
            _gameOverShown = false;
            var startForm = new StartForm();
            startForm.Show();
            Hide();
        }

        private void сохранитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var dialog = new SaveFileDialog();
            dialog.Filter = "JSON Files (*.json)|*.json";
            dialog.Title = "Сохранить партию";

            string savesPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "saves");
            dialog.InitialDirectory = savesPath;
            dialog.FileName = $"save_{DateTime.Now:yyyy-MM-dd_HH-mm}.json";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string json = _controller.SerializeGame();
                    File.WriteAllText(dialog.FileName, json);
                    MessageBox.Show($"Игра сохранена в:\n{dialog.FileName}", "Успех");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка сохранения: " + ex.Message);
                }
            }
        }

        private void загрузитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _isEnemyTurnRunning = false;
            _gameOverShown = false;
            using var dialog = new OpenFileDialog();
            dialog.Filter = "JSON Files (*.json)|*.json";
            dialog.Title = "Загрузить партию";

            string savesPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "saves");
            dialog.InitialDirectory = savesPath;

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string json = File.ReadAllText(dialog.FileName);
                    _controller.DeserializeGame(json);
                    RefreshVisualState();
                    UpdateLog();
                    gameFieldBox.Invalidate();
                    MessageBox.Show("Игра загружена!", "Успех");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки: " + ex.Message);
                }
            }
        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var aboutForm = new AboutForm();
            aboutForm.ShowDialog(this);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _animationTimer?.Stop();
            _moveTimer?.Stop();
            Application.Exit(); // Завершаем всё приложение
            base.OnFormClosing(e);
        }
    }
}