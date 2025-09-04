import { Link } from "react-router-dom";

export default function Navegacion() {
  return (
    <nav>
      <Link to="/">Inicio</Link> |{" "}
      <Link to="/transferencia">Transferencia</Link>
    </nav>
  );
}
