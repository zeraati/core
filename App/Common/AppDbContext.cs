namespace App;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options): base(options) { }

    protected override void ConfigureConventions(ModelConfigurationBuilder builder)
    {
        builder.Properties<string>().HaveMaxLength(500);
        builder.Properties<Enum>().HaveConversion<string>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        modelBuilder.Entity<ApplicationLog>();

        // logging
        //var userType = modelBuilder.Model.FindEntityType(typeof(User));
        //var nameProp = userType?.FindProperty(nameof(Feature.User.Name));
        //var finalMax = nameProp?.GetMaxLength();
        //Console.WriteLine($"User.Name MaxLength = {finalMax}");
    }
}
