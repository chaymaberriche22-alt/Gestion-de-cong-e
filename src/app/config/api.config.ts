export const API_CONFIG = {
  baseUrl: 'http://localhost:5000/api',
  endpoints: {
    auth: {
      login: '/auth/login',
      register: '/auth/register'
    },
    employees: '/employees',
    leaveRequests: '/leaverequests',
    dashboard: {
      stats: '/dashboard/stats',
      notifications: '/dashboard/notifications'
    }
  }
};


