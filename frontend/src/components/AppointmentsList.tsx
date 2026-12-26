"use client";

import { useState } from "react";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { api } from "@/lib/client";
import { dateTime } from "@/lib/format";
import { buttonClass, cardClass, inputClass } from "@/components/styles";
import StatusBadge from "@/components/StatusBadge";
import type { Appointment } from "@/lib/types";

const smallButton = "rounded border border-gray-300 px-3 py-1 text-sm hover:bg-gray-100 disabled:opacity-50";

export default function AppointmentsList({ role }: { role: string }) {
  const queryClient = useQueryClient();
  const [message, setMessage] = useState("");
  const [reviewing, setReviewing] = useState<string | null>(null);
  const [rating, setRating] = useState("5");
  const [comment, setComment] = useState("");

  const list = useQuery({
    queryKey: ["appointments"],
    queryFn: () => api<Appointment[]>("appointments/mine"),
  });

  const action = useMutation({
    mutationFn: ({ id, verb }: { id: string; verb: string }) =>
      api<Appointment>(`appointments/${id}/${verb}`, { method: "PUT" }),
    onSuccess: () => {
      setMessage("");
      queryClient.invalidateQueries({ queryKey: ["appointments"] });
    },
    onError: (error) => setMessage(error.message),
  });

  const review = useMutation({
    mutationFn: (id: string) =>
      api(`appointments/${id}/review`, {
        method: "POST",
        body: JSON.stringify({ rating: Number(rating), comment: comment || null }),
      }),
    onSuccess: () => {
      setReviewing(null);
      setComment("");
      setRating("5");
      setMessage("Thank you for your review.");
    },
    onError: (error) => setMessage(error.message),
  });

  if (list.isLoading) return <p className="text-gray-500">Loading...</p>;
  if (list.error) return <p className="text-red-700">{list.error.message}</p>;
  if (!list.data || list.data.length === 0) return <p className="text-gray-600">You have no appointments yet.</p>;

  const now = Date.now();
  const run = (id: string, verb: string) => action.mutate({ id, verb });

  return (
    <div className="space-y-4">
      {message && <p className="rounded bg-blue-50 p-2 text-sm text-blue-800">{message}</p>}

      {list.data.map((a) => {
        const active = a.status === "Pending" || a.status === "Confirmed";
        const ended = new Date(a.endUtc).getTime() <= now;

        return (
          <div key={a.id} className={cardClass}>
            <div className="flex items-start justify-between gap-4">
              <div>
                <h2 className="font-semibold">{a.serviceName}</h2>
                <p className="text-sm text-gray-600">
                  {role === "Provider" ? `Customer ${a.customerId.slice(0, 8)}` : a.providerName}
                </p>
                <p className="mt-1 text-sm">{dateTime(a.startUtc)}</p>
                {a.notes && <p className="mt-1 text-sm text-gray-500">Note: {a.notes}</p>}
              </div>
              <StatusBadge status={a.status} />
            </div>

            <div className="mt-4 flex flex-wrap gap-2">
              {role === "Provider" && a.status === "Pending" && (
                <>
                  <button onClick={() => run(a.id, "confirm")} disabled={action.isPending} className={smallButton}>
                    Confirm
                  </button>
                  <button onClick={() => run(a.id, "reject")} disabled={action.isPending} className={smallButton}>
                    Reject
                  </button>
                </>
              )}
              {role === "Provider" && a.status === "Confirmed" && ended && (
                <button onClick={() => run(a.id, "complete")} disabled={action.isPending} className={smallButton}>
                  Mark as completed
                </button>
              )}
              {active && (
                <button onClick={() => run(a.id, "cancel")} disabled={action.isPending} className={smallButton}>
                  Cancel
                </button>
              )}
              {role === "Customer" && a.status === "Completed" && reviewing !== a.id && (
                <button onClick={() => setReviewing(a.id)} className={smallButton}>
                  Leave a review
                </button>
              )}
            </div>

            {reviewing === a.id && (
              <div className="mt-4 space-y-3 border-t border-gray-200 pt-4">
                <div>
                  <label className="mb-1 block text-sm">Rating</label>
                  <select value={rating} onChange={(e) => setRating(e.target.value)} className={`${inputClass} max-w-xs`}>
                    {[5, 4, 3, 2, 1].map((n) => (
                      <option key={n} value={n}>
                        {n} / 5
                      </option>
                    ))}
                  </select>
                </div>
                <textarea
                  value={comment}
                  onChange={(e) => setComment(e.target.value)}
                  maxLength={1000}
                  placeholder="Write a comment (optional)"
                  className={inputClass}
                />
                <div className="flex gap-2">
                  <button onClick={() => review.mutate(a.id)} disabled={review.isPending} className={buttonClass}>
                    {review.isPending ? "Sending..." : "Send review"}
                  </button>
                  <button onClick={() => setReviewing(null)} className={smallButton}>
                    Close
                  </button>
                </div>
              </div>
            )}
          </div>
        );
      })}
    </div>
  );
}
