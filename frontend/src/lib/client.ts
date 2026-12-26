export class ApiError extends Error {
  status: number;

  constructor(status: number, message: string) {
    super(message);
    this.status = status;
  }
}

function messageFrom(data: unknown): string {
  if (data && typeof data === "object") {
    const d = data as { error?: string; title?: string; errors?: Record<string, string[]> };
    if (d.error) return d.error;
    if (d.errors) return Object.values(d.errors).flat().join(" ");
    if (d.title) return d.title;
  }
  return "Something went wrong.";
}

export async function request<T>(url: string, init: RequestInit = {}): Promise<T> {
  const res = await fetch(url, {
    ...init,
    headers: { "Content-Type": "application/json", ...init.headers },
  });

  if (res.status === 204) return undefined as T;

  const data = await res.json().catch(() => null);
  if (!res.ok) {
    const message = res.status === 429 ? "Too many attempts. Wait a minute and try again." : messageFrom(data);
    throw new ApiError(res.status, message);
  }
  return data as T;
}

export function api<T>(path: string, init: RequestInit = {}) {
  return request<T>(`/api/bff/${path}`, init);
}
