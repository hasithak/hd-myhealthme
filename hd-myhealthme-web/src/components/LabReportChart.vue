<script setup lang="ts">
import { ref, computed, watch } from 'vue';
import { useLabReportStore } from '../stores/labReport';
import {
  Chart as ChartJS,
  CategoryScale,
  LinearScale,
  PointElement,
  LineElement,
  Title,
  Tooltip,
  Legend,
  Filler,
  type ChartData,
  type ChartOptions
} from 'chart.js';
import { Line } from 'vue-chartjs';

// Register Chart.js components required for Line Chart
ChartJS.register(
  CategoryScale,
  LinearScale,
  PointElement,
  LineElement,
  Title,
  Tooltip,
  Legend,
  Filler
);

const labReportStore = useLabReportStore();

// Selected test names for multi-line comparison
const selectedTestNames = ref<string[]>([]);

// Pre-defined color palette for multiple test lines
const COLOR_PALETTE = [
  { border: '#38bdf8', bg: 'rgba(56, 189, 248, 0.15)' }, // Cyan
  { border: '#34d399', bg: 'rgba(52, 211, 153, 0.15)' }, // Emerald
  { border: '#fbbf24', bg: 'rgba(251, 191, 36, 0.15)' }, // Amber
  { border: '#f43f5e', bg: 'rgba(244, 63, 94, 0.15)' },  // Rose
  { border: '#c084fc', bg: 'rgba(192, 132, 252, 0.15)' },// Purple
  { border: '#60a5fa', bg: 'rgba(96, 165, 250, 0.15)' }, // Blue
  { border: '#2dd4bf', bg: 'rgba(45, 212, 191, 0.15)' }, // Teal
  { border: '#fb923c', bg: 'rgba(251, 146, 60, 0.15)' }  // Orange
];

/**
 * Safely extract raw date string from report DTO (prioritizing reportDate over createdAt)
 */
function getReportRawDate(report: any): string {
  if (!report) return '';
  return report.reportDate || report.createdAt || report.createdDate || '';
}

/**
 * Safely parse numeric timestamp for sorting
 */
function getReportTimestamp(report: any): number {
  const dateStr = getReportRawDate(report);
  if (!dateStr) return 0;
  const time = new Date(dateStr).getTime();
  return isNaN(time) ? 0 : time;
}

/**
 * Extract numeric value from test string (e.g., "154.5 mg/dL" -> 154.5, "< 0.05" -> 0.05)
 */
function parseNumericValue(valueStr?: string): number | null {
  if (!valueStr) return null;
  const match = valueStr.match(/[-+]?\d*\.?\d+/);
  if (match) {
    const parsed = parseFloat(match[0]);
    return isNaN(parsed) ? null : parsed;
  }
  return null;
}

/**
 * Format ISO Date for X-Axis labels
 */
function formatDateLabel(report: any, index: number): string {
  const dateStr = getReportRawDate(report);
  let dateFormatted = `Report #${index + 1}`;

  if (dateStr) {
    const date = new Date(dateStr);
    if (!isNaN(date.getTime())) {
      dateFormatted = date.toLocaleDateString(undefined, {
        month: 'short',
        day: 'numeric',
        year: '2-digit'
      });
    }
  }

  // Append short file name or index hint so every report has a distinct X-axis label
  const nameHint = report.fileName ? report.fileName.substring(0, 12) : `R${index + 1}`;
  return `${dateFormatted} (${nameHint})`;
}

/**
 * Vue Computed Property: Returns list of chronologically sorted lab reports (Oldest -> Newest)
 */
const chronologicalReports = computed(() => {
  return [...labReportStore.reports].sort((a, b) => {
    return getReportTimestamp(a) - getReportTimestamp(b);
  });
});

/**
 * Extract canonical core key for medical test name matching
 * (e.g. "TSH (3rd Gen)", "TSH (3rd Generation)", "TSH - Ultra Sensitive" -> "tsh")
 */
