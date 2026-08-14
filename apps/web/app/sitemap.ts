import type { MetadataRoute } from "next";
export default function sitemap(): MetadataRoute.Sitemap {
  const base = process.env.NEXT_PUBLIC_SITE_URL ?? "http://localhost:3000";
  return ["", "/photographers", "/weddings", "/proposals", "/engagements", "/graduations", "/families", "/private-events", "/company-events", "/how-it-works", "/pricing", "/photographer-signup", "/contact", "/privacy", "/terms", "/accessibility"].map(path => ({ url: `${base}${path}`, lastModified: new Date(), changeFrequency: path === "" ? "weekly" : "monthly" }));
}
