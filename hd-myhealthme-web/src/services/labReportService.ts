import { apiClient } from './api';

export interface LabTestItemDto {
  id?: string;
  testName: string;
  value: string;
  unit?: string;
  referenceRange?: string;
  flag?: string; // 'Normal', 'High', 'Low', 'Abnormal'
}

export interface LabReportDto {
  id: string;
  fileName: string;
  patientName?: string;
  reportDate?: string;
  laboratoryName?: string;
  createdAt: string;
  userId: string;
  summaryNote?: string;
  testResults: LabTestItemDto[];
}

export const labReportService = {
  /**
   * Get all past lab reports for the authenticated user.
   * Endpoint: GET /api/labreports
   */
  async getMyReports(): Promise<LabReportDto[]> {
    const response = await apiClient.get<LabReportDto[]>('/api/labreports');
    return response.data;
  },

  /**
   * Get a single lab report by ID.
   * Endpoint: GET /api/labreports/{id}
   */
  async getReportById(id: string): Promise<LabReportDto> {
    const response = await apiClient.get<LabReportDto>(`/api/labreports/${id}`);
    return response.data;
  },

  /**
   * Upload a lab report file (PDF or Image) to be processed by Gemini AI.
   * Endpoint: POST /api/labreports/process
   * Send multipart/form-data with key 'file'
   */
  async processReport(file: File): Promise<LabReportDto> {
    const formData = new FormData();
    formData.append('file', file);

    const response = await apiClient.post<LabReportDto>('/api/labreports/process', formData);
    return response.data;
  },
};
