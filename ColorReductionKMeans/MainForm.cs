using System.Drawing.Imaging;
namespace ColorReductionKMeans;

public partial class MainForm : Form
{
    private readonly ImageManager _images = new();

    public MainForm()
    {
        InitializeComponent();
        FormClosed += (s, e) => _images.Dispose();

        // Load the sample images from disk
        _images.LoadImages();

        // Display the first image of the list
        ChangeImg_Click(null, EventArgs.Empty);
    }

    /// <summary>
    /// Displays the next image of the list.
    /// </summary>
    private void ChangeImg_Click(object? sender, EventArgs e)
    {
        PictureOld.Image = _images.NextImage();

        // The old result belongs to the previous picture and must not be saved anymore
        PictureNew.Image = null;
        SaveBtn.Enabled = false;
    }

    /// <summary>
    /// Displays the altered picture; the calculation runs on a background thread.
    /// </summary>
    private async void Refresh_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(ColorCount.Text, out int colorCount)
            || colorCount < ImageManager.MinColors || colorCount > ImageManager.MaxColors)
        {
            MessageBox.Show(
                $"Please enter a whole number between {ImageManager.MinColors} and {ImageManager.MaxColors}.");
            return;
        }

        // Detach the old result, it is disposed on the background thread
        PictureNew.Image = null;

        // Block the buttons while calculating (changing the image meanwhile would cause a race)
        var refreshButton = (Button)sender!;
        refreshButton.Enabled = false;
        ChangeImg.Enabled = false;
        UploadBtn.Enabled = false;
        SaveBtn.Enabled = false;
        UseWaitCursor = true;

        try
        {
            // Heavy work off the UI thread, so the window stays responsive
            Image? result = await Task.Run(() => _images.CreateReducedImage(colorCount));
            if (result is null) return;

            PictureNew.Image = result;
            SaveBtn.Enabled = true;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
        finally
        {
            // Runs on every exit path, including the early return
            refreshButton.Enabled = true;
            ChangeImg.Enabled = true;
            UploadBtn.Enabled = true;
            UseWaitCursor = false;
        }
    }

    /// <summary>
    /// Saves the altered picture as PNG or JPEG.
    /// </summary>
    private void SaveBtn_Click(object? sender, EventArgs e)
    {
        if (PictureNew.Image is null) return;

        using var dialog = new SaveFileDialog
        {
            Filter = "PNG (*.png)|*.png|JPEG (*.jpg)|*.jpg",
            Title = "Save reduced picture",
            FileName = "reduced"
        };

        if (dialog.ShowDialog() != DialogResult.OK) return;

        // Select the format based on the file extension
        string ext = Path.GetExtension(dialog.FileName).ToLowerInvariant();
        ImageFormat format = ext is ".jpg" or ".jpeg" ? ImageFormat.Jpeg : ImageFormat.Png;

        try
        {
            PictureNew.Image.Save(dialog.FileName, format);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    /// <summary>
    /// Lets the user pick an image file and displays it as the new original.
    /// </summary>
    private void UploadBtn_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Filter = "Images (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp",
            Title = "Select a picture"
        };

        if (dialog.ShowDialog() != DialogResult.OK) return;

        try
        {
            PictureOld.Image = _images.AddImage(dialog.FileName);

            // The old result belongs to the previous picture and must not be saved anymore
            PictureNew.Image = null;
            SaveBtn.Enabled = false;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }
}