using System.Data.Entity.ModelConfiguration;
using WpfApp2.Domain.Entities;

namespace WpfApp2.Infrastructure.Data.Configurations
{
    public class CompanyConfiguration : EntityTypeConfiguration<Company>
    {
        public CompanyConfiguration()
        {
            // Table name
            ToTable("Company");

            // Primary key
            HasKey(c => c.Id);

            // Properties
            Property(c => c.Id)
                .HasColumnName("pk_comp_id")
                .HasDatabaseGeneratedOption(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.Identity);

            Property(c => c.Name)
                .HasColumnName("comp_name")
                .IsRequired()
                .HasMaxLength(200);

            Property(c => c.GSTIN)
                .HasColumnName("comp_gstin")
                .IsRequired()
                .HasMaxLength(15);

            Property(c => c.State)
                .HasColumnName("comp_state")
                .IsRequired()
                .HasMaxLength(100);

            Property(c => c.Country)
                .HasColumnName("comp_country")
                .IsRequired()
                .HasMaxLength(100);
        }
    }
}
