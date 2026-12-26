import { NextRequest, NextResponse } from "next/server";
import { API_URL, clearSession, refreshOnce, setSession, type AuthResponse } from "@/lib/session";

export const dynamic = "force-dynamic";

type Context = { params: Promise<{ path: string[] }> };

async function handler(req: NextRequest, ctx: Context) {
  const { path } = await ctx.params;
  const url = `${API_URL}/api/${path.join("/")}${req.nextUrl.search}`;
  const body = req.method === "GET" || req.method === "HEAD" ? undefined : await req.text();

  const accessToken = req.cookies.get("access_token")?.value;
  const refreshToken = req.cookies.get("refresh_token")?.value;
  let renewed: AuthResponse | null = null;

  const call = (token?: string) =>
    fetch(url, {
      method: req.method,
      headers: {
        "Content-Type": "application/json",
        ...(token ? { Authorization: `Bearer ${token}` } : {}),
      },
      body,
      cache: "no-store",
    });

  let upstream = await call(accessToken);

  if (upstream.status === 401 && refreshToken) {
    renewed = await refreshOnce(refreshToken);
    if (renewed) {
      upstream = await call(renewed.token);
    }
  }

  const noBody = upstream.status === 204 || upstream.status === 205 || upstream.status === 304;
  const res = new NextResponse(noBody ? null : await upstream.text(), {
    status: upstream.status,
    headers: { "Content-Type": upstream.headers.get("Content-Type") ?? "application/json" },
  });

  if (renewed) {
    setSession(res, renewed);
  } else if (upstream.status === 401 && refreshToken) {
    clearSession(res);
  }

  return res;
}

export { handler as GET, handler as POST, handler as PUT, handler as DELETE };
