using TacticalGame.Core.Game;
using TacticalGame.Core.Units;
using TacticalGame.AI;
using System.Drawing;
using System.Threading.Tasks;
using System.IO;
using TacticalGame.Core.Serialization;

namespace TacticalGame.WinForms
{
    public partial class MainForm : Form
    {
        private GameState _state = new();
        private TurnManager _turnManager;
        private ActionResolver _actionResolver;
        private EnemyAI _ai;

        private Image? _backgroundTexture;

        private const int CellSize = 75;
        private Unit? _selectedUnit = null;
        private List<(int X, int Y)> _availableMoves = new();

        private System.Windows.Forms.Timer _animationTimer;
        private Dictionary<string, SpriteAnimation> _animations = new();
        private Dictionary<Unit, string> _unitStates = new();
        private Dictionary<Unit, PointF> _visualPositions = new();
        private System.Windows.Forms.Timer _moveTimer;

        public MainForm()
        {
            InitializeComponent();

            string savesPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Saves");
            if (!Directory.Exists(savesPath))
            {
                Directory.CreateDirectory(savesPath);
            }

            _state.InitializeNewGame();

            _visualPositions.Clear();
            foreach (var unit in _state.PlayerUnits.Concat(_state.EnemyUnits))
            {
                _visualPositions[unit] = new PointF(unit.X * CellSize, unit.Y * CellSize);
            }

            foreach (var u in _state.PlayerUnits.Concat(_state.EnemyUnits))
                _unitStates[u] = "Idle";

            _turnManager = new TurnManager(_state);
            _actionResolver = new ActionResolver(_state);
            _ai = new EnemyAI(_state, _actionResolver);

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

            LoadSprites();

            UpdateLog();
        }


