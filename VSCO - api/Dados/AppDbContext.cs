using Microsoft.EntityFrameworkCore;
using VscoCloneApi.Modelos;
using VSCO___api.Modelos;
using System;


namespace VscoCloneApi.Dados
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Foto> Fotos { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
    }
}
