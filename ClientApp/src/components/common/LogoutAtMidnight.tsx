import { logout } from "@/auth/userManager";
import React, { useEffect } from "react";

const LogoutAtMidnight: React.FC = () => {
  useEffect(() => {
    const scheduleLogoutAtMidnight = (): (() => void) | undefined => {
      const now = new Date();
      const midnight = new Date();

      midnight.setHours(24, 0, 0, 0);

      const msUntilMidnight = midnight.getTime() - now.getTime();

      if (msUntilMidnight > 0) {
        const timeoutId = window.setTimeout(() => {
          signout();
          scheduleLogoutAtMidnight(); // reschedule for next midnight
        }, msUntilMidnight);

        // Return cleanup function
        return () => clearTimeout(timeoutId);
      }
    };

    const cleanup = scheduleLogoutAtMidnight();

    return () => {
      if (typeof cleanup === "function") cleanup();
    };
  }, []);

  const signout = (): void => {
    logout();
  };

  return null;
};

export default LogoutAtMidnight;
