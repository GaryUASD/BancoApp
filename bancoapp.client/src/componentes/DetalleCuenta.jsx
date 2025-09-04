import { useParams } from "react-router-dom";
import { useEffect, useState } from "react";
import axios from "axios";

export default function DetalleCuenta() {
  const { id } = useParams();
  const [cuenta, setCuenta] = useState(null);

  useEffect(() => {
    axios.get(`/api/Cuentas/${id}`).then(res => setCuenta(res.data));
  }, [id]);

  if (!cuenta) return <p>Cargando...</p>;

  return (
    <div>
      <h2>Cuenta {cuenta.numeroCuenta}</h2>
      <p>Saldo: {cuenta.saldo}</p>

      <h3>Transacciones</h3>
      <ul>
        {cuenta.transaccionesOrigen?.map(t => (
          <li key={t.id}>Enviado {t.monto} a cuenta {t.cuentaDestinoId}</li>
        ))}
        {cuenta.transaccionesDestino?.map(t => (
          <li key={t.id}>Recibido {t.monto} de cuenta {t.cuentaOrigenId}</li>
        ))}
      </ul>
    </div>
  );
}
