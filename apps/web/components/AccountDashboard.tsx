"use client";

import Link from "next/link";
import { useEffect, useState } from "react";
import { euro } from "@/lib/api";

type User = { displayName: string; email: string; roles: string[] };
type Booking = { id: string; reference: string; eventType: string; location: string; startUtc: string; status: string; paymentStatus: string; totalCents: number; depositCents: number; balanceCents: number; photographer: string; package: string };

export function AccountDashboard() {
  const [user, setUser] = useState<User | null>(null); const [bookings, setBookings] = useState<Booking[]>([]); const [loading, setLoading] = useState(true);
  useEffect(() => { Promise.all([fetch("/api/auth/me", { credentials: "include" }), fetch("/api/bookings/mine", { credentials: "include" })]).then(async ([me, mine]) => { if (me.ok) setUser(await me.json()); if (mine.ok) setBookings(await mine.json()); }).finally(() => setLoading(false)); }, []);
  async function logout() { await fetch("/api/auth/logout", { method: "POST", credentials: "include" }); window.location.href = "/"; }
  function exportData() { const blob = new Blob([JSON.stringify({ user, bookings }, null, 2)], { type: "application/json" }); const href = URL.createObjectURL(blob); const anchor = document.createElement("a"); anchor.href = href; anchor.download = "lumo-account-export.json"; anchor.click(); URL.revokeObjectURL(href); }
  if (loading) return <div className="shell dashboard"><p>Loading account…</p></div>;
  if (!user) return <div className="shell dashboard"><h1>Sign in required</h1><p>Sign in to view bookings and receipts.</p><Link className="button" href="/login">Sign in</Link></div>;
  return <div className="shell dashboard"><div className="section-heading"><div><p className="eyebrow">Customer account</p><h1>{user.displayName}</h1><p>{user.email}</p></div><div className="actions">{user.roles.includes("Photographer") && <Link href="/photographer/dashboard">Photographer dashboard</Link>}{user.roles.includes("Admin") && <Link href="/admin">Admin</Link>}<button className="button button-secondary" onClick={logout}>Sign out</button></div></div><div className="stat-grid"><div className="stat"><span>Bookings</span><strong>{bookings.length}</strong></div><div className="stat"><span>Confirmed</span><strong>{bookings.filter(x => x.status === "Confirmed").length}</strong></div><div className="stat"><span>Paid deposits</span><strong>{euro(bookings.filter(x => x.paymentStatus === "Paid").reduce((sum, x) => sum + x.depositCents, 0))}</strong></div><div className="stat"><span>Upcoming</span><strong>{bookings.filter(x => new Date(x.startUtc) > new Date()).length}</strong></div></div><div className="section-heading"><h2>My bookings</h2><div className="actions"><button className="button button-secondary" onClick={exportData}>Export my data</button><Link className="button" href="/photographers">New booking</Link></div></div>{bookings.length === 0 ? <p>No bookings yet.</p> : <table><thead><tr><th>Reference</th><th>Photographer</th><th>Event</th><th>Date</th><th>Status</th><th>Total</th></tr></thead><tbody>{bookings.map(x => <tr key={x.id}><td>{x.reference}</td><td>{x.photographer}</td><td>{x.package}</td><td>{new Intl.DateTimeFormat("en-FI", { dateStyle: "medium", timeStyle: "short", timeZone: "Europe/Helsinki" }).format(new Date(x.startUtc))}</td><td>{x.status}</td><td>{euro(x.totalCents)}</td></tr>)}</tbody></table>}</div>;
}

