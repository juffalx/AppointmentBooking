import Link from "next/link";
import { cardClass } from "@/components/styles";

const steps = [
  { title: "Find a service", text: "Browse services by category and see the price and the time it takes." },
  { title: "Pick a free time", text: "Choose a date and see only the times that are really free." },
  { title: "Get it confirmed", text: "The provider confirms your request and you get a notification." },
];

export default function HomePage() {
  return (
    <div className="space-y-12">
      <section className="rounded-2xl bg-linear-to-br from-indigo-600 to-violet-600 px-6 py-16 text-center text-white shadow-lg">
        <h1 className="text-4xl font-bold sm:text-5xl">Book an appointment in minutes</h1>
        <p className="mx-auto mt-4 max-w-xl text-indigo-100">
          Find a provider, see the free times, and book online. Providers manage their services and schedule in one
          place.
        </p>
        <div className="mt-8 flex flex-wrap justify-center gap-3">
          <Link
            href="/services"
            className="rounded-lg bg-white px-5 py-2.5 text-sm font-semibold text-indigo-700 transition hover:bg-indigo-50"
          >
            Browse services
          </Link>
          <Link
            href="/register"
            className="rounded-lg border border-white/60 px-5 py-2.5 text-sm font-semibold text-white transition hover:bg-white/10"
          >
            Create an account
          </Link>
        </div>
      </section>

      <section className="grid gap-4 sm:grid-cols-3">
        {steps.map((s, i) => (
          <div key={s.title} className={cardClass}>
            <span className="flex h-8 w-8 items-center justify-center rounded-full bg-indigo-50 text-sm font-bold text-indigo-700">
              {i + 1}
            </span>
            <h2 className="mt-3 font-semibold">{s.title}</h2>
            <p className="mt-1 text-sm text-slate-600">{s.text}</p>
          </div>
        ))}
      </section>

      <section className="rounded-2xl border border-indigo-100 bg-indigo-50 p-8 text-center">
        <h2 className="text-xl font-semibold">Do you offer a service?</h2>
        <p className="mt-2 text-sm text-slate-600">
          Create a provider account, set your working hours, and let customers book you online.
        </p>
        <Link
          href="/register"
          className="mt-4 inline-block rounded-lg bg-indigo-600 px-5 py-2.5 text-sm font-semibold text-white transition hover:bg-indigo-700"
        >
          Become a provider
        </Link>
      </section>
    </div>
  );
}
