"use client";

import { useState } from "react";
import Link from "next/link";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { api } from "@/lib/client";
import { dateTime } from "@/lib/format";
import { buttonClass, cardClass, inputClass } from "@/components/styles";
import type { Appointment, Slot } from "@/lib/types";

export default function BookingPanel({ serviceId, role }: { serviceId: string; role: string | null }) {
  const queryClient = useQueryClient();
  const [date, setDate] = useState("");
  const [selected, setSelected] = useState<Slot | null>(null);
  const [notes, setNotes] = useState("");
  const [booked, setBooked] = useState<Appointment | null>(null);

  const slots = useQuery({
    queryKey: ["slots", serviceId, date],
    queryFn: () => api<Slot[]>(`services/${serviceId}/slots?date=${date}`),
    enabled: date !== "",
  });

  const book = useMutation({
    mutationFn: (slot: Slot) =>
      api<Appointment>("appointments", {
        method: "POST",
        body: JSON.stringify({ serviceId, startUtc: slot.startUtc, notes: notes || null }),
      }),
    onSuccess: (appointment) => {
      setBooked(appointment);
      setSelected(null);
      setNotes("");
      queryClient.invalidateQueries({ queryKey: ["slots", serviceId] });
    },
    onError: () => {
      setSelected(null);
      queryClient.invalidateQueries({ queryKey: ["slots", serviceId] });
    },
  });

  return (
    <div className={`${cardClass} space-y-4`}>
      <h2 className="text-lg font-semibold">Book a time</h2>

      <div>
        <label className="mb-1 block text-sm">Pick a date</label>
        <input
          type="date"
          value={date}
          onChange={(e) => {
            setDate(e.target.value);
            setSelected(null);
            setBooked(null);
            book.reset();
          }}
          className={`${inputClass} max-w-xs`}
        />
      </div>

      {date !== "" && (
        <div>
          {slots.isLoading && <p className="text-sm text-gray-500">Loading free times...</p>}
          {slots.error && <p className="text-sm text-red-700">{slots.error.message}</p>}
          {slots.data && slots.data.length === 0 && (
            <p className="text-sm text-gray-600">No free times on this day. Try another date.</p>
          )}
          {slots.data && slots.data.length > 0 && (
            <>
              <p className="mb-2 text-xs text-gray-500">Times are in the provider&apos;s local time.</p>
              <div className="flex flex-wrap gap-2">
                {slots.data.map((slot) => (
                  <button
                    key={slot.startUtc}
                    onClick={() => {
                      setSelected(slot);
                      setBooked(null);
                      book.reset();
                    }}
                    className={`rounded border px-3 py-1 text-sm ${
                      selected?.startUtc === slot.startUtc
                        ? "border-indigo-600 bg-indigo-600 text-white"
                        : "border-gray-300 hover:bg-gray-100"
                    }`}
                  >
                    {slot.localStart}
                  </button>
                ))}
              </div>
            </>
          )}
        </div>
      )}

      {selected && role === "Customer" && (
        <div className="space-y-3">
          <textarea
            value={notes}
            onChange={(e) => setNotes(e.target.value)}
            maxLength={500}
            placeholder="Notes for the provider (optional)"
            className={inputClass}
          />
          <button onClick={() => book.mutate(selected)} disabled={book.isPending} className={buttonClass}>
            {book.isPending ? "Booking..." : `Book ${selected.localStart}`}
          </button>
        </div>
      )}

      {selected && !role && (
        <p className="text-sm">
          <Link href="/login" className="underline">
            Login
          </Link>{" "}
          or{" "}
          <Link href="/register" className="underline">
            register
          </Link>{" "}
          as a customer to book this time.
        </p>
      )}

      {selected && role && role !== "Customer" && (
        <p className="text-sm text-gray-600">Only customer accounts can book appointments.</p>
      )}

      {book.error && <p className="rounded bg-red-50 p-2 text-sm text-red-700">{book.error.message}</p>}

      {booked && (
        <div className="rounded bg-green-50 p-3 text-sm text-green-800">
          Request sent for {dateTime(booked.startUtc)}. Status: {booked.status}. The provider will confirm it.
        </div>
      )}
    </div>
  );
}
