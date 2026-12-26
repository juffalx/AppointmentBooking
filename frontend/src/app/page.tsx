import Link from "next/link";
import { buttonClass } from "@/components/styles";

export default function HomePage() {
  return (
    <section className="py-16 text-center">
      <h1 className="text-4xl font-bold">Book an appointment in minutes</h1>
      <p className="mx-auto mt-4 max-w-xl text-gray-600">
        Find a provider, see the free times, and book online. Providers manage their services and schedule in one place.
      </p>
      <div className="mt-8 flex justify-center gap-3">
        <Link href="/services" className={buttonClass}>
          Browse services
        </Link>
        <Link href="/register" className="rounded border border-gray-300 px-4 py-2 text-sm hover:bg-gray-100">
          Create an account
        </Link>
      </div>
    </section>
  );
}
