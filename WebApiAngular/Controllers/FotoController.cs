using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApiAngular.Models;
using WebApiAngular.Services;

namespace WebApiAngular.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FotoController : ControllerBase
    {
        private readonly PhotoServices _photoService;

        public FotoController(PhotoServices photoServices)
        {
            _photoService = photoServices;
        }


        [HttpPost("CreatePhoto")]
        public async Task<ActionResult<bool>> Create([FromBody] Models.ViewModel.Photos model)
        {
            try
            {
                //if (!ModelState.IsValid)
                //    return BadRequest("Se encontraron campos vacíos");

                if (!ModelState.IsValid)
                {
                    var errores = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();

                    return BadRequest(new
                    {
                        Error = "campos vacíos o inválidos.",
                        Detalles = errores
                    });
                }


                var response = await _photoService.InsertFoto(model);
                if (response)
                {
                    return Ok("Imagen insertada");
                }
                return BadRequest("No se inserto la imagen");
            }
            catch (Exception ex)
            {
                return BadRequest(new {Error = ex.Message, model});
            }
        }

        [HttpGet("GetPhotos")]
        public async Task<ActionResult<List<Photo>>> GetPhotos()
        {
            return await _photoService.GetAllFotos();
        }

        [HttpGet("GetPhotoById")]
        public async Task<ActionResult<Photo>> GetPhotoById(int id)
        {
            var response = await _photoService.GetPhoto(id);
            if (response != null)
            {
                return response;
            }
            else
            {
                return BadRequest("No se encontro la imagen");
            }
        }

        [HttpPut("UpdatePhoto")]
        public async Task<ActionResult<bool>> UpdatePhoto([FromBody] Models.ViewModel.Photos model)
        {
            if (!ModelState.IsValid)
            {
                var errores = ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage).ToList();
                return BadRequest(new
                {
                    Error = "campos vacíos o inválidos.",
                    Detalles = errores
                });
            }

            var response = await _photoService.UpdateFoto(model);
            if(response != false)
            {
                return Ok("imagen modificada");
            }
            return BadRequest("Error al modificar la imagen");
        }

        [HttpDelete("DeletePhoto")]
        public async Task<ActionResult<bool>> DeletePhoto(int id)
        {
            var result = await _photoService.DeleteFoto(id);
            if (result != false)
            {
                return Ok("imagen eliminada");
            }
            return BadRequest("Error al eliminar la imagen");
        }

    }
}
