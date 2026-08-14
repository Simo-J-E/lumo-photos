import Link from "next/link";
import { api, displayDate, euro } from "@/lib/api";
import type { PhotographerCard } from "@/lib/types";

export const dynamic = "force-dynamic";
type Params = Record<string, string | string[] | undefined>;

function value(params: Params, key: string) { const current = params[key]; return Array.isArray(current) ? current[0] ?? "" : current ?? ""; }

export default async function Photographers({ searchParams }: { searchParams: Promise<Params> }) {
  const params = await searchParams;
  const query = new URLSearchParams();
  for (const key of ["city", "eventType", "budget", "rating", "sort"]) { const current = value(params, key); if (current) query.set(key, current); }
  if (value(params, "verified") === "true") query.set("verified", "true");
  const photographers = await api<PhotographerCard[]>(`/public/photographers?${query.toString()}`);
  return <>
    <header className="page-head"><div className="shell"><p className="eyebrow">Photographers in Finland</p><h1>Find your photographer</h1><p className="lede">Compare {photographers.length} matching profiles. Every listed cost includes VAT and the booking fee.</p></div></header>
    <div className="shell search-layout">
      <form className="filters" action="/photographers">
        <h2>Filters</h2>
        <div className="field"><label htmlFor="city">City</label><input id="city" name="city" defaultValue={value(params, "city")} placeholder="Helsinki" /></div>
        <div className="field"><label htmlFor="eventType">Event type</label><select id="eventType" name="eventType" defaultValue={value(params, "eventType")}><option value="">Any event</option><option>Weddings</option><option>Proposals</option><option>Engagements</option><option>Graduations</option><option>Families</option><option>Private events</option><option>Company events</option></select></div>
        <div className="field"><label htmlFor="date">Available date</label><input id="date" name="date" type="date" defaultValue={value(params, "date")} /></div>
        <div className="field"><label htmlFor="budget">Maximum budget</label><select id="budget" name="budget" defaultValue={value(params, "budget")}><option value="">Any budget</option><option value="300">€300</option><option value="500">€500</option><option value="800">€800</option><option value="1500">€1,500</option><option value="2500">€2,500</option></select></div>
        <div className="field"><label htmlFor="rating">Minimum rating</label><select id="rating" name="rating" defaultValue={value(params, "rating")}><option value="">Any rating</option><option value="4.5">4.5</option><option value="4.7">4.7</option><option value="4.9">4.9</option></select></div>
        <div className="field"><label htmlFor="sort">Sort by</label><select id="sort" name="sort" defaultValue={value(params, "sort")}><option value="recommended">Recommended</option><option value="price">Lowest price</option><option value="rating">Highest rating</option><option value="reviews">Most reviewed</option></select></div>
        <label><input name="verified" type="checkbox" value="true" defaultChecked={value(params, "verified") === "true"} style={{ width: 20, minHeight: 20, marginRight: 8 }} /> Verified only</label>
        <button className="button" type="submit">Apply filters</button>
        <Link href="/photographers">Clear filters</Link>
      </form>
      <section aria-label="Search results"><div className="results">
        {photographers.length === 0 && <div><h2>No matches</h2><p>Try a nearby city or a larger budget.</p><Link href="/photographers">Clear filters</Link></div>}
        {photographers.map(x => <article className="result-card" key={x.id}>
          <Link href={`/photographers/${x.slug}`}><img src={x.portraitUrl} alt={`${x.displayName}, ${x.style} photographer`} /></Link>
          <div className="result-content"><div className="card-meta"><span>{x.city}</span><span>{x.rating.toFixed(1)} / 5, {x.reviewCount} reviews</span></div><h2><Link href={`/photographers/${x.slug}`}>{x.displayName}</Link></h2><p>{x.specialties}. {x.style} style.</p>{x.isVerified && <p><span className="verified">Identity and business verified</span></p>}<div className="actions"><div><strong>From {euro(x.startingPriceCents)}</strong><br /><span className="muted">Next available {displayDate(x.nextAvailableDate)}</span></div><Link className="button" href={`/photographers/${x.slug}`}>View profile</Link></div></div>
        </article>)}
      </div></section>
    </div>
  </>;
}

