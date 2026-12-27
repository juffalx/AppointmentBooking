import { requireRole } from "@/lib/guard";
import UsersTable from "@/components/admin/UsersTable";

export default async function AdminPage() {
  await requireRole("Admin");

  return (
    <div className="space-y-6">
      <h1 className="text-2xl font-bold text-slate-900">Users</h1>
      <UsersTable />
    </div>
  );
}
