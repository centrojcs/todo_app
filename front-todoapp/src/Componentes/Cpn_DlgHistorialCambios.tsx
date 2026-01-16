import React, { useState } from 'react';
import { Dialog } from 'primereact/dialog';
import { Button } from 'primereact/button';
import type { Historial } from '../Models/Historial';
import clsHistorial from '../Librerias/clsHistorial';
import { DataTable } from 'primereact/datatable';
import { Column } from 'primereact/column';

interface DlgHistorialCambiosProps {
    visible: boolean;
    pIdTarea: number;
    onHide: () => void;
}

export const DlgHistorialCambios: React.FC<DlgHistorialCambiosProps> = ({ visible, pIdTarea, onHide }) => {

    const [sHistorial, setHistorial] = useState<Historial[]>([]);


    const mtdCargarHistorial = () => {
        //····························································
        const xMtdExito = (pDatos: Historial[]) => {
            //·····································
            setHistorial([]);
            //·····································
            pDatos.forEach(xItem => {
                const obj_xHistorial: Historial = {
                    frm_id: xItem.frm_id,
                    frm_id_tarea: xItem.frm_id_tarea,
                    frm_id_tipo_estado_anterior: xItem.frm_id_tipo_estado_anterior,
                    frm_nombre_tipo_estado_anterior: xItem.frm_nombre_tipo_estado_anterior,
                    frm_id_tipo_estado_actual: xItem.frm_id_tipo_estado_actual,
                    frm_nombre_tipo_estado_actual: xItem.frm_nombre_tipo_estado_actual,
                    frm_fecha_alta: xItem.frm_fecha_alta,

                };
                setHistorial(currentHistorial => [...currentHistorial, obj_xHistorial]);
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
        clsHistorial.mtd_ObtenerPorIdTarea(xMtdExito, xMtdError, pIdTarea);
        //····························································
    };//fin mtdCargarActividades


    const mtdCerrar = () => {
        setHistorial([]);
        pIdTarea = 0;
        onHide();
    }


    const dateBodyTemplate = (rowData: Historial) => {
        if (!rowData.frm_fecha_alta) return '-';
        
        const date = new Date(rowData.frm_fecha_alta);
        return date.toLocaleDateString('es-ES', {
            day: '2-digit', 
            month: '2-digit', 
            year: 'numeric', 
            hour: '2-digit', 
            minute: '2-digit'
        });
    };    


    // Footer con los botones de acción
    const footerContent = (
        <div>
            <Button label="Cerrar" raised  icon="pi pi-times" size="small" onClick={mtdCerrar} />
        </div>
    );
        
    //···················································································
    React.useEffect(
        ()=> {
            if(visible){
                mtdCargarHistorial();
            }
        },[visible]
    );
    //···················································································
    

    return (
        <Dialog 
            header="Historial de cambios" 
            visible={visible} 
            style={{ width: '50vw' }} 
            breakpoints={{ '960px': '75vw', '641px': '95vw' }}
            onHide={onHide}
            footer={footerContent}
        >
            
            <DataTable 
                value={sHistorial} 
                responsiveLayout="stack" // <--- CLAVE PARA MÓVIL (Transforma filas en tarjetas)
                breakpoint="960px"       // Punto de quiebre para cambiar de tabla a stack
                paginator                // Agregamos paginación por si el historial es largo
                rows={5}                 // 5 items por página para no saturar el móvil
                rowsPerPageOptions={[5, 10]}
                emptyMessage="No hay historial disponible."
                stripedRows              // Filas alternadas para mejor lectura
                size="small"             // Tabla compacta
                className="p-datatable-sm"
            >
                {/* header: El título visible de la columna.
                   field: El nombre exacto de la propiedad en tu JSON.
                */}
                <Column 
                    field="frm_nombre_tipo_estado_anterior" 
                    header="Estado Anterior" 
                    sortable // Permite ordenar
                    style={{ width: '30%' }}
                />
                
                <Column 
                    field="frm_nombre_tipo_estado_actual" 
                    header="Estado Nuevo" 
                    sortable
                    style={{ width: '30%', fontWeight: 'bold' }} 
                />
                
                <Column 
                    field="frm_fecha_alta" 
                    header="Fecha de Cambio" 
                    body={dateBodyTemplate}
                    sortable
                    style={{ width: '40%' }}
                />
            </DataTable>


        </Dialog>
    );

};//fin DlgHistorialCambios

//e.target.value