function getCanonicalTestKey(testName?: string): string {
  if (!testName) return '';

  let name = testName.trim().toLowerCase();

  // Replace common variant words
  name = name.replace(/\bgeneration\b/g, 'gen');
  name = name.replace(/\bultrasensitive\b/g, 'ultra');
  name = name.replace(/\bultra sensitive\b/g, 'ultra');

  // Remove non-alphanumeric except spaces
  name = name.replace(/[^a-z0-9\s]/g, ' ');

  // Standardize multiple spaces
  name = name.replace(/\s+/g, ' ').trim();

  // Check for common medical acronyms
  const acronymMatch = name.match(/\b(tsh|hba1c|fbs|ppbs|sgot|sgpt|hdl|ldl|vldl|wbc|rbc|hb|t3|t4|ft3|ft4|cbc|crp|esr|vit d|b12)\b/i);
  if (acronymMatch) {
    return acronymMatch[1].toLowerCase();
  }

  // Strip common noisy tail words if core name remains
  const stripped = name
    .replace(/\b(3rd gen|ultra|method|eclia|clia|elisa|serum|plasma|whole blood|total|direct|calculated|automated|fasting|random)\b/g, '')
    .replace(/\s+/g, ' ')
    .trim();

  return stripped || name;
}

/**
 * Smart test matching function supporting exact clean matches and canonical medical aliases
 */
function isTestMatch(testNameInReport?: string, targetTestName?: string): boolean {
  if (!testNameInReport || !targetTestName) return false;

  // 1. Direct clean match
  const cleanA = testNameInReport.trim().toLowerCase().replace(/[\s\-_:()]/g, '');
  const cleanB = targetTestName.trim().toLowerCase().replace(/[\s\-_:()]/g, '');
  if (cleanA === cleanB) return true;

  // 2. Canonical key match
  const keyA = getCanonicalTestKey(testNameInReport);
  const keyB = getCanonicalTestKey(targetTestName);

  return keyA.length > 0 && keyA === keyB;
}

/**
 * Vue Computed Property: Extracts unique test names across all reports, deduplicating aliases
 */
const availableTestNames = computed(() => {
  const testMap = new Map<string, string>(); // Canonical Key -> Representative Display Name
  
  labReportStore.reports.forEach(report => {
    report.testResults?.forEach(test => {
      if (test.testName && test.testName.trim()) {
        const rawName = test.testName.trim();
        const key = getCanonicalTestKey(rawName);
        if (!testMap.has(key)) {
          testMap.set(key, rawName);
        }
      }
    });
  });

  return Array.from(testMap.values()).sort();
});

// Auto-select initial test parameters when reports are loaded
watch(availableTestNames, (newTests) => {
  if (newTests.length > 0 && selectedTestNames.value.length === 0) {
    selectedTestNames.value = newTests.slice(0, Math.min(3, newTests.length));
  }
}, { immediate: true });

function toggleTestSelection(testName: string) {
  const index = selectedTestNames.value.indexOf(testName);
  if (index >= 0) {
    selectedTestNames.value.splice(index, 1);
  } else {
    selectedTestNames.value.push(testName);
  }
}

function selectAllTests() {
  selectedTestNames.value = [...availableTestNames.value];
}

function clearAllTests() {
  selectedTestNames.value = [];
}

/**
 * Helper to get test result for a report and test name
 */
function getTestResultForReport(report: any, testName: string) {
  return report.testResults?.find((t: any) => isTestMatch(t.testName, testName));
}

/**
 * Vue Computed Property: Generates Chart.js data object for reactive multi-line rendering
 */
