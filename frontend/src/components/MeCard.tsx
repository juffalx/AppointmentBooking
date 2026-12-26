"use client";

import { useQuery } from "@tanstack/react-query";
import { api } from "@/lib/client";
import { cardClass } from "@/components/styles";

type Me = { userId: string; role: string };

export default function MeCard() {
  const { data, error, isLoading } = useQuery({
    queryKey: ["me"],
    queryFn: () => api<Me>("auth/me"),
  });

  if (isLoading) return <div className={cardClass}>Loading...</div>;
  if (error) return <div className={`${cardClass} text-red-700`}>{error.message}</div>;

  return (
    <div className={cardClass}>
      <p className="text-sm text-gray-500">Connected to the API through the proxy</p>
      <p className="mt-2 text-sm">User id: {data?.userId}</p>
      <p className="text-sm">Role: {data?.role}</p>
    </div>
  );
}
