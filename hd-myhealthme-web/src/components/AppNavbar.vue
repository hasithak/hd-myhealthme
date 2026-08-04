<script setup lang="ts">
import { useAuthStore } from '../stores/auth';
import { useRouter } from 'vue-router';

const authStore = useAuthStore();
const router = useRouter();

function handleLogout() {
  authStore.logout();
  router.push('/login');
}
</script>

<template>
  <header class="navbar">
    <div class="navbar-container">
      <router-link to="/" class="brand">
        <span class="brand-icon">💚</span>
        <span class="brand-name">HdMyHealthMe</span>
      </router-link>

      <nav class="nav-actions">
        <template v-if="authStore.isAuthenticated">
          <span class="user-greeting">
            Hello, <strong>{{ authStore.user?.firstName || 'User' }}</strong>
          </span>
          <button @click="handleLogout" class="btn-logout">
            Sign Out
          </button>
        </template>
        <template v-else>
          <router-link to="/login" class="nav-link">Sign In</router-link>
          <router-link to="/register" class="nav-link nav-link-btn">Create Account</router-link>
        </template>
      </nav>
    </div>
  </header>
</template>

<style scoped>
.navbar {
  background: rgba(15, 23, 42, 0.8);
  backdrop-filter: blur(12px);
  -webkit-backdrop-filter: blur(12px);
  border-bottom: 1px solid rgba(255, 255, 255, 0.1);
  position: sticky;
  top: 0;
  z-index: 100;
  padding: 0.85rem 1.5rem;
}

.navbar-container {
  max-width: 1100px;
  margin: 0 auto;
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.brand {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  text-decoration: none;
  font-weight: 700;
  font-size: 1.2rem;
  color: #fff;
}

.brand-icon {
  font-size: 1.4rem;
}

.brand-name {
  background: linear-gradient(135deg, #38bdf8 0%, #8b5cf6 100%);
  -webkit-background-clip: text;
  -webkit-text-fill-color: transparent;
}

.nav-actions {
  display: flex;
  align-items: center;
  gap: 1.25rem;
}

.user-greeting {
  font-size: 0.9rem;
  color: #cbd5e1;
}

.nav-link {
  color: #94a3b8;
  text-decoration: none;
  font-size: 0.9rem;
  font-weight: 500;
  transition: color 0.2s;
}

.nav-link:hover {
  color: #fff;
}

.nav-link-btn {
  background: rgba(56, 189, 248, 0.1);
  color: #38bdf8;
  padding: 0.4rem 0.9rem;
  border-radius: 6px;
  border: 1px solid rgba(56, 189, 248, 0.3);
}

.nav-link-btn:hover {
  background: rgba(56, 189, 248, 0.2);
  color: #fff;
}

.btn-logout {
  background: rgba(239, 68, 68, 0.15);
  color: #fca5a5;
  border: 1px solid rgba(239, 68, 68, 0.3);
  padding: 0.4rem 0.9rem;
  border-radius: 6px;
  font-size: 0.85rem;
  font-weight: 500;
  cursor: pointer;
  transition: all 0.2s ease;
}

.btn-logout:hover {
  background: rgba(239, 68, 68, 0.3);
  color: #fff;
}
</style>
