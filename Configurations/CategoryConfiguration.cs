using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC_Introduction.Models.Entities;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.HasKey(c => c.ID);
        builder.Property(c => c.CategoryName).HasMaxLength(200);

        builder.HasData(
            new Category
            {
                ID = 1,
                CategoryName = "Yemekler"

            },
            new Category
            {
                ID = 2,
                CategoryName = "İçecekler"

            },
            new Category
            {
                ID = 3,
                CategoryName = "Eşyalar"

            }
         );
    }
}