        private void LoadSprites()
        {
            // Получаем РЕАЛЬНЫЙ путь к папке, где лежит exe-файл (даже если он упакован в один файл)
            string exePath = Environment.ProcessPath ?? Application.ExecutablePath;
            string basePath = Path.GetDirectoryName(exePath) ?? AppDomain.CurrentDomain.BaseDirectory;

            string spriteFolder = Path.Combine(basePath, "Sprites");

            // Умный поиск (на случай вложенных папок)
            if (!Directory.Exists(spriteFolder))
            {
                var parentDir = Directory.GetParent(basePath.TrimEnd('\\'));
                if (parentDir != null)
                {
                    string parentSpriteFolder = Path.Combine(parentDir.FullName, "Sprites");
                    if (Directory.Exists(parentSpriteFolder))
                    {
                        spriteFolder = parentSpriteFolder;
                    }
                }
            }

            if (!Directory.Exists(spriteFolder))
            {
                MessageBox.Show($"Не удалось найти папку Sprites!\nИскал здесь: {spriteFolder}", "Ошибка");
                return;
            }

            int fw = 32;
            int fh = 32;
            int framesPerAction = 10;

            try
            {
                // ВОИН
                string warriorPath = Path.Combine(spriteFolder, "warrior_spritesheet.png");
                if (File.Exists(warriorPath))
                {
                    _animations["Warrior_Idle"] = new SpriteAnimation(SpriteAnimation.SliceRow(warriorPath, 0, fw, fh, framesPerAction));
                    _animations["Warrior_Walk"] = new SpriteAnimation(SpriteAnimation.SliceRow(warriorPath, 2, fw, fh, framesPerAction));
                    _animations["Warrior_Attack"] = new SpriteAnimation(SpriteAnimation.SliceRow(warriorPath, 3, fw, fh, framesPerAction));
                    _animations["Warrior_Idle"].Start();
                }

                // ЛУЧНИК
                string archerPath = Path.Combine(spriteFolder, "archer_spritesheet.png");
                if (File.Exists(archerPath))
                {
                    _animations["Archer_Idle"] = new SpriteAnimation(SpriteAnimation.SliceRow(archerPath, 0, fw, fh, framesPerAction));
                    _animations["Archer_Walk"] = new SpriteAnimation(SpriteAnimation.SliceRow(archerPath, 2, fw, fh, framesPerAction));
                    _animations["Archer_Attack"] = new SpriteAnimation(SpriteAnimation.SliceRow(archerPath, 3, fw, fh, framesPerAction));
                    _animations["Archer_Idle"].Start();
                }

                // МАГ
                string magePath = Path.Combine(spriteFolder, "wizard_spritesheet.png");
                if (File.Exists(magePath))
                {
                    _animations["Mage_Idle"] = new SpriteAnimation(SpriteAnimation.SliceRow(magePath, 0, fw, fh, framesPerAction));
                    _animations["Mage_Walk"] = new SpriteAnimation(SpriteAnimation.SliceRow(magePath, 2, fw, fh, framesPerAction));
                    _animations["Mage_Attack"] = new SpriteAnimation(SpriteAnimation.SliceRow(magePath, 3, fw, fh, framesPerAction));
                    _animations["Mage_Idle"].Start();
                }

                // ЗАГРУЗКА ФОНА (уменьшаем в 4 раза)
                string bgPath = Path.Combine(spriteFolder, "background.png");
                if (File.Exists(bgPath))
                {
                    using var fullImage = Image.FromFile(bgPath);
                    // Создаем уменьшенную копию (512 / 4 = 128 пикселей)
                    _backgroundTexture = new Bitmap(fullImage, new Size(fullImage.Width / 4, fullImage.Height / 4));
                }
                else
                {
                    MessageBox.Show("Фон не найден: " + bgPath);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки ресурсов: " + ex.Message);
            }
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

            foreach (var unit in _state.PlayerUnits.Concat(_state.EnemyUnits))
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
                    {
                        SetUnitState(unit, "Idle");
                    }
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

            // 1. Рисуем фон (замощение)
            if (_backgroundTexture != null)
            {
                using (var textureBrush = new TextureBrush(_backgroundTexture, System.Drawing.Drawing2D.WrapMode.Tile))
                {
                    g.FillRectangle(textureBrush, 0, 0, 600, 600);
                }
            }

            // 2. Рисуем полупрозрачную сетку
            using (var gridPen = new Pen(Color.FromArgb(80, 0, 0, 0), 1))
            {
                for (int i = 0; i <= 8; i++)
                {
                    g.DrawLine(gridPen, i * CellSize, 0, i * CellSize, 600);
                    g.DrawLine(gridPen, 0, i * CellSize, 600, i * CellSize);
                }
            }

            // 3. Подсветка доступных ходов (полупрозрачный зеленый)
            using (var moveBrush = new SolidBrush(Color.FromArgb(120, 144, 238, 144)))
            {
                foreach (var (x, y) in _availableMoves)
                {
                    g.FillRectangle(moveBrush, x * CellSize, y * CellSize, CellSize, CellSize);
                }
            }

            // 4. Подсветка зоны атаки
            if (_selectedUnit != null)
            {
                for (int x = 0; x < 8; x++)
                {
                    for (int y = 0; y < 8; y++)
                    {
                        if (_selectedUnit.X == x && _selectedUnit.Y == y) continue;

                        int distance = Math.Abs(_selectedUnit.X - x) + Math.Abs(_selectedUnit.Y - y);

                        if (distance <= _selectedUnit.AttackRange)
                        {
                            var unitInCell = _state.Board.GetUnitAt(x, y);

                            if (unitInCell != null && _state.EnemyUnits.Contains(unitInCell))
                            {
                                // Ярко-красный (но с прозрачностью 180, чтобы текстура чуть проглядывала)
                                using (var attackBrush = new SolidBrush(Color.FromArgb(180, 255, 0, 0)))
                                {
                                    g.FillRectangle(attackBrush, x * CellSize, y * CellSize, CellSize, CellSize);
                                }
                            }
                            else if (unitInCell == null && !_availableMoves.Contains((x, y)))
                            {
                                using (var brush = new SolidBrush(Color.FromArgb(80, 255, 0, 0)))
                                {
                                    g.FillRectangle(brush, x * CellSize, y * CellSize, CellSize, CellSize);
                                }
                            }
                        }
                    }
                }
            }

            // 5. Рисуем юнитов
            foreach (var unit in _state.PlayerUnits.Concat(_state.EnemyUnits))
            {
                if (!unit.IsAlive) continue;

                var pos = _visualPositions.ContainsKey(unit) ? _visualPositions[unit] : new PointF(unit.X * CellSize, unit.Y * CellSize);

                if (unit == _selectedUnit)
                {
                    using (var selBrush = new SolidBrush(Color.FromArgb(120, 255, 255, 0)))
                    {
                        g.FillRectangle(selBrush, pos.X, pos.Y, CellSize, CellSize);
                    }
                }

                string unitType = unit.GetType().Name;
                string state = _unitStates.ContainsKey(unit) ? _unitStates[unit] : "Idle";
                string animKey = $"{unitType}_{state}";
                Image? currentImage = null;

                if (_animations.ContainsKey(animKey))
                {
                    currentImage = _animations[animKey].Frames[_animations[animKey].CurrentFrame];
                }

                if (currentImage != null)
                {
                    // Уменьшили отрисовку до 48x48, чтобы персонажи не казались гигантами
                    g.DrawImage(currentImage, pos.X + 13, pos.Y + 13, 48, 48);
                }
                else
                {
                    Brush brush = unit switch
                    {
                        Warrior => Brushes.DarkRed,
                        Archer => Brushes.DarkGreen,
                        Mage => Brushes.Blue,
                        _ => Brushes.Gray
                    };
                    g.FillEllipse(brush, pos.X + 15, pos.Y + 15, 45, 45);
                }

                // Полоска здоровья
                int hpWidth = (int)(45 * ((float)unit.CurrentHealth / unit.MaxHealth));
                g.FillRectangle(Brushes.Green, pos.X + 15, pos.Y + 65, hpWidth, 5);
                g.DrawRectangle(Pens.Black, pos.X + 15, pos.Y + 65, 45, 5);
            }
        }

        private async void GameFieldBox_MouseClick(object? sender, MouseEventArgs e)
        {
            if (_state.IsGameOver || !_state.IsPlayerTurn) return;

            int x = e.X / CellSize;
            int y = e.Y / CellSize;

            var clickedUnit = _state.Board.GetUnitAt(x, y);

            if (_selectedUnit == null)
            {
                if (clickedUnit != null && _state.PlayerUnits.Contains(clickedUnit))
                {
                    _selectedUnit = clickedUnit;
                    if (!_selectedUnit.HasMoved)
                        _availableMoves = _actionResolver.GetAvailableMoves(_selectedUnit);
                    else
                        _availableMoves.Clear();

                    gameFieldBox.Invalidate();
                }
            }
            else
            {
                if (clickedUnit != null && _state.EnemyUnits.Contains(clickedUnit))
                {
                    SetUnitState(_selectedUnit, "Attack", 1200);

                    if (_actionResolver.TryAttackUnit(_selectedUnit, clickedUnit))
                    {
                        _selectedUnit = null;
                        _availableMoves.Clear();
                        UpdateLog();
                        gameFieldBox.Invalidate();

                        _turnManager.CheckTurnEnd();
                        if (_state.IsGameOver) ShowGameOver();
                        else if (!_state.IsPlayerTurn) await RunEnemyTurnAsync();
                    }
                }
                else if (_availableMoves.Contains((x, y)))
                {
                    SetUnitState(_selectedUnit, "Walk");

                    if (_actionResolver.TryMoveUnit(_selectedUnit, x, y))
                    {
                        _selectedUnit = null;
                        _availableMoves.Clear();
                        UpdateLog();
                        gameFieldBox.Invalidate();

                        _turnManager.CheckTurnEnd();
                        if (!_state.IsPlayerTurn) await RunEnemyTurnAsync();
                    }
                }
                else
                {
                    _selectedUnit = null;
                    _availableMoves.Clear();
                    gameFieldBox.Invalidate();
                }
            }
        }

        private async Task RunEnemyTurnAsync()
        {
            if (_state.IsPlayerTurn || _state.IsGameOver) return;

            gameFieldBox.Invalidate();
            UpdateLog();

            await Task.Delay(500);

            foreach (var enemy in _state.EnemyUnits.Where(u => u.IsAlive).ToList())
            {
                if (_state.IsGameOver || _state.IsPlayerTurn) break;

                string action = _ai.TakeTurn(enemy);

                if (action == "Attack")
                {
                    SetUnitState(enemy, "Attack", 1200);
                }
                else if (action == "Walk")
                {
                    SetUnitState(enemy, "Walk");
                }

                UpdateLog();
                gameFieldBox.Invalidate();

                await Task.Delay(1500);
                SetUnitState(enemy, "Idle");
            }

            if (!_state.IsGameOver && !_state.IsPlayerTurn)
            {
                _turnManager.EndTurn();
            }

            UpdateLog();
            gameFieldBox.Invalidate();

            if (_state.IsGameOver) ShowGameOver();
        }

        private void UpdateLog()
        {
            logTextBox.Text = string.Join(Environment.NewLine, _state.BattleLog);
            logTextBox.SelectionStart = logTextBox.Text.Length;
            logTextBox.ScrollToCaret();
        }

        private void ShowGameOver()
        {
            string msg = _state.IsPlayerVictory ? "Вы победили!" : "Вы проиграли.";
            MessageBox.Show(msg, "Игра окончена");
        }

        private async void endTurnButton_Click(object sender, EventArgs e)
        {
            if (!_state.IsPlayerTurn || _state.IsGameOver) return;

            _turnManager.EndTurn();

            _selectedUnit = null;
            _availableMoves.Clear();
            UpdateLog();
            gameFieldBox.Invalidate();

            await RunEnemyTurnAsync();
        }

        private void новаяИграToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _state.InitializeNewGame();
            _visualPositions.Clear();
            foreach (var unit in _state.PlayerUnits.Concat(_state.EnemyUnits))
            {
                _visualPositions[unit] = new PointF(unit.X * CellSize, unit.Y * CellSize);
                _unitStates[unit] = "Idle";
            }
            _selectedUnit = null;
            _availableMoves.Clear();
            UpdateLog();
            gameFieldBox.Invalidate();
        }

