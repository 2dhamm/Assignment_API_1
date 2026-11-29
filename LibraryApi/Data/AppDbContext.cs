using Microsoft.EntityFrameworkCore;
    using LibraryApi.Models;

    namespace LibraryApi.Data;

    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Author> Authors => Set<Author>();
public DbSet<Book> Books => Set<Book>();
public DbSet<Borrower> Borrowers => Set<Borrower>();
public DbSet<Loan> Loans => Set<Loan>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Author>().ToTable("Authors");
modelBuilder.Entity<Author>().Property(x => x.Name).HasMaxLength(150).IsRequired();
modelBuilder.Entity<Book>().ToTable("Books");
modelBuilder.Entity<Book>().Property(x => x.Title).HasMaxLength(150).IsRequired();
modelBuilder.Entity<Book>().Property(x => x.ISBN).HasMaxLength(320).IsRequired();
modelBuilder.Entity<Borrower>().ToTable("Borrowers");
modelBuilder.Entity<Borrower>().Property(x => x.Name).HasMaxLength(150).IsRequired();
modelBuilder.Entity<Loan>().ToTable("Loans");
modelBuilder.Entity<Book>().HasOne(x => x.Author).WithMany(x => x.Books).HasForeignKey(x => x.AuthorId).OnDelete(DeleteBehavior.Restrict);
modelBuilder.Entity<Loan>().HasKey(x => new { x.BookId, x.BorrowerId });
modelBuilder.Entity<Loan>().HasOne(x => x.Book).WithMany(x => x.Loans).HasForeignKey(x => x.BookId).OnDelete(DeleteBehavior.Cascade);
modelBuilder.Entity<Loan>().HasOne(x => x.Borrower).WithMany(x => x.Loans).HasForeignKey(x => x.BorrowerId).OnDelete(DeleteBehavior.Cascade);
        }
    }
