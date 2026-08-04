import { apiClient } from './api';

export interface LoginPayload {
  email: string;
  password: string;
}

export interface RegisterPayload {
  firstName: string;
  lastName: string;
  email: string;
  password: string;
}

export interface AuthResultDto {
  succeeded: boolean;
  token?: string;
  userId?: string;
  email?: string;
  firstName?: string;
  lastName?: string;
  expiresAt?: string;
  errors?: string[];
}

export const authService = {
  /**
   * Log in user with email and password
   */
  async login(payload: LoginPayload): Promise<AuthResultDto> {
    const response = await apiClient.post<AuthResultDto>('/api/auth/login', payload);
    return response.data;
  },

  /**
   * Register a new user
   */
  async register(payload: RegisterPayload): Promise<AuthResultDto> {
    const response = await apiClient.post<AuthResultDto>('/api/auth/register', payload);
    return response.data;
  }
};
