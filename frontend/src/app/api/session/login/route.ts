import { NextRequest, NextResponse } from "next/server";
import { API_URL, setSession, type AuthResponse } from "@/lib/session";

export const dynamic = "force-dynamic";

export async function POST(req: NextRequest) {
  const upstream = await fetch(`${API_URL}/api/auth/login`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: await req.text(),
    cache: "no-store",
  });

  if (!upstream.ok) {
    return new NextResponse(await upstream.text(), {
      status: upstream.status,
      headers: { "Content-Type": "application/json" },
    });
  }

  const auth = (await upstream.json()) as AuthResponse;
  const res = NextResponse.json({ role: auth.role });
  setSession(res, auth);
  return res;
}
