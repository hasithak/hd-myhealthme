<script setup lang="ts">
import { useLabReportStore } from '../stores/labReport';

const labReportStore = useLabReportStore();

function formatDate(dateInput: any): string {
  if (!dateInput) return 'N/A';
  const dateString = typeof dateInput === 'string'
    ? dateInput
    : dateInput.createdAt || dateInput.reportDate || dateInput.createdDate || '';
  if (!dateString) return 'N/A';
  const date = new Date(dateString);
  if (isNaN(date.getTime())) return 'N/A';
  return date.toLocaleDateString(undefined, {
    year: 'numeric',
    month: 'short',
    day: 'numeric',
    hour: '2-digit',
    minute: '2-digit',
  });
}

function getFlagBadgeClass(flag?: string): string {
  if (!flag) return 'badge-normal';
  const normalized = flag.toLowerCase();
  if (normalized.includes('high')) return 'badge-high';
  if (normalized.includes('low')) return 'badge-low';
  if (normalized.includes('abnormal')) return 'badge-abnormal';
  return 'badge-normal';
}
</script>

<template>
  <div class="reports-container">
    <div class="section-title">
      <h3>📊 Past Lab Reports</h3>
      <span v-if="labReportStore.reports.length > 0" class="count-badge">
        {{ labReportStore.reports.length }} {{ labReportStore.reports.length === 1 ? 'Report' : 'Reports' }}
      </span>
    </div>

    <!-- Loading state -->
    <div v-if="labReportStore.isLoading" class="loading-box">
      <div class="small-spinner"></div>
      <span>Loading past lab reports...</span>
    </div>

    <!-- Empty state -->
    <div v-else-if="labReportStore.reports.length === 0" class="empty-box">
      <p class="empty-title">No lab reports found</p>
      <p class="empty-sub">Upload your first report above to extract health parameters automatically.</p>
    </div>

    <!-- Reports & Details layout -->
    <div v-else class="reports-grid">
      <!-- Left sidebar / Cards list -->
      <div class="reports-list">
        <div
          v-for="report in labReportStore.reports"
          :key="report.id"
          class="report-card"
          :class="{ 'active': labReportStore.selectedReport?.id === report.id }"
          @click="labReportStore.selectReport(report)"
        >
          <div class="card-icon">📄</div>
          <div class="card-info">
            <h4 class="file-name" :title="report.fileName">{{ report.fileName }}</h4>
            <span class="file-date">{{ formatDate(report) }}</span>
          </div>
          <div class="card-meta">
            <span class="test-count">{{ report.testResults?.length || 0 }} tests</span>
          </div>
        </div>
      </div>

      <!-- Right panel / Selected Report details -->
      <div v-if="labReportStore.selectedReport" class="report-detail-panel">
        <div class="panel-header">
          <div>
            <h3 class="panel-title">{{ labReportStore.selectedReport.fileName }}</h3>
            <p class="panel-subtitle">Uploaded on {{ formatDate(labReportStore.selectedReport) }}</p>
          </div>
        </div>

        <div v-if="labReportStore.selectedReport.summaryNote" class="summary-box">
          <strong>AI Summary Note:</strong> {{ labReportStore.selectedReport.summaryNote }}
        </div>

        <!-- Extracted Test items table -->
        <div class="table-wrapper">
          <table class="test-table">
            <thead>
              <tr>
                <th>Test Parameter</th>
                <th>Result Value</th>
                <th>Reference Range</th>
                <th>Status / Flag</th>
              </tr>
            </thead>
            <tbody>
              <tr
                v-for="(test, index) in labReportStore.selectedReport.testResults"
                :key="test.id || index"
              >
                <td class="font-medium">{{ test.testName }}</td>
                <td class="font-bold">
                  {{ test.value }} <span class="unit-text" v-if="test.unit">{{ test.unit }}</span>
                </td>
                <td class="text-muted">{{ test.referenceRange || 'N/A' }}</td>
                <td>
                  <span class="flag-badge" :class="getFlagBadgeClass(test.flag)">
                    {{ test.flag || 'Normal' }}
                  </span>
                </td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.reports-container {
  margin-top: 1rem;
}

.section-title {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  margin-bottom: 1.25rem;
}

.section-title h3 {
  font-size: 1.25rem;
  font-weight: 600;
}

.count-badge {
  background: rgba(56, 189, 248, 0.15);
  color: var(--primary-glow);
  border: 1px solid rgba(56, 189, 248, 0.3);
  padding: 0.25rem 0.6rem;
  border-radius: 20px;
  font-size: 0.8rem;
  font-weight: 600;
}

.loading-box, .empty-box {
  background: var(--bg-card);
  border: 1px solid var(--border-color);
  border-radius: var(--radius-md);
  padding: 2.5rem;
  text-align: center;
  color: var(--text-muted);
}

