import clsWebApi from './clsWebApi';

class clsTipoEstados {
    

    static async mtd_ObtenerTodos(pMtdExito: Function, pMtdError: Function) {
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
        const xUrl = '/api/v1/operaciones/tipo_estado';
        //···················································································
        clsWebApi.mtd_Get(xMtdExito, xMtdError, xUrl);
        //···················································································
    }//fin mtd_ObtenerTodos

    
}//fin clsTipoEstados

export default clsTipoEstados;
