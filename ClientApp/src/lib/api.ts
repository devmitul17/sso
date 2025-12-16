// Centralized endpoints grouped by feature
export const API_ENDPOINTS = {
  AUTH: {
    USER_INFO: "/connect/userinfo", // Get logged-in user info
  },

  USER_APP: {
    ADD_OR_UPDATE: "/api/user-app",
    DELETE: (id: number) => `/api/user-app/${id}`,
    LIST: "/api/user-app/list",
  },

  USER_APP_GROUP: {
    ADD_OR_UPDATE: "/api/user-app-group",
    DELETE: (id: number) => `/api/user-app-group/${id}`,
    GET_USER_APP_GROUP_BY_ID: (id: number) => `/api/user-app-group/${id}`,
    LIST: "/api/user-app-group/list",
    GROUP_BY_APP: "api/user-app-group/grouped-by-app",
  },

  EMAIL_TEMPLATE: {
    ADD_OR_UPDATE: "/api/master-data/email-template",
    DELETE: (id: number) => `/api/master-data/email-template?id=${id}`,
    LIST: "/api/master-data/email-template/list",
  },

  USERS: {
    ADD_OR_UPDATE: "/api/user/detail",
    DELETE: (id: string) => `/api/user/detail/${id}`,
    IMPORT: "/api/user/import",
    LIST: "/api/user/list",
    GET_ALL_ROLES: "/api/user/role",
    GET_USER_DETAIL_BY_ID: (id: string) => `/api/user/detail/${id}`,
    USER: {
      INVITATION: "/api/email/invitation"
    }
  },
};
