using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ERPSimplesLTE.Models
{
    public class Logs
    {
        public Guid? Id { get; set; }
        public DateTime? Data { get; set; }
        public string Operacao { get; set; }
        public Guid? Usuario { get; set; }

    }
}