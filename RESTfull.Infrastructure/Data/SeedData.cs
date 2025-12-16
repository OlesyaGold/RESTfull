using RESTfull.Domain.Model;

namespace RESTfull.Infrastructure.Data
{
    /// <summary>
    /// Seed data для демографической базы данных Санкт-Петербурга
    /// </summary>
    public static class SeedData
    {
        public static void Initialize(Context context)
        {
            // Проверяем, есть ли уже данные
            if (context.Districts.Any())
            {
                return; // БД уже заполнена
            }

            // Создание районов Санкт-Петербурга
            var districts = new List<District>
            {
                new District { Name = "Адмиралтейский", AreaKm2 = 13.8, EstablishedYear = 1994, Description = "Центральный исторический район" },
                new District { Name = "Василеостровский", AreaKm2 = 14.6, EstablishedYear = 1917, Description = "Васильевский остров" },
                new District { Name = "Выборгский", AreaKm2 = 115.3, EstablishedYear = 1936, Description = "Северный промышленный район" },
                new District { Name = "Калининский", AreaKm2 = 40.2, EstablishedYear = 1936, Description = "Восточный район" },
                new District { Name = "Кировский", AreaKm2 = 48.0, EstablishedYear = 1936, Description = "Южный промышленный район" },
                new District { Name = "Красногвардейский", AreaKm2 = 56.6, EstablishedYear = 1973, Description = "Северо-восточный район" },
                new District { Name = "Московский", AreaKm2 = 73.4, EstablishedYear = 1919, Description = "Южный район возле аэропорта Пулково" },
                new District { Name = "Невский", AreaKm2 = 61.8, EstablishedYear = 1917, Description = "Крупнейший по населению район" },
                new District { Name = "Петроградский", AreaKm2 = 24.3, EstablishedYear = 1917, Description = "Петроградская сторона" },
                new District { Name = "Приморский", AreaKm2 = 110.0, EstablishedYear = 1936, Description = "Северный прибрежный район" }
            };

            context.Districts.AddRange(districts);
            context.SaveChanges();

            // Общегородские данные о населении по годам
            var cityPopulation = new List<PopulationData>
            {
                new PopulationData { Year = 1990, TotalPopulation = 5023500, MalePopulation = 2340000, FemalePopulation = 2683500, DistrictId = null },
                new PopulationData { Year = 2000, TotalPopulation = 4661200, MalePopulation = 2150000, FemalePopulation = 2511200, DistrictId = null },
                new PopulationData { Year = 2010, TotalPopulation = 4879000, MalePopulation = 2260000, FemalePopulation = 2619000, DistrictId = null },
                new PopulationData { Year = 2015, TotalPopulation = 5191700, MalePopulation = 2415000, FemalePopulation = 2776700, DistrictId = null },
                new PopulationData { Year = 2020, TotalPopulation = 5398000, MalePopulation = 2512000, FemalePopulation = 2886000, DistrictId = null },
                new PopulationData { Year = 2023, TotalPopulation = 5601900, MalePopulation = 2605000, FemalePopulation = 2996900, DistrictId = null }
            };

            context.PopulationData.AddRange(cityPopulation);

            // Данные по районам (2023 год)
            var districtPopulation = new List<PopulationData>
            {
                new PopulationData { Year = 2023, TotalPopulation = 158000, MalePopulation = 72000, FemalePopulation = 86000, PopulationDensity = 11449, DistrictId = districts[0].Id },
                new PopulationData { Year = 2023, TotalPopulation = 205000, MalePopulation = 94000, FemalePopulation = 111000, PopulationDensity = 14041, DistrictId = districts[1].Id },
                new PopulationData { Year = 2023, TotalPopulation = 520000, MalePopulation = 242000, FemalePopulation = 278000, PopulationDensity = 4509, DistrictId = districts[2].Id },
                new PopulationData { Year = 2023, TotalPopulation = 548000, MalePopulation = 255000, FemalePopulation = 293000, PopulationDensity = 13632, DistrictId = districts[3].Id },
                new PopulationData { Year = 2023, TotalPopulation = 340000, MalePopulation = 158000, FemalePopulation = 182000, PopulationDensity = 7083, DistrictId = districts[4].Id },
                new PopulationData { Year = 2023, TotalPopulation = 362000, MalePopulation = 169000, FemalePopulation = 193000, PopulationDensity = 6395, DistrictId = districts[5].Id },
                new PopulationData { Year = 2023, TotalPopulation = 380000, MalePopulation = 177000, FemalePopulation = 203000, PopulationDensity = 5177, DistrictId = districts[6].Id },
                new PopulationData { Year = 2023, TotalPopulation = 557000, MalePopulation = 259000, FemalePopulation = 298000, PopulationDensity = 9013, DistrictId = districts[7].Id },
                new PopulationData { Year = 2023, TotalPopulation = 144000, MalePopulation = 66000, FemalePopulation = 78000, PopulationDensity = 5926, DistrictId = districts[8].Id },
                new PopulationData { Year = 2023, TotalPopulation = 610000, MalePopulation = 284000, FemalePopulation = 326000, PopulationDensity = 5545, DistrictId = districts[9].Id }
            };

            context.PopulationData.AddRange(districtPopulation);

            // Демографические показатели (общегородские)
            var demographicIndicators = new List<DemographicIndicator>
            {
                new DemographicIndicator { Year = 1990, BirthRate = 10.2m, DeathRate = 12.1m, NaturalGrowthRate = -1.9m, MigrationBalance = 8000, TotalFertilityRate = 1.45m, LifeExpectancy = 69.5m, DistrictId = null },
                new DemographicIndicator { Year = 2000, BirthRate = 7.5m, DeathRate = 17.6m, NaturalGrowthRate = -10.1m, MigrationBalance = 15000, TotalFertilityRate = 0.98m, LifeExpectancy = 67.8m, DistrictId = null },
                new DemographicIndicator { Year = 2010, BirthRate = 11.4m, DeathRate = 14.2m, NaturalGrowthRate = -2.8m, MigrationBalance = 35000, TotalFertilityRate = 1.35m, LifeExpectancy = 71.2m, DistrictId = null },
                new DemographicIndicator { Year = 2015, BirthRate = 12.9m, DeathRate = 13.2m, NaturalGrowthRate = -0.3m, MigrationBalance = 45000, TotalFertilityRate = 1.52m, LifeExpectancy = 73.4m, DistrictId = null },
                new DemographicIndicator { Year = 2020, BirthRate = 10.3m, DeathRate = 15.8m, NaturalGrowthRate = -5.5m, MigrationBalance = 28000, TotalFertilityRate = 1.28m, LifeExpectancy = 74.1m, DistrictId = null },
                new DemographicIndicator { Year = 2023, BirthRate = 9.8m, DeathRate = 14.5m, NaturalGrowthRate = -4.7m, MigrationBalance = 42000, TotalFertilityRate = 1.22m, LifeExpectancy = 75.2m, DistrictId = null }
            };

            context.DemographicIndicators.AddRange(demographicIndicators);

            // Возрастная структура (общегородская, 2023 год)
            var ageGroups = new List<AgeGroupData>
            {
                new AgeGroupData { Year = 2023, AgeGroup = "0-15 лет", Population = 868000, Percentage = 15.5m, DistrictId = null },
                new AgeGroupData { Year = 2023, AgeGroup = "16-64 года", Population = 3697000, Percentage = 66.0m, DistrictId = null },
                new AgeGroupData { Year = 2023, AgeGroup = "65+ лет", Population = 1037000, Percentage = 18.5m, DistrictId = null }
            };

            // Возрастная структура 2010 для сравнения
            var ageGroups2010 = new List<AgeGroupData>
            {
                new AgeGroupData { Year = 2010, AgeGroup = "0-15 лет", Population = 634000, Percentage = 13.0m, DistrictId = null },
                new AgeGroupData { Year = 2010, AgeGroup = "16-64 года", Population = 3489000, Percentage = 71.5m, DistrictId = null },
                new AgeGroupData { Year = 2010, AgeGroup = "65+ лет", Population = 756000, Percentage = 15.5m, DistrictId = null }
            };

            context.AgeGroupData.AddRange(ageGroups);
            context.AgeGroupData.AddRange(ageGroups2010);

            context.SaveChanges();
        }
    }
}
