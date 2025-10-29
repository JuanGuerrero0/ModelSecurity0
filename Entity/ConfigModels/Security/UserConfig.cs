using Entity.ConfigModels.global;
using Entity.Model.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Entity.ConfigModels.Security
{
    public class UserConfig : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("user", schema: "security");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Id)
                .HasColumnName("id")
                .IsRequired();
            builder.Property(p => p.UserName)
                .HasColumnName("user_name")
                .IsRequired()
                .HasMaxLength(100);
            builder.Property(p => p.Email)
                .HasColumnName("email")
                .IsRequired()
                .HasMaxLength(255);
            builder.Property(p => p.Password)
               .HasColumnName("password")
               .HasColumnType("text")
               .IsRequired();
            builder.Property(p => p.PersonId)
                 .HasColumnName("person_id")
                 .IsUnicode()
                 .IsRequired();

            builder.MapBaseModel();

            builder.HasIndex(p => p.PersonId)
                    .IsUnique();

            builder.HasOne(p => p.Person)
               .WithOne()
               .HasForeignKey<User>(p => p.PersonId)
               .OnDelete(DeleteBehavior.Restrict);

            builder.HasData
            (
                new User { 
                    Id = 1, 
                    Email = "ejemplo@gmail.com", 
                    Password = "$2a$11$6LpgqG3XuJ3xbpRp4gcJXeL/pQT79cDv6Vt063Tk5c2klWRpNgR0.",
                    Status = 1,
                    PersonId = 1,
                    UserName= "seguridad"
                }  
            );
        }
    }
    
}
