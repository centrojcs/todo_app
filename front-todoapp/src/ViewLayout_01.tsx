
import { Outlet } from 'react-router-dom';
import './Estilos/ViewLayout_01.css';

const ViewLayout_01 = () => {   
    //·····················································································
    const xNombreApp = 'Todo-App';
    //·····················································································
    return(
        <>
            <header>
                <div className='StickyTop'>
                    <span style={{color: 'var(--color_Enfasi_01)', fontSize: '16px'}}>[ {xNombreApp} ]</span>
                </div>
            </header>
            <div>
                <Outlet/>
            </div>
            <footer>
                <div className='Footer'>
                    <span>Derechos reservados &#174; {(new Date()).getFullYear()} - Julio Sosa</span>
                </div>
            </footer>
        </>
    );
    //·····················································································
}//fin ViewLayout_01

export default ViewLayout_01;

