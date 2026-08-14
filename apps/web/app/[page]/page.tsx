import type { Metadata } from "next";
import Link from "next/link";
import { notFound } from "next/navigation";

type Content = { title: string; intro: string; body: React.ReactNode };

const services: Record<string, { title: string; intro: string; price: string; delivery: string }> = {
  weddings: { title: "Wedding photography", intro: "Coverage for small ceremonies, full wedding days, and everything between.", price: "€790", delivery: "Within four weeks" },
  proposals: { title: "Proposal photography", intro: "Location planning and discreet coverage of the proposal.", price: "€390", delivery: "Within two weeks" },
  engagements: { title: "Engagement photography", intro: "A guided 90-minute portrait session at a location you choose.", price: "€320", delivery: "Within two weeks" },
  graduations: { title: "Graduation photography", intro: "Individual and family portraits at school, outdoors, or in a studio.", price: "€220", delivery: "Within two weeks" },
  families: { title: "Family photography", intro: "A relaxed hour at home or outdoors with clear direction.", price: "€240", delivery: "Within two weeks" },
  "private-events": { title: "Private event photography", intro: "Natural coverage for birthdays, anniversaries, and other celebrations.", price: "€590", delivery: "Within three weeks" },
  "company-events": { title: "Company event photography", intro: "Event and team photography with commercial web rights.", price: "€750", delivery: "Within three weeks" }
};

function content(page: string): Content | null {
  const service = services[page];
  if (service) return { title: service.title, intro: service.intro, body: <><h2>What is included</h2><p>Each photographer lists exact hours, image count, editing, usage rights, and delivery terms on the package. Travel within 30 km is included. Extra travel costs €0.65 per km.</p><h2>Typical price and delivery</h2><ul><li>Starting price: {service.price}</li><li>Typical delivery: {service.delivery}</li><li>VAT and the platform fee are included in the listed price.</li></ul><h2>Find an available photographer</h2><p>Compare portfolios, reviews, languages, and open dates before reserving.</p><Link className="button" href={`/photographers?eventType=${encodeURIComponent(service.title.split(" ")[0])}`}>View relevant photographers</Link></> };
  const pages: Record<string, Content> = {
    "how-it-works": { title: "How Lumo Photos works", intro: "Compare, reserve, and manage photography bookings in one place.", body: <><h2>1. Search</h2><p>Choose your event, city, and date. Filters stay in the URL, so you can share or return to the same search.</p><h2>2. Compare</h2><p>Profiles show real package contents, prices, travel terms, delivery times, and verified reviews.</p><h2>3. Reserve</h2><p>Availability is checked twice. You pay a 30% deposit to confirm. The remaining balance is due 14 days before the event.</p><h2>4. Receive and review</h2><p>The photographer delivers the gallery under the package terms. A review can be added after a completed booking.</p><Link className="button" href="/photographers">Find photographers</Link></> },
    pricing: { title: "Clear booking prices", intro: "The price you see includes VAT and the Lumo Photos booking fee.", body: <><h2>For customers</h2><p>There is no separate customer service charge. Package prices start at €220. Travel within 30 km is included, then costs €0.65 per kilometre.</p><h2>Payments</h2><p>A 30% deposit reserves the date. The remaining 70% is due 14 days before the event. The exact split appears before checkout.</p><h2>For photographers</h2><p>Lumo Photos keeps a 12% commission from completed bookings. Joining and publishing a profile are free.</p><Link className="button" href="/photographers">Compare packages</Link></> },
    privacy: { title: "Privacy", intro: "This page explains what Lumo Photos stores and why.", body: <><h2>Account data</h2><p>We store your name, email, account role, messages, favorites, and booking records to provide the service. Payment card details stay with the payment provider and are never stored by Lumo Photos.</p><h2>Your choices</h2><p>You can export your account data from the account page. You may request correction or deletion by contacting privacy@lumo.example.</p><h2>Retention</h2><p>Booking and payment records are retained where Finnish accounting and consumer law requires it. Other account data is deleted when it is no longer needed.</p></> },
    terms: { title: "Terms of service", intro: "These demo terms describe the main booking rules.", body: <><h2>Booking</h2><p>A booking becomes confirmed after the availability check and successful deposit. The photographer provides the service described in the selected package.</p><h2>Cancellation</h2><p>The photographer’s visible cancellation terms apply. Refunds return through the original payment method.</p><h2>Platform role</h2><p>Lumo Photos provides search, messaging, booking, and payment tools. Photographers remain responsible for their services and business obligations.</p></> },
    accessibility: { title: "Accessibility", intro: "Lumo Photos aims to meet WCAG 2.2 AA.", body: <><h2>Supported use</h2><p>The site supports keyboard navigation, visible focus, semantic headings, form labels, screen readers, reduced motion, and zoom up to 200%.</p><h2>Report a problem</h2><p>Email accessibility@lumo.example. Include the page address and a short description. We aim to reply within five working days.</p></> },
    contact: { title: "Contact Lumo Photos", intro: "Questions about a booking, photographer profile, or payment.", body: <><h2>Customer support</h2><p>Email <a href="mailto:support@lumo.example">support@lumo.example</a>. Include your booking reference if you have one.</p><h2>Photographer support</h2><p>Email <a href="mailto:photographers@lumo.example">photographers@lumo.example</a>.</p><h2>Hours</h2><p>Monday to Friday, 09:00 to 17:00, Europe/Helsinki.</p></> }
  };
  return pages[page] ?? null;
}

export async function generateMetadata({ params }: { params: Promise<{ page: string }> }): Promise<Metadata> { const item = content((await params).page); return item ? { title: item.title, description: item.intro } : {}; }

export default async function ContentPage({ params }: { params: Promise<{ page: string }> }) {
  const item = content((await params).page); if (!item) notFound();
  return <article className="shell content-page"><p className="eyebrow">Lumo Photos</p><h1>{item.title}</h1><p className="lede">{item.intro}</p>{item.body}</article>;
}

