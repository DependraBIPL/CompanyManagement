using System.Data.Entity.ModelConfiguration;
using WpfApp2.Domain.Entities;

namespace WpfApp2.Infrastructure.Data.Configurations
{
    public class AccountConfiguration : EntityTypeConfiguration<Account>
    {
        public AccountConfiguration()
        {
            // Table name
            ToTable("Account");

            // Primary key
            HasKey(a => a.Id);

            // Properties
            Property(a => a.Id)
                .HasColumnName("pk_account_id")
                .HasDatabaseGeneratedOption(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.Identity);

            Property(a => a.Name)
                .HasColumnName("account_name")
                .IsRequired()
                .HasMaxLength(200);

            Property(a => a.Group)
                .HasColumnName("account_grp")
                .IsRequired()
                .HasMaxLength(100);

            Property(a => a.Balance)
                .HasColumnName("account_balance")
                .IsRequired()
                .HasPrecision(18, 2);

            Property(a => a.UserId)
                .HasColumnName("fk_user_id")
                .IsOptional();

            Property(a => a.CompanyId)
                .HasColumnName("fk_comp_id")
                .IsRequired();

            // Foreign key relationships
            HasOptional(a => a.User)
                .WithMany()
                .HasForeignKey(a => a.UserId)
                .WillCascadeOnDelete(false);

            HasRequired(a => a.Company)
                .WithMany()
                .HasForeignKey(a => a.CompanyId)
                .WillCascadeOnDelete(false);
        }
    }
}
