import { create } from "zustand";
import type { ProfileInfo, Token } from "@/types/auth";
import type { UserApp } from "@/types/user-app";
import type { AppGroup } from "@/types/app-group";
import type { Role } from "@/types/User";

interface State {
  apps: UserApp[];
  appGroups: AppGroup[];
  roles: Role[];
  profileInfo: ProfileInfo | null;
  token: Token | null;
  setRoles: (apps: Role[]) => void;
  setApps: (apps: UserApp[]) => void;
  setAppGroups: (apps: AppGroup[]) => void;
  setProfileInfo: (info: ProfileInfo) => void;
  setToken: (token: Token) => void;
  clearState: () => void;
}

export const useStore = create<State>((set) => ({
  apps: [],
  appGroups: [],
  roles: [],
  profileInfo: null,
  token: null,

  setRoles: (roles: Role[]) => set({ roles: roles }),
  setApps: (apps) => set({ apps: apps }),
  setAppGroups: (appGroups) => set({ appGroups: appGroups }),
  setProfileInfo: (info) => set({ profileInfo: info }),
  setToken: (token) => set({ token }),
  clearState: () =>
    set({ profileInfo: null, token: null, appGroups: [], apps: [], roles: [] }),
}));
