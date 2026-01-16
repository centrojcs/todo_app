
using Microsoft.AspNetCore.Mvc;
using TodoApp.API;
using TodoApp.API.DataServices;

namespace TodoApp.API.Controllers
{
    [Route(ApiRoutes.v1.TipoEstado)]
    [ApiController]
    public class TipoEstadoController : Controller
    {
        private readonly clsDataServices.iTipoEstado _serviceData;
        public TipoEstadoController(clsDataServices.iTipoEstado serviceData)
        {
            _serviceData = serviceData;
        }

        [HttpGet]
        public IResult mtd_ObtenerTodos()
        {
            //······································································
            IResult obj_xResultado = Results.BadRequest();
            //······································································
            if (ModelState.IsValid)
            {

                TodoApp.DTO.shared.clsEstadoBase obj_xEdoBase = new TodoApp.DTO.shared.clsEstadoBase { Ok = true, MsgErr = string.Empty };

                var lst_xResultado = _serviceData.mtd_ObtenerTodos(out obj_xEdoBase);

                if (obj_xEdoBase.Ok)
                    obj_xResultado = Results.Ok(lst_xResultado);
                else
                    obj_xResultado = Results.Problem(obj_xEdoBase.MsgErr, statusCode: 500);
                
            }
            else
            {
                
                obj_xResultado = Results.BadRequest(ModelState);
                
            }//fin if (ModelState.IsValid)
            //······································································
            return obj_xResultado;
            //······································································
        }//fin mtd_ObtenerTodos

    }//fin TipoEstadoController

}//fin TodoApp.API.Controllers
