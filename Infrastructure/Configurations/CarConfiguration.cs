using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Configurations
{
    public class CarConfiguration : IEntityTypeConfiguration<Car>
    {
        public void Configure(EntityTypeBuilder<Car> builder)
        {
            builder.Property(c => c.Make).IsRequired().HasMaxLength(100);
            builder.Property(c => c.Model).IsRequired().HasMaxLength(100);
            builder.Property(c => c.Price).HasColumnType("decimal(18,2)");

            builder.HasOne(c => c.Dealer)
                .WithMany(d => d.Cars)
                .HasForeignKey(c => c.DealerId);

            builder.HasOne(c => c.CarType)
                .WithMany()
                .HasForeignKey(c => c.CarTypeId);
        }
    }
}
