using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using VSCO___api.Modelos;
using VscoCloneApi.Modelos;
using System.Linq;

namespace VscoCloneApi.Controladores
{
    [ApiController]
    [Route("api/[controller]")]
    public class FotosControlador : ControllerBase
    {
        // Lista simulando um banco de dados em memória
        private static List<Foto> fotos = new List<Foto>
        {
            new Foto
            {
                Id = 1,
                UsuarioId = 1,
                Url = "https://picsum.photos/200/300",
                Legenda = "Minha primeira foto",
                DataCriacao = DateTime.Now
            }
        };

        // Retorna todas as fotos
        [HttpGet]
        public IActionResult ObterFotos()
        {
            return Ok(fotos);
        }

        // Recebe uma nova foto para adicionar
        [HttpPost]
        public IActionResult EnviarFoto([FromBody] Foto novaFoto)
        {
            if (novaFoto == null || string.IsNullOrEmpty(novaFoto.Url))
            {
                return BadRequest("Foto inválida");
            }

            novaFoto.Id = fotos.Count + 1;
            novaFoto.DataCriacao = DateTime.Now;
            fotos.Add(novaFoto);

            return CreatedAtAction(nameof(ObterFotos), new { id = novaFoto.Id }, novaFoto);
        }
    }
}
