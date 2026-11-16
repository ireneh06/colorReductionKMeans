using System;
using System.Collections.Generic;
using System.Text;
using _42Entwickler.ImageLib;

namespace ColorReductionKMeans;


public class ImageManager
{
    private readonly List<Image> imageList = new();
    private int currentImageIndex = -1;
    public KMeans kmeans;

    private byte[,,] imageData; //original Bilddata [width,height,channel]
    private byte[,,] newImageData;
    public byte[,] flatImageData; //flatted Daten [width*height,channel]

    //Ordner "img" liegt neben der .exe (Bilder: "In Ausgabeverzeichnis kopieren")
    private readonly string imgFolder = Path.Combine(AppContext.BaseDirectory, "img");

    private readonly string[] picName =
    {
        "african-lion-2888519_1920.jpg",
        "dog-3277416_1920.jpg",
        "fox-4589927_1920.jpg",
        "girl-2696947_1920.jpg",
        "red-kite-50498_1280.jpg",
        "siblings-817369_1920.jpg",
        "zebra-163052_1920.jpg"
    };

    /// <summary>
    /// Creates List of given Images
    /// </summary>
    public void CreateList()
    {
        foreach (string name in picName)
        {
            //get image from file and add to list
            imageList.Add(Image.FromFile(Path.Combine(imgFolder, name)));
        }
    }

    /// <summary>
    /// display new Image
    /// </summary>
    /// <returns>current Image</returns>
    public Image NewImage()
    {
        if (currentImageIndex == picName.Length - 1)
            currentImageIndex = -1;
        //Increase count before use
        return imageList[++currentImageIndex];
    }

    /// <summary>
    /// Makes image of newImageData
    /// </summary>
    /// <param name="number">number of colors</param>
    /// <returns>New Altered Picture</returns>
    public Image MakeImage(string number)
    {
        try
        {
            //convert string colorcount to int
            int colorCount = int.Parse(number);
            ConvertArray(colorCount);
            //get newImageData
            newImageData = kmeans.newImageData;
            return ArrayImage.CreateImage(newImageData);
        }
        catch (FormatException) //if no valid number is put into the TextBox
        {
            return imageList[currentImageIndex];
        }
    }

    /// <summary>
    /// Converts Array to flatImageData[pixelcount,channel]
    /// executes KMeans.Programm
    /// </summary>
    /// <param name="colorCount">number of colors</param>
    public void ConvertArray(int colorCount)
    {
        //current picture read as [,,] and saved as imageData  [width,height,channel]
        imageData = ArrayImage.ReadAs3DArray(Path.Combine(imgFolder, picName[currentImageIndex]));
        int width = imageData.GetLength(0);
        int height = imageData.GetLength(1);
        //convert in [,] flatImageData
        flatImageData = new byte[height * width, 3];

        int index = 0; //Pixelnumbering
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                for (int c = 0; c < 3; c++)
                {
                    flatImageData[index, c] = imageData[i, j, c]; //convert to flat array
                }
                index++;
            }
        }

        //class KMeans
        kmeans = new KMeans(colorCount, flatImageData, imageData);
        kmeans.KMeansProgram();
    }
}