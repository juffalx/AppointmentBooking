import { cookies } from "next/headers";
import Link from "next/link";
import { publicApi } from "@/lib/server-api";
import { dateTime, money } from "@/lib/format";
import type { ProviderReviews, ServiceItem } from "@/lib/types";
import { cardClass } from "@/components/styles";
import BookingPanel from "@/components/BookingPanel";

export default async function ServiceDetailPage({ params }: { params: Promise<{ id: string }> }) {
  const { id } = await params;
  const service = await publicApi<ServiceItem>(`services/${id}`);
  const reviews = await publicApi<ProviderReviews>(`providers/${service.providerId}/reviews`);
  const role = (await cookies()).get("role")?.value ?? null;

  return (
    <div className="space-y-6">
      <Link href="/services" className="text-sm text-gray-600 underline">
        Back to services
      </Link>

      <div className={cardClass}>
        <p className="inline-block rounded-full bg-indigo-50 px-2 py-0.5 text-xs font-medium text-indigo-700">{service.categoryName}</p>
        <h1 className="mt-1 text-2xl font-bold text-slate-900">{service.name}</h1>
        <p className="text-gray-600">by {service.providerName}</p>
        <div className="mt-4 flex gap-6 text-sm">
          <span>{service.durationMinutes} minutes</span>
          <span className="font-semibold text-indigo-700">{money(service.price)}</span>
          <span>
            {reviews.count === 0 ? "No reviews yet" : `${reviews.averageRating} / 5 (${reviews.count} reviews)`}
          </span>
        </div>
      </div>

      <BookingPanel serviceId={service.id} role={role} />

      {reviews.items.length > 0 && (
        <div className="space-y-3">
          <h2 className="text-lg font-semibold">Reviews</h2>
          {reviews.items.slice(0, 5).map((r) => (
            <div key={r.id} className={cardClass}>
              <p className="text-sm font-medium">
                {r.customerName} - {r.rating} / 5
              </p>
              {r.comment && <p className="mt-1 text-sm text-gray-700">{r.comment}</p>}
              <p className="mt-1 text-xs text-gray-500">{dateTime(r.createdAt)}</p>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
