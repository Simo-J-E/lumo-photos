import Link from "next/link";
import { displayDate, euro } from "@/lib/api";
import type { PhotographerCard as Photographer } from "@/lib/types";

export function PhotographerCard({ photographer }: { photographer: Photographer }) {
  return <article className="photo-card">
    <Link href={`/photographers/${photographer.slug}`}>
      <img src={photographer.portraitUrl} alt={`${photographer.displayName}, photographer in ${photographer.city}`} loading="lazy" />
      <h3>{photographer.displayName}</h3>
    </Link>
    <div className="card-meta"><span>{photographer.city}</span><span className="rating">{photographer.rating.toFixed(1)} / 5</span></div>
    <p className="muted">{photographer.style}. From {euro(photographer.startingPriceCents)}.</p>
    {photographer.isVerified && <span className="verified">Identity and business verified</span>}
    <p className="muted">Next available {displayDate(photographer.nextAvailableDate)}</p>
  </article>;
}

