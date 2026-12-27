"use client";

import Link from "next/link";
import { useQuery } from "@tanstack/react-query";
import { api } from "@/lib/client";
import type { NotificationItem } from "@/lib/types";

export default function NotificationBell() {
  const { data } = useQuery({
    queryKey: ["notifications-count"],
    queryFn: () => api<NotificationItem[]>("notifications?unreadOnly=true"),
    refetchInterval: 30000,
  });

  const count = data?.length ?? 0;

  return (
    <Link href="/notifications" className="text-gray-600 hover:text-indigo-600">
      Notifications
      {count > 0 && <span className="ml-1 rounded-full bg-red-600 px-1.5 py-0.5 text-xs text-white">{count}</span>}
    </Link>
  );
}
