"use client";

import { useState } from "react";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { api } from "@/lib/client";
import { dateTime } from "@/lib/format";
import { buttonClass, cardClass, inputClass } from "@/components/styles";
import type { BlockedTime } from "@/lib/types";

export default function BlockedTimesManager() {
  const queryClient = useQueryClient();
  const [start, setStart] = useState("");
  const [end, setEnd] = useState("");
  const [reason, setReason] = useState("");

  const blocked = useQuery({
    queryKey: ["blocked-times"],
    queryFn: () => api<BlockedTime[]>("availability/blocked-times"),
  });

  const refresh = () => queryClient.invalidateQueries({ queryKey: ["blocked-times"] });

  const add = useMutation({
    mutationFn: () =>
      api<BlockedTime>("availability/blocked-times", {
        method: "POST",
        body: JSON.stringify({
          startUtc: new Date(start).toISOString(),
          endUtc: new Date(end).toISOString(),
          reason: reason || null,
        }),
      }),
    onSuccess: () => {
      setStart("");
      setEnd("");
      setReason("");
      refresh();
    },
  });

  const remove = useMutation({
    mutationFn: (id: string) => api(`availability/blocked-times/${id}`, { method: "DELETE" }),
    onSuccess: refresh,
  });

  const error = add.error ?? remove.error;

  return (
    <div className="space-y-4">
      <form
        onSubmit={(e) => {
          e.preventDefault();
          add.mutate();
        }}
        className={`${cardClass} flex flex-wrap items-end gap-3`}
      >
        <div>
          <label className="mb-1 block text-sm">From</label>
          <input type="datetime-local" value={start} onChange={(e) => setStart(e.target.value)} className={inputClass} required />
        </div>
        <div>
          <label className="mb-1 block text-sm">To</label>
          <input type="datetime-local" value={end} onChange={(e) => setEnd(e.target.value)} className={inputClass} required />
        </div>
        <div>
          <label className="mb-1 block text-sm">Reason (optional)</label>
          <input value={reason} onChange={(e) => setReason(e.target.value)} className={inputClass} maxLength={250} />
        </div>
        <button type="submit" disabled={add.isPending} className={buttonClass}>
          {add.isPending ? "Adding..." : "Block time"}
        </button>
        <p className="w-full text-xs text-gray-500">
          You cannot block a time that has pending or confirmed appointments. Cancel or reject them first.
        </p>
      </form>

      {error && <p className="rounded bg-red-50 p-2 text-sm text-red-700">{error.message}</p>}

      {blocked.isLoading && <p className="text-gray-500">Loading...</p>}
      {blocked.data && blocked.data.length === 0 && <p className="text-gray-600">No blocked times.</p>}

      {blocked.data?.map((b) => (
        <div key={b.id} className={`${cardClass} flex items-center justify-between`}>
          <span className="text-sm">
            {dateTime(b.startUtc)} to {dateTime(b.endUtc)}
            {b.reason && <span className="text-gray-500"> - {b.reason}</span>}
          </span>
          <button onClick={() => remove.mutate(b.id)} disabled={remove.isPending} className="text-sm underline">
            Remove
          </button>
        </div>
      ))}
    </div>
  );
}
