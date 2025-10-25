using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using app.Model;

namespace app
{
    public partial class FormPlayGame : Form
    {
        private string LoggedInUsername { get; set; }
        private string SelectedMode { get; set; }
        private string SelectedSubject { get; set; }
        private int TimePerQuestion { get; set; }
        private int CurrentQuestionIndex { get; set; } = 0;
        private int Score { get; set; } = 0;
        private int Lives { get; set; } = 5;
        private int CurrentTime { get; set; }
        private List<Question> AvailableQuestions { get; set; }
        private List<Question> UsedQuestions { get; set; } = new List<Question>();
        private Question CurrentQuestion { get; set; }
        private TextBox[] AnswerTextBoxes { get; set; }
        private Random Random { get; set; } = new Random();
        private bool IsPaused { get; set; } = false;

        public FormPlayGame(string username, string mode, string subject, int timePerQ)
        {
            InitializeComponent();
            LoggedInUsername = username;
            SelectedMode = mode;
            SelectedSubject = subject;
            TimePerQuestion = timePerQ;
            this.Text = $"Chơi {mode} - {subject}";
        }

        private void FormPlayGame_Load(object sender, EventArgs e)
        {
            LoadQuestions();
            if (AvailableQuestions == null || AvailableQuestions.Count == 0)
            {
                MessageBox.Show($"Không có câu hỏi cho môn {SelectedSubject} và chế độ {SelectedMode}! Vui lòng kiểm tra database.",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Console.WriteLine($"Debug: SelectedMode={SelectedMode}, SelectedSubject={SelectedSubject}, Questions count={AvailableQuestions?.Count}");
                this.Close();
                return;
            }
            LoadNextQuestion();
            timerGame.Interval = 1000;
            timerGame.Tick += TimerGame_Tick;
            timerGame.Start();
        }

        private void LoadQuestions()
        {
            try
            {
                using (var context = new Model1())
                {
                    // Chuẩn hóa Mode và Subject để khớp với database (ví dụ: loại bỏ khoảng trắng thừa, viết hoa/thường)
                    string normalizedMode = SelectedMode.Trim().ToLower();
                    string normalizedSubject = SelectedSubject.Trim().ToLower();
                    AvailableQuestions = context.Questions
                        .Where(q => q.Subject.Trim().ToLower() == normalizedSubject && q.Mode.Trim().ToLower() == normalizedMode)
                        .OrderBy(q => Guid.NewGuid())
                        .ToList();
                    Console.WriteLine($"Debug: Normalized Mode={normalizedMode}, Normalized Subject={normalizedSubject}");
                    Console.WriteLine($"Debug: Loaded {AvailableQuestions.Count} questions");
                    foreach (var q in AvailableQuestions)
                    {
                        Console.WriteLine($"Question: {q.QuestionText}, Mode: {q.Mode}, Subject: {q.Subject}");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải câu hỏi: {ex.Message}\nChi tiết: {ex.InnerException?.Message}",
                    "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                AvailableQuestions = new List<Question>();
            }
        }

        private void LoadNextQuestion()
        {
            if (AvailableQuestions.Count == 0 || CurrentQuestionIndex >= 10)
            {
                WinGame();
                return;
            }

            int randomIndex = Random.Next(AvailableQuestions.Count);
            CurrentQuestion = AvailableQuestions[randomIndex];
            AvailableQuestions.RemoveAt(randomIndex);
            UsedQuestions.Add(CurrentQuestion);
            CurrentQuestionIndex++;

            richTextBoxQuestion.Text = CurrentQuestion.QuestionText;
            labelCurrentQuestion.Text = $"Câu {CurrentQuestionIndex}/10";

            CreateAnswerSlots();
            CurrentTime = TimePerQuestion;
            UpdateTimeLabel();
            if (!IsPaused) timerGame.Start();
        }

        private void CreateAnswerSlots()
        {
            panelAnswerSlots.Controls.Clear();
            string cleanAnswer = CleanAnswer(CurrentQuestion.Answer);
            AnswerTextBoxes = new TextBox[cleanAnswer.Length];

            for (int i = 0; i < cleanAnswer.Length; i++)
            {
                TextBox tb = new TextBox
                {
                    Size = new Size(30, 30),
                    MaxLength = 1,
                    TextAlign = HorizontalAlignment.Center,
                    Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                    Enabled = true
                };
                tb.KeyPress += (s, ev) =>
                {
                    if (!char.IsLetterOrDigit(ev.KeyChar) && ev.KeyChar != (char)Keys.Back)
                    {
                        ev.Handled = true;
                    }
                    if (ev.KeyChar == (char)Keys.Enter)
                    {
                        btnSubmit_Click(null, null);
                        ev.Handled = true;
                    }
                };
                panelAnswerSlots.Controls.Add(tb);
                AnswerTextBoxes[i] = tb;
            }
        }

        private string CleanAnswer(string answer)
        {
            return new string(answer?.Where(char.IsLetterOrDigit).ToArray() ?? new char[0]).ToUpper();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (IsPaused) return;
            timerGame.Stop();
            string userAnswer = string.Join("", AnswerTextBoxes.Select(tb => tb.Text.ToUpper()));
            string cleanCorrect = CleanAnswer(CurrentQuestion.Answer);

            if (userAnswer.Length == cleanCorrect.Length && userAnswer == cleanCorrect)
            {
                Score += 10;
                UpdateScoreLabel();
                MessageBox.Show("Đúng! +10 điểm", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                Lives--;
                UpdateLivesLabel();
                MessageBox.Show($"Sai! Đáp án đúng: {CurrentQuestion.Answer}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (Lives <= 0)
                {
                    LoseGame();
                    return;
                }
            }

            if (CurrentQuestionIndex >= 10)
            {
                WinGame();
            }
            else
            {
                LoadNextQuestion();
            }
        }

        private void TimerGame_Tick(object sender, EventArgs e)
        {
            if (!IsPaused)
            {
                CurrentTime--;
                UpdateTimeLabel();
                if (CurrentTime <= 0)
                {
                    timerGame.Stop();
                    Lives--;
                    UpdateLivesLabel();
                    MessageBox.Show("Hết thời gian! -1 lượt", "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    if (Lives <= 0)
                    {
                        LoseGame();
                    }
                    else
                    {
                        LoadNextQuestion();
                    }
                }
            }
        }

        private void UpdateTimeLabel()
        {
            labelTime.Text = $"Thời gian: {CurrentTime}s";
        }

        private void UpdateScoreLabel()
        {
            labelScore.Text = $"Điểm: {Score}";
        }

        private void UpdateLivesLabel()
        {
            labelLives.Text = $"Lượt sai: {Lives}/5";
        }

        private void WinGame()
        {
            timerGame.Stop();
            MessageBox.Show("CHÚC MỪNG BẠN ĐÃ WIN GAME! HÃY TIẾP TỤC NÀO", "Thắng!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            SaveScore(Score);
            this.Close();
        }

        private void LoseGame()
        {
            timerGame.Stop();
            MessageBox.Show("BẠN ĐÃ THUA. NHƯNG HÃY CỐ LÊN", "Thua!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            SaveScore(Score);
            this.Close();
        }

        private void SaveScore(int score)
        {
            Database.SaveSingleRank(LoggedInUsername, SelectedMode, score, TimePerQuestion * 10);
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            IsPaused = !IsPaused;
            if (IsPaused)
            {
                timerGame.Stop();
                btnPause.Text = "▶️";
            }
            else
            {
                timerGame.Start();
                btnPause.Text = "⏸️";
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            timerGame.Stop();
            this.Close();
        }
    }
}