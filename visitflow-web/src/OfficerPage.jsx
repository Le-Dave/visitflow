import { useEffect, useState } from "react";
import { apiFetch } from "./api";

function OfficerPage({ token }) {
  const [visits, setVisits] = useState([]);
  const [filter, setFilter] = useState("Pending");
  const [message, setMessage] = useState("");
  const [reloadKey, setReloadKey] = useState(0);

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
      setReloadKey((k) => k + 1);
    } else {
      setMessage(await res.text());
    }
  }

  const shown = filter === "All" ? visits : visits.filter((v) => v.status === filter);

  return (
    <div className="card">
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

      {message && <p className="message">{message}</p>}

      {shown.length === 0 ? (
        <p>Aucune visite.</p>
      ) : (
        <div className="table-wrap"> 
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
                        <button className="danger" onClick={() => decide(v.id, "reject")}>
                          Refuser
                        </button>
                      </>
                    )}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
}

export default OfficerPage;