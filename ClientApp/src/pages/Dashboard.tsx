import { useEffect, useState } from "react";
import type { CustomUser } from "../types/User";
import { getUser } from "../utility/userInformation";
import { login } from "@/auth/userManager";

const Dashboard: React.FC = () => {
  const [user, setUser] = useState<CustomUser | null>(null);
  const [loading, setLoading] = useState<boolean>(true);

  useEffect(() => {
    const fetchUser = async () => {
      const fetchedUser = await getUser();
      setUser(fetchedUser); // Now setUser can accept null
      //  or CustomUser
      setLoading(false);
    };

    fetchUser();
  }, []);

  useEffect(() => {
    getUser().then((user) => {
      if (!user || user.expired) {
        login(); // start login
      } else {
        setUser(user);
      }
    });
  }, []);

  // const handleLogout = async () => {
  //   try {
  //     await logout(); // calls your shared logout function
  //   } catch (error) {
  //     console.error("Logout failed", error);
  //   }
  // };

  if (!user?.userInfo.sub || loading) return <div className="p-4">Loading...</div>;

  return (
    <div className="p-4">
      {/* <h1>Welcome, {user?.userInfo.name} 👋</h1> */}
      {/* <button onClick={handleLogout}>Logout</button> */}
    </div>
  );
};

export default Dashboard;