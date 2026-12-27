import Link from "next/link";
import { publicApi } from "@/lib/server-api";
import { money } from "@/lib/format";
import type { Category, Paged, ServiceItem } from "@/lib/types";
import { cardClass } from "@/components/styles";

type Props = { searchParams: Promise<{ categoryId?: string; page?: string }> };

function pageLink(categoryId: string | undefined, page: number) {
  const params = new URLSearchParams({ page: String(page) });
  if (categoryId) params.set("categoryId", categoryId);
  return `/services?${params}`;
}

export default async function ServicesPage({ searchParams }: Props) {
  const { categoryId, page = "1" } = await searchParams;

  const query = new URLSearchParams({ page, pageSize: "9" });
  if (categoryId) query.set("categoryId", categoryId);

  const [categories, result] = await Promise.all([
    publicApi<Category[]>("categories"),
    publicApi<Paged<ServiceItem>>(`services?${query}`),
  ]);

  const totalPages = Math.max(1, Math.ceil(result.total / result.pageSize));
  const chip = "rounded-full border px-3 py-1 text-sm";

  return (
    <div className="space-y-6">
      <h1 className="text-2xl font-bold text-slate-900">Services</h1>

      <div className="flex flex-wrap gap-2">
        <Link
          href="/services"
          className={`${chip} ${!categoryId ? "border-indigo-600 bg-indigo-600 text-white" : "border-gray-300 hover:bg-gray-100"}`}
        >
          All
        </Link>
        {categories.map((c) => (
          <Link
            key={c.id}
            href={`/services?categoryId=${c.id}`}
            className={`${chip} ${categoryId === String(c.id) ? "border-indigo-600 bg-indigo-600 text-white" : "border-gray-300 hover:bg-gray-100"}`}
          >
            {c.name}
          </Link>
        ))}
      </div>

      {result.items.length === 0 ? (
        <p className="text-gray-600">No services found.</p>
      ) : (
        <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
          {result.items.map((s) => (
            <Link key={s.id} href={`/services/${s.id}`} className={`${cardClass} block hover:border-indigo-400 hover:shadow-md`}>
              <p className="inline-block rounded-full bg-indigo-50 px-2 py-0.5 text-xs font-medium text-indigo-700">{s.categoryName}</p>
              <h2 className="mt-1 text-lg font-semibold">{s.name}</h2>
              <p className="text-sm text-gray-600">{s.providerName}</p>
              <div className="mt-4 flex items-center justify-between text-sm">
                <span>{s.durationMinutes} min</span>
                <span className="font-semibold text-indigo-700">{money(s.price)}</span>
              </div>
            </Link>
          ))}
        </div>
      )}

      {totalPages > 1 && (
        <div className="flex items-center justify-center gap-4 text-sm">
          {result.page > 1 && (
            <Link href={pageLink(categoryId, result.page - 1)} className="underline">
              Previous
            </Link>
          )}
          <span>
            Page {result.page} of {totalPages}
          </span>
          {result.page < totalPages && (
            <Link href={pageLink(categoryId, result.page + 1)} className="underline">
              Next
            </Link>
          )}
        </div>
      )}
    </div>
  );
}
