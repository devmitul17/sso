import Header from "@/components/common/Header";
import LogoutAtMidnight from "@/components/common/LogoutAtMidnight";
import {  Outlet } from "react-router-dom";

const AppLayout = () => {
  return (
    <>
      <Header/>
      <main className="bg-[linear-gradient(rgba(255,255,255,0.79),rgba(255,255,255,0.79)),url('./assets/page-bg.jpg')] min-h-[calc(100dvh-100px)] bg-no-repeat bg-center bg-[length:100%_100%] mt-[100px]">
        <Outlet />
      </main>
      <LogoutAtMidnight />
    </>
  );
};

export default AppLayout;
