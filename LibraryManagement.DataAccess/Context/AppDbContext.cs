using LibraryManagement.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.DataAccess.Context
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<User> Users { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Category> Categories { get; set; } 
        public DbSet<BorrowRecord> BorrowRecords { get; set; } 
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            //one cat - > many books
            modelBuilder.Entity<Book>()
                   .HasOne(a=>a.Category)
                  .WithMany(a=>a.Books)
                   .HasForeignKey(a=>a.CategoryId)
                   .OnDelete(DeleteBehavior.Restrict);
            //one book - > many book records
            modelBuilder.Entity<BorrowRecord>()
                 .HasOne(a => a.Book)
                 .WithMany(a => a.BorrowRecords)
                 .HasForeignKey(a=>a.BookId)
                 .OnDelete(DeleteBehavior.Restrict);
            //one user - > many book records
            modelBuilder.Entity<BorrowRecord>()
                 .HasOne(a => a.User)
                 .WithMany(a => a.BorrowRecords)
                 .HasForeignKey(a=>a.UserId)
                 .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<BorrowRecord>()
                .HasKey(a => new {a.BookId , a.UserId});

        }
    }
}
