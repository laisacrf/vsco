using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace VSCO___api.Controllers
{
    public class FotosControllers
    {
    
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public string Url { get; set; }
        public string Legenda { get; set; }
        public DateTime DataCriacao { get; set; }
    }
}


