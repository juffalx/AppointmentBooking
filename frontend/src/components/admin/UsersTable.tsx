"use client";

import { useState } from "react";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { api } from "@/lib/client";
import { dateTime } from "@/lib/format";
import { cardClass } from "@/components/styles";
import type { AdminUser, Paged } from "@/lib/types";

const smallButton = "rounded border border-gray-300 px-3 py-1 text-sm hover:bg-gray-100 disabled:opacity-50";

export default function UsersTable() {
  const queryClient = useQueryClient();
  const [page, setPage] = useState(1);

  const users = useQuery({
    queryKey: ["admin-users", page],
    queryFn: () => api<Paged<AdminUser>>(`admin/users?page=${page}&pageSize=10`),
  });

  const change = useMutation({
    mutationFn: ({ id, verb }: { id: string; verb: "disable" | "enable" }) =>
      api<AdminUser>(`admin/users/${id}/${verb}`, { method: "PUT" }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ["admin-users"] }),
  });

  if (users.isLoading) return <p className="text-gray-500">Loading...</p>;
  if (users.error) return <p className="text-red-700">{users.error.message}</p>;
  if (!users.data) return null;

  const totalPages = Math.max(1, Math.ceil(users.data.total / users.data.pageSize));

  return (
    <div className="space-y-4">
      {change.error && <p className="rounded bg-red-50 p-2 text-sm text-red-700">{change.error.message}</p>}

      <div className={`${cardClass} overflow-x-auto p-0`}>
        <table className="w-full text-left text-sm">
          <thead className="border-b border-gray-200 bg-gray-50">
            <tr>
              <th className="px-4 py-2">Name</th>
              <th className="px-4 py-2">Email</th>
              <th className="px-4 py-2">Role</th>
              <th className="px-4 py-2">Joined</th>
              <th className="px-4 py-2">Status</th>
              <th className="px-4 py-2"></th>
            </tr>
          </thead>
          <tbody>
            {users.data.items.map((u) => (
              <tr key={u.id} className="border-b border-gray-100 last:border-0">
                <td className="px-4 py-2">{u.fullName}</td>
                <td className="px-4 py-2">{u.email}</td>
                <td className="px-4 py-2">{u.role}</td>
                <td className="px-4 py-2">{dateTime(u.createdAt)}</td>
                <td className="px-4 py-2">{u.isDisabled ? "Disabled" : "Active"}</td>
                <td className="px-4 py-2 text-right">
                  {u.role !== "Admin" && (
                    <button
                      onClick={() => change.mutate({ id: u.id, verb: u.isDisabled ? "enable" : "disable" })}
                      disabled={change.isPending}
                      className={smallButton}
                    >
                      {u.isDisabled ? "Enable" : "Disable"}
                    </button>
                  )}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      <div className="flex items-center justify-center gap-4 text-sm">
        <button onClick={() => setPage(page - 1)} disabled={page <= 1} className={smallButton}>
          Previous
        </button>
        <span>
          Page {users.data.page} of {totalPages}
        </span>
        <button onClick={() => setPage(page + 1)} disabled={page >= totalPages} className={smallButton}>
          Next
        </button>
      </div>
    </div>
  );
}
