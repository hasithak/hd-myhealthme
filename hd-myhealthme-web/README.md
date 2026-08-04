# HD MyHealthMe Web

## Introduction

**HD MyHealthMe Web** is the frontend web application for the MyHealthMe healthcare platform, built using **Vue 3**, **TypeScript**, and **Vite**. The application provides an intuitive user interface for patient authentication, multi-step registration, and health management dashboard metrics.

### Key Features
- **User Authentication**: Secure Login & multi-step Registration flows.
- **Protected Routing**: Vue Router navigation guards ensuring route protection based on authentication state.
- **State Management**: Centralized state powered by Pinia.
- **API Integration**: Axios HTTP client configured for backend service interaction.
- **Modern UI & Responsive Design**: Lightweight, performant user experience built with Vue 3 Composition API (`<script setup>`).

### Technology Stack
- **Framework**: Vue 3 (Composition API)
- **Language**: TypeScript
- **Build Tool**: Vite
- **State Management**: Pinia
- **Routing**: Vue Router 4
- **HTTP Client**: Axios

---

## Setup Instructions

Follow these steps to set up the project locally on your machine.

### Prerequisites

Ensure you have the following installed:
- **Node.js**: `v18.x` or higher (LTS recommended)
- **npm**: `v9.x` or higher (comes with Node.js)

### 1. Clone & Navigate to Repository

```bash
git clone <repository-url>
cd hd-myhealthme-web
```

### 2. Install Dependencies

Install the project dependencies using `npm`:

```bash
npm install
```

### 3. Environment Configuration

Copy `.env.example` to create a `.env` file in the root directory:

```bash
cp .env.example .env
```

Or manually create `.env` and set your backend API endpoint URL:

```env
VITE_API_BASE_URL=http://localhost:5027
```

> **Note**: Replace `http://localhost:5027` with your backend server URL if running on a different port or environment.

---

## Running the Application

### Development Server

To start the local development server with hot-module replacement (HMR):

```bash
npm run dev
```

Once started, open your browser and navigate to `http://localhost:5173` (or the URL displayed in your terminal).

### Build for Production

To compile and bundle the application for production deployment:

```bash
npm run build
```

This will run TypeScript type checking (`vue-tsc`) and output compiled production-ready assets into the `dist/` folder.

### Preview Production Build

To locally test the production build from the `dist/` directory:

```bash
npm run preview
```

---

## Project Structure

```text
hd-myhealthme-web/
├── public/              # Static assets
├── src/
│   ├── assets/          # CSS, images, and visual assets
│   ├── components/      # Reusable UI components
│   ├── router/          # Vue Router configurations and navigation guards
│   ├── services/        # API services & HTTP handlers
│   ├── stores/          # Pinia state management stores
│   ├── views/           # Page views (Login, Register, Dashboard)
│   ├── App.vue          # Root component
│   └── main.ts          # Application entry point
├── .env                 # Environment variables configuration (local/private)
├── .env.example         # Template for environment variables
├── index.html           # HTML entry template
├── package.json         # Project scripts & dependencies
├── tsconfig.json        # TypeScript configuration
└── vite.config.ts       # Vite build configuration
```
