"use client";

import { useRouter } from "next/navigation";
import { request } from "@/lib/client";

export default function LogoutButton() {
  const router = useRouter();

  async function logout() {
    await request("/api/session/logout", { method: "POST" });
    router.push("/login");
    router.refresh();
  }

  return (
    <button onClick={logout} className="rounded border border-gray-300 px-3 py-1 hover:bg-gray-100">
      Logout
    </button>
  );
}
