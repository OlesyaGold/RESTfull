namespace RESTfull.Domain.Model
{
    /// <summary>
    /// Данные о возрастной структуре населения
    /// Age structure data
    /// </summary>
    public class AgeGroupData
    {
        public int Id { get; set; }

        /// <summary>
        /// Год данных
        /// Data year
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        /// Возрастная группа
        /// Age group category
        /// </summary>
        public string AgeGroup { get; set; } = string.Empty;

        /// <summary>
        /// Численность населения в данной возрастной группе
        /// Population in this age group
        /// </summary>
        public int Population { get; set; }

        /// <summary>
        /// Процент от общей численности населения
        /// Percentage of total population
        /// </summary>
        public decimal Percentage { get; set; }

        /// <summary>
        /// ID района (null для общегородских данных)
        /// District ID (null for city-wide data)
        /// </summary>
        public int? DistrictId { get; set; }

        // Navigation property
        public District? District { get; set; }
    }
}
