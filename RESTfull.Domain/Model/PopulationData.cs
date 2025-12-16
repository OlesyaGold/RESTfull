namespace RESTfull.Domain.Model
{
    /// <summary>
    /// Данные о численности населения по годам
    /// Population statistics by year
    /// </summary>
    public class PopulationData
    {
        public int Id { get; set; }

        /// <summary>
        /// Год данных
        /// Data year
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        /// Общая численность населения
        /// Total population
        /// </summary>
        public int TotalPopulation { get; set; }

        /// <summary>
        /// Мужское население
        /// Male population
        /// </summary>
        public int? MalePopulation { get; set; }

        /// <summary>
        /// Женское население
        /// Female population
        /// </summary>
        public int? FemalePopulation { get; set; }

        /// <summary>
        /// Плотность населения (человек/км²)
        /// Population density (people/km²)
        /// </summary>
        public double? PopulationDensity { get; set; }

        /// <summary>
        /// ID района (null для общегородских данных)
        /// District ID (null for city-wide data)
        /// </summary>
        public int? DistrictId { get; set; }

        // Navigation property
        public District? District { get; set; }
    }
}
