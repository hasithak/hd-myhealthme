<script setup lang="ts">
import { ref } from 'vue';
import { useAuthStore } from '../stores/auth';
import { useRouter } from 'vue-router';

const authStore = useAuthStore();
const router = useRouter();

const email = ref('');
const password = ref('');
const showPassword = ref(false);
const localError = ref('');

async function handleSubmit() {
  localError.value = '';

  if (!email.value.trim() || !password.value) {
    localError.value = 'Please enter both email and password.';
    return;
  }

  const success = await authStore.login({
    email: email.value.trim(),
    password: password.value,
  });

  if (success) {
    router.push('/');
  }
}
</script>

<template>
  <div class="auth-container">
    <div class="auth-card">
      <div class="auth-header">
        <h1>Welcome Back</h1>
        <p>Sign in to access your health portal</p>
      </div>

      <!-- Display Server or Client Errors -->
      <div v-if="localError || authStore.error" class="alert alert-danger">
        <span>⚠️</span> {{ localError || authStore.error }}
      </div>

      <form @submit.prevent="handleSubmit">
        <!-- Email Input -->
        <div class="form-group">
          <label for="email" class="form-label">Email Address</label>
          <div class="form-input-wrapper">
            <input
              id="email"
              v-model="email"
              type="email"
              class="form-input"
              placeholder="you@example.com"
              required
              autocomplete="email"
            />
          </div>
        </div>

        <!-- Password Input -->
        <div class="form-group">
          <label for="password" class="form-label">Password</label>
          <div class="form-input-wrapper">
            <input
              id="password"
              v-model="password"
              :type="showPassword ? 'text' : 'password'"
              class="form-input"
              placeholder="••••••••"
              required
              autocomplete="current-password"
            />
            <button
              type="button"
              class="password-toggle"
              @click="showPassword = !showPassword"
            >
              {{ showPassword ? 'Hide' : 'Show' }}
            </button>
          </div>
        </div>

        <!-- Submit Button -->
        <button type="submit" class="btn-primary" :disabled="authStore.isLoading">
          <span v-if="authStore.isLoading" class="spinner"></span>
          <span v-else>Sign In</span>
        </button>
      </form>

      <!-- Footer navigation -->
      <div class="auth-footer">
        Don't have an account?
        <router-link to="/register" class="auth-link">Create Account</router-link>
      </div>
    </div>
  </div>
</template>
