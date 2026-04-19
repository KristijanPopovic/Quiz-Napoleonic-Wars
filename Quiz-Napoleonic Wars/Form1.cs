using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Quiz_Napoleonic_Wars
{
    public partial class Form1 : Form
    {
        private string[] questions = new string[8];
        private string[][] answers = new string[8][];
        private int[] correctAnswers = new int[8];

        private void LoadQuestions()
        {
            // Question 1
            questions[0] = "When did the Napoleonic wars occur?";
            answers[0] = new string[] { "1803-1815", "1800-1820", "1789-1799", "1815-1830" };
            correctAnswers[0] = 0;

            // Question 2
            questions[1] = "Who was the leader of France during the Napoleonic wars?";
            answers [1] = new string[] {"Napoleon Bonaparte", "Napoleon II Bonaparte", "Napoleon Robespierre", "Napoleon III Bonaparte" };
            correctAnswers [1] = 0;

            // Question 3
            questions[2] = "Which battle is considered Napoleon's greatest victory?";
            answers[2] = new string[] { "Battle of Novi", "Battle of Austerlitz", "Battle of Leipzig", "Battle of Borodino" };
            correctAnswers[2] = 1;

            //question 4
            questions[3] = "Which country was NOT part of the first coalition against Napoleon?";
            answers[3] = new string[] { "Russia", "Sweden", "Prussia", "Naples" };
            correctAnswers[3] = 2;

            // Question 5
            questions[4] = "What was the name of Napoleon's elite infantry?";
            answers[4] = new string[] { "Imperial Guard", "Old Guard", "Voltiguers", "Velites" };
            correctAnswers[4] = 1;

            //Question 6
            questions[5] = "Which US state did Napoleon sell to the United States?";
            answers[5] = new string[] { "Florida", "Louisiana", "Texas", "Alaska" };
            correctAnswers[5] = 1;

            // Question 7
            questions[6] = "What was the name of the youngest marshal of Napoleon's empire?";
            answers[6] = new string[] { "Jean Lannes", "Michel Ney", "Joachim Murat", "Louis-Nicolas Davout" };
            correctAnswers[6] = 3;

            // Question 8
            questions[7] = "Who was nicknamed 'Napoleon's wife'?";
            answers [7] = new string[] { "Josephine de Beauharnais", "Marie Louise of Austria", "Louis-Alexandre Berthier", "Caroline Bonaparte" };
            correctAnswers [7] = 2;
        }
        // UI kontrole
        private Label lblQuestion;
        private Label lblCounter;
        private RadioButton[] rbAnswers;
        private GroupBox groupBox;
        private Button btnNext;
        private Button btnRestart;
        private int currentQuestion = 0;
        private int score = 0;

        public Form1()
        {
            LoadQuestions();       // učitaj tvoje podatke
            InitializeComponent();
            SetupUI();
            ShowQuestion();
        }

        private void InitializeComponent()
        {
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(550, 400);
            this.Text = "Quiz - Napoleonic Wars";
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void SetupUI()
        {
            // Label za pitanje
            lblQuestion = new Label
            {
                Location = new Point(20, 20),
                Size = new Size(510, 60),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            // Label za brojač pitanja i bodove
            lblCounter = new Label
            {
                Location = new Point(20, 90),
                Size = new Size(510, 25),
                Font = new Font("Segoe UI", 9, FontStyle.Italic)
            };

            // GroupBox za radio gumbe
            groupBox = new GroupBox
            {
                Location = new Point(20, 120),
                Size = new Size(510, 150),
                Text = "Choose your answer"
            };

            // Stvori 4 radio gumba
            rbAnswers = new RadioButton[4];
            int yOffset = 25;
            for (int i = 0; i < 4; i++)
            {
                rbAnswers[i] = new RadioButton
                {
                    Location = new Point(10, yOffset),
                    Size = new Size(480, 25),
                    Text = $"Option {i + 1}",
                    Tag = i
                };
                groupBox.Controls.Add(rbAnswers[i]);
                yOffset += 30;
            }

            // Gumb Next
            btnNext = new Button
            {
                Text = "Next",
                Location = new Point(20, 290),
                Size = new Size(100, 35),
                BackColor = Color.LightGreen,
                FlatStyle = FlatStyle.Flat
            };
            btnNext.Click += BtnNext_Click;

            // Gumb Restart
            btnRestart = new Button
            {
                Text = "Restart",
                Location = new Point(420, 290),
                Size = new Size(100, 35),
                BackColor = Color.LightCoral,
                FlatStyle = FlatStyle.Flat
            };
            btnRestart.Click += BtnRestart_Click;

            // Dodaj sve na formu
            this.Controls.Add(lblQuestion);
            this.Controls.Add(lblCounter);
            this.Controls.Add(groupBox);
            this.Controls.Add(btnNext);
            this.Controls.Add(btnRestart);
        }

        private void ShowQuestion()
        {
            if (currentQuestion >= questions.Length)
            {
                EndQuiz();
                return;
            }

            lblQuestion.Text = questions[currentQuestion];
            for (int i = 0; i < 4; i++)
            {
                rbAnswers[i].Text = answers[currentQuestion][i];
                rbAnswers[i].Checked = false;
            }
            lblCounter.Text = $"Question {currentQuestion + 1} of {questions.Length}   |   Score: {score}";
            groupBox.Enabled = true;
            btnNext.Text = (currentQuestion == questions.Length - 1) ? "Finish" : "Next";
        }

        private void BtnNext_Click(object sender, EventArgs e)
        {
            // Provjeri je li odabran odgovor
            int selected = -1;
            for (int i = 0; i < rbAnswers.Length; i++)
            {
                if (rbAnswers[i].Checked)
                {
                    selected = i;
                    break;
                }
            }
            if (selected == -1)
            {
                MessageBox.Show("Please select an answer!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Provjeri točnost
            if (selected == correctAnswers[currentQuestion])
            {
                score++;
                MessageBox.Show("Correct! +1 point", "Great!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                string correctText = answers[currentQuestion][correctAnswers[currentQuestion]];
                MessageBox.Show($"Wrong! The correct answer is: {correctText}", "Oops",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            currentQuestion++;
            ShowQuestion();
        }

        private void EndQuiz()
        {
            groupBox.Enabled = false;
            lblQuestion.Text = $"Quiz finished! You scored {score} out of {questions.Length} points.";
            lblCounter.Text = "Press 'Restart' to play again.";
            btnNext.Enabled = false;
        }

        private void BtnRestart_Click(object sender, EventArgs e)
        {
            currentQuestion = 0;
            score = 0;
            btnNext.Enabled = true;
            groupBox.Enabled = true;
            ShowQuestion();
        }
    }
}
