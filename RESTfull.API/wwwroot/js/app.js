// SPB Demographics Dashboard - Main Application

const API_BASE_URL = window.location.origin + '/api';

// Chart instances
let populationTrendChart = null;
let ageDistributionChart = null;
let genderDistributionChart = null;

// Initialize application
document.addEventListener('DOMContentLoaded', async () => {
    console.log('📊 Initializing SPB Demographics Dashboard...');

    try {
        await Promise.all([
            loadDistricts(),
            loadPopulationTrend(),
            loadAgeDistribution(),
            loadDemographicIndicators(),
            loadGenderDistribution()
        ]);

        // Setup event listeners
        setupEventListeners();

        console.log('✅ Dashboard loaded successfully');
    } catch (error) {
        console.error('❌ Error initializing dashboard:', error);
        showError('Ошибка загрузки данных. Проверьте, что API сервер запущен.');
    }
});

// Load districts
async function loadDistricts() {
    try {
        const response = await fetch(`${API_BASE_URL}/District`);
        const districts = await response.json();

        const container = document.getElementById('districtsContainer');
        container.innerHTML = '';

        districts.forEach((district, index) => {
            const card = createDistrictCard(district, index);
            container.appendChild(card);
        });

        document.getElementById('districtCount').textContent = `${districts.length} районов`;
    } catch (error) {
        console.error('Error loading districts:', error);
        throw error;
    }
}

// Create district card
function createDistrictCard(district, index) {
    const col = document.createElement('div');
    col.className = 'col-md-6 col-lg-4 fade-in';
    col.style.animationDelay = `${index * 0.1}s`;

    const icons = ['building', 'landmark', 'city', 'university', 'industry', 'ship', 'train', 'bridge', 'monument', 'fort-awesome'];
    const icon = icons[index % icons.length];

    col.innerHTML = `
        <div class="district-card">
            <div class="district-icon">
                <i class="fas fa-${icon}"></i>
            </div>
            <div class="district-name">${district.name}</div>
            <p class="text-muted small mb-3">${district.description || 'Район города'}</p>
            <div class="district-info">
                <div class="district-info-item">
                    <span class="value">${district.areaKm2}</span>
                    <span class="label">км²</span>
                </div>
                <div class="district-info-item">
                    <span class="value">${district.establishedYear || '—'}</span>
                    <span class="label">год</span>
                </div>
            </div>
        </div>
    `;

    return col;
}

