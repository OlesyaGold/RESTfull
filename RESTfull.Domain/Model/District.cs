namespace RESTfull.Domain.Model
{
    /// <summary>
    /// Административный район Санкт-Петербурга
    /// Administrative district of Saint Petersburg
    /// </summary>
    public class District
    {
        public int Id { get; set; }

        /// <summary>
        /// Название района на русском
        /// District name in Russian
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Площадь района в квадратных километрах
        /// District area in square kilometers
        /// </summary>
        public double AreaKm2 { get; set; }

        /// <summary>
        /// Год образования района
        /// Year when district was established
        /// </summary>
        public int? EstablishedYear { get; set; }

        /// <summary>
        /// Описание района
        /// District description
        /// </summary>
        public string? Description { get; set; }

        // Navigation properties
        public ICollection<PopulationData> PopulationRecords { get; set; } = new List<PopulationData>();
        public ICollection<DemographicIndicator> DemographicIndicators { get; set; } = new List<DemographicIndicator>();
        public ICollection<AgeGroupData> AgeGroupRecords { get; set; } = new List<AgeGroupData>();
    }
}
