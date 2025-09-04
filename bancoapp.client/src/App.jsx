import { BrowserRouter, Routes, Route } from "react-router-dom";
import Inicio from "./componentes/Inicio";
import DetalleCuenta from "./componentes/DetalleCuenta";
import Transferencia from "./componentes/Transferencia";
import Navegacion from "./componentes/Navegacion";

function App() {
    return (
        <BrowserRouter>
            <Navegacion />
            <Routes>
                <Route path="/" element={<Inicio />} />
                <Route path="/cuenta/:id" element={<DetalleCuenta />} />
                <Route path="/transferencia" element={<Transferencia />} />
            </Routes>
        </BrowserRouter>
    );
}

export default App;
