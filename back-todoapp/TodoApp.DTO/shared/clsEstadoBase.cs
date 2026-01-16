using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoApp.DTO.shared
{
    public class clsEstadoBase
    {
        public bool Ok { get; set; }
        public string MsgErr { get; set; }
        public clsEstadoBase(bool pOk = true, string pMsgErr = "")
        {
            this.Ok = pOk;
            this.MsgErr = pMsgErr;
        }
    }
}
