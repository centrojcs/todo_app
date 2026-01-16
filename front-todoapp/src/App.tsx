import { BrowserRouter as Router, Routes, Route } from 'react-router-dom';
import Cpn_ScrollToTop from './Componentes/Cpn_ScrollToTop';
import ViewLayout_01 from './ViewLayout_01';
import View_Inicio from './Vistas/View_Inicio';
import View_DetalleActividad from './Vistas/View_DetalleActividad';
import View_Err404 from './Vistas/View_Err404';
import './Estilos/App.css';

function App() {
  return (
    <>
      <Router>
          <div>
            <Cpn_ScrollToTop />
            <Routes>
              <Route path="/" element={<ViewLayout_01 />}>
                <Route index element={<View_Inicio />}/>
                <Route path="/detalle_actividad/:pId" element={<View_DetalleActividad />} />
                <Route path='/educacion' element={<h3>LO QUE SEA 02</h3>}/>
              </Route>
              <Route path="*" element={<View_Err404 />}/>
            </Routes>
          </div>
      </Router>
    </>
  );
}

export default App;
