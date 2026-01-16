import React, { useState } from 'react';
import { Dialog } from 'primereact/dialog';
import { Button } from 'primereact/button';
import { InputTextarea } from "primereact/inputtextarea";
import { Dropdown } from 'primereact/dropdown';
import type { DropdownChangeEvent } from 'primereact/dropdown';
import { InputText } from 'primereact/inputtext';
import clsTipoEstados from '../Librerias/clsTipoEstados';
import clsTareas from '../Librerias/clsTareas';
import type { Tarea } from '../Models/Tarea';
import type { TipoEstado } from '../Models/TipoEstado';
import type { TipoPrioridad } from '../Models/TipoPrioridad';
import '../Estilos/Cpn_ActivityDialog.css';

interface DlgUpdTareaProps {
    visible: boolean;
    pIdTarea: number;
    onHide: () => void;
    onSave: (pDatos: Tarea) => void;
}

export const DlgUpdTarea: React.FC<DlgUpdTareaProps> = ({ visible, pIdTarea, onHide, onSave }) => {

    const [sTipoEstados, setTipoEstados] = useState<TipoEstado[]>([]);
    const [sPrioridades, _] = useState<TipoPrioridad[]>([
        {frm_id: 'B', frm_nombre: 'BAJA'},
        {frm_id: 'M', frm_nombre: 'MEDIA'},
        {frm_id: 'A', frm_nombre: 'ALTA'}
    ]);
    const [sTarea, setTarea] = useState<Tarea>({
        frm_id: 0,
        frm_id_actividad: 0,
        frm_nombre: '',
        frm_detalle: '',
        frm_id_tipo_estado: 0,
        frm_nombre_tipo_estado: '',
        frm_prioridad: ''
    }); 
    

    const mtdCargarTarea = () => {
        //····························································
        const xMtdExito = (pDatos: Tarea[]) => {
            //·····································
            if (pDatos && pDatos.length > 0) {
                setTarea(pDatos[0]);
            }
            //·····································
        };//fin xMtdExito
        //····························································
        const xMtdError = (pError: any) => {
            alert("Ha ocurrido un error, intente más tarde.");
            console.error('Ocurrío un error: ', pError);
        };//fin xMtdError
        //····························································
        clsTareas.mtd_ObtenerPorId(xMtdExito, xMtdError, pIdTarea);
        //····························································
    };//fin mtdCargarTarea    
    
    const mtdCargarTipoEstados = () => {
        //····························································
        const xMtdExito = (pDatos: TipoEstado[]) => {
            //·····································
            setTipoEstados([]);
            //·····································
            pDatos.forEach(xItem => {
                const obj_xTipoEstado: TipoEstado = {
                    frm_id: xItem.frm_id,
                    frm_nombre: xItem.frm_nombre
                };
                setTipoEstados(currentTipoEstados => [...currentTipoEstados, obj_xTipoEstado]);
            });
            //·····································
        };//fin xMtdExito
        //····························································
        const xMtdError = (pError: any) => {
            alert("Ha ocurrido un error, intente más tarde.");
            console.error('Ocurrío un error: ', pError);
        };//fin xMtdError
        //····························································
        clsTipoEstados.mtd_ObtenerTodos(xMtdExito, xMtdError);
        //····························································
    };//fin mtdCargarActividades


    const handleSave = () => {
        if (sTarea) {
            onSave(sTarea);
            setTarea({
                frm_id: 0,
                frm_id_actividad: 0,
                frm_nombre: '',
                frm_detalle: '',
                frm_id_tipo_estado: 0,
                frm_nombre_tipo_estado: '',
                frm_prioridad: ''                
            });
            onHide();    // Cerramos el modal
        }//fin if
    };

    const MtdCancelarv = () => {
        setTarea({
            frm_id: 0,
            frm_id_actividad: 0,
            frm_nombre: '',
            frm_detalle: '',
            frm_id_tipo_estado: 0,
            frm_nombre_tipo_estado: '',
            frm_prioridad: ''                
        });
        onHide();    // Cerramos el modal        
    };

    // Footer con los botones de acción
    const footerContent = (
        <div>
            <Button label="Cancelar" raised  icon="pi pi-times" size="small" onClick={MtdCancelarv} />
            <Button label="Aceptar" icon="pi pi-check" onClick={handleSave} size="small" autoFocus />
        </div>
    );
        

    //···················································································
    React.useEffect(
        ()=> {
            if(visible){
                mtdCargarTarea();
                mtdCargarTipoEstados();                
            }
        },[visible]
    );
    //···················································································
    

    return (
        <Dialog 
            header="Actualizar Tarea" 
            visible={visible} 
            style={{ width: '50vw' }} 
            breakpoints={{ '960px': '75vw', '641px': '95vw' }}
            onHide={onHide}
            footer={footerContent}
        >
            <div style={{display:'flex', flexDirection: 'row', alignItems:'center'}}>
                <label htmlFor="frm_nombre" className="font-bold" style={{paddingRight: '10px'}}>
                    Nombre:
                </label>
                <InputText 
                    name="frm_nombre"
                    style={{width: '100%'}}
                    value={sTarea.frm_nombre} 
                    onChange={(e) => setTarea({...sTarea,[e.target.name]: e.target.value}) } 
                    placeholder="Ingresar nombre"
                    autoFocus
                />
            </div>

            <div style={{display:'flex', flexDirection: 'row', alignItems:'center'}}>
                <label htmlFor="frm_detalle" className="font-bold" style={{paddingRight: '10px'}}>
                    Detalle:
                </label>
                <InputTextarea 
                        name="frm_detalle"
                        value={sTarea.frm_detalle} 
                        style={{width: '100%', resize: 'none'}}
                        onChange={(e) => setTarea({...sTarea,[e.target.name]: e.target.value}) } 
                        rows={3} 
                        placeholder="Detalles adicionales..."
                    />
            </div>

            <div style={{display:'flex', flexDirection: 'row', alignItems:'center'}}>
                <label htmlFor="frm_id_tipo_estado" className="font-bold" style={{paddingRight: '10px'}}>
                    Estado:
                </label>
                    <Dropdown 
                        name="frm_id_tipo_estado"
                        value={sTarea.frm_id_tipo_estado}
                        style={{width: '100%'}}
                        onChange={(e: DropdownChangeEvent) => setTarea({...sTarea,[e.target.name]: e.value}) } 
                        options={sTipoEstados} 
                        optionLabel="frm_nombre"
                        optionValue='frm_id'
                        placeholder="Seleccione"                         
                    />
            </div>

            <div style={{display:'flex', flexDirection: 'row', alignItems:'center'}}>
                <label htmlFor="frm_prioridad" className="font-bold" style={{paddingRight: '10px'}}>
                    Prioridad:  
                </label>
                    <Dropdown 
                        name="frm_prioridad"
                        value={sTarea.frm_prioridad}
                        style={{width: '100%'}}
                        onChange={(e: DropdownChangeEvent) => setTarea({...sTarea,[e.target.name]: e.value}) } 
                        options={sPrioridades}
                        optionLabel="frm_nombre"
                        optionValue='frm_id'
                        placeholder="Seleccione"                         
                    />
            </div>             

        </Dialog>
    );

};//fin DlgUpdTarea

//e.target.value