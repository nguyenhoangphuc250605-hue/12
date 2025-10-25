using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Cryptography;
using System.Text;

namespace app.Model
{
    [Table("Account")]
    public partial class Account
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Username { get; set; }

        [Required]
        [StringLength(256)] // Tăng giới hạn để chứa hashed password (SHA256 base64 ~44 ký tự, để an toàn hơn)
        public string Password { get; set; }

        public void SetPassword(string plainPassword)
        {
            this.Password = HashPassword(plainPassword);
        }

        public bool CheckPassword(string plainPassword)
        {
            string hashedInput = HashPassword(plainPassword);
            return this.Password == hashedInput;
        }

        public string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }
    }
}