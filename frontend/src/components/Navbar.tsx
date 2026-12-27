import Link from "next/link";
import LogoutButton from "./LogoutButton";
import NotificationBell from "./NotificationBell";

type NavLink = { href: string; label: string };

function linksFor(role: string | null): NavLink[] {
  if (role === "Admin") return [{ href: "/admin", label: "Users" }];
  if (role === "Provider") {
    return [
      { href: "/provider", label: "My business" },
      { href: "/appointments", label: "Appointments" },
    ];
  }
  if (role === "Customer") return [{ href: "/appointments", label: "My appointments" }];
  return [];
}

const link = "text-slate-600 transition hover:text-indigo-600";

export default function Navbar({ role }: { role: string | null }) {
  return (
    <header className="sticky top-0 z-10 border-b border-slate-200 bg-white/90 backdrop-blur">
      <nav className="mx-auto flex max-w-5xl flex-wrap items-center gap-6 px-4 py-3 text-sm">
        <Link href="/" className="flex items-center gap-2 font-semibold text-slate-900">
          <span className="flex h-7 w-7 items-center justify-center rounded-lg bg-indigo-600 text-sm font-bold text-white">
            A
          </span>
          Appointment Booking
        </Link>
        <Link href="/services" className={link}>
          Services
        </Link>
        {linksFor(role).map((l) => (
          <Link key={l.href} href={l.href} className={link}>
            {l.label}
          </Link>
        ))}
        <div className="ml-auto flex items-center gap-4">
          {role ? (
            <>
              <NotificationBell />
              <Link href="/dashboard" className={link}>
                Dashboard
              </Link>
              <span className="rounded-full bg-indigo-50 px-3 py-1 text-xs font-medium text-indigo-700">{role}</span>
              <LogoutButton />
            </>
          ) : (
            <>
              <Link href="/login" className={link}>
                Login
              </Link>
              <Link
                href="/register"
                className="rounded-lg bg-indigo-600 px-3 py-1.5 font-medium text-white transition hover:bg-indigo-700"
              >
                Register
              </Link>
            </>
          )}
        </div>
      </nav>
    </header>
  );
}
