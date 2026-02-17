/*
 * STUDY NOTES: Account Entity Class
 * 
 * PURPOSE:
 * Represents a financial Account that belongs to a Company and optionally to a User.
 * Demonstrates OPTIONAL foreign key relationships (nullable FK).
 * 
 * KEY RELATIONSHIPS:
 * - Many-to-One (Required): Many Accounts -> One Company (CompanyId)
 * - Many-to-One (Optional): Many Accounts -> One User (UserId can be NULL)
 * 
 * BUSINESS LOGIC:
 * - If UserId is NULL: Account belongs to the company (company-wide account)
 * - If UserId has value: Account belongs to specific user (user-specific account)
 * 
 * LEARNING POINTS:
 * - int? means "nullable int" - can store a number OR null
 * - Optional FK allows records to exist without a parent relationship
 * - One entity can have multiple foreign keys to different tables
 */

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WpfApp2.Domain.Entities
{
    [Table("Account")]
    public class Account
    {
        [Key]
        [Column("pk_account_id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [Column("account_name")]
        [StringLength(200)]
        public string Name { get; set; }

        [Required]
        [Column("account_grp")]
        [StringLength(100)]
        public string Group { get; set; }

        [Required]
        [Column("account_balance")]
        public decimal Balance { get; set; }

        [Column("fk_user_id")]
        public int? UserId { get; set; }  // Nullable - can be NULL if created without user

        [Required]
        [Column("fk_comp_id")]
        public int CompanyId { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [ForeignKey("CompanyId")]
        public virtual Company Company { get; set; }
    }
}
