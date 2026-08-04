import { defineStore } from 'pinia';
import { ref } from 'vue';
import { labReportService, type LabReportDto } from '../services/labReportService';

export const useLabReportStore = defineStore('labReport', () => {
  // State
  const reports = ref<LabReportDto[]>([]);
  const selectedReport = ref<LabReportDto | null>(null);
  const isLoading = ref<boolean>(false);
  const isUploading = ref<boolean>(false);
  const error = ref<string | null>(null);

  // Actions
  async function fetchReports() {
    isLoading.value = true;
    error.value = null;
    try {
      const data = await labReportService.getMyReports();
      reports.value = data;
      // Auto-select the most recent report if available and none currently selected
      if (data.length > 0 && !selectedReport.value) {
        selectedReport.value = data[0];
      }
    } catch (err: any) {
      console.error('Failed to fetch lab reports:', err);
      error.value = err.response?.data?.detail || err.message || 'Failed to load past lab reports.';
    } finally {
      isLoading.value = false;
    }
  }

  async function uploadReport(file: File): Promise<boolean> {
    isUploading.value = true;
    error.value = null;
    try {
      const newReport = await labReportService.processReport(file);
      // Prepend newly uploaded & processed report to top of list
      reports.value.unshift(newReport);
      selectedReport.value = newReport;
      return true;
    } catch (err: any) {
      console.error('Failed to upload lab report:', err);
      error.value = err.response?.data?.detail || err.response?.data?.Title || 'Error processing report with AI.';
      return false;
    } finally {
      isUploading.value = false;
    }
  }

  function selectReport(report: LabReportDto | null) {
    selectedReport.value = report;
  }

  return {
    reports,
    selectedReport,
    isLoading,
    isUploading,
    error,
    fetchReports,
    uploadReport,
    selectReport,
  };
});
