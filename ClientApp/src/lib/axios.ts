import axios from "axios";
import { useStore } from "@/store/appStore";
import { logout } from "@/auth/userManager";

// const getCookie = (name: string): string | null => {
//   const match = document.cookie.match(new RegExp("(^| )" + name + "=([^;]+)"));
//   return match ? decodeURIComponent(match[2]) : null;
// };
const currentHostname = window.location.hostname;
// eslint-disable-next-line @typescript-eslint/no-explicit-any
const baseURL = (window as any).__APP_CONFIG__?.VITE_API_URL.replace("{{localhost}}", currentHostname);
console.log("baseurl->", baseURL)

const axiosInstance = axios.create({
  baseURL: baseURL,
  withCredentials: true,
});

axiosInstance.interceptors.request.use((config) => {
  const { token } = useStore.getState();

  if (token) {
    config.headers.Authorization = `Bearer ${token.token}`;
  } 
  // else {
  //   const token = getCookie('.SharedAuth.Cookie');
  //   config.headers.Authorization = `Bearer ${token}`;
  // }
  return config;
});

// Add response interceptor to handle 401
axiosInstance.interceptors.response.use(
  (response) => response,
  (error) => {
    if (axios.isAxiosError(error) && error.response?.status === 401) {
      console.log("Session expired, logging out...");
      logout();
    }
    return Promise.reject(error);
  }
);


export default axiosInstance;
