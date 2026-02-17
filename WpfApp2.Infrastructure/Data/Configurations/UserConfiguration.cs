using System.Data.Entity.ModelConfiguration;
using WpfApp2.Domain.Entities;

namespace WpfApp2.Infrastructure.Data.Configurations
{
    public class UserConfiguration : EntityTypeConfiguration<User>
    {
        public UserConfiguration()
        {
            // Table name
            ToTable("User");

            // Primary key
            HasKey(u => u.Id);

            // Properties
            Property(u => u.Id)
                .HasColumnName("pk_userid")
                .HasDatabaseGeneratedOption(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.Identity);

            Property(u => u.Name)
                .HasColumnName("user_name")
                .IsRequired()
                .HasMaxLength(100);

            Property(u => u.Password)
                .HasColumnName("user_password")
                .IsRequired()
                .HasMaxLength(255);

            Property(u => u.CompanyId)
                .HasColumnName("fk_comp_id")
                .IsRequired();

            // Foreign key relationship
            HasRequired(u => u.Company)
                .WithMany()
                .HasForeignKey(u => u.CompanyId)
                .WillCascadeOnDelete(true);
        }
    }
}
