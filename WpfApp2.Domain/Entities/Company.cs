using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WpfApp2.Domain.Entities
{
    [Table("Company")] // Maps this class to the "Company" table in database
    public class Company
    {
        // PRIMARY KEY CONFIGURATION
        // [Key] marks this as the primary key column
        // [DatabaseGenerated(DatabaseGeneratedOption.Identity)] means SQL Server auto-generates this value
        [Key]
        [Column("pk_comp_id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [Column("comp_name")]
        [StringLength(200)]
        public string Name { get; set; }

        [Required]
        [Column("comp_gstin")]
        [StringLength(15)]
        public string GSTIN { get; set; }

        [Required]
        [Column("comp_state")]
        [StringLength(100)]
        public string State { get; set; }

        [Required]
        [Column("comp_country")]
        [StringLength(100)]
        public string Country { get; set; }
    }
}
