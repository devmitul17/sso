// src/types/user.ts
import { User as OidcUser } from "oidc-client-ts";

// Extending the `OidcUser` type
export interface CustomUser extends OidcUser {
  // eslint-disable-next-line @typescript-eslint/no-explicit-any
  userInfo?: any; // Add userInfo to the custom User type
}

export interface User {
  id: string;
  userName: string;
  phoneNumber: string;
  email: string;
  role: Role;
  userAppIds: number[];
  userAppGroupIds: number[];
  recordStatus: string;
  twoFactorEnabled: boolean;
}

export interface UserWithRolesAndApps {
  id: string;
  userName: string;
  fullName: string;
  phoneNumber: string;
  email: string;
  role: Role;
  emailConfirmed: boolean;
  userAppIds: number[];
  userAppGroupIds: number[];
  recordStatus: string;
  twoFactorEnabled: boolean;
  apps: App[];
}

export interface Role {
  id: string;
  name: string;
  priority: number;
}

export interface App {
  app: string;
  groups: string[];
}

export interface UserDetail {
  id: string;
  userName: string;
  phoneNumber: string;
  email: string;
  role: Role;
  userAppIds: number[];
  userAppGroupIds: number[];
  recordStatus: string;
  twoFactorEnabled: boolean;
}
