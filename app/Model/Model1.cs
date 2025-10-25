using app.Model;
using System.Data.Entity;

public partial class Model1 : DbContext
{
    public Model1()
        : base("name=Model1")
    {
        System.Data.Entity.Database.SetInitializer(new CreateDatabaseIfNotExists<Model1>());
    }

    public virtual DbSet<Account> Accounts { get; set; }
    public virtual DbSet<Question> Questions { get; set; }
    public virtual DbSet<RankMulti> RankMultis { get; set; }
    public virtual DbSet<RankSingle> RankSingles { get; set; }

    protected override void OnModelCreating(DbModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>()
            .Property(a => a.Password)
            .IsRequired()
            .HasMaxLength(256); // Đã sửa trong Account.cs

        modelBuilder.Entity<Question>()
            .Property(q => q.Answer)
            .HasMaxLength(50);

        modelBuilder.Entity<Question>()
            .Property(q => q.Mode)
            .HasMaxLength(50); // Cập nhật độ dài Mode

        modelBuilder.Entity<RankMulti>()
            .Property(r => r.Winner)
            .HasMaxLength(50);

        modelBuilder.Entity<RankSingle>()
            .Property(r => r.Mode)
            .HasMaxLength(10);
    }
}