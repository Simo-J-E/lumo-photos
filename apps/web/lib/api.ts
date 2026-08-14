export async function api<T>(path: string): Promise<T> {
  const base = process.env.API_INTERNAL_URL ?? "http://localhost:8080";
  const response = await fetch(`${base}/api${path}`, { cache: "no-store" });
  if (!response.ok) throw new Error(`API request failed with ${response.status}`);
  return response.json() as Promise<T>;
}

export function euro(cents: number) {
  return new Intl.NumberFormat("en-FI", { style: "currency", currency: "EUR", minimumFractionDigits: 0 }).format(cents / 100);
}

export function displayDate(value: string) {
  return new Intl.DateTimeFormat("en-FI", { dateStyle: "medium", timeZone: "Europe/Helsinki" }).format(new Date(value));
}