        private void сохранитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var dialog = new SaveFileDialog();
            dialog.Filter = "JSON Files (*.json)|*.json";
            dialog.Title = "Сохранить партию";

            // Указываем папку saves и имя файла по умолчанию (с датой и временем)
            string savesPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "saves");
            dialog.InitialDirectory = savesPath;
            dialog.FileName = $"save_{DateTime.Now:yyyy-MM-dd_HH-mm}.json";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var saveData = _state.CreateSaveData();
                    string json = GameSerializer.Serialize(saveData);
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
            using var dialog = new OpenFileDialog();
            dialog.Filter = "JSON Files (*.json)|*.json";
            dialog.Title = "Загрузить партию";

            // Открываем папку saves
            string savesPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "saves");
            dialog.InitialDirectory = savesPath;

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string json = File.ReadAllText(dialog.FileName);
                    var saveData = GameSerializer.Deserialize(json);

                    if (saveData != null)
                    {
                        _state.LoadFromSaveData(saveData);

                        _visualPositions.Clear();
                        foreach (var unit in _state.PlayerUnits.Concat(_state.EnemyUnits))
                        {
                            _visualPositions[unit] = new PointF(unit.X * CellSize, unit.Y * CellSize);
                            _unitStates[unit] = "Idle";
                        }

                        _selectedUnit = null;
                        _availableMoves.Clear();
                        UpdateLog();
                        gameFieldBox.Invalidate();
                        MessageBox.Show("Игра загружена!", "Успех");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки: " + ex.Message);
                }
            }
        }
    }
}