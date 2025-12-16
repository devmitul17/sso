import React, { useEffect } from "react";
import { handleLoginCallback } from "../auth/userManager";
import { useNavigate } from "react-router-dom";

const LoginCallback: React.FC = () => {
  const navigate = useNavigate();

  useEffect(() => {
    handleLoginCallback().then(() => {
      navigate("/dashboard");
      // window.location.href = "/dashboard"; // go to dashboard/home
    });
  }, []);

  // return <div className="p-4">Completing login...</div>;
  return (
    <div className="h-dvh flex items-center justify-center">
      <div className="flex space-x-2">
        <div className="w-4 h-4 rounded-full bg-primary-800 animate-bounce1"></div>
        <div className="w-4 h-4 rounded-full bg-primary-800 animate-bounce2"></div>
        <div className="w-4 h-4 rounded-full bg-primary-800 animate-bounce3"></div>
      </div>
    </div>
  );
};

export default LoginCallback;
