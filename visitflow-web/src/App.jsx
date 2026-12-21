import { useState } from "react";
import LoginPage from "./LoginPage";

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
      <p>Connecté avec le rôle : {auth.role}</p>
      <button onClick={() => setAuth(null)}>Se déconnecter</button>
    </div>
  );
}

export default App;