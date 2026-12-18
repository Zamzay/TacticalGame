using System.Drawing;

namespace TacticalGame.WinForms
{
    public partial class AboutForm : Form
    {
        public AboutForm()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            Text = "О программе";
            ClientSize = new Size(560, 600);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.FromArgb(30, 30, 30);

            var titleLabel = new Label
            {
                Text = "ТАКТИЧЕСКАЯ ИГРА",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.Gold,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 50
            };

            var contentBox = new RichTextBox
            {
                Text = GetAboutText(),
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.LightGray,
                BackColor = Color.FromArgb(30, 30, 30),
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                Location = new Point(20, 60),
                Size = new Size(520, 480),
                ScrollBars = RichTextBoxScrollBars.Vertical
            };

            var closeButton = new Button
            {
                Text = "Закрыть",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(140, 35),
                Location = new Point(210, 555),
                BackColor = Color.FromArgb(70, 130, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            closeButton.Click += (s, e) => Close();

            Controls.Add(titleLabel);
            Controls.Add(contentBox);
            Controls.Add(closeButton);
        }

        private string GetAboutText()
        {
            return
@"Курсовая работа по дисциплине «Объектно-ориентированное программирование».

Студент: Лобанов И.Д.
Группа: 25-ИСТ-1-2

────────────────────────────
ФУНКЦИОНАЛ
────────────────────────────
• Пошаговая тактическая игра на сетке 8×8.
• Два отряда: игрок и компьютер (по 3 юнита).
• Три типа юнитов: Воин, Лучник, Маг.
• Разная сложность (Лёгкая, Средняя, Сложная).
• Плавные анимации (Idle, Walk, Attack).
• Маг атакует по площади и наносит x2 урон,
  если у противника меньше половины здоровья.
• Простой ИИ противника.
• Сохранение и загрузка партии в JSON.
• Журнал боя с логом действий.

────────────────────────────
УПРАВЛЕНИЕ
────────────────────────────
• Клик по своему юниту — выбрать его.
• Зелёные клетки — куда можно походить.
• Красные клетки — зона атаки (враги подсвечены ярче).
• Клик по врагу в зоне атаки — атаковать.
• Кнопка «Завершить ход» — передать ход противнику.
• Меню «Игра» — новая игра, сохранение, загрузка.
• Меню «Справка» — о программе.

────────────────────────────
КАК ИГРАТЬ
────────────────────────────
1. Выберите юнита кликом.
2. Переместите его в зелёную клетку (или атакуйте, если враг рядом).
3. Каждый юнит может один раз походить и один раз атаковать за раунд.
4. Когда все ваши юниты сделали действия — нажмите «Завершить ход».
5. Победа: уничтожить всех врагов. Поражение: потерять всех своих.

────────────────────────────
В ЧЁМ СМЫСЛ
────────────────────────────
Смысл игры — в тактическом планировании на ограниченном поле. Нужно учитывать дальность атаки и радиус хода разных типов юнитов, выбирать порядок активации и позиционирование: Воин прикрывает, Лучник стреляет с безопасной дистанции, Маг использует атаку по площади. Победа достигается не за счёт скорости реакции, а за счёт комбинации юнитов и грамотного использования их сильных сторон.";
        }
    }
}