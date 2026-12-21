import { useEffect, useState } from "react";
import { apiFetch } from "./api";

const SLOTS = ["09:00", "10:00", "11:00", "12:00", "13:00", "14:00"];

function VisitorPage({ token }) {
  const [inmates, setInmates] = useState([]);
  const [inmateId, setInmateId] = useState("");
  const [visitDate, setVisitDate] = useState("");
  const [slotStart, setSlotStart] = useState("10:00");
  const [message, setMessage] = useState("");

  // Charger les détenus une fois, à l'affichage de la page
  useEffect(() => {
    apiFetch("/api/inmates", token)
      .then((res) => res.json())
      .then((data) => setInmates(data));
  }, [token]);

  async function handleSubmit(e) {
    e.preventDefault();
    setMessage("");

    const res = await apiFetch("/api/visits", token, {
      method: "POST",
      body: JSON.stringify({
        inmateId: Number(inmateId),
        visitorId: 1, // TODO : lire l'identité du visiteur dans le token (amélioration prévue)
        visitDate,
        slotStart: slotStart + ":00",
      }),
    });

    if (res.ok) {
      const visit = await res.json();
      setMessage(`Demande n° ${visit.id} envoyée : en attente de validation.`);
    } else {
      setMessage(await res.text()); // le message de la règle métier renvoyé par l'API
    }
  }

  return (
    <form className="card" onSubmit={handleSubmit}>
      <h2>Demander une visite</h2>

      <label>
        Détenu
        <select value={inmateId} onChange={(e) => setInmateId(e.target.value)} required>
          <option value="">-- Choisir --</option>
          {inmates.map((i) => (
            <option key={i.id} value={i.id}>
              {i.fullName} ({i.inmateNumber})
            </option>
          ))}
        </select>
      </label>

      <label>
        Date
        <input type="date" value={visitDate} onChange={(e) => setVisitDate(e.target.value)} required />
      </label>

      <label>
        Créneau
        <select value={slotStart} onChange={(e) => setSlotStart(e.target.value)}>
          {SLOTS.map((s) => (
            <option key={s} value={s}>{s}</option>
          ))}
        </select>
      </label>

      <button type="submit">Envoyer la demande</button>
      {message && <p className="message">{message}</p>}
    </form>
  );
}

export default VisitorPage;