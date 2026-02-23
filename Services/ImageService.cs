namespace shephjl_Recipes_Explorer.Services;

public class ImageService
{
    private readonly string _imageDirectory;
    private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5MB
    
    private readonly string[] _allowedExtensions = 
    { 
        ".jpg", ".jpeg", ".png", ".gif", ".webp" 
    };

    public ImageService()
    {
        _imageDirectory = Path.Combine(
            FileSystem.AppDataDirectory, "RecipeImages");
        
        if (!Directory.Exists(_imageDirectory))
        {
            Directory.CreateDirectory(_imageDirectory);
        }
    }

    public async Task<string?> PickAndSaveImageAsync()
    {
        try
        {
            var result = await MediaPicker.PickPhotoAsync(
                new MediaPickerOptions
                {
                    Title = "Select a recipe image"
                });

            if (result == null)
                return null;

            var extension = Path.GetExtension(result.FileName)
                .ToLowerInvariant();
            if (!_allowedExtensions.Contains(extension))
            {
                throw new InvalidOperationException(
                    "Invalid file type. Only image files are allowed.");
            }

            await using var sourceStream = await result.OpenReadAsync();
            if (sourceStream.Length > MaxFileSizeBytes)
            {
                throw new InvalidOperationException(
                    "File size exceeds 5MB limit.");
            }

            var safeFileName = GenerateSafeFileName(extension);
            var destinationPath = Path.Combine(
                _imageDirectory, safeFileName);

            await using var destinationStream = File.Create(destinationPath);
            sourceStream.Seek(0, SeekOrigin.Begin);
            await sourceStream.CopyToAsync(destinationStream);

            return destinationPath;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error picking image: {ex.Message}");
            throw;
        }
    }

    public async Task<string?> TakePhotoAsync()
    {
        try
        {
            if (!MediaPicker.Default.IsCaptureSupported)
            {
                throw new InvalidOperationException(
                    "Camera not supported on this device");
            }

            var photo = await MediaPicker.Default.CapturePhotoAsync();
            
            if (photo == null)
                return null;

            var extension = Path.GetExtension(photo.FileName)
                .ToLowerInvariant();
            var safeFileName = GenerateSafeFileName(extension);
            var destinationPath = Path.Combine(
                _imageDirectory, safeFileName);

            using var sourceStream = await photo.OpenReadAsync();
            using var destinationStream = File.Create(destinationPath);
            await sourceStream.CopyToAsync(destinationStream);

            return destinationPath;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error taking photo: {ex.Message}");
            throw;
        }
    }

    public void DeleteImage(string imagePath)
    {
        try
        {
            if (File.Exists(imagePath) && 
                imagePath.StartsWith(_imageDirectory))
            {
                File.Delete(imagePath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error deleting image: {ex.Message}");
        }
    }

    private string GenerateSafeFileName(string extension)
    {
        return $"{Guid.NewGuid()}{extension}";
    }
}