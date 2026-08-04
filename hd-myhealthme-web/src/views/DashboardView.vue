<script setup lang="ts">
import { onMounted } from 'vue';
import { useAuthStore } from '../stores/auth';
import { useLabReportStore } from '../stores/labReport';
import { useRouter } from 'vue-router';
import LabReportUpload from '../components/LabReportUpload.vue';
import LabReportChart from '../components/LabReportChart.vue';
import LabReportList from '../components/LabReportList.vue';

const authStore = useAuthStore();
const labReportStore = useLabReportStore();
const router = useRouter();

// Vue Lifecycle Hook: Automatically fetch lab reports when Dashboard is loaded/mounted
onMounted(() => {
  if (authStore.isAuthenticated) {
    labReportStore.fetchReports();
  }
});

function handleLogout() {
  authStore.logout();
  router.push('/login');
}
</script>

<template>
  <div class="dashboard-container">
    <!-- Top Welcome Banner -->
    <div class="welcome-card">
      <div class="welcome-header">
        <div>
          <div class="user-badge">Authenticated Session</div>
          <h1>Welcome back, {{ authStore.user?.firstName || 'User' }} {{ authStore.user?.lastName || '' }}! 👋</h1>
          <p class="subtitle">Manage your lab reports and view AI-extracted health parameter trends.</p>
        </div>
        <button @click="handleLogout" class="btn-logout">
          Sign Out
        </button>
      </div>
    </div>

    <!-- Lab Report File Upload Component -->
    <LabReportUpload />

    <!-- Health Parameters Variation Trend Chart -->
    <LabReportChart />

    <!-- Lab Reports List & Test Parameter View Component -->
    <LabReportList />
  </div>
</template>

<style scoped>
.dashboard-container {
  max-width: 1100px;
  margin: 2rem auto;
  padding: 0 1.5rem;
}

.welcome-card {
  background: var(--bg-card);
  backdrop-filter: blur(16px);
  -webkit-backdrop-filter: blur(16px);
  border: 1px solid var(--border-color);
  border-radius: var(--radius-lg);
  padding: 1.75rem 2rem;
  box-shadow: var(--shadow-card);
  margin-bottom: 2rem;
}

.welcome-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  gap: 1rem;
}

@media (max-width: 600px) {
  .welcome-header {
    flex-direction: column;
  }
}

.user-badge {
  display: inline-block;
  background: var(--success-bg);
  color: #6ee7b7;
  border: 1px solid rgba(16, 185, 129, 0.3);
  padding: 0.25rem 0.75rem;
  border-radius: 50px;
  font-size: 0.75rem;
  font-weight: 600;
  margin-bottom: 0.75rem;
}

h1 {
  font-size: 1.75rem;
  font-weight: 700;
  margin-bottom: 0.3rem;
  color: var(--text-main);
}

.subtitle {
  color: var(--text-muted);
  font-size: 0.95rem;
}

.btn-logout {
  background: rgba(239, 68, 68, 0.15);
  color: #fca5a5;
  border: 1px solid rgba(239, 68, 68, 0.3);
  padding: 0.6rem 1.25rem;
  border-radius: var(--radius-sm);
  font-size: 0.9rem;
  font-weight: 600;
  cursor: pointer;
  white-space: nowrap;
  transition: all 0.2s ease;
}

.btn-logout:hover {
  background: rgba(239, 68, 68, 0.3);
  color: #fff;
}
</style>