const chartData = computed<ChartData<'line'>>(() => {
  const labels = chronologicalReports.value.map((report, idx) => formatDateLabel(report, idx));

  const datasets = selectedTestNames.value.map((testName, index) => {
    const color = COLOR_PALETTE[index % COLOR_PALETTE.length];

    // For each report timestamp, find the numerical value of this specific test
    const dataPoints = chronologicalReports.value.map(report => {
      const foundTest = getTestResultForReport(report, testName);
      return foundTest ? parseNumericValue(foundTest.value) : null;
    });

    // Find unit string if available
    let unitLabel = '';
    for (const report of chronologicalReports.value) {
      const found = getTestResultForReport(report, testName);
      if (found?.unit) {
        unitLabel = ` (${found.unit})`;
        break;
      }
    }

    return {
      label: `${testName}${unitLabel}`,
      data: dataPoints,
      borderColor: color.border,
      backgroundColor: color.bg,
      borderWidth: 3,
      pointBackgroundColor: color.border,
      pointBorderColor: '#0f172a',
      pointBorderWidth: 2,
      pointRadius: 6,
      pointHoverRadius: 8,
      tension: 0.35, // Smooth curve
      fill: false,
      spanGaps: true // Connect points across missing reports
    };
  });

  return {
    labels,
    datasets
  };
});

/**
 * Chart.js Options for Dark Theme Aesthetics
 */
const chartOptions = computed<ChartOptions<'line'>>(() => ({
  responsive: true,
  maintainAspectRatio: false,
  plugins: {
    legend: {
      position: 'top',
      labels: {
        color: '#94a3b8',
        font: {
          family: 'Inter, system-ui, sans-serif',
          size: 12,
          weight: 600
        },
        padding: 16,
        usePointStyle: true,
        pointStyle: 'circle'
      }
    },
    tooltip: {
      backgroundColor: '#090d16',
      titleColor: '#38bdf8',
      bodyColor: '#f8fafc',
      borderColor: 'rgba(56, 189, 248, 0.3)',
      borderWidth: 1,
      padding: 12,
      displayColors: true,
      callbacks: {
        title: (tooltipItems) => {
          if (!tooltipItems.length) return '';
          const idx = tooltipItems[0].dataIndex;
          const report = chronologicalReports.value[idx];
          return `${report?.fileName || 'Report'} (${tooltipItems[0].label})`;
        },
        label: (context) => {
          const val = context.raw;
          return `${context.dataset.label}: ${val !== null ? val : 'Not present in this report'}`;
        }
      }
    }
  },
  scales: {
    x: {
      grid: {
        color: 'rgba(255, 255, 255, 0.06)'
      },
      ticks: {
        color: '#94a3b8',
        font: {
          size: 11
        }
      }
    },
    y: {
      grid: {
        color: 'rgba(255, 255, 255, 0.06)'
      },
      ticks: {
        color: '#94a3b8',
        font: {
          size: 11
        }
      }
    }
  }
}));
</script>

