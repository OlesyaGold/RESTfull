using Microsoft.EntityFrameworkCore;
using RESTfull.Domain.Model;

namespace RESTfull.Infrastructure.Data
{
    /// <summary>
    /// Database context for Saint Petersburg Demographic Information System
    /// </summary>
    public class Context : DbContext
    {
        public Context(DbContextOptions<Context> options) : base(options)
        {
        }

        // DbSets для демографических данных
        public DbSet<District> Districts { get; set; } = null!;
        public DbSet<PopulationData> PopulationData { get; set; } = null!;
        public DbSet<DemographicIndicator> DemographicIndicators { get; set; } = null!;
        public DbSet<AgeGroupData> AgeGroupData { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Настройка маппинга для District
            modelBuilder.Entity<District>(entity =>
            {
                entity.ToTable("Districts");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.Property(e => e.AreaKm2).IsRequired();
                entity.Property(e => e.Description).HasMaxLength(1000);

                // Индексы
                entity.HasIndex(e => e.Name).IsUnique();
            });

            // Настройка маппинга для PopulationData
            modelBuilder.Entity<PopulationData>(entity =>
            {
                entity.ToTable("PopulationData");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Year).IsRequired();
                entity.Property(e => e.TotalPopulation).IsRequired();

                // Связь с District
                entity.HasOne(e => e.District)
                      .WithMany(d => d.PopulationRecords)
                      .HasForeignKey(e => e.DistrictId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Индексы
                entity.HasIndex(e => e.Year);
                entity.HasIndex(e => new { e.Year, e.DistrictId }).IsUnique();
            });

            // Настройка маппинга для DemographicIndicator
            modelBuilder.Entity<DemographicIndicator>(entity =>
            {
                entity.ToTable("DemographicIndicators");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Year).IsRequired();
                entity.Property(e => e.BirthRate).HasColumnType("decimal(10,2)");
                entity.Property(e => e.DeathRate).HasColumnType("decimal(10,2)");
                entity.Property(e => e.NaturalGrowthRate).HasColumnType("decimal(10,2)");
                entity.Property(e => e.TotalFertilityRate).HasColumnType("decimal(10,2)");
                entity.Property(e => e.LifeExpectancy).HasColumnType("decimal(10,2)");

                // Связь с District
                entity.HasOne(e => e.District)
                      .WithMany(d => d.DemographicIndicators)
                      .HasForeignKey(e => e.DistrictId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Индексы
                entity.HasIndex(e => e.Year);
                entity.HasIndex(e => new { e.Year, e.DistrictId }).IsUnique();
            });

            // Настройка маппинга для AgeGroupData
            modelBuilder.Entity<AgeGroupData>(entity =>
            {
                entity.ToTable("AgeGroupData");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Year).IsRequired();
                entity.Property(e => e.AgeGroup).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Population).IsRequired();
                entity.Property(e => e.Percentage).HasColumnType("decimal(5,2)");

                // Связь с District
                entity.HasOne(e => e.District)
                      .WithMany(d => d.AgeGroupRecords)
                      .HasForeignKey(e => e.DistrictId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Индексы
                entity.HasIndex(e => e.Year);
                entity.HasIndex(e => new { e.Year, e.AgeGroup, e.DistrictId }).IsUnique();
            });
        }
    }
}
