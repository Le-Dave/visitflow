import { useState } from "react";

function App() {
  const [count, setCount] = useState(0);

  return (
    <div>
      <h1>VisitFlow</h1>
      <p>Système de gestion des visites</p>
      <button onClick={() => setCount(count + 1)}>
        Cliqué {count} fois
      </button>
    </div>
  );
}

export default App;