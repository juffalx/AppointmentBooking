import { notFound } from "next/navigation";

const API_URL = process.env.API_URL ?? "";

export async function publicApi<T>(path: string): Promise<T> {
  const res = await fetch(`${API_URL}/api/${path}`, { cache: "no-store" });
  if (res.status === 404) notFound();
  if (!res.ok) throw new Error(`The API answered with status ${res.status}.`);
  return (await res.json()) as T;
}
