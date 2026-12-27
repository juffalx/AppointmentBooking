import { requireRole } from "@/lib/guard";
import NotificationsList from "@/components/NotificationsList";

export default async function NotificationsPage() {
  await requireRole();

  return (
    <div className="space-y-6">
      <h1 className="text-2xl font-bold text-slate-900">Notifications</h1>
      <NotificationsList />
    </div>
  );
}
