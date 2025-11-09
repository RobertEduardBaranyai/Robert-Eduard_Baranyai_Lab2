using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Robert_Eduard_Baranyai_Lab2.Models;

namespace Robert_Eduard_Baranyai_Lab2.Data
{
    public class Robert_Eduard_Baranyai_Lab2Context : DbContext
    {
        public Robert_Eduard_Baranyai_Lab2Context (DbContextOptions<Robert_Eduard_Baranyai_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Robert_Eduard_Baranyai_Lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Robert_Eduard_Baranyai_Lab2.Models.Publisher> Publisher { get; set; } = default!;
    }
}
