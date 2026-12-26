import { cookies } from "next/headers";
import { redirect } from "next/navigation";

export async function requireRole(...roles: string[]) {
  const store = await cookies();
  if (!store.get("refresh_token")) {
    redirect("/login");
  }

  const role = store.get("role")?.value ?? "";
  if (roles.length > 0 && !roles.includes(role)) {
    redirect("/dashboard");
  }

  return role;
}
