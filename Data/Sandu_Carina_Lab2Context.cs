using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Sandu_Carina_Lab2.Models;

namespace Sandu_Carina_Lab2.Data
{
    public class Sandu_Carina_Lab2Context : DbContext
    {
        public Sandu_Carina_Lab2Context (DbContextOptions<Sandu_Carina_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Sandu_Carina_Lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Sandu_Carina_Lab2.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Sandu_Carina_Lab2.Models.Author> Author { get; set; } = default!;

    }
}
