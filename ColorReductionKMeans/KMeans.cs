using System;
using System.Collections.Generic;
using System.Text;

namespace ColorReductionKMeans;


public class KMeans
{
    public int Colorcount;
    //List with Datatype Cluster
    public List<Cluster> clusters = new();
    public int Iterations = 15;
    public byte[,] ImageData;
    public byte[,,] newImageData;
    //List of each pixel in [r,g,b]
    public List<byte[]> DataPoints = new();

    public KMeans(int colorCount, byte[,] imageData, byte[,,] oldImageData)
    {
        Colorcount = colorCount;
        ImageData = imageData;
        //eigenes Array (Kopie), damit das Original nicht überschrieben wird
        newImageData = new byte[oldImageData.GetLength(0), oldImageData.GetLength(1), 3];
    }

    /// <summary>
    /// Main Programm
    /// </summary>
    public void KMeansProgram()
    {
        //Add cluster to List
        CreateCluster();

        //allocate Datapoints to cluster
        GetCluster();

        //KMeans Iteration
        for (int i = 0; i < Iterations; i++)
        {
            //Move centroids to Center
            foreach (Cluster cluster in clusters) cluster.MoveCentroids();

            //clear ImagePoints
            foreach (Cluster cluster in clusters) cluster.ImagePoints.Clear();

            //set new Imagepoints to Centroid
            GetCluster();
        }

        GetNewImageData();
    }

    /// <summary>
    /// Assign rgb values of Centroid to each dataPoint
    /// convert DataPoints back to [,,] array
    /// </summary>
    public void GetNewImageData()
    {
        foreach (var dataPoint in DataPoints)
        {
            foreach (var cluster in clusters)
            {
                if (cluster.ImagePoints.Contains(dataPoint))
                {
                    for (int i = 0; i < 3; i++)
                    {
                        dataPoint[i] = cluster.Centroid[i];
                    }
                    break;
                }
            }
        }

        int index = 0;
        for (int i = 0; i < newImageData.GetLength(0); i++)
        {
            for (int k = 0; k < newImageData.GetLength(1); k++)
            {
                for (int l = 0; l < 3; l++)
                {
                    newImageData[i, k, l] = DataPoints[index][l];
                }
                index++;
            }
        }
    }

    /// <summary>
    /// Adds new Cluster to cluster List, Gets Centroids foreach cluster
    /// Adds [r,g,b] values of each Pixel to DataPoints List
    /// </summary>
    public void CreateCluster()
    {
        for (int i = 0; i < Colorcount; i++)
        {
            //Add Cluster to clusters List
            clusters.Add(new Cluster());
        }
        foreach (var cluster in clusters)
        {
            //Get Centroids for each cluster
            cluster.GetCentroids(ImageData);
        }
        for (int i = 0; i < ImageData.GetLength(0); i++) //Add datapoints to list
            DataPoints.Add(GetDatapoint(i));
    }

    /// <summary>
    /// Gets [r,g,b] values of pixel i in 2Dim.Array ImageData
    /// </summary>
    /// <param name="i">pixel at point i</param>
    /// <returns>byte array of [r,g,b]</returns>
    private byte[] GetDatapoint(int i)
    {
        var dataPoint = new byte[3];

        for (int j = 0; j < 3; j++)
        {
            dataPoint[j] = ImageData[i, j];
        }
        return dataPoint;
    }

    /// <summary>
    /// Assign DataPoints ([r,g,b] values) to Nearest cluster
    /// </summary>
    public void GetCluster()
    {
        for (int i = 0; i < ImageData.GetLength(0); i++)
        {
            //Get Nearest Cluster for each Pixel and add Pixel to its ImagePoints
            Cluster selected = GetNearestCluster(DataPoints[i]);
            selected.ImagePoints.Add(DataPoints[i]);
        }
    }

    /// <summary>
    /// Gets cluster with smallest EuclidDistance for given dataPoint
    /// </summary>
    /// <returns>nearest Cluster</returns>
    private Cluster GetNearestCluster(byte[] dataPoint)
    {
        //set min Distance to Max value
        double minDistance = double.MaxValue;
        Cluster nearestCluster = clusters[0];
        foreach (Cluster cluster in clusters)
        {
            //Calculate distance from datapoint to each Centroid
            double distance = GetEuclidDistance(cluster.Centroid, dataPoint);
            if (distance < minDistance)
            {
                minDistance = distance;
                nearestCluster = cluster;
            }
        }
        return nearestCluster;
    }

    /// <summary>
    /// Calculates the EuclidDistance between two given Points
    /// </summary>
    private static double GetEuclidDistance(byte[] point1, byte[] point2)
    {
        double sum = 0;
        for (int i = 0; i < point1.Length; i++) //point1.Length = 3
        {
            double diff = point1[i] - point2[i];
            sum += diff * diff;
        }
        return Math.Sqrt(sum);
    }
}

public class Cluster
{
    public byte[] Centroid = new byte[3];
    public HashSet<byte[]> ImagePoints = new(); //HashSet to prevent duplicates

    private readonly Random random = new();

    /// <summary>
    /// get random centroid (DataPoint) of given Picture
    /// </summary>
    /// <param name="imageData">needed for Length</param>
    public void GetCentroids(byte[,] imageData)
    {
        //a = random pixel number
        int a = random.Next(0, imageData.GetLength(0));
        for (int k = 0; k < 3; k++)
            Centroid[k] = imageData[a, k];
    }

    /// <summary>
    /// Move centroid to center
    /// </summary>
    public void MoveCentroids()
    {
        Centroid = CalculateCenter();
    }

    /// <summary>
    /// Calculate Center of the ImagePoints of cluster
    /// </summary>
    public byte[] CalculateCenter()
    {
        //leeres Cluster: Zentrum behalten (sonst Division durch 0)
        if (ImagePoints.Count == 0) return Centroid;

        //calculate center of ImagePoints
        var sumxyz = new int[3];
        foreach (var points in ImagePoints)
        {
            for (int i = 0; i < 3; i++)
            {
                sumxyz[i] += points[i];
            }
        }
        //divide by Count for center of gravity
        for (int i = 0; i < 3; i++)
            sumxyz[i] /= ImagePoints.Count;

        return sumxyz.Select(x => (byte)x).ToArray();
    }
}