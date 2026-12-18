using TacticalGame.Core.Game;
using System.Drawing;

namespace TacticalGame.WinForms
{
    public partial class StartForm : Form
    {
        public Difficulty SelectedDifficulty { get; private set; } = Difficulty.Normal;

        public StartForm()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            Text = "Tactical Game — Главное меню";
            ClientSize = new Size(400, 300);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.FromArgb(40, 40, 40);

            var titleLabel = new Label
            {
                Text = "ТАКТИЧЕСКАЯ ИГРА",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 60
            };

            var difficultyLabel = new Label
            {
                Text = "Выберите сложность:",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.LightGray,
                Location = new Point(30, 80),
                AutoSize = true
            };

            var easyButton = CreateDifficultyButton("Лёгкая", 30, 110, Difficulty.Easy, Color.FromArgb(100, 200, 100));
            var normalButton = CreateDifficultyButton("Средняя", 150, 110, Difficulty.Normal, Color.FromArgb(255, 200, 100));
            var hardButton = CreateDifficultyButton("Сложная", 270, 110, Difficulty.Hard, Color.FromArgb(220, 80, 80));

            var startButton = new Button
            {
                Text = "НАЧАТЬ ИГРУ",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Size = new Size(200, 50),
                Location = new Point(100, 200),
                BackColor = Color.FromArgb(70, 130, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            startButton.Click += (s, e) =>
            {
                var gameForm = new MainForm(SelectedDifficulty);
                gameForm.Show();
                Hide();
            };

            Controls.Add(titleLabel);
            Controls.Add(difficultyLabel);
            Controls.Add(easyButton);
            Controls.Add(normalButton);
            Controls.Add(hardButton);
            Controls.Add(startButton);
        }

        private Button CreateDifficultyButton(string text, int x, int y, Difficulty difficulty, Color color)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(100, 40),
                Location = new Point(x, y),
                BackColor = color,
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btn.Click += (s, e) =>
            {
                SelectedDifficulty = difficulty;
                foreach (Control c in Controls)
                    if (c is Button b && b != btn && b.Text != "НАЧАТЬ ИГРУ")
                        b.BackColor = Color.FromArgb(180, 180, 180);
                btn.BackColor = color;
            };
            return btn;
        }
    }
}