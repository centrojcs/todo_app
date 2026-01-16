import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { ActivityList } from '../Componentes/Cpn_ActivityList';
import type { Actividad } from '../Models/Actividad';
import { ActivityDialog } from '../Componentes/Cpn_ActivityDialog';
import { CpnDlgMsg_Exito } from '../Componentes/Cpn_DlgMsg_Exito';
import clsActividades from '../Librerias/clsActividades';
import { Cpn_BotonAgregarFlotante } from '../Componentes/Cpn_BotonAgregarFlotante';
import '../Estilos/View_Inicio.css';

const View_Inicio = () => {

    const xCaption = 'Actividades';
    const xNavigate = useNavigate();

    const [isDialogVisible, setDialogVisible] = useState(false);
    const [isDlMsgExito01, SetDlMsgExito01] = useState(false);
    const [sCptDlg01, SetCptDlg01] = useState('');
    const [sMsgDlg01, SetMsgDlg01] = useState('');
    const [activities, setActivities] = useState<Actividad[]>([]);


    const mtdCargarActividades = () => {
        //····························································
        const xMtdExito = (pDatos: Actividad[]) => {
            //·····································
            setActivities([]);
            //·····································
            pDatos.forEach(xItem => {
                const obj_xActividad: Actividad = {
                    frm_id: xItem.frm_id,
                    frm_nombre: xItem.frm_nombre
                };
                setActivities(currentActivities => [...currentActivities, obj_xActividad]);
            });
            //·····································
        };//fin xMtdExito
        //····························································
        const xMtdError = (pError: any) => {
            alert("Ha ocurrido un error, intente más tarde.");
            console.error('Ocurrío un error: ', pError);
        };//fin xMtdError
        //····························································
        clsActividades.mtd_ObtenerTodos(xMtdExito, xMtdError);
        //····························································
    };//fin mtdCargarActividades


    const mtdAgregarActividad = (pNombre: string) => {
        //····························································
        const xMtdExito = () => {
            //·····································
            mtdCargarActividades();
            //·····································
            SetCptDlg01('Exito');
            SetMsgDlg01('El registro se guardó correctamente');
            SetDlMsgExito01(true);
            //·····································
        }
        //····························································
        const xMtdError = (pError: any) => {
            alert("Ha ocurrido un error, intente más tarde.");
            console.error('Ocurrío un error: ', pError);
        }
        //····························································
        const obj_xActividad: Actividad = {
            frm_id: 0, 
            frm_nombre: pNombre
        };
        //····························································
        clsActividades.mtd_Guardar(xMtdExito, xMtdError, obj_xActividad);
        //····························································
    };//fin mtdAgregarActividad


    const mtdMostrarDetalle = (pId: number) => {

        xNavigate(`/detalle_actividad/${pId}`);

    }


    //····························································
    useEffect(
        ()=>mtdCargarActividades()
        , []);
    //····························································


    return (
        <>
            <div className='divContenedor'>

                <div className='divPrincipal'>
                    <div className='divCaption' style={{justifyContent:'flex-end'}} >
                        <span>·:: {xCaption} ::·</span>
                    </div>
                    <div className='divContenido'>
                        
                        <ActivityList activities={activities} onClick={mtdMostrarDetalle} />

                    </div>
                </div>

                <Cpn_BotonAgregarFlotante onClick={() => setDialogVisible(true)} />

                <ActivityDialog visible={isDialogVisible} onHide={() => setDialogVisible(false)} onSave={mtdAgregarActividad} />

                <CpnDlgMsg_Exito pVisible={isDlMsgExito01} pCaption={sCptDlg01} pMensaje={sMsgDlg01} pMtdOnHide={() => SetDlMsgExito01(false)} />

            </div>
        </>
    );

};//fin View_Inicio


export default View_Inicio;