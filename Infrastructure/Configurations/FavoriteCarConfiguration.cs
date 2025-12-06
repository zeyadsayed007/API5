using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Configurations
{
    public class FavoriteCarConfiguration : IEntityTypeConfiguration<FavoriteCar>
    {
        public void Configure(EntityTypeBuilder<FavoriteCar> builder)
        {
            builder.HasKey(f => new { f.UserId, f.CarId });

            builder.HasOne(f => f.User)
                .WithMany(u => u.FavoriteCars)
                .HasForeignKey(f => f.UserId);

            builder.HasOne(f => f.Car)
                .WithMany()
                .HasForeignKey(f => f.CarId);
        }
    }
}
