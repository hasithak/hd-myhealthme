import { defineStore } from 'pinia';
import { ref, computed } from 'vue';
import { authService, type LoginPayload, type RegisterPayload, type AuthResultDto } from '../services/authService';

export interface UserProfile {
  userId?: string;
  email?: string;
  firstName?: string;
  lastName?: string;
}

export const useAuthStore = defineStore('auth', () => {
  // State
  const token = ref<string | null>(localStorage.getItem('auth_token'));
  const user = ref<UserProfile | null>(
    localStorage.getItem('auth_user') 
      ? JSON.parse(localStorage.getItem('auth_user')!) 
      : null
  );
  const isLoading = ref<boolean>(false);
  const error = ref<string | null>(null);

  // Getters
  const isAuthenticated = computed(() => !!token.value);

  // Actions
  function setSession(authResult: AuthResultDto) {
    if (authResult.succeeded && authResult.token) {
      token.value = authResult.token;
      user.value = {
        userId: authResult.userId,
        email: authResult.email,
        firstName: authResult.firstName,
        lastName: authResult.lastName,
      };

      localStorage.setItem('auth_token', authResult.token);
      localStorage.setItem('auth_user', JSON.stringify(user.value));
    }
  }

  async function login(credentials: LoginPayload): Promise<boolean> {
    isLoading.value = true;
    error.value = null;
    try {
      const result = await authService.login(credentials);
      if (result.succeeded) {
        setSession(result);
        return true;
      } else {
        error.value = result.errors?.[0] || 'Login failed. Please check your credentials.';
        return false;
      }
    } catch (err: any) {
      console.error('Login error:', err);
      const apiErrors = err.response?.data?.errors;
      error.value = Array.isArray(apiErrors) && apiErrors.length > 0
        ? apiErrors[0]
        : err.response?.data?.title || 'Unable to connect to the backend server.';
      return false;
    } finally {
      isLoading.value = false;
    }
  }

  async function register(userData: RegisterPayload): Promise<boolean> {
    isLoading.value = true;
    error.value = null;
    try {
      const result = await authService.register(userData);
      if (result.succeeded) {
        setSession(result);
        return true;
      } else {
        error.value = result.errors?.[0] || 'Registration failed.';
        return false;
      }
    } catch (err: any) {
      console.error('Registration error:', err);
      const apiErrors = err.response?.data?.errors;
      error.value = Array.isArray(apiErrors) && apiErrors.length > 0
        ? apiErrors[0]
        : err.response?.data?.title || 'Unable to register user. Please try again.';
      return false;
    } finally {
      isLoading.value = false;
    }
  }

  function logout() {
    token.value = null;
    user.value = null;
    error.value = null;
    localStorage.removeItem('auth_token');
    localStorage.removeItem('auth_user');
  }

  return {
    token,
    user,
    isLoading,
    error,
    isAuthenticated,
    login,
    register,
    logout,
  };
});
