using TacticalGame.Core.Game;
using System.Drawing;

namespace TacticalGame.WinForms
{
    public partial class GameOverForm : Form
    {
        public GameOverForm(GameState state, Difficulty difficulty)
        {
            InitializeComponent();
            SetupUI(state, difficulty);
        }

        private void SetupUI(GameState state, Difficulty difficulty)
        {
            bool victory = state.IsPlayerVictory;

            Text = victory ? "Победа!" : "Поражение";
            ClientSize = new Size(420, 320);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = victory ? Color.FromArgb(30, 50, 30) : Color.FromArgb(50, 30, 30);

            var titleLabel = new Label
            {
                Text = victory ? "🏆 ПОБЕДА!" : "💀 ПОРАЖЕНИЕ",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = victory ? Color.Gold : Color.IndianRed,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 70
            };

            var statsLabel = new Label
            {
                Text = $"Раундов сыграно: {state.CurrentRound}\nСложность: {GetDifficultyName(difficulty)}",
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.LightGray,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 80),
                Size = new Size(420, 60)
            };

            var playAgainButton = new Button
            {
                Text = "Играть снова",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Size = new Size(180, 45),
                Location = new Point(120, 160),
                BackColor = Color.FromArgb(70, 130, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            playAgainButton.Click += (s, e) =>
            {
                DialogResult = DialogResult.Retry;
                Close();
            };

            var menuButton = new Button
            {
                Text = "В главное меню",
                Font = new Font("Segoe UI", 10),
                Size = new Size(180, 40),
                Location = new Point(120, 215),
                BackColor = Color.FromArgb(100, 100, 100),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            menuButton.Click += (s, e) =>
            {
                DialogResult = DialogResult.Abort;
                Close();
            };

            var exitButton = new Button
            {
                Text = "Выход",
                Font = new Font("Segoe UI", 10),
                Size = new Size(180, 40),
                Location = new Point(120, 265),
                BackColor = Color.FromArgb(120, 60, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            exitButton.Click += (s, e) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            Controls.Add(titleLabel);
            Controls.Add(statsLabel);
            Controls.Add(playAgainButton);
            Controls.Add(menuButton);
            Controls.Add(exitButton);
        }

        private string GetDifficultyName(Difficulty difficulty) => difficulty switch
        {
            Difficulty.Easy => "Лёгкая",
            Difficulty.Normal => "Средняя",
            Difficulty.Hard => "Сложная",
            _ => "Неизвестно"
        };
    }
}