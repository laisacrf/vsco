using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VSCO___api.Modelos;                       

namespace VSCO___api.Controllers
{
    public class Usuario
    {
        public int Id { get; set; }
        public string NomeUsuario { get; set; }
        public string NomeExibicao { get; set; }
        public string UrlAvatar { get; set; }
    }
}