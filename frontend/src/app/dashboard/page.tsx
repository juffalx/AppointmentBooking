import Link from "next/link";
import { requireRole } from "@/lib/guard";
import MeCard from "@/components/MeCard";
import { cardClass } from "@/components/styles";

const hubs: Record<string, { href: string; title: string; text: string }[]> = {
  Customer: [
    { href: "/services", title: "Find a service", text: "Browse services and book a free time." },
    { href: "/appointments", title: "My appointments", text: "See, cancel and review your appointments." },
    { href: "/notifications", title: "Notifications", text: "Updates about your bookings." },
  ],
  Provider: [
    { href: "/provider", title: "My business", text: "Profile, services, working hours and days off." },
    { href: "/appointments", title: "Appointments", text: "Confirm, reject and complete booking requests." },
    { href: "/notifications", title: "Notifications", text: "New requests, cancellations and reviews." },
  ],
  Admin: [
    { href: "/admin", title: "Users", text: "See all users and disable or enable accounts." },
    { href: "/notifications", title: "Notifications", text: "Platform updates." },
  ],
};

export default async function DashboardPage() {
  const role = await requireRole();
  const cards = hubs[role] ?? [];

  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-2xl font-bold text-slate-900">Dashboard</h1>
        <p className="text-gray-600">You are signed in as {role}.</p>
      </div>

      <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
        {cards.map((c) => (
          <Link key={c.href} href={c.href} className={`${cardClass} block hover:border-indigo-400 hover:shadow-md`}>
            <h2 className="font-semibold">{c.title}</h2>
            <p className="mt-1 text-sm text-gray-600">{c.text}</p>
          </Link>
        ))}
      </div>

      <MeCard />
    </div>
  );
}
