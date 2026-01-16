import clsWebApi from './clsWebApi';

class clsHistorial {
    

    static async mtd_ObtenerPorIdTarea(pMtdExito: Function, pMtdError: Function, pId: number) {
        //···················································································
        const xMtdExito = (pResponse: any) => {
            //····························································
            pMtdExito(pResponse);
            //····························································
        }
        //···················································································
        const xMtdError = (pError: any) => {
            //····························································
            pMtdError(pError);
            //····························································
        }
        //···················································································
        const xUrl = `/api/v1/operaciones/historial/${pId}`;
        //···················································································
        clsWebApi.mtd_Get(xMtdExito, xMtdError, xUrl);
        //···················································································
    }//fin mtd_ObtenerPorIdTarea

    
}//fin clsHistorial

export default clsHistorial;
