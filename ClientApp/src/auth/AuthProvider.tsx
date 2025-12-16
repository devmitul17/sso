"use client";
import {  useEffect, useState, type ReactNode } from "react";
import { AuthContext, type AuthContextValue } from "./AuthContext";
import type { CustomUser } from "../types/User";
import { getUsers, login as doLogin, logout as doLogout } from "../auth/userManager";

export const AuthProvider = ({ children }: { children: ReactNode }) => {
  const [user, setUser] = useState<CustomUser | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    (async () => {
      const fetched = await getUsers();
      if (fetched && !fetched.expired) {
        setUser(fetched);
      }
      setLoading(false);
    })();
  }, []);

  const login = () => {
    doLogin(); // kick off login flow
  };

  const logout = () => {
    doLogout();
    setUser(null);
  };

  const value: AuthContextValue = { user, loading, login, logout };

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
};
