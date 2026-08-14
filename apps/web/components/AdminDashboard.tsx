"use client";

import Link from "next/link";
import { useEffect, useState } from "react";
import { euro } from "@/lib/api";

type Data = { customers: number; photographers: number; pendingApprovals: number; bookings: number; grossBookingCents: number; settings: { id: string; key: string; value: string }[]; recentAudit: { id: string; action: string; target: string; reason: string; createdAtUtc: string }[] };

export function AdminDashboard() {
  const [data, setData] = useState<Data | null>(null); const [loading, setLoading] = useState(true);
  useEffect(() => { fetch("/api/dashboard/admin", { credentials: "include" }).then(async response => { if (response.ok) setData(await response.json()); }).finally(() => setLoading(false)); }, []);
  if (loading) return <div className="shell dashboard">Loading admin…</div>;
  if (!data) return <div className="shell dashboard"><h1>Admin sign-in required</h1><p>Use the development admin account.</p><Link className="button" href="/login">Sign in</Link></div>;
  return <div className="shell dashboard"><p className="eyebrow">Administration</p><h1>Lumo Photos dashboard</h1><div className="stat-grid"><div className="stat"><span>Customers</span><strong>{data.customers}</strong></div><div className="stat"><span>Photographers</span><strong>{data.photographers}</strong></div><div className="stat"><span>Bookings</span><strong>{data.bookings}</strong></div><div className="stat"><span>Booking value</span><strong>{euro(data.grossBookingCents)}</strong></div></div><div className="profile-layout"><section><h2>Approval queue</h2>{data.pendingApprovals === 0 ? <p>No profiles waiting for approval.</p> : <p><strong>{data.pendingApprovals}</strong> profile application is waiting for review.</p>}<h2>Recent audit events</h2>{data.recentAudit.length === 0 ? <p>No sensitive admin actions recorded.</p> : <table><thead><tr><th>Action</th><th>Reason</th><th>Time</th></tr></thead><tbody>{data.recentAudit.map(x => <tr key={x.id}><td>{x.action}</td><td>{x.reason}</td><td>{new Date(x.createdAtUtc).toLocaleString("en-FI")}</td></tr>)}</tbody></table>}</section><aside className="booking-aside"><h2>Price rules</h2>{data.settings.map(x => <div className="summary-row" key={x.id}><span>{x.key}</span><strong>{x.value}</strong></div>)}<p className="muted">Production changes require a reason and create an audit event.</p></aside></div></div>;
}

