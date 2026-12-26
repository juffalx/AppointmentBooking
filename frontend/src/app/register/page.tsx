"use client";

import { useState } from "react";
import { useRouter } from "next/navigation";
import Link from "next/link";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { z } from "zod";
import { request } from "@/lib/client";
import { buttonClass, cardClass, inputClass } from "@/components/styles";

const schema = z.object({
  fullName: z.string().min(2, "Enter your full name."),
  email: z.string().email("Enter a valid email."),
  password: z.string().min(6, "Use at least 6 characters."),
  role: z.enum(["Customer", "Provider"]),
});

type Values = z.infer<typeof schema>;

export default function RegisterPage() {
  const router = useRouter();
  const [error, setError] = useState("");
  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm<Values>({
    resolver: zodResolver(schema),
    defaultValues: { role: "Customer" },
  });

  async function onSubmit(values: Values) {
    setError("");
    try {
      await request("/api/session/register", { method: "POST", body: JSON.stringify(values) });
      await request("/api/session/login", {
        method: "POST",
        body: JSON.stringify({ email: values.email, password: values.password }),
      });
      router.push("/dashboard");
      router.refresh();
    } catch (e) {
      setError(e instanceof Error ? e.message : "Registration failed.");
    }
  }

  return (
    <div className={`mx-auto max-w-md ${cardClass}`}>
      <h1 className="mb-4 text-xl font-semibold">Create an account</h1>
      <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
        <div>
          <label className="mb-1 block text-sm">Full name</label>
          <input className={inputClass} {...register("fullName")} />
          {errors.fullName && <p className="mt-1 text-xs text-red-600">{errors.fullName.message}</p>}
        </div>
        <div>
          <label className="mb-1 block text-sm">Email</label>
          <input type="email" className={inputClass} {...register("email")} />
          {errors.email && <p className="mt-1 text-xs text-red-600">{errors.email.message}</p>}
        </div>
        <div>
          <label className="mb-1 block text-sm">Password</label>
          <input type="password" className={inputClass} {...register("password")} />
          {errors.password && <p className="mt-1 text-xs text-red-600">{errors.password.message}</p>}
          <p className="mt-1 text-xs text-gray-500">Needs an upper case letter, a lower case letter, a number and a symbol.</p>
        </div>
        <div>
          <label className="mb-1 block text-sm">I am a</label>
          <select className={inputClass} {...register("role")}>
            <option value="Customer">Customer (I want to book)</option>
            <option value="Provider">Provider (I offer a service)</option>
          </select>
        </div>
        {error && <p className="rounded bg-red-50 p-2 text-sm text-red-700">{error}</p>}
        <button type="submit" disabled={isSubmitting} className={`${buttonClass} w-full`}>
          {isSubmitting ? "Creating..." : "Register"}
        </button>
      </form>
      <p className="mt-4 text-sm text-gray-600">
        Already have an account?{" "}
        <Link href="/login" className="underline">
          Login
        </Link>
      </p>
    </div>
  );
}
