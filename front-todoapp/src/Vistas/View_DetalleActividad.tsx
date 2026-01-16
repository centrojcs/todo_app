import { useEffect, useState } from 'react';
import { useParams } from 'react-router-dom';
import { useNavigate } from 'react-router-dom';
import { Button } from 'primereact/button';
import type { Actividad } from '../Models/Actividad';
import type { Tarea } from '../Models/Tarea';
import { DlgUpdNombreActividad } from '../Componentes/Cpn_DlgUpdNombreActividad';
import { CpnDlgMsg_Exito } from '../Componentes/Cpn_DlgMsg_Exito';
import { DlgAddTarea } from '../Componentes/Cpn_DlgAddTarea';
import { DlgUpdTarea } from '../Componentes/Cpn_DlgUpdTarea';
import { DlgHistorialCambios } from '../Componentes/Cpn_DlgHistorialCambios';
import clsActividades from '../Librerias/clsActividades';
import clsTareas from '../Librerias/clsTareas';
import { InputText } from 'primereact/inputtext';
import { TareasList } from '../Componentes/Cpn_TareasList';
import '../Estilos/View_Inicio.css';

const View_DetalleActividad = () => {

    const xCaption = 'Detalle Actividad';
    const xNavigate = useNavigate();

    const { pId } = useParams();

    const [isDialogVisible, setDialogVisible] = useState(false);
    const [isDlgAddTareaVisible, setDlgAddTareaVisible] = useState(false);
    const [isDlgUpdTareaVisible, setDlgUpdTareaVisible] = useState(false);
    const [isDlgHistorialCambiosVisible, setDlgHistorialCambiosVisible] = useState(false);
    const [isDlMsgExito01, SetDlMsgExito01] = useState(false);    
    const [sCptDlg01, SetCptDlg01] = useState('');
    const [sMsgDlg01, SetMsgDlg01] = useState('');
    const [actividad, setActividad] = useState<Actividad>({
        frm_id: 0,
        frm_nombre: ''
    });
    const [tareas, setTareas] = useState<Tarea[]>([]);
    const [sIdTareaSelect , setIdTareaSelect] = useState<number>(0);

     const mtdCargarActividad = (pId: number) => {
        //····························································
        const xMtdExito = (pDatos: Actividad[]) => {
            //·····································
            if (pDatos && pDatos.length > 0) {
                setActividad(pDatos[0]);
            }
            //·····································
        };//fin xMtdExito
        //····························································
        const xMtdError = (pError: any) => {
            alert("Ha ocurrido un error, intente más tarde.");
            console.error('Ocurrío un error: ', pError);
        };//fin xMtdError
        //····························································
        clsActividades.mtd_ObtenerPorId(xMtdExito, xMtdError, pId);
        //····························································
    };//fin mtdCargarActividades   


    const mtdActulizarNombreActividad = (pActividad: Actividad) => {
        //····························································
        const xMtdExito = () => {
            //·····································
            mtdCargarActividad(Number(pId));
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
            frm_id: pActividad.frm_id, 
            frm_nombre: pActividad.frm_nombre
        };
        //····························································
        clsActividades.mtd_Actualizar(xMtdExito, xMtdError, obj_xActividad);
        //····························································
    };//fin mtdActulizarNombreActividad  


    const mtdEliminarActividad = () => {
        //····························································
        const xMtdExito = () => {
            //·····································
            xNavigate(`/`);
            //·····································
        }
        //····························································
        const xMtdError = (pError: any) => {
            alert("Ha ocurrido un error, intente más tarde.");
            console.error('Ocurrío un error: ', pError);
        }
        //····························································
        if(confirm("¿Seguro que desea eliminar esta actividad? (Se borrarán todas las tareas asociadas)")){
            clsActividades.mtd_Eliminar(xMtdExito, xMtdError, Number(pId));
        }
        //····························································
    };//fin mtdEliminarActividad 
    

    const mtdCargarTareas = (pIdActividad: number) => {
        //····························································
        const xMtdExito = (pDatos: Tarea[]) => {
            //·····································
            setTareas([]);
            //·····································
            pDatos.forEach(xItem => {
                const obj_xTarea: Tarea = {
                    frm_id: xItem.frm_id,
                    frm_id_actividad: xItem.frm_id_actividad,
                    frm_nombre: xItem.frm_nombre,
                    frm_detalle: xItem.frm_detalle,
                    frm_id_tipo_estado: xItem.frm_id_tipo_estado,
                    frm_nombre_tipo_estado: xItem.frm_nombre_tipo_estado,
                    frm_prioridad: xItem.frm_prioridad
                };
                setTareas(currentTareas => [...currentTareas, obj_xTarea]);
            });
            //·····································
        };//fin xMtdExito
        //····························································
        const xMtdError = (pError: any) => {
            if(pError?.frm_CodErr != 404) {
                alert("Ha ocurrido un error, intente más tarde.");
                console.error('Ocurrío un error: ', pError);
            }
        };//fin xMtdError
        //····························································
        clsTareas.mtd_ObtenerPorActividad(xMtdExito, xMtdError, pIdActividad);
        //····························································
    };//fin mtdCargarTareas  


    const mtdAgregarTarea = (pTarea: Tarea) => {
        //····························································
        const xMtdExito = () => {
            //·····································
            mtdCargarTareas(Number(pId));
            //·····································
            SetCptDlg01('Exito');
            SetMsgDlg01('El registro se guardó correctamente');
            SetDlMsgExito01(true);
            //·····································
        };//fin xMtdExito
        //····························································
        const xMtdError = (pError: any) => {
            alert("Ha ocurrido un error, intente más tarde.");
            console.error('Ocurrío un error: ', pError);
        };//fin xMtdError
        //····························································
        const obj_xTarea: Tarea = {
            frm_id: 0,
            frm_id_actividad: Number(pId),
            frm_nombre: pTarea.frm_nombre,
            frm_detalle: pTarea.frm_detalle,
            frm_id_tipo_estado: pTarea.frm_id_tipo_estado,
            frm_nombre_tipo_estado: '',
            frm_prioridad: pTarea.frm_prioridad
        };
        //····························································
        clsTareas.mtd_Guardar(xMtdExito, xMtdError, obj_xTarea);
        //····························································
    }//fin mtdAgregarTarea


    const mtdActualizarTarea = (pTarea: Tarea) => {
        //····························································
        const xMtdExito = () => {
            //·····································
            mtdCargarTareas(Number(pId));
            //·····································
            SetCptDlg01('Exito');
            SetMsgDlg01('El registro se actualizó correctamente');
            SetDlMsgExito01(true);
            //·····································
        };//fin xMtdExito
        //····························································
        const xMtdError = (pError: any) => {
            alert("Ha ocurrido un error, intente más tarde.");
            console.error('Ocurrío un error: ', pError);
        };//fin xMtdError
        //····························································
        const obj_xTarea: Tarea = {
            frm_id: pTarea.frm_id,
            frm_id_actividad: pTarea.frm_id_actividad,
            frm_nombre: pTarea.frm_nombre,
            frm_detalle: pTarea.frm_detalle,
            frm_id_tipo_estado: pTarea.frm_id_tipo_estado,
            frm_nombre_tipo_estado: '',
            frm_prioridad: pTarea.frm_prioridad
        };
        //····························································
        clsTareas.mtd_Actualizar(xMtdExito, xMtdError, obj_xTarea);
        //····························································
    }//fin mtdActualizarTarea


    const mtdEliminarTarea = (pIdTarea: number) => {
        //····························································
        const xMtdExito = () => {
            //·····································
            mtdCargarTareas(Number(pId));
            //·····································            
            SetCptDlg01('Exito');
            SetMsgDlg01('La tarea se eliminó correctamente');
            SetDlMsgExito01(true);
            //·····································
        }
        //····························································
        const xMtdError = (pError: any) => {
            alert("Ha ocurrido un error, intente más tarde.");
            console.error('Ocurrío un error: ', pError);
        }
        //····························································
        if(confirm("¿Seguro que desea eliminar esta tarea?")){
            clsTareas.mtd_Eliminar(xMtdExito, xMtdError, Number(pIdTarea));
        }
        //····························································
    }//fin mtdEliminarTarea


    const mtdActivarDlgUpdTarea = (pId: number) => {
        
        setIdTareaSelect(pId);
        setDlgUpdTareaVisible(true);

    }//fin mtdActivarDlgUpdTarea    


    const mtdActivarDlgHistorialTarea = (pId: number) => {
        
        setIdTareaSelect(pId);
        setDlgHistorialCambiosVisible(true);

    }//fin mtdActivarDlgHistorialTarea      

    //····························································
    useEffect(
        ()=> {
            mtdCargarActividad(Number(pId));
            mtdCargarTareas(Number(pId));
        }
        , []);
    //····························································


    return (
        <>
            <div className='divContenedor'>

                <div className='divPrincipal'>
                    <div className='divCaption'>
                        <Button icon="pi pi-arrow-left" rounded severity="info" aria-label="Search" size="small" tooltip="Regresar" onClick={() => xNavigate(`/`)} />
                        <span>·:: {xCaption} ::·</span>
                    </div>
                    <div className='divContenido'>

                        <div style={{paddingBottom: '15px', marginBottom: '30px', borderBottom: '1px solid var(--color_Enfasi_01)'}}>

                            <div style={{marginBottom: '15px'}}>

                                <div style={{display:'flex', flexDirection: 'row', alignItems:'center'}}>
                                    <label htmlFor="frmNombreActividad" className="font-bold" style={{paddingRight: '10px'}}>
                                        Nombre:
                                    </label>
                                    <InputText 
                                        id="frmNombreActividad"
                                        style={{width: '100%'}}
                                        value={actividad?.frm_nombre}
                                        placeholder="Nombre tarea"
                                        autoFocus
                                        readOnly
                                    />
                                </div>

                            </div>

                            <div style={{display: 'flex', flexDirection:'row', gap: '5px'}}>

                                <Button icon="pi pi-plus" rounded severity="success" aria-label="Search" size="small" tooltip="Agregar tarea" onClick={() => setDlgAddTareaVisible(true)} />
                                <Button icon="pi pi-pencil" rounded severity="info" aria-label="Search" size="small" tooltip="Cambiar nombre" onClick={() => setDialogVisible(true)} />
                                <Button icon="pi pi-trash" rounded severity="danger" aria-label="Search" size="small" tooltip="Eliminar" onClick={()=>mtdEliminarActividad()} />

                            </div>

                        </div>

                        <TareasList tareas={tareas} onEditar={mtdActivarDlgUpdTarea} onHistorial={mtdActivarDlgHistorialTarea} onEliminar={mtdEliminarTarea} />

                    </div>
                </div>

                <DlgUpdNombreActividad visible={isDialogVisible} pActividad={actividad} onHide={() => setDialogVisible(false)} onSave={mtdActulizarNombreActividad} />

                <CpnDlgMsg_Exito pVisible={isDlMsgExito01} pCaption={sCptDlg01} pMensaje={sMsgDlg01} pMtdOnHide={() => SetDlMsgExito01(false)} />

                <DlgAddTarea visible={isDlgAddTareaVisible} onHide={() => setDlgAddTareaVisible(false)} onSave={mtdAgregarTarea} />

                <DlgUpdTarea visible={isDlgUpdTareaVisible} pIdTarea={sIdTareaSelect} onHide={() => setDlgUpdTareaVisible(false)} onSave={mtdActualizarTarea} />

                <DlgHistorialCambios visible={isDlgHistorialCambiosVisible} pIdTarea={sIdTareaSelect} onHide={() => setDlgHistorialCambiosVisible(false)} />
                    
            </div>
        </>
    );

};//fin View_DetalleActividad


export default View_DetalleActividad;