using Microsoft.EntityFrameworkCore;
using WebApiAngular.Models;

namespace WebApiAngular.Services
{
    public class PhotoServices
    {
        private readonly FotosCrudContext _context;
        public PhotoServices(FotosCrudContext fotosCrudContext)
        {
            _context = fotosCrudContext;
        }

        public async Task<bool> InsertFoto(Models.ViewModel.Photos photos)
        {
            var entity = new Photo()
            {
                Nombre = photos.Nombre,
                Descripcion = photos.Descripcion,
                IdPhoto = photos.IdPhoto,
                Url = photos.Url,
            };
            
            await _context.Photos.AddAsync(entity);
            var result = await _context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<List<Photo>> GetAllFotos()
        {
            return await _context.Photos.Select(p => new Photo
            {
                IdPhoto = p.IdPhoto,
                Nombre = p.Nombre,
                Descripcion = p.Descripcion,
                Url = p.Url
            }).ToListAsync();
        }

        public async Task<Photo> GetPhoto(int id)
        {
            var response = await _context.Photos.Where(x => x.IdPhoto == id).FirstOrDefaultAsync();
            if(response != null)
            {
                return response;
            }
            return null;
        }

        public async Task<bool> UpdateFoto(Models.ViewModel.Photos photo)
        {
            var entity = await _context.Photos.Where(x => x.IdPhoto == photo.IdPhoto).FirstOrDefaultAsync();
            if (entity != null)
            {
                entity.IdPhoto = photo.IdPhoto;
                entity.Nombre = photo.Nombre;
                entity.Descripcion = photo.Descripcion;
                entity.Url = photo.Url;

                _context.Photos.Update(entity);
                var result = await _context.SaveChangesAsync();
                return result > 0;
            }
            return false;
        }

        public async Task<bool> DeleteFoto(int id)
        {
            var entity = await _context.Photos.Where(x => x.IdPhoto == id).FirstOrDefaultAsync();
            if(entity != null)
            {
                _context.Photos.Remove(entity);
                var result = await _context.SaveChangesAsync();
                return result > 0;
            }
            return false;
        }
    }
}
