export type PhotographerCard = {
  id: string; slug: string; displayName: string; city: string; isVerified: boolean;
  rating: number; reviewCount: number; specialties: string; style: string; portraitUrl: string;
  startingPriceCents: number; startingPackage: string; nextAvailableDate: string;
};

export type Package = { id: string; name: string; description: string; priceCents: number; durationMinutes: number; category: string };
export type PortfolioItem = { id: string; imageUrl: string; altText: string };
export type Review = { id?: string; customerName: string; rating: number; body: string; isVerified: boolean; createdAtUtc: string; photographerName?: string };
export type Category = { slug: string; name: string; description: string; startingPriceCents: number; typicalDelivery: string };
export type Profile = PhotographerCard & { languages: string; biography: string; yearsExperience: number; serviceRadiusKm: number; responseTime: string; cancellationTerms: string; portfolio: PortfolioItem[]; packages: Package[]; reviews: Review[] };
export type Extra = { id: string; name: string; priceCents: number };

