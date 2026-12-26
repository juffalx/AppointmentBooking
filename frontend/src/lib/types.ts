export type Category = { id: number; name: string };

export type ServiceItem = {
  id: string;
  providerId: string;
  providerName: string;
  categoryId: number;
  categoryName: string;
  name: string;
  durationMinutes: number;
  price: number;
  isActive: boolean;
};

export type Paged<T> = { items: T[]; page: number; pageSize: number; total: number };

export type Slot = { startUtc: string; endUtc: string; localStart: string };

export type Appointment = {
  id: string;
  serviceId: string;
  serviceName: string;
  providerId: string;
  providerName: string;
  customerId: string;
  startUtc: string;
  endUtc: string;
  status: string;
  notes: string | null;
};

export type ProviderReviews = {
  averageRating: number;
  count: number;
  items: { id: string; rating: number; comment: string | null; createdAt: string; customerName: string }[];
};

export type NotificationItem = {
  id: string;
  title: string;
  message: string;
  isRead: boolean;
  createdAt: string;
};

export type ProviderProfile = { id: string; businessName: string; bio: string | null; timeZone: string };

export type WorkingHour = { id: string; dayOfWeek: string; startTime: string; endTime: string };

export type BlockedTime = { id: string; startUtc: string; endUtc: string; reason: string | null };

export type AdminUser = {
  id: string;
  email: string;
  fullName: string;
  role: string;
  isDisabled: boolean;
  createdAt: string;
};
