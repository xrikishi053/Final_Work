using System.ComponentModel.DataAnnotations.Schema;

namespace Final_Work.Models
{
    [Table("Users")]

    public class Users
    {
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public string FullName { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
    }
}
