import React, { useEffect } from "react";
import { handleLogoutCallback } from "../auth/userManager";
import Loader from "@/components/common/Loader";

const LogoutCallback: React.FC = () => {
  useEffect(() => {
    handleLogoutCallback().then(() => {
      // window.location.href = "/";
      window.location.replace("/");
    });
  }, []);

  return <div className="content-wrapper"><Loader /></div>;
};

export default LogoutCallback;