<script setup lang="ts">
import { ref } from 'vue';
import { useLabReportStore } from '../stores/labReport';

const labReportStore = useLabReportStore();

const fileInputRef = ref<HTMLInputElement | null>(null);
const isDragOver = ref(false);
const localError = ref<string | null>(null);

function triggerFileInput() {
  fileInputRef.value?.click();
}

function handleFileSelect(event: Event) {
  const target = event.target as HTMLInputElement;
  if (target.files && target.files.length > 0) {
    processAndUploadFile(target.files[0]);
  }
}

function handleDrop(event: DragEvent) {
  isDragOver.value = false;
  if (event.dataTransfer?.files && event.dataTransfer.files.length > 0) {
    processAndUploadFile(event.dataTransfer.files[0]);
  }
}

async function processAndUploadFile(file: File) {
  localError.value = null;

  // Validate File Type (PDF or Images)
  const allowedTypes = ['application/pdf', 'image/png', 'image/jpeg', 'image/jpg', 'image/webp'];
  if (!allowedTypes.includes(file.type)) {
    localError.value = 'Please select a valid PDF document or image file (PNG, JPG, WEBP).';
    return;
  }

  // Validate File Size (e.g., max 10MB)
  if (file.size > 10 * 1024 * 1024) {
    localError.value = 'File size exceeds 10MB limit.';
    return;
  }

  const success = await labReportStore.uploadReport(file);
  if (success) {
    // Clear input value so same file can be re-selected if needed
    if (fileInputRef.value) {
      fileInputRef.value.value = '';
    }
  }
}
</script>

<template>
  <div class="upload-card">
    <div class="upload-header">
      <h3>📄 Upload New Lab Report</h3>
      <p>Upload your PDF or medical image to automatically extract and analyze test results using Gemini AI.</p>
    </div>

    <!-- Dropzone UI -->
    <div
      class="dropzone"
      :class="{ 'drag-over': isDragOver, 'uploading': labReportStore.isUploading }"
      @click="triggerFileInput"
      @dragover.prevent="isDragOver = true"
      @dragleave.prevent="isDragOver = false"
      @drop.prevent="handleDrop"
    >
      <input
        ref="fileInputRef"
        type="file"
        accept="application/pdf, image/png, image/jpeg, image/webp"
        class="hidden-file-input"
        @change="handleFileSelect"
      />

      <div v-if="!labReportStore.isUploading" class="dropzone-content">
        <div class="icon-circle">
          <svg xmlns="http://www.w3.org/2000/svg" width="32" height="32" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
            <path d="M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4"></path>
            <polyline points="17 8 12 3 7 8"></polyline>
            <line x1="12" y1="3" x2="12" y2="15"></line>
          </svg>
        </div>
        <p class="drop-title">Drag & drop your lab report here, or <span class="browse-link">browse</span></p>
        <p class="drop-hint">Supports PDF, PNG, JPG (Max 10MB)</p>
      </div>

      <!-- Uploading / Processing State -->
      <div v-else class="uploading-state">
        <div class="spinner"></div>
        <p class="processing-title">Analyzing report with Gemini AI...</p>
        <p class="processing-sub">Extracting test parameters, values, and reference ranges. Please wait.</p>
      </div>
    </div>

    <!-- Error Messages -->
    <div v-if="localError || labReportStore.error" class="error-banner">
      ⚠️ {{ localError || labReportStore.error }}
    </div>
  </div>
</template>

<style scoped>
.upload-card {
  background: var(--bg-card);
  border: 1px solid var(--border-color);
  border-radius: var(--radius-lg);
  padding: 1.75rem;
  box-shadow: var(--shadow-card);
  margin-bottom: 2rem;
}

.upload-header h3 {
  font-size: 1.25rem;
  font-weight: 600;
  margin-bottom: 0.3rem;
  color: var(--text-main);
}

.upload-header p {
  font-size: 0.9rem;
  color: var(--text-muted);
  margin-bottom: 1.25rem;
}

.dropzone {
  border: 2px dashed rgba(56, 189, 248, 0.3);
  background: rgba(15, 23, 42, 0.4);
  border-radius: var(--radius-md);
  padding: 2.5rem 1.5rem;
  text-align: center;
  cursor: pointer;
  transition: all 0.2s ease-in-out;
  position: relative;
}

.dropzone:hover, .dropzone.drag-over {
  border-color: var(--primary-glow);
  background: rgba(56, 189, 248, 0.08);
}

.dropzone.uploading {
  cursor: wait;
  border-style: solid;
  border-color: rgba(56, 189, 248, 0.4);
}

.hidden-file-input {
  display: none;
}

.icon-circle {
  width: 56px;
  height: 56px;
  border-radius: 50%;
  background: rgba(56, 189, 248, 0.1);
  color: var(--primary-glow);
  display: flex;
  align-items: center;
  justify-content: center;
  margin: 0 auto 1rem;
}

.drop-title {
  font-size: 1rem;
  font-weight: 500;
  color: var(--text-main);
  margin-bottom: 0.4rem;
}

.browse-link {
  color: var(--primary-glow);
  text-decoration: underline;
  font-weight: 600;
}

.drop-hint {
  font-size: 0.8rem;
  color: var(--text-muted);
}

.uploading-state {
  display: flex;
  flex-direction: column;
  align-items: center;
}

.spinner {
  width: 40px;
  height: 40px;
  border: 3px solid rgba(56, 189, 248, 0.2);
  border-top-color: var(--primary-glow);
  border-radius: 50%;
  animation: spin 0.8s linear infinite;
  margin-bottom: 1rem;
}

@keyframes spin {
  to { transform: rotate(360deg); }
}

.processing-title {
  font-weight: 600;
  color: var(--primary-glow);
  margin-bottom: 0.3rem;
}

.processing-sub {
  font-size: 0.85rem;
  color: var(--text-muted);
}

.error-banner {
  margin-top: 1rem;
  padding: 0.75rem 1rem;
  background: rgba(239, 68, 68, 0.15);
  border: 1px solid rgba(239, 68, 68, 0.3);
  border-radius: var(--radius-sm);
  color: #fca5a5;
  font-size: 0.9rem;
}
</style>
