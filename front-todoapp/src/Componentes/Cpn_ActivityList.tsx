import React from 'react';
import { Card } from 'primereact/card';
import '../Estilos/Cpn_ActivityList.css';
import type { Actividad } from '../Models/Actividad';

interface ActivityListProps {
    activities: Actividad[];
    onClick: (pId: number) => void;
}

export const ActivityList: React.FC<ActivityListProps> = ({ activities, onClick }) => {
    
    if (activities.length === 0) {
        return (
            <div className="text-center p-4 text-500">
                <i className="pi pi-inbox text-4xl mb-3"></i>
                <p>No hay actividades registradas aún.</p>
            </div>
        );
    }

    return (
        <div className="flex flex-column gap-3 w-full">
            {activities.map((act) => (
                <Card key={act.frm_id} className="w-full shadow-2 surface-card border-round-md" onClick={()=>onClick(act.frm_id)} >

                    <div className="flex align-items-center">
                        <span className="text-xl font-medium text-900">
                            {act.frm_nombre}
                        </span>
                    </div>

                </Card>
            ))}
        </div>
    );
};                    
                    
                    
                    
                    
                    
                    
                    




// 'pt-0 pb-0' reduce el padding por defecto si lo sientes muy alto
