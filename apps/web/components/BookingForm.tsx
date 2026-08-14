"use client";

import Link from "next/link";
import { useEffect, useMemo, useState } from "react";
import { euro } from "@/lib/api";
import type { Extra, Package } from "@/lib/types";

type Quote = { packagePriceCents: number; extrasCents: number; travelCents: number; taxCents: number; totalCents: number; depositCents: number; balanceCents: number };

export function BookingForm({ photographerName, packages, extras, initialPackageId }: { photographerName: string; packages: Package[]; extras: Extra[]; initialPackageId?: string }) {
  const [packageId, setPackageId] = useState(initialPackageId && packages.some(x => x.id === initialPackageId) ? initialPackageId : packages[0]?.id ?? "");
  const [start, setStart] = useState("");
  const [location, setLocation] = useState("");
  const [distance, setDistance] = useState(15);
  const [selectedExtras, setSelectedExtras] = useState<string[]>([]);
  const [card, setCard] = useState("4242 4242 4242 4242");
  const [quote, setQuote] = useState<Quote | null>(null);
  const [error, setError] = useState("");
  const [result, setResult] = useState<{ reference: string } | null>(null);
  const [loading, setLoading] = useState(false);
  const quoteKey = useMemo(() => `${packageId}-${distance}-${selectedExtras.join()}`, [packageId, distance, selectedExtras]);

  useEffect(() => {
    if (!packageId) return;
    const controller = new AbortController();
    const timer = setTimeout(async () => {
      try {
        const response = await fetch("/api/bookings/quote", { method: "POST", headers: { "Content-Type": "application/json" }, body: JSON.stringify({ packageId, distanceKm: distance, extraIds: selectedExtras }), signal: controller.signal });
        if (response.ok) setQuote(await response.json());
      } catch (exception) { if ((exception as Error).name !== "AbortError") setError("Could not update the price. Try again."); }
    }, 150);
    return () => { controller.abort(); clearTimeout(timer); };
  }, [quoteKey, packageId, distance, selectedExtras]);

  function toggleExtra(id: string) { setSelectedExtras(current => current.includes(id) ? current.filter(x => x !== id) : [...current, id]); }

  async function submit(event: React.FormEvent) {
    event.preventDefault(); setError(""); setLoading(true);
    try {
      const response = await fetch("/api/bookings", { method: "POST", credentials: "include", headers: { "Content-Type": "application/json" }, body: JSON.stringify({ packageId, startUtc: new Date(start).toISOString(), location, distanceKm: distance, extraIds: selectedExtras, paymentCardNumber: card }) });
      const body = await response.json().catch(() => ({}));
      if (response.status === 401) { setError("Sign in before payment. Your selections will stay on this page."); return; }
      if (!response.ok) { setError(body.title ?? "Booking could not be confirmed."); return; }
      setResult(body);
    } catch { setError("The service is unavailable. Try again."); }
    finally { setLoading(false); }
  }

  if (result) return <div className="success"><h2>Booking confirmed</h2><p>Your reference is <strong>{result.reference}</strong>.</p><p>A receipt and confirmation were created for your account.</p><Link className="button" href="/account">View my bookings</Link></div>;

  return <form className="form-card" onSubmit={submit}>
    <div><p className="eyebrow">Secure test checkout</p><h1>Book {photographerName}</h1><p>The date is checked again before confirmation.</p></div>
    {error && <div className="error" role="alert">{error} {error.startsWith("Sign in") && <Link href={`/login?next=${encodeURIComponent(window.location.pathname + window.location.search)}`}>Sign in here</Link>}</div>}
    <div className="field"><label htmlFor="package">Package</label><select id="package" value={packageId} onChange={event => setPackageId(event.target.value)}>{packages.map(x => <option key={x.id} value={x.id}>{x.name}, {euro(x.priceCents)}</option>)}</select></div>
    <div className="field"><label htmlFor="date">Event date and start time</label><input required id="date" type="datetime-local" min={new Date(Date.now() + 86400000).toISOString().slice(0, 16)} value={start} onChange={event => setStart(event.target.value)} /></div>
    <div className="field"><label htmlFor="location">Event address or city</label><input required id="location" maxLength={150} value={location} onChange={event => setLocation(event.target.value)} placeholder="Aurakatu 1, Turku" /></div>
    <div className="field"><label htmlFor="distance">Travel distance from photographer, km</label><input required id="distance" type="number" min="0" max="500" value={distance} onChange={event => setDistance(Number(event.target.value))} /><span className="muted">The first 30 km are included. Extra distance costs €0.65/km.</span></div>
    <fieldset><legend className="field-label">Extras</legend>{extras.map(x => <label key={x.id} style={{ display: "block", padding: ".4rem 0" }}><input type="checkbox" checked={selectedExtras.includes(x.id)} onChange={() => toggleExtra(x.id)} style={{ width: 20, minHeight: 20, marginRight: 10 }} />{x.name}, {euro(x.priceCents)}</label>)}</fieldset>
    {quote && <div className="summary" aria-live="polite"><div className="summary-row"><span>Package</span><span>{euro(quote.packagePriceCents)}</span></div><div className="summary-row"><span>Extras</span><span>{euro(quote.extrasCents)}</span></div><div className="summary-row"><span>Travel</span><span>{euro(quote.travelCents)}</span></div><div className="summary-row"><span>VAT</span><span>Included</span></div><div className="summary-row summary-total"><span>Total</span><span>{euro(quote.totalCents)}</span></div><div className="summary-row"><strong>Deposit due now</strong><strong>{euro(quote.depositCents)}</strong></div><div className="summary-row"><span>Remaining balance</span><span>{euro(quote.balanceCents)}</span></div></div>}
    <div className="field"><label htmlFor="card">Test card number</label><input required id="card" inputMode="numeric" autoComplete="cc-number" value={card} onChange={event => setCard(event.target.value)} /><span className="muted">Development mode accepts only 4242 4242 4242 4242. No real charge is made.</span></div>
    <p className="muted">By confirming, you accept the photographer’s cancellation terms and Lumo Photos terms.</p>
    <button className="button" disabled={loading || !quote} type="submit">{loading ? "Confirming…" : `Pay deposit${quote ? ` ${euro(quote.depositCents)}` : ""}`}</button>
  </form>;
}

