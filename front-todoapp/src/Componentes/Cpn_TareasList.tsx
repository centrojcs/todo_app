import React from 'react';
import { Card } from 'primereact/card';
import '../Estilos/Cpn_TareasList.css';
import type { Tarea } from '../Models/Tarea';
import { Button } from 'primereact/button';

interface TareasListProps {
    tareas: Tarea[];
    onEliminar: (pId: number) => void;
    onHistorial: (pId: number) => void; 
    onEditar: (pId: number) => void;    
}

export const TareasList: React.FC<TareasListProps> = ({ tareas, onEliminar, onHistorial, onEditar }) => {
    
    if (tareas.length === 0) {
        return (
            <div className="text-center p-4 text-500">
                <i className="pi pi-inbox text-4xl mb-3"></i>
                <p>No hay tareas registradas aún.</p>
            </div>
        );
    }

    const MtdTipoPrioridad = (pValor: string)  => {

        let xResultado : string = '';

        switch(pValor){
            case 'B': 
                xResultado = 'BAJA';
            break;
            case 'M': 
                xResultado = 'MEDIA';
            break;
            case 'A': 
                xResultado = 'ALTA';
            break;                        
        }       

        return xResultado;
    }; //fin MtdTipoPrioridad

    return (
        <div >
            {tareas.map((xItem) => (
                <Card key={xItem.frm_id} >

                    <div className='divAgrupador'>

                        <div className='CtrlShowInfo'>
                            <div style={{width:'100px', textAlign: 'right'}}>Nombre: </div> <div className='DivTxt'><span>{xItem.frm_nombre}</span></div>
                        </div>
                        <div className='CtrlShowInfo'>
                            <div style={{width:'100px', textAlign: 'right'}}>Detalle: </div> <div className='DivTxtLarge'><span>{xItem.frm_detalle}</span></div>
                        </div>
                        <div className='CtrlShowInfo'>
                            <div style={{width:'100px', textAlign: 'right'}}>Estado: </div> <div className='DivTxt'><span>{xItem.frm_nombre_tipo_estado}</span></div>
                        </div>
                        <div className='CtrlShowInfo'>
                            <div style={{width:'100px', textAlign: 'right'}}>Prioridad: </div> <div className='DivTxt'><span>{MtdTipoPrioridad(xItem.frm_prioridad)}</span></div>
                        </div>

                    </div>


                    <div className='DivBotonera'>                        
                        <Button icon="pi pi-pencil" rounded severity="info" aria-label="Search" size="small" tooltip="Editar" onClick={()=>onEditar(xItem.frm_id)} />
                        <Button icon="pi pi-list" rounded severity="info" aria-label="Search" size="small" tooltip="Historial" onClick={()=>onHistorial(xItem.frm_id)} />
                        <Button icon="pi pi-trash" rounded severity="danger" aria-label="Search" size="small" tooltip="Eliminar" onClick={() => onEliminar(xItem.frm_id)} />                        
                    </div>

                </Card>
            ))}
        </div>
    );
};                    
                    
                    
                    
                    
                    
                    
                    




// 'pt-0 pb-0' reduce el padding por defecto si lo sientes muy alto
