import { useState } from "react";
import LoginPage from "./LoginPage";
import VisitorPage from "./VisitorPage";
import OfficerPage from "./OfficerPage";

function App() {
  const [auth, setAuth] = useState(null);   // null = pas connecté

  if (auth === null) {
    return (
      <div className="app">
        <div className="header">
          <h1>VisitFlow</h1>
        </div>
        <LoginPage onLogin={setAuth} />
      </div>
    );
  }

  return (
    <div className="app">
      <div className="header">
        <h1>VisitFlow</h1>
        <div>
          {auth.role === "Officer" ? "Agent" : "Visiteur"}{" "}
          <button className="secondary" onClick={() => setAuth(null)}>
            Se déconnecter
          </button>
        </div>
      </div>

      {auth.role === "Visitor" ? (
        <VisitorPage token={auth.token} />
      ) : (
        <OfficerPage token={auth.token} />
      )}
    </div>
  );
}

export default App;