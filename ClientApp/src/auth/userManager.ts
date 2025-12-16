import { UserManager, WebStorageStateStore, SignoutResponse } from "oidc-client-ts";
import type { CustomUser } from "../types/User";
import { useStore } from "@/store/appStore";

const currentHostname = window.location.hostname;
// eslint-disable-next-line @typescript-eslint/no-explicit-any
const viteApiUrl = (window as any).__APP_CONFIG__?.VITE_API_URL
// eslint-disable-next-line @typescript-eslint/no-explicit-any
const viteClientId = (window as any).__APP_CONFIG__?.VITE_CLIENT_ID
const authority = viteApiUrl?.replace("{{localhost}}", currentHostname);
const clientId = viteClientId?.replace("{{localhost}}", currentHostname);
const localPort = `${window.location.origin}`;


const oidcConfig = {
  authority: authority,
  client_id: clientId,
  redirect_uri: `${localPort}/auth/callback`,
  response_type: "code",
  scope: "openid profile email",
  post_logout_redirect_uri: `${localPort}/auth/logout-callback`,
  userStore: new WebStorageStateStore({ store: window.localStorage }),
};

export const userManager = new UserManager(oidcConfig);

export const login = async (): Promise<void> => {
  await userManager.signinRedirect();
};

export const handleLoginCallback = async (): Promise<CustomUser> => {
  return await userManager.signinRedirectCallback();
};

export const logout = async (): Promise<void> => {
   useStore.getState().clearState();
  await userManager.signoutRedirect();
};

export const handleLogoutCallback = async (): Promise<SignoutResponse> => {
  return await userManager.signoutRedirectCallback();
};

export const getUsers = async (): Promise<CustomUser | null> => {
  return await userManager.getUser();
};