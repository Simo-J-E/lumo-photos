import Link from "next/link";
import { api, euro } from "@/lib/api";
import type { Category, PhotographerCard as Photographer, Review } from "@/lib/types";
import { PhotographerCard } from "@/components/PhotographerCard";

export const dynamic = "force-dynamic";

type HomeData = { featured: Photographer[]; categories: Category[]; reviews: Review[] };

export default async function Home() {
  const data = await api<HomeData>("/public/home");
  const minDate = new Date().toISOString().slice(0, 10);
  const structuredData = {
    "@context": "https://schema.org", "@type": "Service", name: "Lumo Photos photography booking",
    provider: { "@type": "Organization", name: "Lumo Photos" }, areaServed: "Finland",
    offers: { "@type": "AggregateOffer", lowPrice: 220, highPrice: 2290, priceCurrency: "EUR" }
  };
  return <>
    <script type="application/ld+json" dangerouslySetInnerHTML={{ __html: JSON.stringify(structuredData) }} />
    <section className="hero">
      <div className="shell">
        <div className="hero-copy">
          <div><p className="eyebrow">Photographers across Finland</p><h1>Find a photographer you trust.</h1></div>
          <div><p className="lede">Compare real portfolios, see clear prices, and reserve your date.</p><div className="actions"><Link className="button" href="/photographers">Find photographers</Link><Link className="button button-secondary" href="/photographer-signup">Join as a photographer</Link></div></div>
        </div>
        <form className="search-panel" action="/photographers">
          <div className="field"><label htmlFor="eventType">Event</label><select id="eventType" name="eventType" defaultValue=""><option value="">All event types</option>{data.categories.map(x => <option key={x.slug} value={x.name}>{x.name}</option>)}</select></div>
          <div className="field"><label htmlFor="city">City</label><input id="city" name="city" placeholder="Turku" /></div>
          <div className="field"><label htmlFor="date">Date</label><input id="date" name="date" type="date" min={minDate} /></div>
          <button className="button" type="submit">Search</button>
        </form>
      </div>
    </section>

    <section className="section section-rule"><div className="shell"><div className="section-heading"><div><p className="eyebrow">Featured photographers</p><h2>Experienced people, clear portfolios</h2></div><Link href="/photographers">View all photographers</Link></div><div className="photo-grid">{data.featured.map(x => <PhotographerCard key={x.id} photographer={x} />)}</div></div></section>

    <section className="section section-rule"><div className="shell"><div className="section-heading"><div><p className="eyebrow">Services</p><h2>Choose what you need photographed</h2></div></div><div className="category-grid">{data.categories.map(x => <Link className="category-link" href={`/${x.slug}`} key={x.slug}><h3>{x.name}</h3><p>{x.description}</p><strong>From {euro(x.startingPriceCents)}</strong></Link>)}</div></div></section>

    <section className="section section-rule"><div className="shell"><div className="section-heading"><div><p className="eyebrow">How booking works</p><h2>Know the price before you reserve</h2></div></div><div className="steps"><div className="step"><h3>Compare photographers</h3><p>Filter by location, event, budget, style, rating, and availability.</p></div><div className="step"><h3>Choose a package</h3><p>See the included hours, delivery time, travel price, and cancellation terms.</p></div><div className="step"><h3>Pay the deposit</h3><p>Reserve with a 30% deposit. The remaining balance is due 14 days before the event.</p></div></div></div></section>

    <section className="section section-rule"><div className="shell"><div className="section-heading"><div><p className="eyebrow">Verified reviews</p><h2>Feedback from completed bookings</h2></div></div><div className="review-grid">{data.reviews.map((x, index) => <blockquote className="review" key={`${x.customerName}-${index}`}><div className="rating">{x.rating} / 5</div><p>“{x.body}”</p><footer>{x.customerName}, booked {x.photographerName}</footer></blockquote>)}</div></div></section>

    <section className="section signup-band"><div className="shell signup-inner"><div><p className="eyebrow">For photographers</p><h2>Manage enquiries, dates, and bookings in one place.</h2></div><div><p>List packages with clear prices. Lumo keeps a 12% commission from completed bookings.</p><Link className="button" href="/photographer-signup">Join as a photographer</Link></div></div></section>
  </>;
}

