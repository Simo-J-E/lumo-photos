import type { Metadata } from "next";
import Link from "next/link";
import { notFound } from "next/navigation";
import { api, euro } from "@/lib/api";
import type { Profile } from "@/lib/types";
import { PortfolioGallery } from "@/components/PortfolioGallery";

export const dynamic = "force-dynamic";

export async function generateMetadata({ params }: { params: Promise<{ slug: string }> }): Promise<Metadata> {
  try { const profile = await api<Profile>(`/public/photographers/${(await params).slug}`); return { title: `${profile.displayName}, photographer in ${profile.city}`, description: profile.biography }; }
  catch { return { title: "Photographer" }; }
}

export default async function PhotographerProfile({ params }: { params: Promise<{ slug: string }> }) {
  const { slug } = await params;
  let profile: Profile;
  try { profile = await api<Profile>(`/public/photographers/${slug}`); } catch { notFound(); }
  const firstPackage = profile.packages[0];
  const structuredData = { "@context": "https://schema.org", "@type": "LocalBusiness", name: profile.displayName, address: { "@type": "PostalAddress", addressLocality: profile.city, addressCountry: "FI" }, aggregateRating: { "@type": "AggregateRating", ratingValue: profile.rating, reviewCount: profile.reviewCount } };
  return <>
    <script type="application/ld+json" dangerouslySetInnerHTML={{ __html: JSON.stringify(structuredData) }} />
    <div className="shell profile-head"><img src={profile.portraitUrl} alt={`${profile.displayName}, photographer in ${profile.city}`} /><div className="profile-title"><p className="eyebrow">{profile.city} · {profile.style}</p><h1>{profile.displayName}</h1><div className="profile-stats"><strong>{profile.rating.toFixed(1)} / 5</strong><span>{profile.reviewCount} reviews</span>{profile.isVerified && <span className="verified">Verified</span>}</div><p className="lede">{profile.biography}</p><p><strong>Specialties:</strong> {profile.specialties}</p><p><strong>Languages:</strong> {profile.languages}</p><p className="muted">{profile.responseTime}</p></div></div>
    <div className="section-rule"><div className="shell section profile-layout"><div>
      <section><p className="eyebrow">Portfolio</p><h2>Recent work</h2><PortfolioGallery items={profile.portfolio} /></section>
      <section className="section"><p className="eyebrow">Packages</p><h2>Clear prices and deliverables</h2>{profile.packages.map(item => <article className="package" key={item.id}><div className="card-meta"><span>{item.category}</span><span>{item.durationMinutes / 60 >= 1 ? `${item.durationMinutes / 60} hours` : `${item.durationMinutes} minutes`}</span></div><h3>{item.name}</h3><p>{item.description}</p><div className="actions"><span className="package-price">{euro(item.priceCents)}</span><Link className="button" href={`/booking/${profile.slug}?package=${item.id}`}>Book this package</Link></div></article>)}</section>
      <section><p className="eyebrow">Reviews</p><h2>Verified customer feedback</h2><div className="review-grid">{profile.reviews.slice(0, 3).map(item => <blockquote className="review" key={item.id}><div className="rating">{item.rating} / 5</div><p>“{item.body}”</p><footer>{item.customerName}, verified booking</footer></blockquote>)}</div></section>
      <section className="section"><h2>Booking details</h2><h3>Travel</h3><p>Travel within 30 km is included. Extra travel costs €0.65 per km. The full cost appears before payment.</p><h3>Cancellation</h3><p>{profile.cancellationTerms}</p><h3>Availability</h3><p>Choose a date during booking. Availability is checked before checkout and again before confirmation.</p></section>
    </div><aside className="booking-aside"><p className="eyebrow">Book {profile.displayName}</p><h2>{firstPackage ? `From ${euro(firstPackage.priceCents)}` : "Ask for availability"}</h2><p>Pay a 30% deposit today. The remaining balance is due 14 days before the event.</p>{firstPackage && <Link className="button" href={`/booking/${profile.slug}?package=${firstPackage.id}`}>Check date and price</Link>}<p className="muted">Prices include VAT and the Lumo booking fee.</p></aside></div></div>
  </>;
}
