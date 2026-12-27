import { requireRole } from "@/lib/guard";
import ProfileForm from "@/components/provider/ProfileForm";
import ServicesManager from "@/components/provider/ServicesManager";
import WorkingHoursManager from "@/components/provider/WorkingHoursManager";
import BlockedTimesManager from "@/components/provider/BlockedTimesManager";

export default async function ProviderPage() {
  await requireRole("Provider");

  return (
    <div className="space-y-10">
      <h1 className="text-2xl font-bold text-slate-900">My business</h1>

      <section className="space-y-3">
        <h2 className="text-lg font-semibold">Profile</h2>
        <ProfileForm />
      </section>

      <section className="space-y-3">
        <h2 className="text-lg font-semibold">Services</h2>
        <ServicesManager />
      </section>

      <section className="space-y-3">
        <h2 className="text-lg font-semibold">Working hours</h2>
        <WorkingHoursManager />
      </section>

      <section className="space-y-3">
        <h2 className="text-lg font-semibold">Days off and breaks</h2>
        <BlockedTimesManager />
      </section>
    </div>
  );
}
