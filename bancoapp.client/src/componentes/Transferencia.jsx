import { useState } from "react";
import axios from "axios";

export default function Transferencia() {
  const [origen, setOrigen] = useState("");
  const [destino, setDestino] = useState("");
  const [monto, setMonto] = useState("");
  const [mensaje, setMensaje] = useState("");

  const transferir = () => {
    axios.post(`/api/Transacciones/transferir?origenId=${origen}&destinoId=${destino}&monto=${monto}`)
      .then(res => setMensaje(res.data))
      .catch(err => setMensaje("Error: " + err.response.data));
  };

  return (
    <div>
      <h2>Transferencia</h2>
      <input placeholder="Cuenta origen" value={origen} onChange={e => setOrigen(e.target.value)} />
      <input placeholder="Cuenta destino" value={destino} onChange={e => setDestino(e.target.value)} />
      <input placeholder="Monto" value={monto} onChange={e => setMonto(e.target.value)} />
      <button onClick={transferir}>Transferir</button>
      <p>{mensaje}</p>
    </div>
  );
}
