import React from 'react';
import { Dialog } from 'primereact/dialog';
import { Button } from 'primereact/button';
import { InputText } from 'primereact/inputtext';
import type { Actividad } from '../Models/Actividad';
import '../Estilos/Cpn_ActivityDialog.css';

interface ActivityDialogProps {
    visible: boolean;
    onHide: () => void;
    onSave: (pActividad: Actividad) => void;
    pActividad: Actividad;
}


export const DlgUpdNombreActividad: React.FC<ActivityDialogProps> = ({ visible, pActividad, onHide, onSave }) => {

    const [sActividadUpd, setActividadUpd] = React.useState<Actividad>({
        frm_id: 0,
        frm_nombre: ''
    });

    // Función interna para validar y enviar el dato
    const handleSave = () => {
        if (sActividadUpd.frm_nombre.trim()) {
            onSave(sActividadUpd);
            onHide();    // Cerramos el modal
        }
    };

    // Footer con los botones de acción
    const footerContent = (
        <div>
            <Button label="Cancelar" raised  icon="pi pi-times" size="small" onClick={onHide} />
            <Button label="Aceptar" icon="pi pi-check" onClick={handleSave} size="small" autoFocus />
        </div>
    );

    React.useEffect(() => {
        if (visible) {
            setActividadUpd({
                frm_id: pActividad.frm_id,
                frm_nombre: pActividad.frm_nombre
            });            
        }
    }, [visible]);

    return (
        <Dialog 
            header="Cambiar nombre" 
            visible={visible} 
            style={{ width: '50vw' }} 
            breakpoints={{ '960px': '75vw', '641px': '95vw' }}
            onHide={onHide}
            footer={footerContent}
        >
            <div style={{display:'flex', flexDirection: 'row', alignItems:'center'}}>
                <label htmlFor="activityName" className="font-bold" style={{paddingRight: '10px'}}>
                    Nombre:
                </label>
                <InputText 
                    id="activityName"
                    style={{width: '100%'}}
                    value={sActividadUpd.frm_nombre} 
                    onChange={(e) => setActividadUpd({...sActividadUpd,['frm_nombre']: e.target.value})} 
                    placeholder="Nuevo nombre"
                    autoFocus
                />
            </div>
        </Dialog>
    );
};
