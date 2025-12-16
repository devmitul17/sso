import React, { useEffect, useState } from "react";
import { getUsers, login } from "./auth/userManager";
import type { CustomUser } from "./types/User";

import { useNavigate } from "react-router-dom";
import Loader from "./components/common/Loader";

const App: React.FC = () => {
  const navigate = useNavigate();
  const [user, setUser] = useState<CustomUser | null>(null);
  const [loading, setLoading] = useState<boolean>(true);

  useEffect(() => {
    const fetchUser = async () => {
      const fetchedUser = await getUsers();
      if (!fetchedUser || fetchedUser.expired) {
        login(); // start login
      } else {
        setUser(fetchedUser);
        setLoading(false);
      }
    };

    fetchUser();
  }, []);

  useEffect(() => {
    if (user?.profile) {
      navigate("/dashboard");
    }
  }, [user, navigate]);

  if (!user?.userInfo?.token || loading)
    return (
      <Loader />
    );

  return (
    <div className="p-4">
      <h1>Welcome, {user?.profile?.name} 👋</h1>
    </div>
  );
};

export default App;
