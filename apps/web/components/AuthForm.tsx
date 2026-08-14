"use client";

import Link from "next/link";
import { useRouter } from "next/navigation";
import { useState } from "react";

export function AuthForm({ mode, next = "/account" }: { mode: "login" | "register"; next?: string }) {
  const router = useRouter();
  const [name, setName] = useState(""); const [email, setEmail] = useState(mode === "login" ? "customer@lumo.local" : ""); const [password, setPassword] = useState(mode === "login" ? "Customer123!" : ""); const [error, setError] = useState(""); const [loading, setLoading] = useState(false);
  async function submit(event: React.FormEvent) {
    event.preventDefault(); setLoading(true); setError("");
    try {
      const response = await fetch(`/api/auth/${mode}`, { method: "POST", credentials: "include", headers: { "Content-Type": "application/json" }, body: JSON.stringify(mode === "login" ? { email, password, rememberMe: true } : { name, email, password }) });
      const body = await response.json().catch(() => ({}));
      if (!response.ok) { setError(body.title ?? Object.values(body.errors ?? {}).flat().join(" ") ?? "Could not continue."); return; }
      router.push(next.startsWith("/") ? next : "/account"); router.refresh();
    } catch { setError("The service is unavailable. Try again."); } finally { setLoading(false); }
  }
  return <form className="form-card" onSubmit={submit}><div><p className="eyebrow">Lumo Photos account</p><h1>{mode === "login" ? "Sign in" : "Create an account"}</h1></div>{error && <div className="error" role="alert">{error}</div>}{mode === "register" && <div className="field"><label htmlFor="name">Name</label><input required id="name" autoComplete="name" value={name} onChange={e => setName(e.target.value)} /></div>}<div className="field"><label htmlFor="email">Email</label><input required id="email" type="email" autoComplete="email" value={email} onChange={e => setEmail(e.target.value)} /></div><div className="field"><label htmlFor="password">Password</label><input required id="password" minLength={10} type="password" autoComplete={mode === "login" ? "current-password" : "new-password"} value={password} onChange={e => setPassword(e.target.value)} /></div><button className="button" disabled={loading}>{loading ? "Please wait…" : mode === "login" ? "Sign in" : "Create account"}</button><p>{mode === "login" ? <>No account? <Link href="/register">Register</Link></> : <>Already registered? <Link href="/login">Sign in</Link></>}</p></form>;
}

