import { StrictMode } from "react";
import { createRoot } from "react-dom/client";

const root = document.getElementById("root");
if (!root) {
  throw new Error("The Job Tracker mount element is missing.");
}

createRoot(root).render(
  <StrictMode>
    <main>
      <h1>Job Tracker</h1>
    </main>
  </StrictMode>,
);
