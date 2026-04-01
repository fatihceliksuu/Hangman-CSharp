using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Hangman___C_
{
    public partial class HangmanSpiel : Form
    {

        public HangmanSpiel()
        {
            InitializeComponent();
            this.KeyPreview = true; 
            this.KeyDown += HangmanSpiel_KeyDown;
        }

        private void HangmanSpiel_KeyDown(object sender, KeyEventArgs e)
        {
            char key = (char)e.KeyCode;

            if (!char.IsLetter(key)) return;

            key = char.ToUpper(key);

            
            foreach (Control c in panelKeyboard.Controls)
            {
                if (c is Button btn && btn.Text == key.ToString())
                {
                    if (btn.Enabled)
                    {
                        GuessLetter(key, btn);
                    }
                    break;
                }
            }
        }



        string secretWord;
        char[] guessedWord;
        List<char> wrongGuesses = new List<char>();
        int maxAttempts;

        Random rnd = new Random();

        void CreateKeyboard()
        {
            string[] rows =
            {
        "QWERTYUIOP",
        "ASDFGHJKL",
        "ZXCVBNM"
    };

            int startY = 10;
            int buttonWidth = 40;
            int spacing = 5;

            foreach (string row in rows)
            {
                
                int rowWidth = row.Length * (buttonWidth + spacing);

               
                int startX = (panelKeyboard.Width - rowWidth) / 2;

                foreach (char letter in row)
                {
                    Button btn = new Button();
                    btn.Text = letter.ToString();

                    btn.Width = buttonWidth;
                    btn.Height = buttonWidth;

                    btn.Left = startX;
                    btn.Top = startY;

                    btn.Click += (s, e) => GuessLetter(letter, btn);

                    panelKeyboard.Controls.Add(btn);

                    startX += buttonWidth + spacing;
                }

                startY += buttonWidth + spacing;
            }
        }

        void StartGame()
        {
            ResetKeyboard();
            lblWrong.Text = "";
            lblAttempts.Text = "Verbleibende Versuche: 7";

            string[] words =
{
    "apfel", "auto", "computer", "katze", "buch",
    "schule", "lehrer", "tisch", "stuhl", "fenster",
    "garten", "blume", "wasser", "feuer", "erde",
    "luft", "haus", "baum", "straße", "zug",
    "flugzeug", "telefon", "kamera", "bildschirm", "maus",
    "tastatur", "internet", "programm", "spiel", "code"
};
            secretWord = words[rnd.Next(words.Length)];

            maxAttempts = 7;

            guessedWord = new string('_', secretWord.Length).ToCharArray();
            wrongGuesses.Clear();

            UpdateUI();

            btnStart.Enabled = false;
        }

        void GuessLetter(char guess, Button btn)
        {
            if (secretWord == null) return;
            btn.Enabled = false;

            if (secretWord.Contains(char.ToLower(guess)))
            {
                for (int i = 0; i < secretWord.Length; i++)
                {
                    if (secretWord[i] == char.ToLower(guess))
                        guessedWord[i] = char.ToLower(guess);
                }

                btn.BackColor = System.Drawing.Color.Green;
            }
            else
            {
                if (!wrongGuesses.Contains(char.ToLower(guess)))
                    wrongGuesses.Add(char.ToLower(guess));

                btn.BackColor = System.Drawing.Color.Red;
            }

            UpdateUI();
            CheckGame();
        }

        void ResetKeyboard()
        {
            foreach (Control c in panelKeyboard.Controls)
            {
                if (c is Button btn && btn.Text.Length == 1)
                {
                    btn.Enabled = true;
                    btn.BackColor = System.Drawing.Color.LightGray;
                }
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            StartGame();
        }

        void UpdateUI()
        {
            lblWord.Text = string.Join(" ", guessedWord);
            lblWrong.Text = "Falsche Buchstaben: " + string.Join(", ", wrongGuesses);
          
            lblAttempts.Text = "Verbleibende Versuche: " + (maxAttempts - wrongGuesses.Count);
            panelHangman.Invalidate();
        }

        void CheckGame()
        {
            if (!guessedWord.Contains('_'))
            {
                MessageBox.Show("Glückwunsch! Du hast gewonnen!");
                btnStart.Enabled = true;
                DisableKeyboard(); 
            }
            else if (wrongGuesses.Count >= maxAttempts)
            {
                MessageBox.Show("Leider verloren! Das Wort war: " + secretWord);
                btnStart.Enabled = true;
                DisableKeyboard(); 
            }
        }

        void DisableKeyboard()
        {
            foreach (Control c in panelKeyboard.Controls)
            {
                if (c is Button btn && btn.Text.Length == 1)
                    btn.Enabled = false;
            }
        }

        private void lblWrong_Click(object sender, EventArgs e)
        {

        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            panelKeyboard.Left = (this.ClientSize.Width - panelKeyboard.Width) / 2;
        }

        private void HangmanSpiel_Load(object sender, EventArgs e)
        {

            CreateKeyboard();
            StartGame();


        }

        private void panelHangman_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Pen pen = new Pen(System.Drawing.Color.Black, 3);

            int wrong = wrongGuesses.Count;

                g.DrawLine(pen, 10, 250, 200, 250); 
                g.DrawLine(pen, 50, 250, 50, 20);   
                g.DrawLine(pen, 50, 20, 150, 20);   
                g.DrawLine(pen, 150, 20, 150, 50);  

            if (wrong > 0)
                g.DrawEllipse(pen, 130, 50, 40, 40); 

            if (wrong > 1)
                g.DrawLine(pen, 150, 90, 150, 150); 

            if (wrong > 2)
                g.DrawLine(pen, 150, 110, 120, 130); 

            if (wrong > 3)
                g.DrawLine(pen, 150, 110, 180, 130); 

            if (wrong > 4)
                g.DrawLine(pen, 150, 150, 120, 190); 

            if (wrong > 5)
                g.DrawLine(pen, 150, 150, 180, 190); 

            if (wrong > 6)
{
                g.DrawLine(pen, 140, 60, 145, 65); 
                g.DrawLine(pen, 145, 60, 140, 65);
        
                g.DrawLine(pen, 155, 60, 160, 65); 
                g.DrawLine(pen, 160, 60, 155, 65);

                g.DrawArc(pen, 140, 70, 20, 10, 0, 180); 
}
        }
    }
}