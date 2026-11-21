using _42Entwickler.ImageLib;

namespace ColorReductionKMeans;

/// <summary>
/// Loads the sample images and creates color-reduced versions of them.
/// Owns all images it loads or creates and releases them in <see cref="Dispose"/>.
/// </summary>
public sealed class ImageManager : IDisposable
{
    /// <summary>Smallest allowed number of colors.</summary>
    public const int MinColors = 1;

    /// <summary>Largest allowed number of colors. Adjust here to allow more.</summary>
    public const int MaxColors = 256;

    private const int Channels = 3; // r, g, b

    private static readonly string[] PictureNames =
    {
        "african-lion-2888519_1920.jpg",
        "dog-3277416_1920.jpg",
        "fox-4589927_1920.jpg",
        "girl-2696947_1920.jpg",
        "red-kite-50498_1280.jpg",
        "siblings-817369_1920.jpg",
        "zebra-163052_1920.jpg"
    };

    // "img" folder is located next to the .exe (images: "Copy to output directory")
    private readonly string _imgFolder = Path.Combine(AppContext.BaseDirectory, "img");

    private readonly List<Image> _images = new();

    // Full file path of each loaded image (same order as _images)
    private readonly List<string> _paths = new();
    private int _currentIndex = -1;

    // Last created result image; disposed when the next one is created
    private Image? _resultImage;

    /// <summary>
    /// Loads all sample images from the img folder.
    /// Calling it again reloads the list instead of adding the images twice.
    /// </summary>
    /// <exception cref="FileNotFoundException">An image file is missing in the img folder.</exception>
    public void LoadImages()
    {
        DisposeImages();

        foreach (string name in PictureNames)
        {
            string path = Path.Combine(_imgFolder, name);
            _images.Add(Image.FromFile(path));
            _paths.Add(path);
        }

        _currentIndex = -1;
    }

    /// <summary>
    /// Switches to the next image (wraps around after the last one).
    /// </summary>
    /// <returns>The current image (owned by the ImageManager, do not dispose).</returns>
    /// <exception cref="InvalidOperationException">No images have been loaded.</exception>
    public Image NextImage()
    {
        if (_images.Count == 0)
            throw new InvalidOperationException("No images loaded. Call LoadImages first.");

        _currentIndex = (_currentIndex + 1) % _images.Count;
        return _images[_currentIndex];
    }

    /// <summary>
    /// Adds an image from the given file and makes it the current image.
    /// </summary>
    /// <param name="path">Full path of the image file.</param>
    /// <returns>The added image (owned by the ImageManager, do not dispose).</returns>
    /// <exception cref="InvalidDataException">The file is not a valid image.</exception>
    public Image AddImage(string path)
    {
        Image image;
        try
        {
            image = Image.FromFile(path);
        }
        catch (OutOfMemoryException)
        {
            // Image.FromFile throws OutOfMemoryException for unsupported or corrupt files
            throw new InvalidDataException("The selected file is not a valid image.");
        }

        _images.Add(image);
        _paths.Add(path);
        _currentIndex = _images.Count - 1;
        return image;
    }

    /// <summary>
    /// Creates a color-reduced version of the current image.
    /// </summary>
    /// <param name="colorCount">Number of colors, between MinColors and MaxColors.</param>
    /// <returns>
    /// The reduced image, or null if no image has been selected yet.
    /// The image is owned by the ImageManager and must not be disposed by the caller.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">colorCount is outside the allowed range.</exception>
    public Image? CreateReducedImage(int colorCount)
    {
        if (_currentIndex < 0) return null;

        if (colorCount < MinColors || colorCount > MaxColors)
        {
            throw new ArgumentOutOfRangeException(
                nameof(colorCount), $"Must be between {MinColors} and {MaxColors}.");
        }

        byte[,,] reduced = ReduceColors(colorCount);

        // Release the previous result before replacing it (prevents a memory leak)
        _resultImage?.Dispose();
        _resultImage = ArrayImage.CreateImage(reduced);
        return _resultImage;
    }

    /// <summary>
    /// Reads the current picture from disk, flattens it and runs K-Means on it.
    /// </summary>
    /// <returns>The color-reduced image as [width, height, channel].</returns>
    private byte[,,] ReduceColors(int colorCount)
    {
        // Read the current picture as [width, height, channel]
        byte[,,] imageData = ArrayImage.ReadAs3DArray(_paths[_currentIndex]);

        byte[,] flatImageData = Flatten(imageData);

        var kMeans = new KMeans(colorCount, flatImageData, imageData);
        kMeans.Run();
        return kMeans.NewImageData;
    }

    /// <summary>
    /// Converts [width, height, channel] into [pixelCount, channel].
    /// The pixel order (x first, then y) must match KMeans.WriteResultImage.
    /// </summary>
    private static byte[,] Flatten(byte[,,] imageData)
    {
        int width = imageData.GetLength(0);
        int height = imageData.GetLength(1);
        var flat = new byte[width * height, Channels];

        int index = 0; // pixel numbering
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++, index++)
            {
                for (int ch = 0; ch < Channels; ch++)
                    flat[index, ch] = imageData[x, y, ch];
            }
        }

        return flat;
    }

    /// <summary>
    /// Disposes and clears the loaded images and the last result.
    /// </summary>
    private void DisposeImages()
    {
        foreach (Image image in _images) image.Dispose();
        _images.Clear();
        _paths.Clear();

        _resultImage?.Dispose();
        _resultImage = null;
    }

    /// <summary>
    /// Releases all loaded and created images.
    /// </summary>
    public void Dispose()
    {
        DisposeImages();
    }
}