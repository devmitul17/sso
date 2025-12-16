import React from "react";
import ReactDOM from "react-dom/client";
import { BrowserRouter, Routes, Route, Navigate } from "react-router-dom";
import RequireAuth from "./routes/RequireAuth";
import AppLayout from "./layouts/AppLayout";
import LoginCallback from "./pages/LoginCallback";
import LogoutCallback from "./pages/LogoutCallback";
import "./index.css";
import { AuthProvider } from "./auth/AuthProvider";
import Users from "./pages/Users";
import UserGroups from "./pages/UserGroups";
import Apps from "./pages/Apps";
import { ToastProvider } from "./context/ToastContext";
import EmailTemplates from "./pages/EmailTemplates";

ReactDOM.createRoot(document.getElementById("root") as HTMLElement).render(
  <React.StrictMode>
    <AuthProvider>
      <ToastProvider>
        <BrowserRouter>
          <Routes>
            {/* Protected routes */}
            <Route
              element={
                <RequireAuth>
                  <AppLayout />
                </RequireAuth>
              }
            >
              <Route path="/dashboard" element={<Navigate to="/" replace />} />
              <Route path="/users" element={<Users />} />
              <Route path="/" element={<Users />} />
              <Route path="/email-templates" element={<EmailTemplates />} />
              <Route path="/user-groups" element={<UserGroups />} />
              <Route path="/apps" element={<Apps />} />
              {/* add more protected routes here later */}
            </Route>

            {/* Public routes */}
            <Route path="/auth/callback" element={<LoginCallback />} />
            <Route path="/auth/logout-callback" element={<LogoutCallback />} />

            {/* Fallback */}
            <Route path="*" element={<Navigate to="/" replace />} />
          </Routes>
        </BrowserRouter>
      </ToastProvider>
    </AuthProvider>
  </React.StrictMode>
);
