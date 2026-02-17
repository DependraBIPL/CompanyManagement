using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WpfApp2.Domain.Entities
{
    [Table("User")]
    public class User
    {
        [Key]
        [Column("pk_userid")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [Column("user_name")]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [Column("user_password")]
        [StringLength(255)]
        public string Password { get; set; }

        [Required]
        [Column("fk_comp_id")]
        public int CompanyId { get; set; }

        [ForeignKey("CompanyId")]
        public virtual Company Company { get; set; }
    }
}
