import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import axios from "axios";

export default function Inicio() {
  const [cuentas, setCuentas] = useState([]);

  useEffect(() => {
    axios.get("/api/Cuentas").then(res => setCuentas(res.data));
  }, []);

  return (
    <div>
      <h2>Listado de Cuentas</h2>
      <ul>
        {cuentas.map(c => (
          <li key={c.id}>
            <Link to={`/cuenta/${c.id}`}>
              Cuenta {c.numeroCuenta} - Saldo: {c.saldo}
            </Link>
          </li>
        ))}
      </ul>
    </div>
  );
}
