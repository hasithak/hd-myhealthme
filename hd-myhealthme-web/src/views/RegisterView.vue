<script setup lang="ts">
import { ref } from 'vue';
import { useAuthStore } from '../stores/auth';
import { useRouter } from 'vue-router';

const authStore = useAuthStore();
const router = useRouter();

const firstName = ref('');
const lastName = ref('');
const email = ref('');
const password = ref('');
const confirmPassword = ref('');
const showPassword = ref(false);
const localError = ref('');

async function handleSubmit() {
  localError.value = '';

  if (!firstName.value.trim() || !lastName.value.trim() || !email.value.trim() || !password.value) {
    localError.value = 'Please fill out all required fields.';
    return;
  }

  if (password.value.length < 6) {
    localError.value = 'Password must be at least 6 characters long.';
    return;
  }

  if (password.value !== confirmPassword.value) {
    localError.value = 'Passwords do not match.';
    return;
  }

  const success = await authStore.register({
    firstName: firstName.value.trim(),
    lastName: lastName.value.trim(),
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
        <h1>Create Account</h1>
        <p>Join HdMyHealthMe today</p>
      </div>

      <!-- Display Server or Client Errors -->
      <div v-if="localError || authStore.error" class="alert alert-danger">
        <span>⚠️</span> {{ localError || authStore.error }}
      </div>

      <form @submit.prevent="handleSubmit">
        <!-- First & Last Name Grid -->
        <div class="form-row">
          <div class="form-group">
            <label for="firstName" class="form-label">First Name</label>
            <div class="form-input-wrapper">
              <input
                id="firstName"
                v-model="firstName"
                type="text"
                class="form-input"
                placeholder="John"
                required
              />
            </div>
          </div>

          <div class="form-group">
            <label for="lastName" class="form-label">Last Name</label>
            <div class="form-input-wrapper">
              <input
                id="lastName"
                v-model="lastName"
                type="text"
                class="form-input"
                placeholder="Doe"
                required
              />
            </div>
          </div>
        </div>

        <!-- Email Input -->
        <div class="form-group">
          <label for="reg-email" class="form-label">Email Address</label>
          <div class="form-input-wrapper">
            <input
              id="reg-email"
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
          <label for="reg-password" class="form-label">Password</label>
          <div class="form-input-wrapper">
            <input
              id="reg-password"
              v-model="password"
              :type="showPassword ? 'text' : 'password'"
              class="form-input"
              placeholder="••••••••"
              required
              autocomplete="new-password"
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

        <!-- Confirm Password Input -->
        <div class="form-group">
          <label for="confirm-password" class="form-label">Confirm Password</label>
          <div class="form-input-wrapper">
            <input
              id="confirm-password"
              v-model="confirmPassword"
              :type="showPassword ? 'text' : 'password'"
              class="form-input"
              placeholder="••••••••"
              required
              autocomplete="new-password"
            />
          </div>
        </div>

        <!-- Submit Button -->
        <button type="submit" class="btn-primary" :disabled="authStore.isLoading">
          <span v-if="authStore.isLoading" class="spinner"></span>
          <span v-else>Register Account</span>
        </button>
      </form>

      <!-- Footer Link -->
      <div class="auth-footer">
        Already have an account?
        <router-link to="/login" class="auth-link">Sign In</router-link>
      </div>
    </div>
  </div>
</template>
