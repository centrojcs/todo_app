import React from 'react';
import { Button } from 'primereact/button';
import { Tooltip } from 'primereact/tooltip';
import '../Estilos/Cpn_BotonAgregarFlotante.css';

interface BotonAgregarFlotanteProps {
    onClick: () => void;
}

export const Cpn_BotonAgregarFlotante: React.FC<BotonAgregarFlotanteProps> = ({ onClick }) => {
    return (
        <>
            <Tooltip target=".floating-add-btn" content="Agregar Actividad" position="left" />

            <Button 
                icon="pi pi-plus"                
                className="p-button-rounded p-button-raised floating-add-btn BotonAgregarFlotante"
                aria-label="Agregar"
                onClick={onClick}
                style={{
                    position: 'fixed',
                    bottom: '4rem',
                    right: '0.4rem', 
                    zIndex: 1000,
                    width: '3rem',
                    height: '3rem',
                    boxShadow: '0 4px 10px rgba(0,0,0,0.3)'
                }}
            />
        </>
    );
};