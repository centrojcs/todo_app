import React, { useState } from 'react';
import { Dialog } from 'primereact/dialog';
import { Button } from 'primereact/button';
import { InputText } from 'primereact/inputtext';
import '../Estilos/Cpn_ActivityDialog.css';

interface ActivityDialogProps {
    visible: boolean;
    onHide: () => void;
    onSave: (activityName: string) => void;
}

export const ActivityDialog: React.FC<ActivityDialogProps> = ({ visible, onHide, onSave }) => {
    const [name, setName] = useState('');

    // Función interna para validar y enviar el dato
    const handleSave = () => {
        if (name.trim()) {
            onSave(name);
            setName(''); // Limpiamos el campo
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

    return (
        <Dialog 
            header="Nueva Actividad" 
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
                    value={name} 
                    onChange={(e) => setName(e.target.value)} 
                    placeholder="Ingresar tarea"
                    autoFocus
                />
            </div>
        </Dialog>
    );
};