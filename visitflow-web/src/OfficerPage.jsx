import { useEffect, useState } from "react";
import { apiFetch } from "./api";

function OfficerPage({ token }) {
  const [visits, setVisits] = useState([]);
  const [filter, setFilter] = useState("Pending");
  const [message, setMessage] = useState("");
  const [reloadKey, setReloadKey] = useState(0);

  // Recharge la liste au début, puis à chaque fois que reloadKey change
  useEffect(() => {
    apiFetch("/api/visits", token)
      .then((res) => res.json())
      .then((data) => setVisits(data));
  }, [token, reloadKey]);

  async function decide(id, action) {
    setMessage("");
    const res = await apiFetch(`/api/visits/${id}/${action}`, token, { method: "PATCH" });

    if (res.ok) {
      setMessage(`Visite n° ${id} ${action === "approve" ? "approuvée" : "refusée"}.`);
      setReloadKey((k) => k + 1); // 0 → 1 → 2… : relance le useEffect
    } else {
      setMessage(await res.text());
    }
  }

  // Calculé à chaque affichage, pas stocké dans le state
  const shown = filter === "All" ? visits : visits.filter((v) => v.status === filter);

  return (
    <div>
      <h2>Tableau de bord agent</h2>

      <label>
        Afficher{" "}
        <select value={filter} onChange={(e) => setFilter(e.target.value)}>
          <option value="Pending">En attente</option>
          <option value="Approved">Approuvées</option>
          <option value="Rejected">Refusées</option>
          <option value="All">Toutes</option>
        </select>
      </label>

      {message && <p>{message}</p>}

      {shown.length === 0 ? (
        <p>Aucune visite.</p>
      ) : (
        <table>
          <thead>
            <tr>
              <th>N°</th>
              <th>Détenu</th>
              <th>Visiteur</th>
              <th>Date</th>
              <th>Créneau</th>
              <th>Statut</th>
              <th>Actions</th>
            </tr>
          </thead>
          <tbody>
            {shown.map((v) => (
              <tr key={v.id}>
                <td>{v.id}</td>
                <td>{v.inmate?.fullName}</td>
                <td>{v.visitor?.fullName}</td>
                <td>{v.visitDate}</td>
                <td>{v.slotStart.slice(0, 5)}</td>
                <td>{v.status}</td>
                <td>
                  {v.status === "Pending" && (
                    <>
                      <button onClick={() => decide(v.id, "approve")}>Approuver</button>{" "}
                      <button onClick={() => decide(v.id, "reject")}>Refuser</button>
                    </>
                  )}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </div>
  );
}

export default OfficerPage;