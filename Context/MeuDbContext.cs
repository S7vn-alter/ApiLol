using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiLoL.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiLoL.Context
{
    public class MeuDbContext : DbContext
    {
        public MeuDbContext(DbContextOptions<MeuDbContext> options)
            : base(options) { }

        public DbSet<Champ> Champs { get; set; }
    }
}