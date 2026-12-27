import { requireRole } from "@/lib/guard";
import AppointmentsList from "@/components/AppointmentsList";

export default async function AppointmentsPage() {
  const role = await requireRole("Customer", "Provider");

  return (
    <div className="space-y-6">
      <h1 className="text-2xl font-bold text-slate-900">{role === "Provider" ? "Appointments" : "My appointments"}</h1>
      <AppointmentsList role={role} />
    </div>
  );
}
