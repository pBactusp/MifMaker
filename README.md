# 🎨 MifMaker

MifMaker is a Windows Forms utility for preparing bitmap graphics for FPGA or
other memory-initialization workflows. It can:

- 🧠 convert an image to an 8-bit Intel/Altera-style Memory Initialization File
  (`.mif`);
- 🧩 combine several images into one `.mif` or simulator-friendly `.hex` file;
- ✂️ split a sprite sheet or larger image into equally sized PNG tiles;
- 🖼️ place an image on a 640-by-480 white canvas; and
- 👀 preview how an image looks after conversion to the application's 8-bit color
  format.

The application reads pixels from left to right, then top to bottom. Each pixel
is converted from 24-bit RGB to `RRRGGGBB` (3 red bits, 3 green bits, and 2 blue
bits). Pure white is written as `FF`.

## ⬇️ Download

> **[Download the latest MifMaker release](https://github.com/pBactusp/MifMaker/releases/latest)**

You can also browse [all published releases](https://github.com/pBactusp/MifMaker/releases).

## 📚 Table of contents

- [🧩 Tutorial: split a sprite sheet and create a tileset](#-tutorial-split-a-sprite-sheet-and-create-a-tileset)
- [🖼️ Tutorial: convert one image directly to MIF](#️-tutorial-convert-one-image-directly-to-mif)
- [👀 Tutorial: preview the reduced color palette](#-tutorial-preview-the-reduced-color-palette)
- [📐 Tutorial: place an image on a 640-by-480 canvas](#-tutorial-place-an-image-on-a-640-by-480-canvas)
- [✅ Requirements](#-requirements)
- [🚀 Build and run](#-build-and-run)
- [📦 Output formats](#-output-formats)
- [⚠️ Important notes](#️-important-notes)
- [🗂️ Code guide](#️-code-guide)

## 🧩 Tutorial: split a sprite sheet and create a tileset

This is the most complete workflow in the application. Suppose `sprites.png`
contains a grid of 32-by-32 sprites.

### 1. ✂️ Split the sprite sheet

1. Open the **Seperator** tab.
2. Set **Width** to `32` and **Height** to `32`.
3. Click **Seperate To Tiles** and choose `sprites.png`.
4. Look beside the original image for a new `sprites_Tiles` directory.

The generated files are named `spritesTile_0.png`, `spritesTile_1.png`, and so
on, in row-major order. If the source dimensions are not exact multiples of the
tile size, the tiles at the right and bottom edges are padded with white.

### 2. ↕️ Choose the tile order

1. Open the **Combine Tiles** tab.
2. Click **Add**, select the generated PNG files, and click **Open**. Multiple
   files may be selected at once.
3. Select a tile and use the up/down arrow buttons to change its position.
4. Use **Remove** to delete the selected entry or **Remove All** to start over.

The displayed order becomes the memory order. For 32-by-32 tiles, tile 0 uses
the first 1,024 pixel addresses, tile 1 uses the next 1,024, and so forth.

You can also click **Import From Text File** and select a plain-text file that
contains one full image path per line, for example:

```text
C:\Graphics\sprites_Tiles\spritesTile_0.png
C:\Graphics\sprites_Tiles\spritesTile_1.png
C:\Graphics\sprites_Tiles\spritesTile_2.png
```

### 3. 💾 Export the tile data

To create a MIF:

1. Ensure every listed image is at least 32-by-32 pixels. The MIF exporter
   reads exactly the top-left 32-by-32 pixels of each item.
2. Click **Make Mif**.
3. Choose an output directory. The result is named `TileSet.mif`.

To create a HEX file instead:

1. Click **Make Hex**.
2. Choose an output directory. The result is named `images.hex`.

The HEX exporter uses the full dimensions of every listed image, adds an
address marker before each image, and pads the final data to the next power of
two with `FF` bytes.

## 🖼️ Tutorial: convert one image directly to MIF

1. Open the **Misc** tab.
2. Click **Make Mif From Any Image**.
3. Select an image.

A file with the same base name and a `.mif` extension is written beside the
source image. For example, selecting `logo.png` creates `logo.mif`.

The output header uses an 8-bit word width and a depth equal to the image width
multiplied by its height:

```text
DEPTH = 4;
WIDTH = 8;
ADDRESS_RADIX = HEX;
DATA_RADIX = HEX;

CONTENT BEGIN
00000 : FF;
00001 : E0;
00002 : 1C;
00003 : 03;
END;
```

## 👀 Tutorial: preview the reduced color palette

1. Open the **Misc** tab.
2. Click **Preview Color Conversion**.
3. Select an image.

A separate window displays an approximation of the image after conversion to
`RRRGGGBB`. This is useful for checking banding and color loss before creating
the memory file. Pure-white pixels appear transparent in this preview because
the application treats white as the `FF` value.

## 📐 Tutorial: place an image on a 640-by-480 canvas

1. Open the **Misc** tab.
2. Click **Make 480x640**.
3. Select an image.

The result is written beside the source with `640x480` appended to its name.
For example, `logo.png` becomes `logo640x480.png`.

Despite the button label, the canvas is 640 pixels wide and 480 pixels high.
The current implementation does not resize the source: it draws it at the
top-left on a white background. Any part extending beyond 640 by 480 is
clipped.

## ✅ Requirements

- Windows
- Visual Studio with the **.NET desktop development** workload, or another
  installation of MSBuild capable of building .NET Framework projects
- .NET Framework 4.8

No third-party NuGet packages are required.

## 🚀 Build and run

### 🪟 Visual Studio

1. Open `MifMaker.sln`.
2. Select **Debug** or **Release** and **Any CPU**.
3. Press **F5** to build and run the application.

### ⌨️ Command line

From a Visual Studio Developer PowerShell prompt, run:

```powershell
msbuild .\MifMaker.sln /p:Configuration=Release
.\MifMaker\bin\Release\MifMaker.exe
```

## 📦 Output formats

### 🧠 MIF

The single-image exporter produces one address/value pair per pixel. The
tileset exporter concatenates the top-left 32-by-32 area of each selected image
in list order.

### 🔢 HEX

The HEX output uses this general layout:

```text
// Image: sprite0
@0
FF E0 1C 03 ...
// Image: sprite1
@400
...
// Padding:
FF FF ...
```

Addresses and pixel bytes are hexadecimal. `@400`, for example, starts the
next image at hexadecimal address `0x400` (1,024 decimal).

## ⚠️ Important notes

- Use PNG or another bitmap format supported by `System.Drawing`. The file
  chooser's image filter is narrow, but **All files** can be used for other
  supported extensions.
- The tileset MIF routine assumes 32-by-32 tiles, regardless of the dimensions
  chosen in the separator tab.
- `TileSet.mif` is currently opened in append mode. Exporting again to an
  existing file appends another complete MIF block, so delete or rename an old
  `TileSet.mif` before regenerating it.
- Cancel the folder chooser rather than selecting a folder only when you also
  intend to cancel the export; the current UI does not display a completion
  message.
- Large images can take time to convert because pixels are processed one at a
  time.

## 🗂️ Code guide

- `MifMaker/Program.cs` starts the Windows Forms application.
- `MifMaker/Form1.cs` contains image processing, MIF/HEX serialization, tile
  splitting, and button event handlers.
- `MifMaker/Form1.Designer.cs` defines the main window and its controls.
- `MifMaker/ListItem.cs` stores the display name and full path for each image in
  the combine list.
- `MifMaker/ImageDisplayForm.cs` implements the color-conversion preview window.

