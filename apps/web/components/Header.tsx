import Link from "next/link";

export function Header() {
  return <header className="site-header">
    <div className="shell header-inner">
      <Link className="wordmark" href="/" aria-label="Lumo Photos home">Lumo Photos</Link>
      <nav aria-label="Main navigation">
        <Link href="/photographers">Find photographers</Link>
        <Link href="/how-it-works">How it works</Link>
        <Link href="/pricing">Pricing</Link>
        <Link href="/login">Sign in</Link>
        <Link className="button button-small" href="/photographer-signup">Join as a photographer</Link>
      </nav>
    </div>
  </header>;
}

