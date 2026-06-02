using System.ComponentModel.DataAnnotations.Schema;

namespace ProjBookStore.Models
{
    [Table("users")]
    public class User
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("role")]
        public string Role { get; set; } = "";

        [Column("full_name")]
        public string FullName { get; set; } = "";

        [Column("login")]
        public string Login { get; set; } = "";

        [Column("password")]
        public string Password { get; set; } = "";
    }
}
