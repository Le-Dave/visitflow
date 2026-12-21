import { useState } from "react";

const API_URL = "http://localhost:5192";

function LoginPage({ onLogin }) {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState("");

  async function handleSubmit(e) {
    e.preventDefault();          // empêche le navigateur de recharger la page
    setError("");

    try {
      const res = await fetch(`${API_URL}/api/auth/login`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ email, password }),
      });

      if (!res.ok) {             // statut 401
        setError("Email ou mot de passe incorrect.");
        return;
      }

      const data = await res.json();   // { token: "eyJ...", role: "Officer" }
      onLogin(data);                   // on prévient le parent
    } catch {
      setError("Serveur injoignable.");
    }
  }

  return (
    <form className="card" onSubmit={handleSubmit}>
      <h2>Connexion</h2>
      <input
        type="email"
        placeholder="Email"
        value={email}
        onChange={(e) => setEmail(e.target.value)}
      />
      <input
        type="password"
        placeholder="Mot de passe"
        value={password}
        onChange={(e) => setPassword(e.target.value)}
      />
      <button type="submit">Se connecter</button>
      {error && <p className="error">{error}</p>}
    </form>
  );
}

export default LoginPage;