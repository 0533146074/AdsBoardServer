using AdsBoardApi.Services.Interfaces;

namespace AdsBoardApi.Services
{
	public class FileStorageService : IFileStorageService
	{
		private readonly string _imagesFolder;

		public FileStorageService(IHostEnvironment env)
		{
			_imagesFolder = Path.Combine(env.ContentRootPath, "wwwroot", "images");
			if (!Directory.Exists(_imagesFolder))
			{
				Directory.CreateDirectory(_imagesFolder);
			}
		}

		public async Task<string> SaveImageAsync(IFormFile file)
		{
			var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
			var savePath = Path.Combine(_imagesFolder, fileName);

			using (var stream = new FileStream(savePath, FileMode.Create))
			{
				await file.CopyToAsync(stream);
			}

			return $"/images/{fileName}";
		}
	}
}
