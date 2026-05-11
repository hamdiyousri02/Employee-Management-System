using Demo.DataAccess.Models.Shared;

namespace Demo.DataAccess.Data.Configurations
{
    public class BaseEntityConfigurations<T> : IEntityTypeConfiguration<T> where T : BaseEntity
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(t => t.CreatedOn).HasDefaultValueSql("GETDATE()");
            builder.Property(t => t.LastModifiedOn).HasComputedColumnSql("GETDATE()");
        }
    }
}