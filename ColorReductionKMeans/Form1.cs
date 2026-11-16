using System.Drawing.Imaging;

namespace ColorReductionKMeans;


public partial class Form1 : Form
{
    private readonly ImageManager images = new();

    public Form1()
    {
        InitializeComponent();
        images.CreateList();  //List with Pictures is Created

        //changeImg_click is executed to display first Image in List
        changeImg_Click(null, EventArgs.Empty);
    }

    /// <summary>
    /// displays next Image in the list by images.NewImage
    /// </summary>
    private void changeImg_Click(object sender, EventArgs e)
    {
        pictureOld.Image = images.NewImage();
    }

    /// <summary>
    /// Displays Altered Picture by images.MakeImage(colorcount.Text)
    /// </summary>
    private void Refresh_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(ColorCount.Text, out int colorCount) || colorCount < 1)
        {
            MessageBox.Show("Bitte eine ganze Zahl ab 1 eingeben.");
            return;
        }

        try
        {
            pictureNew.Image = images.MakeImage(ColorCount.Text);
            SaveBtn.Enabled = true;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    /// <summary>
    /// Saves the altered picture as PNG or JPEG
    /// </summary>
    private void SaveBtn_Click(object sender, EventArgs e)
    {
        if (pictureNew.Image is null) return;

        using var dialog = new SaveFileDialog
        {
            Filter = "PNG (*.png)|*.png|JPEG (*.jpg)|*.jpg",
            Title = "Save reduced picture",
            FileName = "reduced"
        };

        if (dialog.ShowDialog() != DialogResult.OK) return;

        //Format anhand der Dateiendung wählen
        string ext = Path.GetExtension(dialog.FileName).ToLowerInvariant();
        ImageFormat format = ext is ".jpg" or ".jpeg" ? ImageFormat.Jpeg : ImageFormat.Png;

        try
        {
            pictureNew.Image.Save(dialog.FileName, format);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }
}
