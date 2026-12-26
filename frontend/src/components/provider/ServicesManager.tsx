"use client";

import { useState } from "react";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { api } from "@/lib/client";
import { money } from "@/lib/format";
import { buttonClass, cardClass, inputClass } from "@/components/styles";
import type { Category, ServiceItem } from "@/lib/types";

const smallButton = "rounded border border-gray-300 px-3 py-1 text-sm hover:bg-gray-100 disabled:opacity-50";

export default function ServicesManager() {
  const queryClient = useQueryClient();
  const [categoryId, setCategoryId] = useState("");
  const [name, setName] = useState("");
  const [duration, setDuration] = useState("30");
  const [price, setPrice] = useState("");

  const services = useQuery({
    queryKey: ["my-services"],
    queryFn: () => api<ServiceItem[]>("services/mine"),
  });

  const categories = useQuery({
    queryKey: ["categories"],
    queryFn: () => api<Category[]>("categories"),
  });

  const refresh = () => queryClient.invalidateQueries({ queryKey: ["my-services"] });
  const chosenCategory = categoryId || String(categories.data?.[0]?.id ?? "");

  const create = useMutation({
    mutationFn: () =>
      api<ServiceItem>("services", {
        method: "POST",
        body: JSON.stringify({
          categoryId: Number(chosenCategory),
          name,
          durationMinutes: Number(duration),
          price: Number(price),
        }),
      }),
    onSuccess: () => {
      setName("");
      setPrice("");
      refresh();
    },
  });

  const toggle = useMutation({
    mutationFn: (s: ServiceItem) =>
      api<ServiceItem>(`services/${s.id}`, {
        method: "PUT",
        body: JSON.stringify({
          categoryId: s.categoryId,
          name: s.name,
          durationMinutes: s.durationMinutes,
          price: s.price,
          isActive: !s.isActive,
        }),
      }),
    onSuccess: refresh,
  });

  const remove = useMutation({
    mutationFn: (id: string) => api(`services/${id}`, { method: "DELETE" }),
    onSuccess: refresh,
  });

  const error = create.error ?? toggle.error ?? remove.error;

  return (
    <div className="space-y-4">
      <form
        onSubmit={(e) => {
          e.preventDefault();
          create.mutate();
        }}
        className={`${cardClass} grid gap-3 sm:grid-cols-2`}
      >
        <div>
          <label className="mb-1 block text-sm">Service name</label>
          <input value={name} onChange={(e) => setName(e.target.value)} className={inputClass} required />
        </div>
        <div>
          <label className="mb-1 block text-sm">Category</label>
          <select value={chosenCategory} onChange={(e) => setCategoryId(e.target.value)} className={inputClass}>
            {categories.data?.map((c) => (
              <option key={c.id} value={c.id}>
                {c.name}
              </option>
            ))}
          </select>
        </div>
        <div>
          <label className="mb-1 block text-sm">Duration (minutes, 5 to 480)</label>
          <input
            type="number"
            value={duration}
            onChange={(e) => setDuration(e.target.value)}
            className={inputClass}
            required
          />
        </div>
        <div>
          <label className="mb-1 block text-sm">Price (ETB)</label>
          <input
            type="number"
            min="0"
            value={price}
            onChange={(e) => setPrice(e.target.value)}
            className={inputClass}
            required
          />
        </div>
        <div className="sm:col-span-2">
          <button type="submit" disabled={create.isPending} className={buttonClass}>
            {create.isPending ? "Adding..." : "Add service"}
          </button>
        </div>
      </form>

      {error && <p className="rounded bg-red-50 p-2 text-sm text-red-700">{error.message}</p>}

      {services.isLoading && <p className="text-gray-500">Loading...</p>}
      {services.data && services.data.length === 0 && <p className="text-gray-600">You have no services yet.</p>}

      {services.data?.map((s) => (
        <div key={s.id} className={`${cardClass} flex flex-wrap items-center justify-between gap-3`}>
          <div>
            <p className="font-medium">
              {s.name} {!s.isActive && <span className="text-xs text-gray-500">(hidden)</span>}
            </p>
            <p className="text-sm text-gray-600">
              {s.categoryName} - {s.durationMinutes} min - {money(s.price)}
            </p>
          </div>
          <div className="flex gap-2">
            <button onClick={() => toggle.mutate(s)} disabled={toggle.isPending} className={smallButton}>
              {s.isActive ? "Hide" : "Show"}
            </button>
            <button
              onClick={() => {
                if (window.confirm(`Delete ${s.name}?`)) remove.mutate(s.id);
              }}
              disabled={remove.isPending}
              className={smallButton}
            >
              Delete
            </button>
          </div>
        </div>
      ))}
    </div>
  );
}
