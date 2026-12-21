import { useState } from "react";
import LoginPage from "./LoginPage";
import VisitorPage from "./VisitorPage";

function App() {
  const [auth, setAuth] = useState(null);   // null = pas connecté

  if (auth === null) {
    return (
      <div>
        <h1>VisitFlow</h1>
        <LoginPage onLogin={setAuth} />
      </div>
    );
  }

    return (
    <div>
      <h1>VisitFlow</h1>
      <p>
        Connecté avec le rôle : {auth.role}{" "}
        <button onClick={() => setAuth(null)}>Se déconnecter</button>
      </p>

      {auth.role === "Visitor" ? (
        <VisitorPage token={auth.token} />
      ) : (
        <p>Tableau de bord agent : à venir (étape 4).</p>
      )}
    </div>
  );
}

export default App;