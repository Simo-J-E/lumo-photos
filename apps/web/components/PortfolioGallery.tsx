"use client";

import { useEffect, useRef, useState } from "react";
import type { PortfolioItem } from "@/lib/types";

export function PortfolioGallery({ items }: { items: PortfolioItem[] }) {
  const [open, setOpen] = useState<number | null>(null);
  const closeButton = useRef<HTMLButtonElement>(null);
  useEffect(() => {
    if (open === null) return;
    closeButton.current?.focus();
    function key(event: KeyboardEvent) {
      if (event.key === "Escape") setOpen(null);
      if (event.key === "ArrowRight") setOpen(current => current === null ? null : (current + 1) % items.length);
      if (event.key === "ArrowLeft") setOpen(current => current === null ? null : (current - 1 + items.length) % items.length);
    }
    window.addEventListener("keydown", key);
    return () => window.removeEventListener("keydown", key);
  }, [open, items.length]);
  return <><div className="portfolio-grid">{items.map((item, index) => <button className="portfolio-button" type="button" key={item.id} onClick={() => setOpen(index)} aria-label={`Open image ${index + 1} of ${items.length}`}><img src={item.imageUrl} alt={item.altText} loading="lazy" /></button>)}</div>{open !== null && <div className="lightbox" role="dialog" aria-modal="true" aria-label="Portfolio image viewer"><button className="lightbox-close" ref={closeButton} onClick={() => setOpen(null)}>Close</button><button className="lightbox-prev" onClick={() => setOpen((open - 1 + items.length) % items.length)} aria-label="Previous image">Previous</button><figure><img src={items[open].imageUrl} alt={items[open].altText} /><figcaption>{items[open].altText}. Image {open + 1} of {items.length}.</figcaption></figure><button className="lightbox-next" onClick={() => setOpen((open + 1) % items.length)} aria-label="Next image">Next</button></div>}</>;
}

