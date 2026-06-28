using System.ComponentModel.DataAnnotations;

namespace Bank_API.Models
{
    public class Role
    {
        [Key]
        public int RoleId { get; set; }
        [Required(ErrorMessage ="Role name is mandatory,it must be greater than 3 less than 15")]
        [StringLength(15,MinimumLength =3)]
        public string Name { get; set; }

        //navigation properties
        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
