using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Order.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Order.Infrastructure.Persistence.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<OrderEntity>
    {
        public void Configure(EntityTypeBuilder<OrderEntity> builder)
        {
            builder.ToTable("Orders");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.CustomerId)
                .IsRequired();

            builder.Property(x => x.CreatedAtUtc)
                .IsRequired();

            builder.Property(x => x.Status)
                .HasConversion<int>()
                .IsRequired();

            builder.Ignore(x => x.TotalAmount);

            builder.OwnsMany(x => x.Items, item =>
            {
                item.ToTable("OrderItems");

                item.WithOwner()
                    .HasForeignKey("OrderId");

                item.HasKey(x => x.Id);

                item.Property(x => x.ProductId)
                    .IsRequired();

                item.Property(x => x.ProductName)
                    .HasMaxLength(200)
                    .IsRequired();

                item.Property(x => x.UnitPrice)
                    .HasPrecision(18, 2);

                item.Property(x => x.Quantity)
                    .IsRequired();

                item.Ignore(x => x.LineTotal);

                item.HasIndex(x => x.ProductId);
            });

            builder.Navigation(x => x.Items)
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}