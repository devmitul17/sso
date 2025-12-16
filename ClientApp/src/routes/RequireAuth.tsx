"use client";
import type { ReactNode } from "react";
import { useEffect } from "react";
import { useAuth } from "../auth/AuthContext";
import { getUser } from "@/utility/userInformation";
import { useStore } from "@/store/appStore";
import Loader from "@/components/common/Loader";
import axiosInstance from "@/lib/axios";
import type { UserApp } from "@/types/user-app";
import { API_ENDPOINTS } from "@/lib/api";
import type { AppGroup } from "@/types/app-group";
import type { Role } from "@/types/User";
import { useApiError } from "@/hooks/useApiError";

const RequireAuth = ({ children }: { children: ReactNode }) => {
  const { user, loading, login } = useAuth();
  const { setProfileInfo, setToken, setAppGroups, setApps, setRoles } =
    useStore();
  const { handleError } = useApiError();

  useEffect(() => {
    if (!user) return;

    let isMounted = true;

    const fetchData = async () => {
      try {
        const fetchedUser = await getUser();
        if (!fetchedUser || !fetchedUser.access_token) return;

        //  Set user info and token
        setProfileInfo(fetchedUser.userInfo);
        setToken({ token: fetchedUser.access_token });

        const [appsRes, groupsRes, rolesRes] = await Promise.all([
          axiosInstance.post<{ data: UserApp[] }>(API_ENDPOINTS.USER_APP.LIST, {
            searchString: "",
            pagination: { pageNumber: 1, pageSize: 10 },
          }),
          axiosInstance.post<{ data: AppGroup[] }>(
            API_ENDPOINTS.USER_APP_GROUP.GROUP_BY_APP,
            { searchString: "", pagination: { pageNumber: 1, pageSize: 50 } }
          ),
          axiosInstance.get<{ data: Role[] }>(
            API_ENDPOINTS.USERS.GET_ALL_ROLES
          ),
        ]);

        if (isMounted) {
          setApps(appsRes.data.data);
          setAppGroups(groupsRes.data.data);
          setRoles(rolesRes.data.data);
        }
      } catch (err) {
        handleError(err);
      }
    };

    fetchData();

    return () => {
      isMounted = false; // Cleanup
    };
  }, [user]);

  if (loading) return <Loader />;

  if (!user) {
    login();
    // return <div className="p-4">Redirecting to login...</div>;
    return <Loader />;
  }

  return <>{children}</>;
};

export default RequireAuth;
