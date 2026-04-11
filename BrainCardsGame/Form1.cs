using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace BrainCardsGame
{
    public class Form1 : Form
    {
        enum GameState { Intro, Levels, Playing, Win }
        GameState currentState = GameState.Intro;

        Timer gameTimer = new Timer();
        Timer flipBackTimer = new Timer();

        int timeLeft = 120;
        int matchedPairs = 0;
        int totalPairs = 0;

        int lastScore = 0;
        int highestScore = 0;
        int currentScore = 0;

        List<Image> cardImages = new List<Image>();
        List<PictureBox> cards = new List<PictureBox>();

        PictureBox firstCard = null;
        PictureBox secondCard = null;

        string imageFolder = "";
        Color themeColor;
        Image cardBack;

        public Form1()
        {
            this.WindowState = FormWindowState.Maximized;
            this.DoubleBuffered = true;
            ShowIntro();
        }

        // ================= INTRO =================

        void ShowIntro()
        {
            currentState = GameState.Intro;
            this.Controls.Clear();

            string bgPath = Path.Combine(Application.StartupPath, "images", "background.jpg");
            if (File.Exists(bgPath))
            {
                this.BackgroundImage = Image.FromFile(bgPath);
                this.BackgroundImageLayout = ImageLayout.Stretch;
            }

            Label title = new Label();
            title.Text = "BRAINCARDS";
            title.Font = new Font("Impact", 60, FontStyle.Bold);
            title.ForeColor = Color.Cyan;
            title.BackColor = Color.Transparent;
            title.Location = new Point(100, 200);
            title.AutoSize = true;
            this.Controls.Add(title);

            string[] letters = { "F", "L", "I", "P" };

            for (int i = 0; i < letters.Length; i++)
            {
                Button btn = new Button();
                btn.Text = letters[i];
                btn.Font = new Font("Arial", 40, FontStyle.Bold);
                btn.Size = new Size(120, 120);
                btn.Location = new Point(Screen.PrimaryScreen.Bounds.Width - 300, 250 + i * 150);
                btn.BackColor = Color.FromArgb(103, 58, 183);
                btn.ForeColor = Color.Yellow;
                btn.FlatStyle = FlatStyle.Flat;
                btn.Tag = letters[i];
                btn.Click += IntroClick;
                this.Controls.Add(btn);
            }
        }

        void IntroClick(object sender, EventArgs e)
        {
            string key = (sender as Button).Tag.ToString();

            if (key == "P")
                ShowLevels();

            else if (key == "L")
                MessageBox.Show(
                    "HOW TO PLAY\n\n" +
                    "• Click two cards to flip.\n" +
                    "• Match identical images.\n" +
                    "• Complete before 2 minutes.\n\nGood Luck!",
                    "Learn");

            else if (key == "I")
                MessageBox.Show(
                    "BrainCards Memory Game\n\n" +
                    "Developed by:\nKhushi & Ishita\n\n" +
                    "College Project - C# .NET\n2026",
                    "Info");

            else if (key == "F")
                MessageBox.Show(
                    "GAME FIGURES\n\n" +
                    "Last Score: " + lastScore +
                    "\nCurrent Score: " + currentScore +
                    "\nHighest Score: " + highestScore,
                    "Figures");
        }

        // ================= LEVEL SELECT =================

        void ShowLevels()
        {
            currentState = GameState.Levels;
            this.Controls.Clear();
            this.BackgroundImage = null;
            this.BackColor = Color.Black;

            CreateLevelButton("Easy (Cats)", 0, Color.FromArgb(255, 193, 7));
            CreateLevelButton("Medium (Games)", 1, Color.FromArgb(103, 58, 183));
            CreateLevelButton("Hard (Emojis)", 2, Color.FromArgb(198, 40, 40));
        }

        void CreateLevelButton(string text, int level, Color color)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Font = new Font("Arial", 30, FontStyle.Bold);
            btn.Size = new Size(500, 120);
            btn.Location = new Point(Screen.PrimaryScreen.Bounds.Width / 2 - 250, 200 + level * 200);
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Tag = level;
            btn.Click += StartLevel;
            this.Controls.Add(btn);
        }

        void StartLevel(object sender, EventArgs e)
        {
            int level = (int)(sender as Button).Tag;

            currentScore = 0;

            if (level == 0)
            {
                imageFolder = Path.Combine(Application.StartupPath, "images", "cats");
                totalPairs = 4;
                themeColor = Color.FromArgb(255, 193, 7);
            }
            else if (level == 1)
            {
                imageFolder = Path.Combine(Application.StartupPath, "images", "games");
                totalPairs = 8;
                themeColor = Color.FromArgb(103, 58, 183);
            }
            else
            {
                imageFolder = Path.Combine(Application.StartupPath, "images", "emojis");
                totalPairs = 10;
                themeColor = Color.FromArgb(198, 40, 40);
            }

            StartGame();
        }

        // ================= GAME =================

        void StartGame()
        {
            currentState = GameState.Playing;
            this.Controls.Clear();
            this.BackColor = themeColor;

            timeLeft = 120;
            matchedPairs = 0;
            cardImages.Clear();
            cards.Clear();

            string backPath = Path.Combine(Application.StartupPath, "images", "back", "back.jpg");
            cardBack = Image.FromFile(backPath);

            Label timerLabel = new Label();
            timerLabel.Font = new Font("Arial", 24, FontStyle.Bold);
            timerLabel.ForeColor = Color.White;
            timerLabel.Location = new Point(20, 20);
            timerLabel.AutoSize = true;
            this.Controls.Add(timerLabel);

            gameTimer = new Timer();
            gameTimer.Interval = 1000;
            gameTimer.Tick += (s, e) =>
            {
                timeLeft--;
                timerLabel.Text = "Time: " + timeLeft + " sec";
                if (timeLeft <= 0)
                {
                    gameTimer.Stop();
                    lastScore = currentScore;
                    if (currentScore > highestScore)
                        highestScore = currentScore;
                    MessageBox.Show("Time's Up!");
                    ShowLevels();
                }
            };
            gameTimer.Start();

            LoadImages();
            CreateGrid();
        }

        void LoadImages()
        {
            var files = Directory.GetFiles(imageFolder).Take(totalPairs).ToList();

            foreach (var file in files)
            {
                Image img = Image.FromFile(file);
                cardImages.Add(img);
                cardImages.Add(img);
            }

            cardImages = cardImages.OrderBy(x => Guid.NewGuid()).ToList();
        }

        void CreateGrid()
        {
            int cols = 4;
            int rows = cardImages.Count / cols;
            int index = 0;

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    PictureBox box = new PictureBox();
                    box.Width = 150;
                    box.Height = 150;
                    box.Left = 300 + c * 170;
                    box.Top = 150 + r * 170;
                    box.Image = cardBack;
                    box.SizeMode = PictureBoxSizeMode.StretchImage;
                    box.Tag = cardImages[index];
                    box.Click += CardClick;
                    box.BorderStyle = BorderStyle.FixedSingle;
                    this.Controls.Add(box);
                    cards.Add(box);
                    index++;
                }
            }
        }

        void CardClick(object sender, EventArgs e)
        {
            PictureBox clicked = sender as PictureBox;

            if (flipBackTimer.Enabled || clicked.Image != cardBack)
                return;

            clicked.Image = (Image)clicked.Tag;

            if (firstCard == null)
            {
                firstCard = clicked;
                return;
            }

            secondCard = clicked;

            if (firstCard.Tag == secondCard.Tag)
            {
                matchedPairs++;
                currentScore += 10;
                firstCard = null;
                secondCard = null;

                if (matchedPairs == totalPairs)
                {
                    gameTimer.Stop();
                    lastScore = currentScore;
                    if (currentScore > highestScore)
                        highestScore = currentScore;
                    ShowWin();
                }
            }
            else
            {
                currentScore -= 2;
                flipBackTimer = new Timer();
                flipBackTimer.Interval = 700;
                flipBackTimer.Tick += FlipBack;
                flipBackTimer.Start();
            }
        }

        void FlipBack(object sender, EventArgs e)
        {
            flipBackTimer.Stop();
            firstCard.Image = cardBack;
            secondCard.Image = cardBack;
            firstCard = null;
            secondCard = null;
        }

        // ================= WIN =================

        void ShowWin()
        {
            this.Controls.Clear();
            this.BackColor = Color.Black;

            Label win = new Label();
            win.Text = "🎉 CONGRATULATIONS! 🎉";
            win.Font = new Font("Impact", 50, FontStyle.Bold);
            win.ForeColor = Color.Cyan;
            win.AutoSize = true;
            win.Location = new Point(Screen.PrimaryScreen.Bounds.Width / 2 - 400,
                                     Screen.PrimaryScreen.Bounds.Height / 2 - 100);
            this.Controls.Add(win);

            Button back = new Button();
            back.Text = "Back to Menu";
            back.Font = new Font("Arial", 30, FontStyle.Bold);
            back.Size = new Size(400, 100);
            back.Location = new Point(Screen.PrimaryScreen.Bounds.Width / 2 - 200,
                                      Screen.PrimaryScreen.Bounds.Height / 2 + 100);
            back.Click += (s, e) => ShowIntro();
            this.Controls.Add(back);
        }
    }
}