using app.Model;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace app
{
    public static class Database
    {
        public static bool Register(string username, string password)
        {
            try
            {
                using (var context = new Model1())
                {
                    if (context.Accounts.Any(a => a.Username == username))
                        return false;

                    var account = new Account
                    {
                        Username = username
                    };
                    account.SetPassword(password); // Sử dụng logic mã hóa của Account class
                    context.Accounts.Add(account);
                    int rowsAffected = context.SaveChanges();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Đăng ký thành công! Tài khoản đã được lưu.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Đăng ký thất bại! Không thể lưu tài khoản.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static bool Login(string username, string password, Form1 form)
        {
            try
            {
                using (var context = new Model1())
                {
                    context.Database.CommandTimeout = 30;
                    var account = context.Accounts.FirstOrDefault(a => a.Username == username);
                    if (account != null && account.CheckPassword(password)) // Sử dụng CheckPassword
                    {
                        if (form != null) // Kiểm tra form không null
                        {
                            form.LoggedInUsername = username;
                        }
                        MessageBox.Show($"Đăng nhập thành công! Chào mừng, {username}!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi đăng nhập: {ex.Message}\nChi tiết: {ex.InnerException?.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static async Task<bool> LoginAsync(string username, string password, Form1 form)
        {
            try
            {
                using (var context = new Model1())
                {
                    context.Database.CommandTimeout = 30;
                    var account = await context.Accounts.FirstOrDefaultAsync(a => a.Username == username);
                    if (account != null && account.CheckPassword(password)) // Sử dụng CheckPassword
                    {
                        if (form != null) // Kiểm tra form không null
                        {
                            form.LoggedInUsername = username;
                        }
                        MessageBox.Show($"Đăng nhập thành công! Chào mừng, {username}!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi đăng nhập: {ex.Message}\nChi tiết: {ex.InnerException?.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static void SaveSingleRank(string username, string mode, int score, int timeUsed)
        {
            try
            {
                using (var context = new Model1())
                {
                    context.Database.CommandTimeout = 30;
                    var rank = new RankSingle
                    {
                        Username = username,
                        Mode = mode,
                        Score = score,
                        TimeUsed = timeUsed
                    };
                    context.RankSingles.Add(rank);
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi lưu xếp hạng đơn: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void SaveMultiRank(string playerA, string playerB, int scoreA, int scoreB, string winner)
        {
            try
            {
                using (var context = new Model1())
                {
                    var rank = new RankMulti
                    {
                        PlayerA = playerA,
                        PlayerB = playerB,
                        ScoreA = scoreA,
                        ScoreB = scoreB,
                        Winner = winner,
                        DatePlayed = DateTime.Now
                    };
                    context.RankMultis.Add(rank);
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi lưu xếp hạng đa: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static DataTable GetRanks(string mode)
        {
            DataTable dt = new DataTable();
            try
            {
                using (var context = new Model1())
                {
                    var query = context.RankSingles.Where(r => r.Mode == mode)
                        .Select(r => new { r.Username, r.Mode, r.Score, r.TimeUsed })
                        .ToList();

                    dt.Columns.Add("Username", typeof(string));
                    dt.Columns.Add("Mode", typeof(string));
                    dt.Columns.Add("Score", typeof(int));
                    dt.Columns.Add("TimeUsed", typeof(int));

                    foreach (var item in query)
                    {
                        dt.Rows.Add(item.Username, item.Mode, item.Score, item.TimeUsed);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi lấy xếp hạng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dt;
        }
    }
}