import { notFound } from "next/navigation";
import { BookingForm } from "@/components/BookingForm";
import { api } from "@/lib/api";
import type { Extra, Profile } from "@/lib/types";

export const dynamic = "force-dynamic";

export default async function BookingPage({ params, searchParams }: { params: Promise<{ slug: string }>; searchParams: Promise<{ package?: string }> }) {
  const { slug } = await params;
  let profile: Profile;
  try { profile = await api<Profile>(`/public/photographers/${slug}`); } catch { notFound(); }
  const extras = await api<Extra[]>("/public/extras");
  return <div className="form-page"><BookingForm photographerName={profile.displayName} packages={profile.packages} extras={extras} initialPackageId={(await searchParams).package} /></div>;
}

