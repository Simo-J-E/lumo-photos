import Link from "next/link";

export function Footer() {
  return <footer className="site-footer">
    <div className="shell footer-grid">
      <div><div className="wordmark">Lumo Photos</div><p>Clear photography booking across Finland.</p></div>
      <div><h2>Services</h2><Link href="/weddings">Weddings</Link><Link href="/families">Families</Link><Link href="/company-events">Company events</Link></div>
      <div><h2>Company</h2><Link href="/contact">Contact</Link><Link href="/accessibility">Accessibility</Link><Link href="/privacy">Privacy</Link><Link href="/terms">Terms</Link></div>
    </div>
    <div className="shell footer-bottom">© {new Date().getFullYear()} Lumo Photos. Prices include VAT.</div>
  </footer>;
}