// Load population trend
async function loadPopulationTrend() {
    try {
        const response = await fetch(`${API_BASE_URL}/PopulationData/trend/citywide`);
        const data = await response.json();

        // Update total population
        const latest = data[data.length - 1];
        if (latest) {
            document.getElementById('totalPopulation').textContent =
                formatNumber(latest.totalPopulation);
        }

        // Create chart
        const ctx = document.getElementById('populationTrendChart');

        if (populationTrendChart) {
            populationTrendChart.destroy();
        }

        populationTrendChart = new Chart(ctx, {
            type: 'line',
            data: {
                labels: data.map(d => d.year),
                datasets: [{
                    label: 'Общее население',
                    data: data.map(d => d.totalPopulation),
                    borderColor: '#0d6efd',
                    backgroundColor: 'rgba(13, 110, 253, 0.1)',
                    borderWidth: 3,
                    fill: true,
                    tension: 0.4,
                    pointRadius: 5,
                    pointHoverRadius: 7
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: true,
                plugins: {
                    legend: {
                        display: true,
                        position: 'top',
                        labels: {
                            font: { size: 14, weight: 'bold' }
                        }
                    },
                    tooltip: {
                        callbacks: {
                            label: function(context) {
                                return `Население: ${formatNumber(context.parsed.y)}`;
                            }
                        }
                    }
                },
                scales: {
                    y: {
                        beginAtZero: false,
                        ticks: {
                            callback: function(value) {
                                return formatNumber(value);
                            }
                        },
                        grid: {
                            color: 'rgba(0, 0, 0, 0.05)'
                        }
                    },
                    x: {
                        grid: {
                            display: false
                        }
                    }
                }
            }
        });
    } catch (error) {
        console.error('Error loading population trend:', error);
        throw error;
    }
}

// Load age distribution
async function loadAgeDistribution() {
    try {
        const response = await fetch(`${API_BASE_URL}/AgeGroupData/citywide/year/2023`);
        const data = await response.json();

        const ctx = document.getElementById('ageDistributionChart');

        if (ageDistributionChart) {
            ageDistributionChart.destroy();
        }

        const colors = ['#0d6efd', '#6c757d', '#dc3545'];

        ageDistributionChart = new Chart(ctx, {
            type: 'doughnut',
            data: {
                labels: data.map(d => d.ageGroup),
                datasets: [{
                    data: data.map(d => d.population),
                    backgroundColor: colors,
                    borderWidth: 3,
                    borderColor: '#fff'
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: true,
                plugins: {
                    legend: {
                        position: 'bottom',
                        labels: {
                            padding: 20,
                            font: { size: 12 }
                        }
                    },
                    tooltip: {
                        callbacks: {
                            label: function(context) {
                                const label = context.label || '';
                                const value = formatNumber(context.parsed);
                                const dataset = context.dataset.data;
                                const total = dataset.reduce((a, b) => a + b, 0);
                                const percentage = ((context.parsed / total) * 100).toFixed(1);
                                return `${label}: ${value} (${percentage}%)`;
                            }
                        }
                    }
                }
            }
        });
    } catch (error) {
        console.error('Error loading age distribution:', error);
        throw error;
    }
}

// Load demographic indicators
async function loadDemographicIndicators() {
    try {
        const response = await fetch(`${API_BASE_URL}/DemographicIndicator/year/2023`);
        const data = await response.json();

        if (data.length === 0) return;

        const indicator = data[0];
        const container = document.getElementById('demographicIndicators');

        container.innerHTML = `
            <div class="indicator-item">
                <div class="indicator-label">
                    <i class="fas fa-baby"></i>
                    Рождаемость
                </div>
                <div class="indicator-value positive">
                    ${indicator.birthRate ? indicator.birthRate.toFixed(1) : '—'} ‰
                </div>
            </div>
            <div class="indicator-item">
                <div class="indicator-label">
                    <i class="fas fa-cross"></i>
                    Смертность
                </div>
                <div class="indicator-value">
                    ${indicator.deathRate ? indicator.deathRate.toFixed(1) : '—'} ‰
                </div>
            </div>
            <div class="indicator-item">
                <div class="indicator-label">
                    <i class="fas fa-chart-line"></i>
                    Естественный прирост
                </div>
                <div class="indicator-value ${indicator.naturalGrowthRate >= 0 ? 'positive' : 'negative'}">
                    ${indicator.naturalGrowthRate ? (indicator.naturalGrowthRate > 0 ? '+' : '') + indicator.naturalGrowthRate.toFixed(1) : '—'} ‰
                </div>
            </div>
            <div class="indicator-item">
                <div class="indicator-label">
                    <i class="fas fa-exchange-alt"></i>
                    Миграционный баланс
                </div>
                <div class="indicator-value ${indicator.migrationBalance >= 0 ? 'positive' : 'negative'}">
                    ${indicator.migrationBalance ? formatNumber(indicator.migrationBalance) : '—'}
                </div>
            </div>
            <div class="indicator-item">
                <div class="indicator-label">
                    <i class="fas fa-heartbeat"></i>
                    Ожидаемая продолжительность жизни
                </div>
                <div class="indicator-value">
                    ${indicator.lifeExpectancy ? indicator.lifeExpectancy.toFixed(1) : '—'} лет
                </div>
            </div>
            <div class="indicator-item">
                <div class="indicator-label">
                    <i class="fas fa-child"></i>
                    Суммарный коэффициент рождаемости
                </div>
                <div class="indicator-value">
                    ${indicator.totalFertilityRate ? indicator.totalFertilityRate.toFixed(2) : '—'}
                </div>
            </div>
        `;
    } catch (error) {
        console.error('Error loading demographic indicators:', error);
        throw error;
    }
}

// Load gender distribution
async function loadGenderDistribution() {
    try {
        const response = await fetch(`${API_BASE_URL}/PopulationData/trend/citywide`);
        const data = await response.json();

        const ctx = document.getElementById('genderDistributionChart');

        if (genderDistributionChart) {
            genderDistributionChart.destroy();
        }

        genderDistributionChart = new Chart(ctx, {
            type: 'bar',
            data: {
                labels: data.map(d => d.year),
                datasets: [
                    {
                        label: 'Мужчины',
                        data: data.map(d => d.malePopulation),
                        backgroundColor: 'rgba(13, 110, 253, 0.7)',
                        borderColor: '#0d6efd',
                        borderWidth: 2
                    },
                    {
                        label: 'Женщины',
                        data: data.map(d => d.femalePopulation),
                        backgroundColor: 'rgba(220, 53, 69, 0.7)',
                        borderColor: '#dc3545',
                        borderWidth: 2
                    }
                ]
            },
            options: {
                responsive: true,
                maintainAspectRatio: true,
                plugins: {
                    legend: {
                        position: 'top',
                        labels: {
                            font: { size: 14 }
                        }
                    },
                    tooltip: {
                        callbacks: {
                            label: function(context) {
                                return `${context.dataset.label}: ${formatNumber(context.parsed.y)}`;
                            }
                        }
                    }
                },
                scales: {
                    y: {
                        stacked: false,
                        ticks: {
                            callback: function(value) {
                                return formatNumber(value);
                            }
                        },
                        grid: {
                            color: 'rgba(0, 0, 0, 0.05)'
                        }
                    },
                    x: {
                        stacked: false,
                        grid: {
                            display: false
                        }
                    }
                }
            }
        });
    } catch (error) {
        console.error('Error loading gender distribution:', error);
        throw error;
    }
}

// Setup event listeners
function setupEventListeners() {
    const year1Select = document.getElementById('year1Select');
    const year2Select = document.getElementById('year2Select');

    if (year1Select && year2Select) {
        year1Select.addEventListener('change', compareYears);
        year2Select.addEventListener('change', compareYears);

        // Initial comparison
        compareYears();
    }
}

// Compare years
async function compareYears() {
    const year1 = document.getElementById('year1Select').value;
    const year2 = document.getElementById('year2Select').value;

    try {
        const response = await fetch(`${API_BASE_URL}/DemographicIndicator/compare/${year1}/${year2}`);
        const data = await response.json();

        const container = document.getElementById('comparisonResults');

        // API возвращает data1 и data2, каждый из которых является массивом
        const year1Data = data.data1 && data.data1.length > 0 ? data.data1[0] : null;
        const year2Data = data.data2 && data.data2.length > 0 ? data.data2[0] : null;

        if (!year1Data || !year2Data) {
            container.innerHTML = '<p class="text-muted text-center">Данные для сравнения недоступны</p>';
            return;
        }

        container.innerHTML = `
            <div class="comparison-table">
                <div class="comparison-row header">
                    <div>Показатель</div>
                    <div>${year1} г.</div>
                    <div>${year2} г.</div>
                    <div>Изменение</div>
                </div>
                ${createComparisonRow('Рождаемость', year1Data.birthRate, year2Data.birthRate, '‰')}
                ${createComparisonRow('Смертность', year1Data.deathRate, year2Data.deathRate, '‰')}
                ${createComparisonRow('Естественный прирост', year1Data.naturalGrowthRate, year2Data.naturalGrowthRate, '‰')}
                ${createComparisonRow('Миграционный баланс', year1Data.migrationBalance, year2Data.migrationBalance, '')}
                ${createComparisonRow('Продолжительность жизни', year1Data.lifeExpectancy, year2Data.lifeExpectancy, 'лет')}
            </div>
        `;
    } catch (error) {
        console.error('Error comparing years:', error);
    }
}

// Create comparison row
function createComparisonRow(label, value1, value2, unit) {
    const val1 = value1 || 0;
    const val2 = value2 || 0;
    const change = val2 - val1;
    const changePercent = val1 !== 0 ? ((change / val1) * 100).toFixed(1) : 0;
    const isPositive = change >= 0;

    return `
        <div class="comparison-row">
            <div><strong>${label}</strong></div>
            <div class="comparison-value">${formatValue(val1)} ${unit}</div>
            <div class="comparison-value">${formatValue(val2)} ${unit}</div>
            <div class="comparison-change">
                <span class="change-badge ${isPositive ? 'positive' : 'negative'}">
                    <i class="fas fa-${isPositive ? 'arrow-up' : 'arrow-down'}"></i>
                    ${isPositive ? '+' : ''}${formatValue(change)} ${unit}
                    (${isPositive ? '+' : ''}${changePercent}%)
                </span>
            </div>
        </div>
    `;
}

// Utility functions
function formatNumber(num) {
    if (!num) return '0';
    return num.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ' ');
}

function formatValue(val) {
    if (val === null || val === undefined) return '—';
    if (Number.isInteger(val)) return formatNumber(val);
    return val.toFixed(1);
}

function showError(message) {
    console.error(message);
    // Could add a toast notification here
}

// Log API base URL for debugging
console.log('🌐 API Base URL:', API_BASE_URL);
