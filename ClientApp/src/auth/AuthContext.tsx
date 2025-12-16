"use client";
import { createContext, useContext } from "react";
import type { CustomUser } from "../types/User";

export interface AuthContextValue {
  user: CustomUser | null;   // allow null before login
  loading: boolean;          // add loading support
  login: () => void;         // sync for now
  logout: () => void;        // sync for now
}

export const AuthContext = createContext<AuthContextValue | undefined>(undefined);

export const useAuth = () => {
  const ctx = useContext(AuthContext);
  if (!ctx) {
    throw new Error("useAuth must be used inside AuthProvider");
  }
  return ctx;
};
