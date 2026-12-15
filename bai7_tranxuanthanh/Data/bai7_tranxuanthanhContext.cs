using bai7_tranxuanthanh.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace bai7_tranxuanthanh.Data
{
    public class bai7_tranxuanthanhContext(DbContextOptions<bai7_tranxuanthanhContext> options)
        : IdentityDbContext(options)
    {
        public DbSet<Genre> Genre { get; set; } = default!;
        public DbSet<Movie> Movie { get; set; } = default!;
    }
}