using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuildMaterials
{
    /// <summary>Таблица «Роли пользователей» (dbo.Roles).</summary>
    [Table("Roles")]
    public class Roles
    {
        public Roles()
        {
            Users = new HashSet<Users>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RoleId { get; set; }

        [Required]
        public string RoleName { get; set; }

        public virtual ICollection<Users> Users { get; set; }
    }
}
