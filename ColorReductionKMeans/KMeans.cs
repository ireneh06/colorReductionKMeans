namespace ColorReductionKMeans;

/// <summary>
/// Reduces the number of colors of an image using K-Means clustering in RGB space.
/// </summary>
public class KMeans
{
    private const int Channels = 3; // r, g, b

    /// <summary>Maximum number of K-Means iterations.</summary>
    private const int MaxIterations = 15;

    private readonly int _colorCount;
    private readonly byte[,] _imageData; // flattened source pixels [pixelIndex, channel]

    /// <summary>Result image: [width, height, channel].</summary>
    public byte[,,] NewImageData { get; }

    /// <param name="colorCount">Number of colors (clusters) in the result image.</param>
    /// <param name="imageData">Flattened source pixels [pixelIndex, channel].</param>
    /// <param name="oldImageData">Original image [width, height, channel], only used for its size.</param>
    public KMeans(int colorCount, byte[,] imageData, byte[,,] oldImageData)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(colorCount, 1);
        ArgumentOutOfRangeException.ThrowIfZero(imageData.GetLength(0));

        _colorCount = colorCount;
        _imageData = imageData;

        // Separate array so the original image data is not overwritten
        NewImageData = new byte[oldImageData.GetLength(0), oldImageData.GetLength(1), Channels];
    }

    /// <summary>
    /// Runs the clustering and writes the reduced image into <see cref="NewImageData"/>.
    /// </summary>
    public void Run()
    {
        int pixelCount = _imageData.GetLength(0);
        int[,] centroids = InitCentroidsPlusPlus(pixelCount, new Random());
        var assignment = new int[pixelCount]; // index of the nearest centroid per pixel

        for (int iteration = 0; iteration < MaxIterations; iteration++)
        {
            AssignPixels(centroids, assignment);

            // Converged: centroids did not move, further iterations change nothing
            if (!UpdateCentroids(centroids, assignment)) break;
        }

        WriteResultImage(centroids, assignment);
    }

    /// <summary>
    /// K-Means++ initialization: the first centroid is a random pixel, each further one is
    /// drawn with a probability proportional to its squared distance to the nearest centroid
    /// already chosen. This spreads the start colors and avoids duplicates.
    /// </summary>
    private int[,] InitCentroidsPlusPlus(int pixelCount, Random random)
    {
        var centroids = new int[_colorCount, Channels];

        // Squared distance of each pixel to its nearest centroid chosen so far
        var minDistance = new long[pixelCount];
        Array.Fill(minDistance, long.MaxValue);

        int chosen = random.Next(pixelCount);
        SetCentroidFromPixel(centroids, 0, chosen);

        for (int c = 1; c < _colorCount; c++)
        {
            // Only the centroid added last can change the nearest distance
            int cr = centroids[c - 1, 0], cg = centroids[c - 1, 1], cb = centroids[c - 1, 2];

            Parallel.For(0, pixelCount, i =>
            {
                int dr = _imageData[i, 0] - cr;
                int dg = _imageData[i, 1] - cg;
                int db = _imageData[i, 2] - cb;
                long distance = dr * dr + dg * dg + db * db;
                if (distance < minDistance[i]) minDistance[i] = distance;
            });

            chosen = PickWeightedPixel(minDistance, random);
            SetCentroidFromPixel(centroids, c, chosen);
        }

        return centroids;
    }

    /// <summary>
    /// Draws a pixel index with a probability proportional to its weight.
    /// Falls back to a uniform draw if all weights are zero
    /// (the image has fewer than k distinct colors).
    /// </summary>
    private static int PickWeightedPixel(long[] weights, Random random)
    {
        long total = 0;
        foreach (long weight in weights) total += weight;

        if (total == 0) return random.Next(weights.Length);

        // Pick the pixel where the running sum passes the random target
        double target = random.NextDouble() * total;
        long cumulative = 0;
        for (int i = 0; i < weights.Length; i++)
        {
            cumulative += weights[i];
            if (cumulative >= target) return i;
        }

        return weights.Length - 1;
    }

    /// <summary>
    /// Copies the color of a pixel into the given centroid.
    /// </summary>
    private void SetCentroidFromPixel(int[,] centroids, int centroidIndex, int pixelIndex)
    {
        for (int ch = 0; ch < Channels; ch++)
            centroids[centroidIndex, ch] = _imageData[pixelIndex, ch];
    }

    /// <summary>
    /// Assigns each pixel to its nearest centroid (in parallel).
    /// The squared distance is sufficient for comparison, so no Math.Sqrt is needed.
    /// </summary>
    private void AssignPixels(int[,] centroids, int[] assignment)
    {
        Parallel.For(0, assignment.Length, i =>
        {
            int r = _imageData[i, 0], g = _imageData[i, 1], b = _imageData[i, 2];
            int nearest = 0, minDistance = int.MaxValue;

            for (int c = 0; c < _colorCount; c++)
            {
                int dr = r - centroids[c, 0];
                int dg = g - centroids[c, 1];
                int db = b - centroids[c, 2];
                int distance = dr * dr + dg * dg + db * db;

                if (distance < minDistance)
                {
                    minDistance = distance;
                    nearest = c;
                }
            }

            assignment[i] = nearest;
        });
    }

    /// <summary>
    /// Moves each centroid to the mean of its assigned pixels.
    /// </summary>
    /// <returns>True if at least one centroid moved.</returns>
    private bool UpdateCentroids(int[,] centroids, int[] assignment)
    {
        // 'long' sums prevent integer overflow for very large images
        var sums = new long[_colorCount, Channels];
        var counts = new int[_colorCount];

        for (int i = 0; i < assignment.Length; i++)
        {
            int c = assignment[i];
            counts[c]++;
            for (int ch = 0; ch < Channels; ch++)
                sums[c, ch] += _imageData[i, ch];
        }

        bool changed = false;
        for (int c = 0; c < _colorCount; c++)
        {
            // Empty cluster: keep the old centroid (avoids division by zero)
            if (counts[c] == 0) continue;

            for (int ch = 0; ch < Channels; ch++)
            {
                int mean = (int)Math.Round((double)sums[c, ch] / counts[c]);
                if (mean == centroids[c, ch]) continue;

                centroids[c, ch] = mean;
                changed = true;
            }
        }

        return changed;
    }

    /// <summary>
    /// Replaces each pixel with the color of its centroid and converts the
    /// flat pixel list back into the [width, height, channel] array.
    /// </summary>
    private void WriteResultImage(int[,] centroids, int[] assignment)
    {
        int width = NewImageData.GetLength(0);
        int height = NewImageData.GetLength(1);
        int index = 0; // same pixel order as the flattening in ImageManager

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++, index++)
            {
                for (int ch = 0; ch < Channels; ch++)
                    NewImageData[x, y, ch] = (byte)centroids[assignment[index], ch];
            }
        }
    }
}