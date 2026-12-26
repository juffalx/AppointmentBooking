"use client";

import { useState } from "react";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { api } from "@/lib/client";
import { buttonClass, cardClass, inputClass } from "@/components/styles";
import type { WorkingHour } from "@/lib/types";

const days = ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"];

export default function WorkingHoursManager() {
  const queryClient = useQueryClient();
  const [day, setDay] = useState("Monday");
  const [start, setStart] = useState("09:00");
  const [end, setEnd] = useState("17:00");

  const hours = useQuery({
    queryKey: ["working-hours"],
    queryFn: () => api<WorkingHour[]>("availability/working-hours"),
  });

  const refresh = () => queryClient.invalidateQueries({ queryKey: ["working-hours"] });

  const add = useMutation({
    mutationFn: () =>
      api<WorkingHour>("availability/working-hours", {
        method: "POST",
        body: JSON.stringify({ dayOfWeek: day, startTime: `${start}:00`, endTime: `${end}:00` }),
      }),
    onSuccess: refresh,
  });

  const remove = useMutation({
    mutationFn: (id: string) => api(`availability/working-hours/${id}`, { method: "DELETE" }),
    onSuccess: refresh,
  });

  const error = add.error ?? remove.error;

  const sorted = [...(hours.data ?? [])].sort(
    (a, b) => days.indexOf(a.dayOfWeek) - days.indexOf(b.dayOfWeek) || a.startTime.localeCompare(b.startTime)
  );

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
          <label className="mb-1 block text-sm">Day</label>
          <select value={day} onChange={(e) => setDay(e.target.value)} className={inputClass}>
            {days.map((d) => (
              <option key={d}>{d}</option>
            ))}
          </select>
        </div>
        <div>
          <label className="mb-1 block text-sm">From</label>
          <input type="time" value={start} onChange={(e) => setStart(e.target.value)} className={inputClass} required />
        </div>
        <div>
          <label className="mb-1 block text-sm">To</label>
          <input type="time" value={end} onChange={(e) => setEnd(e.target.value)} className={inputClass} required />
        </div>
        <button type="submit" disabled={add.isPending} className={buttonClass}>
          {add.isPending ? "Adding..." : "Add period"}
        </button>
        <p className="w-full text-xs text-gray-500">
          For a lunch break, add two periods on the same day, for example 09:00-12:00 and 14:00-17:00.
        </p>
      </form>

      {error && <p className="rounded bg-red-50 p-2 text-sm text-red-700">{error.message}</p>}

      {hours.isLoading && <p className="text-gray-500">Loading...</p>}
      {hours.data && hours.data.length === 0 && <p className="text-gray-600">No working hours yet.</p>}

      <div className="grid gap-2 sm:grid-cols-2">
        {sorted.map((h) => (
          <div key={h.id} className={`${cardClass} flex items-center justify-between`}>
            <span className="text-sm">
              <span className="font-medium">{h.dayOfWeek}</span> {h.startTime.slice(0, 5)} - {h.endTime.slice(0, 5)}
            </span>
            <button
              onClick={() => remove.mutate(h.id)}
              disabled={remove.isPending}
              className="text-sm underline"
            >
              Remove
            </button>
          </div>
        ))}
      </div>
    </div>
  );
}
