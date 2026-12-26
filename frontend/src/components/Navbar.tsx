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

export default function Navbar({ role }: { role: string | null }) {
  return (
    <header className="border-b border-gray-200 bg-white">
      <nav className="mx-auto flex max-w-5xl flex-wrap items-center gap-6 px-4 py-3 text-sm">
        <Link href="/" className="font-semibold">
          Appointment Booking
        </Link>
        <Link href="/services" className="text-gray-600 hover:text-black">
          Services
        </Link>
        {linksFor(role).map((l) => (
          <Link key={l.href} href={l.href} className="text-gray-600 hover:text-black">
            {l.label}
          </Link>
        ))}
        <div className="ml-auto flex items-center gap-4">
          {role ? (
            <>
              <NotificationBell />
              <Link href="/dashboard" className="text-gray-600 hover:text-black">
                Dashboard
              </Link>
              <span className="rounded bg-gray-100 px-2 py-1">{role}</span>
              <LogoutButton />
            </>
          ) : (
            <>
              <Link href="/login" className="text-gray-600 hover:text-black">
                Login
              </Link>
              <Link href="/register" className="rounded bg-black px-3 py-1 text-white hover:bg-gray-800">
                Register
              </Link>
            </>
          )}
        </div>
      </nav>
    </header>
  );
}
