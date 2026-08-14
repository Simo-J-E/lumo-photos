"use client";

import Link from "next/link";
import { useEffect, useState } from "react";
import { euro } from "@/lib/api";

type Data = { displayName: string; isApproved: boolean; rating: number; portfolioCount: number; packageCount: number; earningsCents: number; bookings: { reference: string; eventType: string; startUtc: string; status: string; totalCents: number }[] };

export function PhotographerDashboard() {
  const [data, setData] = useState<Data | null>(null); const [state, setState] = useState<"loading" | "ready" | "denied">("loading");
  useEffect(() => { fetch("/api/dashboard/photographer", { credentials: "include" }).then(async response => { if (!response.ok) { setState("denied"); return; } setData(await response.json()); setState("ready"); }).catch(() => setState("denied")); }, []);
  if (state === "loading") return <div className="shell dashboard">Loading dashboard…</div>;
  if (!data) return <div className="shell dashboard"><h1>Photographer sign-in required</h1><p>Use a photographer account to open this area.</p><Link className="button" href="/login">Sign in</Link></div>;
  return <div className="shell dashboard"><div className="section-heading"><div><p className="eyebrow">Photographer dashboard</p><h1>{data.displayName}</h1><p>{data.isApproved ? "Profile published" : "Waiting for admin approval"}</p></div><div className="actions"><Link className="button button-secondary" href="/photographers/aino-lehto">View public profile</Link><Link className="button" href="/photographer-signup">Edit and resubmit</Link></div></div><div className="stat-grid"><div className="stat"><span>Rating</span><strong>{data.rating.toFixed(1)}</strong></div><div className="stat"><span>Portfolio</span><strong>{data.portfolioCount}</strong></div><div className="stat"><span>Packages</span><strong>{data.packageCount}</strong></div><div className="stat"><span>Paid out</span><strong>{euro(data.earningsCents)}</strong></div></div><h2>Bookings</h2>{data.bookings.length === 0 ? <p>No bookings assigned yet.</p> : <table><thead><tr><th>Reference</th><th>Event</th><th>Date</th><th>Status</th><th>Value</th></tr></thead><tbody>{data.bookings.map(x => <tr key={x.reference}><td>{x.reference}</td><td>{x.eventType}</td><td>{new Date(x.startUtc).toLocaleDateString("en-FI")}</td><td>{x.status}</td><td>{euro(x.totalCents)}</td></tr>)}</tbody></table>}</div>;
}