<template>
  <div class="chart-card">
    <div class="chart-header">
      <div>
        <h3>📈 Health Parameters Variation Over Time</h3>
        <p>
          Plotting timeline for <strong>{{ chronologicalReports.length }}</strong> uploaded {{ chronologicalReports.length === 1 ? 'report' : 'reports' }}.
          Select test parameters below to compare trends.
        </p>
      </div>

      <!-- Quick Action Controls -->
      <div v-if="availableTestNames.length > 0" class="control-actions">
        <button @click="selectAllTests" class="btn-sm">Select All</button>
        <button @click="clearAllTests" class="btn-sm text-subtle">Clear</button>
      </div>
    </div>

    <!-- Test Selector Chips (Multi-Select) -->
    <div v-if="availableTestNames.length > 0" class="test-selector-wrapper">
      <div class="chips-grid">
        <button
          v-for="testName in availableTestNames"
          :key="testName"
          class="test-chip"
          :class="{ 'chip-active': selectedTestNames.includes(testName) }"
          @click="toggleTestSelection(testName)"
        >
          <span class="chip-checkbox">
            <svg v-if="selectedTestNames.includes(testName)" viewBox="0 0 24 24" width="12" height="12" fill="none" stroke="currentColor" stroke-width="3">
              <polyline points="20 6 9 17 4 12"></polyline>
            </svg>
          </span>
          <span class="chip-label">{{ testName }}</span>
        </button>
      </div>
    </div>

    <!-- Chart Visualization Area -->
    <div class="chart-body">
      <!-- Loading / Empty States -->
      <div v-if="labReportStore.isLoading" class="chart-placeholder">
        <div class="small-spinner"></div>
        <span>Loading chart data...</span>
      </div>

      <div v-else-if="labReportStore.reports.length === 0" class="chart-placeholder">
        <p class="empty-title">No lab reports available yet</p>
        <p class="empty-sub">Upload your lab reports above to generate temporal trend graphs.</p>
      </div>

      <div v-else-if="selectedTestNames.length === 0" class="chart-placeholder">
        <p class="empty-title">No test parameters selected</p>
        <p class="empty-sub">Select one or more test parameters from the chips above to plot trends.</p>
      </div>

      <!-- Interactive Line Chart Canvas -->
      <div v-else class="chart-wrapper">
        <Line :data="chartData" :options="chartOptions" />
      </div>
    </div>

    <!-- Report Breakdown Table -->
    <div v-if="chronologicalReports.length > 0 && selectedTestNames.length > 0" class="breakdown-wrapper">
      <h4 class="breakdown-title">📋 Timeline Breakdown Across All {{ chronologicalReports.length }} Reports</h4>
      <div class="table-scroll">
        <table class="breakdown-table">
          <thead>
            <tr>
              <th>Report / File</th>
              <th>Date</th>
              <th v-for="testName in selectedTestNames" :key="testName">
                {{ testName }}
              </th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="(report, idx) in chronologicalReports" :key="report.id || idx">
              <td class="font-medium text-main">{{ report.fileName }}</td>
              <td class="text-muted">{{ formatDateLabel(report, idx) }}</td>
              <td v-for="testName in selectedTestNames" :key="testName">
                <span v-if="getTestResultForReport(report, testName)" class="val-found">
                  {{ getTestResultForReport(report, testName).value }}
                  <small v-if="getTestResultForReport(report, testName).unit">{{ getTestResultForReport(report, testName).unit }}</small>
                </span>
                <span v-else class="val-missing">—</span>
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>
  </div>
</template>

<style scoped>
.chart-card {
  background: var(--bg-card);
  border: 1px solid var(--border-color);
  border-radius: var(--radius-lg);
  padding: 1.75rem;
  box-shadow: var(--shadow-card);
  margin-bottom: 2rem;
}

.chart-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  gap: 1rem;
  margin-bottom: 1.25rem;
}

@media (max-width: 600px) {
  .chart-header {
    flex-direction: column;
  }
}

.chart-header h3 {
  font-size: 1.25rem;
  font-weight: 600;
  color: var(--text-main);
  margin-bottom: 0.3rem;
}

.chart-header p {
  font-size: 0.9rem;
  color: var(--text-muted);
}

.control-actions {
  display: flex;
  gap: 0.5rem;
}

.btn-sm {
  background: rgba(56, 189, 248, 0.15);
  color: var(--primary-glow);
  border: 1px solid rgba(56, 189, 248, 0.3);
  padding: 0.3rem 0.75rem;
  border-radius: var(--radius-sm);
  font-size: 0.8rem;
  font-weight: 600;
  cursor: pointer;
  transition: all 0.2s ease;
}

.btn-sm:hover {
  background: rgba(56, 189, 248, 0.3);
}

.btn-sm.text-subtle {
  background: rgba(255, 255, 255, 0.05);
  color: var(--text-muted);
  border-color: var(--border-color);
}

.btn-sm.text-subtle:hover {
  background: rgba(255, 255, 255, 0.1);
  color: var(--text-main);
}

