namespace RESTfull.Domain.Model
{
    /// <summary>
    /// Демографические показатели (рождаемость, смертность, миграция)
    /// Demographic indicators (birth rate, death rate, migration)
    /// </summary>
    public class DemographicIndicator
    {
        public int Id { get; set; }

        /// <summary>
        /// Год данных
        /// Data year
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        /// Коэффициент рождаемости (на 1000 человек)
        /// Birth rate (per 1000 population)
        /// </summary>
        public decimal? BirthRate { get; set; }

        /// <summary>
        /// Коэффициент смертности (на 1000 человек)
        /// Death rate (per 1000 population)
        /// </summary>
        public decimal? DeathRate { get; set; }

        /// <summary>
        /// Естественный прирост населения (на 1000 человек)
        /// Natural population growth rate (per 1000 population)
        /// </summary>
        public decimal? NaturalGrowthRate { get; set; }

        /// <summary>
        /// Миграционное сальдо (разница между прибывшими и выбывшими)
        /// Migration balance (difference between arrivals and departures)
        /// </summary>
        public int? MigrationBalance { get; set; }

        /// <summary>
        /// Общий коэффициент фертильности (среднее число детей на женщину)
        /// Total fertility rate (average number of children per woman)
        /// </summary>
        public decimal? TotalFertilityRate { get; set; }

        /// <summary>
        /// Ожидаемая продолжительность жизни при рождении (лет)
        /// Life expectancy at birth (years)
        /// </summary>
        public decimal? LifeExpectancy { get; set; }

        /// <summary>
        /// ID района (null для общегородских данных)
        /// District ID (null for city-wide data)
        /// </summary>
        public int? DistrictId { get; set; }

        // Navigation property
        public District? District { get; set; }
    }
}
