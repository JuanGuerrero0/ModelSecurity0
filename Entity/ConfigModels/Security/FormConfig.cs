using Entity.ConfigModels.global;
using Entity.Model.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Entity.ConfigModels.Security
{
    public class FormConfig : IEntityTypeConfiguration<Form>
    {
        public void Configure(EntityTypeBuilder<Form> builder)
        {
            builder.ToTable("form", schema: "security");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Id)
                .HasColumnName("id")
                .IsRequired();
            builder.Property(p => p.Name)
                .HasColumnName("name")
                .IsRequired()
                .HasMaxLength(100);
            builder.Property(p => p.Description)
                .HasColumnName("description")
                .HasColumnType("text")
                .IsRequired();

            builder.MapBaseModel();

            builder.HasData(
                new Form
                {
                    Id = 1,
                    Name = "Usuarios",
                    Description = "Módulo de gestión de usuarios"
                },
                new Form
                {
                    Id = 2,
                    Name = "Todos",
                    Description = "Módulo de gestión de usuarios"
                },
                new Form
                {
                    Id = 3,
                    Name = "Docentes",
                    Description = "Módulo de gestión de usuarios"
                },
                new Form
                {
                    Id = 4,
                    Name = "Estudiantes",
                    Description = "Módulo de gestión de usuarios"
                },
                new Form
                {
                    Id = 5,
                    Name = "Acudientes",
                    Description = "Módulo de gestión de usuarios"
                },
                new Form
                {
                    Id = 6,
                    Name = "Observador",
                    Description = "Módulo de gestión de usuarios"
                },
                new Form
                {
                    Id = 7,
                    Name = "Notas",
                    Description = "Módulo de gestión de usuarios"
                },
                new Form
                {
                    Id = 8,
                    Name = "Reportes",
                    Description = "Módulo de gestión de usuarios"
                },
                new Form
                {
                    Id = 9,
                    Name = "Roles",
                    Description = "Módulo de gestión de usuarios"
                },
                new Form
                {
                    Id = 10,
                    Name = "Permisos",
                    Description = "Módulo de gestión de usuarios"
                }
            );
        }
    }
}