.test-selector-wrapper {
  margin-bottom: 1.5rem;
  background: rgba(15, 23, 42, 0.4);
  border: 1px solid var(--border-color);
  padding: 1rem;
  border-radius: var(--radius-md);
}

.chips-grid {
  display: flex;
  flex-wrap: wrap;
  gap: 0.5rem;
  max-height: 140px;
  overflow-y: auto;
}

.test-chip {
  background: rgba(30, 41, 59, 0.6);
  border: 1px solid var(--border-color);
  color: var(--text-muted);
  padding: 0.35rem 0.75rem;
  border-radius: 20px;
  font-size: 0.825rem;
  font-weight: 500;
  display: flex;
  align-items: center;
  gap: 0.4rem;
  cursor: pointer;
  transition: all 0.2s ease;
  user-select: none;
}

.test-chip:hover {
  border-color: rgba(56, 189, 248, 0.4);
  color: var(--text-main);
}

.test-chip.chip-active {
  background: rgba(56, 189, 248, 0.15);
  border-color: var(--primary-glow);
  color: var(--primary-glow);
  font-weight: 600;
}

.chip-checkbox {
  width: 14px;
  height: 14px;
  border-radius: 3px;
  border: 1px solid var(--border-color);
  display: flex;
  align-items: center;
  justify-content: center;
  background: rgba(0, 0, 0, 0.2);
}

.chip-active .chip-checkbox {
  border-color: var(--primary-glow);
  background: var(--primary-glow);
  color: #0f172a;
}

.chart-body {
  position: relative;
  min-height: 320px;
}

.chart-wrapper {
  position: relative;
  height: 340px;
  width: 100%;
}

.chart-placeholder {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  height: 280px;
  background: rgba(15, 23, 42, 0.3);
  border: 1px dashed var(--border-color);
  border-radius: var(--radius-md);
  color: var(--text-muted);
  text-align: center;
  padding: 2rem;
}

.empty-title {
  font-weight: 600;
  font-size: 1.05rem;
  color: var(--text-main);
  margin-bottom: 0.3rem;
}

.empty-sub {
  font-size: 0.85rem;
}

.small-spinner {
  width: 24px;
  height: 24px;
  border: 2px solid rgba(56, 189, 248, 0.2);
  border-top-color: var(--primary-glow);
  border-radius: 50%;
  animation: spin 0.8s linear infinite;
  margin-bottom: 0.75rem;
}

@keyframes spin {
  to { transform: rotate(360deg); }
}

/* Timeline Breakdown Table */
.breakdown-wrapper {
  margin-top: 1.75rem;
  padding-top: 1.25rem;
  border-top: 1px solid var(--border-color);
}

.breakdown-title {
  font-size: 0.95rem;
  font-weight: 600;
  color: var(--text-main);
  margin-bottom: 0.85rem;
}

.table-scroll {
  overflow-x: auto;
}

.breakdown-table {
  width: 100%;
  border-collapse: collapse;
  text-align: left;
  font-size: 0.85rem;
}

.breakdown-table th {
  background: rgba(15, 23, 42, 0.6);
  color: var(--text-muted);
  padding: 0.6rem 0.85rem;
  border-bottom: 1px solid var(--border-color);
  font-weight: 600;
  text-transform: uppercase;
  font-size: 0.75rem;
  letter-spacing: 0.04em;
}

.breakdown-table td {
  padding: 0.65rem 0.85rem;
  border-bottom: 1px solid rgba(255, 255, 255, 0.04);
}

.text-main {
  color: var(--text-main);
}

.font-medium {
  font-weight: 500;
}

.text-muted {
  color: var(--text-muted);
}

.val-found {
  color: var(--primary-glow);
  font-weight: 600;
}

.val-found small {
  color: var(--text-muted);
  font-weight: 400;
  margin-left: 0.2rem;
}

.val-missing {
  color: rgba(255, 255, 255, 0.2);
}
</style>
