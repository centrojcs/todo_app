import React from 'react';
import { Dialog } from 'primereact/dialog';
import { Button } from 'primereact/button';
import '../Estilos/Cpn_ActivityDialog.css';

interface DlgMsgExito {
    pVisible: boolean;
    pCaption: string;
    pMensaje: string;
    pMtdOnHide: () => void;
}

export const CpnDlgMsg_Exito: React.FC<DlgMsgExito> = ({ pVisible, pCaption, pMensaje, pMtdOnHide }) => {
    // Footer con los botones de acción
    const footerContent = (
        <div>
            <Button label="OK" raised  icon="pi pi-times" size="small" onClick={pMtdOnHide} />
        </div>
    );

    return (
        <Dialog 
            header={pCaption} 
            visible={pVisible} 
            style={{ width: '50vw' }} 
            breakpoints={{ '960px': '75vw', '641px': '95vw' }}
            onHide={pMtdOnHide}
            footer={footerContent}
        >
            <div style={{display:'flex', flexDirection: 'row', alignItems:'center'}}>
                <span>
                    {pMensaje}
                </span>
            </div>
        </Dialog>
    );
};