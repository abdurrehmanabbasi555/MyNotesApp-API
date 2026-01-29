using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NotesApp.Models;

namespace NotesApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }
        public DbSet<Notes> Notes { get; set; }
    }
}

// using Microsoft.EntityFrameworkCore;

// namespace YourApp.Data
// {
//     public class AppDbContext : DbContext
//     {
//         // Constructor: tells EF Core how to connect
//         public AppDbContext(DbContextOptions<AppDbContext> options)
//             : base(options)
//         {
//         }

//         // Tables live here (one DbSet = one table)
//         public DbSet<Note> Notes { get; set; }
//     }
// }
