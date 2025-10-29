using Entity.ConfigModels.global;
using Entity.Model.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Entity.ConfigModels.Security
{
    public class PersonConfig : IEntityTypeConfiguration<Person>
    {
        public void Configure(EntityTypeBuilder<Person> builder)
        {
            builder.ToTable("person", schema: "security");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Id)
                .HasColumnName("id")
                .IsRequired();

            builder.Property(p => p.Names)
                .HasColumnName("names")
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p => p.LastNames)
                .HasColumnName("lastNames")
                .IsRequired();
        

            builder.Property(p => p.Nation)
            .HasColumnName("nation")
            .IsRequired()
            .HasMaxLength(100);

            builder.Property(p => p.Phone)
               .HasColumnName("phone")
               .IsRequired();

            builder.Property(p => p.Age)
              .HasColumnName("age")
              .IsRequired();
         
            builder.MapBaseModel();

            builder.HasData(
                new Person
                {
                    Id = 1,
                    Status = 1,
                    Names= "Jesus Fernando",
                    LastNames = "Carvajal Anacona",
                    Nation = "Colombia",
                    Phone = 315906033,
                    Gender = Enum.GenderEmun.Masculino,
                    Age = 19
                }
              );

        }
    }
}
