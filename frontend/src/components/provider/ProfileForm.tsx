"use client";

import { useState } from "react";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { z } from "zod";
import { api } from "@/lib/client";
import { buttonClass, cardClass, inputClass } from "@/components/styles";
import type { ProviderProfile } from "@/lib/types";

const schema = z.object({
  businessName: z.string().min(2, "Enter a business name."),
  bio: z.string().max(1000, "Use at most 1000 characters."),
  timeZone: z.string().min(1, "Enter a time zone."),
});

type Values = z.infer<typeof schema>;

export default function ProfileForm() {
  const queryClient = useQueryClient();
  const [message, setMessage] = useState("");

  const profile = useQuery({
    queryKey: ["provider-profile"],
    queryFn: () => api<ProviderProfile>("providers/me"),
  });

  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<Values>({
    resolver: zodResolver(schema),
    values: profile.data
      ? { businessName: profile.data.businessName, bio: profile.data.bio ?? "", timeZone: profile.data.timeZone }
      : undefined,
  });

  const save = useMutation({
    mutationFn: (values: Values) =>
      api<ProviderProfile>("providers/me", {
        method: "PUT",
        body: JSON.stringify({ ...values, bio: values.bio || null }),
      }),
    onSuccess: () => {
      setMessage("Saved.");
      queryClient.invalidateQueries({ queryKey: ["provider-profile"] });
    },
    onError: (error) => setMessage(error.message),
  });

  if (profile.isLoading) return <p className="text-gray-500">Loading...</p>;
  if (profile.error) return <p className="text-red-700">{profile.error.message}</p>;

  return (
    <form onSubmit={handleSubmit((v) => save.mutate(v))} className={`${cardClass} space-y-4`}>
      <div>
        <label className="mb-1 block text-sm">Business name</label>
        <input className={inputClass} {...register("businessName")} />
        {errors.businessName && <p className="mt-1 text-xs text-red-600">{errors.businessName.message}</p>}
      </div>
      <div>
        <label className="mb-1 block text-sm">About your business</label>
        <textarea className={inputClass} rows={3} {...register("bio")} />
        {errors.bio && <p className="mt-1 text-xs text-red-600">{errors.bio.message}</p>}
      </div>
      <div>
        <label className="mb-1 block text-sm">Time zone</label>
        <input className={inputClass} placeholder="Africa/Addis_Ababa" {...register("timeZone")} />
        {errors.timeZone && <p className="mt-1 text-xs text-red-600">{errors.timeZone.message}</p>}
        <p className="mt-1 text-xs text-gray-500">Your working hours are in this time zone.</p>
      </div>
      {message && <p className="rounded bg-blue-50 p-2 text-sm text-blue-800">{message}</p>}
      <button type="submit" disabled={save.isPending} className={buttonClass}>
        {save.isPending ? "Saving..." : "Save profile"}
      </button>
    </form>
  );
}
