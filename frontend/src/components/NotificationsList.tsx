"use client";

import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { api } from "@/lib/client";
import { dateTime } from "@/lib/format";
import { cardClass } from "@/components/styles";
import type { NotificationItem } from "@/lib/types";

export default function NotificationsList() {
  const queryClient = useQueryClient();

  const list = useQuery({
    queryKey: ["notifications"],
    queryFn: () => api<NotificationItem[]>("notifications"),
  });

  const refresh = () => {
    queryClient.invalidateQueries({ queryKey: ["notifications"] });
    queryClient.invalidateQueries({ queryKey: ["notifications-count"] });
  };

  const markRead = useMutation({
    mutationFn: (id: string) => api(`notifications/${id}/read`, { method: "PUT" }),
    onSuccess: refresh,
  });

  const markAll = useMutation({
    mutationFn: () => api("notifications/read-all", { method: "PUT" }),
    onSuccess: refresh,
  });

  if (list.isLoading) return <p className="text-gray-500">Loading...</p>;
  if (list.error) return <p className="text-red-700">{list.error.message}</p>;
  if (!list.data || list.data.length === 0) return <p className="text-gray-600">No notifications yet.</p>;

  const unread = list.data.filter((n) => !n.isRead).length;

  return (
    <div className="space-y-4">
      {unread > 0 && (
        <button
          onClick={() => markAll.mutate()}
          disabled={markAll.isPending}
          className="rounded border border-gray-300 px-3 py-1 text-sm hover:bg-gray-100"
        >
          Mark all as read ({unread})
        </button>
      )}

      {list.data.map((n) => (
        <div key={n.id} className={`${cardClass} ${n.isRead ? "opacity-70" : "border-indigo-600"}`}>
          <div className="flex items-start justify-between gap-4">
            <div>
              <p className="font-medium">{n.title}</p>
              <p className="mt-1 text-sm text-gray-700">{n.message}</p>
              <p className="mt-1 text-xs text-gray-500">{dateTime(n.createdAt)}</p>
            </div>
            {!n.isRead && (
              <button
                onClick={() => markRead.mutate(n.id)}
                disabled={markRead.isPending}
                className="shrink-0 text-sm underline"
              >
                Mark as read
              </button>
            )}
          </div>
        </div>
      ))}
    </div>
  );
}
