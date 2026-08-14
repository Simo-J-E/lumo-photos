import { AuthForm } from "@/components/AuthForm";

export default async function Login({ searchParams }: { searchParams: Promise<{ next?: string }> }) { return <div className="form-page"><AuthForm mode="login" next={(await searchParams).next} /></div>; }

