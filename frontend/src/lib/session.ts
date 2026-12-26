import type { NextResponse } from "next/server";

export const API_URL = process.env.API_URL ?? "";

export type AuthResponse = {
  token: string;
  expiresAt: string;
  role: string;
  refreshToken: string;
};

const cookieBase = {
  httpOnly: true,
  sameSite: "lax" as const,
  secure: process.env.NODE_ENV === "production",
  path: "/",
};

const SEVEN_DAYS = 60 * 60 * 24 * 7;

export function setSession(res: NextResponse, auth: AuthResponse) {
  res.cookies.set("access_token", auth.token, { ...cookieBase, maxAge: SEVEN_DAYS });
  res.cookies.set("refresh_token", auth.refreshToken, { ...cookieBase, maxAge: SEVEN_DAYS });
  res.cookies.set("role", auth.role, { ...cookieBase, maxAge: SEVEN_DAYS });
}

export function clearSession(res: NextResponse) {
  for (const name of ["access_token", "refresh_token", "role"]) {
    res.cookies.delete(name);
  }
}

const inflight = new Map<string, Promise<AuthResponse | null>>();

async function callRefresh(refreshToken: string): Promise<AuthResponse | null> {
  const res = await fetch(`${API_URL}/api/auth/refresh`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ refreshToken }),
    cache: "no-store",
  });
  return res.ok ? ((await res.json()) as AuthResponse) : null;
}

export function refreshOnce(refreshToken: string) {
  let pending = inflight.get(refreshToken);
  if (!pending) {
    pending = callRefresh(refreshToken);
    inflight.set(refreshToken, pending);
    setTimeout(() => inflight.delete(refreshToken), 15_000);
  }
  return pending;
}
