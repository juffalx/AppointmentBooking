export function money(value: number) {
  return new Intl.NumberFormat("en-ET", { style: "currency", currency: "ETB" }).format(value);
}

export function dateTime(iso: string) {
  return new Date(iso).toLocaleString("en-GB", { dateStyle: "medium", timeStyle: "short" });
}
