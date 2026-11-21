# Color Reduction with K-Means

A Windows Forms desktop app that reduces the number of colors in a photo using
**K-Means clustering** in RGB space. Pick an image, choose how many colors you want
(1–256), and compare the original with the reduced version side by side.

![Fox, 8 Colors](docs/imageFox.png)
![Girl, 4 Colors](docs/imageGirl.png)
![Hawk, 4 Colors](docs/imageHawk.png)



## Features

- K-Means color quantization with 1–256 colors
- K-Means++ initialization for well-spread start colors
- Parallelized pixel assignment, UI stays responsive during calculation
- Upload your own images (JPG, PNG, BMP) or browse the built-in samples
- Save the result as PNG or JPEG

## Tech Stack

- C# / .NET 10, Windows Forms
- `System.Threading.Tasks` (`Parallel.For`, `async`/`await`)
- Image I/O via the `ImageLib` helper library from my school course

## How it works

1. The image is flattened into a list of RGB pixels.
2. **Initialization:** K-Means++ picks `k` start colors, each one drawn with a
   probability proportional to its squared distance to the colors already chosen.
3. **Assignment:** every pixel is assigned to its nearest centroid (squared
   Euclidean distance).
4. **Update:** each centroid moves to the mean of its pixels. Steps 3–4 repeat for
   up to 15 iterations or until the centroids stop moving.
5. Every pixel is replaced by the color of its centroid.

## Project History

This project has two phases, and I want to be transparent about both.

### Phase 1: Original version (3rd year at HTL Neufelden, no AI)

I built the first version on my own as part of my education at HTL Neufelden.
It included the complete K-Means algorithm with its own
`Cluster` class, the image handling and the Windows Forms UI. It worked correctly,
but it became very slow for high color counts.

### Phase 2: Optimization and modernization (with AI assistance)

Later, as a student of Mobile Computing at FH Hagenberg, I came back to the project
to analyze why it was slow and to modernize it. I used Claude to review and discuss my code, 
and I evaluated and implemented the relevant suggestions myself.

| Area | Before | After |
|---|---|---|
| Distance calculation | `double` + `Math.Sqrt` per pixel and centroid | squared integer distance, no `sqrt` |
| Pixel assignment | single-threaded | `Parallel.For` |
| Color mapping | `Contains` lookup per pixel and cluster | direct index lookup |
| Initialization | random pixels (could create duplicate centroids) | K-Means++ |
| Termination | always 15 iterations | stops early on convergence |
| UI | calculation blocked the window | `async`/`await` with `Task.Run` |
| Resources | images never disposed | `IDisposable` / cleanup |
| Framework | .NET 6 | .NET 10 |

**What I did myself vs. with AI**

- Myself: the original design, algorithm and UI; analyzing the results;
  deciding which suggestions to adopt; integrating everything into the project.
- With AI: finding the bottlenecks, the parallel rewrite, K-Means++, the async UI pattern.


## Getting Started

**Requirements:** Windows, .NET 10 SDK, Visual Studio 2022+ or the `dotnet` CLI

```bash
git clone https://github.com/ireneh06/colorReductionKMeans.git
cd colorReductionKMeans
dotnet run
```

The sample images are in the `img` folder and are copied to the output directory
on build.

## Usage

1. Click **Next** to browse the sample images or **Upload image** to use your own.
2. Enter the number of colors (1–256).
3. Click **Refresh** to calculate the reduced image.
4. Click **Save** to export it as PNG or JPEG.

## Project Structure

| File | Responsibility |
|---|---|
| `MainForm.cs` | UI and event handling |
| `ImageManager.cs` | image loading, flattening, resource management |
| `KMeans.cs` | the clustering algorithm |

## Credits

Sample images from Pixabay (https://pixabay.com).
Original version created during my education at HTL Neufelden.