.loading-box {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 0.75rem;
}

.small-spinner {
  width: 20px;
  height: 20px;
  border: 2px solid rgba(56, 189, 248, 0.2);
  border-top-color: var(--primary-glow);
  border-radius: 50%;
  animation: spin 0.8s linear infinite;
}

@keyframes spin {
  to { transform: rotate(360deg); }
}

.empty-title {
  font-weight: 600;
  font-size: 1.1rem;
  color: var(--text-main);
  margin-bottom: 0.4rem;
}

.empty-sub {
  font-size: 0.9rem;
}

.reports-grid {
  display: grid;
  grid-template-columns: 320px 1fr;
  gap: 1.5rem;
  align-items: start;
}

@media (max-width: 900px) {
  .reports-grid {
    grid-template-columns: 1fr;
  }
}

.reports-list {
  display: flex;
  flex-direction: column;
  gap: 0.75rem;
}

.report-card {
  background: var(--bg-card);
  border: 1px solid var(--border-color);
  border-radius: var(--radius-md);
  padding: 1rem;
  display: flex;
  align-items: center;
  gap: 0.75rem;
  cursor: pointer;
  transition: all 0.2s ease;
}

.report-card:hover {
  border-color: rgba(56, 189, 248, 0.4);
  background: rgba(30, 41, 59, 0.7);
}

.report-card.active {
  border-color: var(--primary-glow);
  background: rgba(56, 189, 248, 0.1);
  box-shadow: 0 0 12px rgba(56, 189, 248, 0.15);
}

.card-icon {
  font-size: 1.5rem;
}

.card-info {
  flex: 1;
  min-width: 0;
}

.file-name {
  font-size: 0.9rem;
  font-weight: 600;
  color: var(--text-main);
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;

}

.file-date {
  font-size: 0.75rem;
  color: var(--text-muted);
}

.test-count {
  font-size: 0.75rem;
  color: var(--primary-glow);
  background: rgba(56, 189, 248, 0.1);
  padding: 0.2rem 0.5rem;
  border-radius: 4px;
}

.report-detail-panel {
  background: var(--bg-card);
  border: 1px solid var(--border-color);
  border-radius: var(--radius-md);
  padding: 1.5rem;
}

.panel-header {
  margin-bottom: 1.25rem;
  padding-bottom: 1rem;
  border-bottom: 1px solid var(--border-color);
}

.panel-title {
  font-size: 1.2rem;
  font-weight: 600;
  color: var(--text-main);
}

.panel-subtitle {
  font-size: 0.85rem;
  color: var(--text-muted);
}

.summary-box {
  background: rgba(56, 189, 248, 0.08);
  border-left: 3px solid var(--primary-glow);
  padding: 0.75rem 1rem;
  border-radius: 0 var(--radius-sm) var(--radius-sm) 0;
  font-size: 0.9rem;
  color: var(--text-main);
  margin-bottom: 1.25rem;
}

.table-wrapper {
  overflow-x: auto;
}

.test-table {
  width: 100%;
  border-collapse: collapse;
  text-align: left;
  font-size: 0.9rem;
}

.test-table th {
  padding: 0.75rem 1rem;
  background: rgba(15, 23, 42, 0.6);
  color: var(--text-muted);
  font-weight: 600;
  font-size: 0.8rem;
  text-transform: uppercase;
  letter-spacing: 0.05em;
  border-bottom: 1px solid var(--border-color);
}

.test-table td {
  padding: 0.85rem 1rem;
  border-bottom: 1px solid rgba(255, 255, 255, 0.05);
}

.font-medium {
  font-weight: 500;
}

.font-bold {
  font-weight: 700;
}

.unit-text {
  font-weight: 400;
  font-size: 0.8rem;
  color: var(--text-muted);
  margin-left: 0.2rem;
}

.text-muted {
  color: var(--text-muted);
}

.flag-badge {
  display: inline-block;
  padding: 0.2rem 0.6rem;
  border-radius: 50px;
  font-size: 0.75rem;
  font-weight: 600;
  text-transform: uppercase;
}

.badge-normal {
  background: rgba(16, 185, 129, 0.15);
  color: #6ee7b7;
  border: 1px solid rgba(16, 185, 129, 0.3);
}

.badge-high {
  background: rgba(239, 68, 68, 0.15);
  color: #fca5a5;
  border: 1px solid rgba(239, 68, 68, 0.3);
}

.badge-low {
  background: rgba(245, 158, 11, 0.15);
  color: #fde68a;
  border: 1px solid rgba(245, 158, 11, 0.3);
}

.badge-abnormal {
  background: rgba(236, 72, 153, 0.15);
  color: #fbcfe8;
  border: 1px solid rgba(236, 72, 153, 0.3);
}
</style>
