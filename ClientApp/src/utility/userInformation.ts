import { login, userManager } from "../auth/userManager";
import type { CustomUser } from "../types/User";
import { API_ENDPOINTS } from "@/lib/api";
import axiosInstance from "@/lib/axios";

// Fetch user info from the OpenIddict userinfo endpoint
export const getUserInfo = async (accessToken: string) => {
  try {
    const response = await axiosInstance.get(
      `${API_ENDPOINTS.AUTH.USER_INFO}`,
      {
        headers: {
          Authorization: `Bearer ${accessToken}`,
        },
      }
    );
    return response.data;
  } catch (err) {
    console.error("Error fetching user info:", err);
    throw err;
  }
};

// Get the user object and additional user info from the OpenIddict server
export const getUser = async (): Promise<CustomUser | null> => {
  const user = await userManager.getUser();
  if (user && user.access_token) {
    if (user.expired) {
      console.log("Access token expired. Redirecting to login...");
      await login(); // Optionally, you can refresh the token or initiate a new login flow
      return null;
    }

    const userInfo = await getUserInfo(user.access_token);

    // Ensure `scopes` is always an array of strings
    const scopes = Array.isArray(user.scope) ? user.scope : user.scope ? user.scope.split(" ") : [];

    // Determine the expired property based on expires_at
    const expired = user.expires_at ? user.expires_at < Date.now() / 1000 : false;

    // Combine user info with the existing user object
    return {
      ...user,
      userInfo,
      expires_in: user.expires_in ?? 3600, // Fallback to default if missing
      scopes, // Ensure `scopes` is an array
      expired, // Add the `expired` property
      toStorageString: user.toStorageString, // Ensure this is available
    };
  }

  return null;
};