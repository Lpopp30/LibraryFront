using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MyLibraryFront.Models;

namespace MyLibraryFront.Data
{
    public class MyLibraryFrontContext : DbContext
    {
        public MyLibraryFrontContext (DbContextOptions<MyLibraryFrontContext> options)
            : base(options)
        {

        }
        public DbSet<Jigsaws> Jigsaws { get; set; }
        public DbSet<books> books { get; set; } 
        
    }
}
