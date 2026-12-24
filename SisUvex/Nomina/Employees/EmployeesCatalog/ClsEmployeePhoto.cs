using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Graphics.Imaging;
using Windows.Media.FaceAnalysis;
using Windows.Storage.Streams;

namespace SisUvex.Nomina.Employees.EmployeesCatalog
{
    /// <summary>
    /// Recorta la foto para llenar el cuadro. Si Windows detecta una cara, ese recorte queda centrado en ella.
    /// </summary>
    internal static class ClsEmployeePhoto
    {
        public static Image FitToFrame(Image source, Size frame, int radius, Color cornerColor, ref Rectangle? face, ref bool faceSearched)
        {
            int width = Math.Max(frame.Width, 1);
            int height = Math.Max(frame.Height, 1);

            if (!faceSearched)
            {
                face = TryDetectFace(source);
                faceSearched = true;
            }

            Rectangle crop = CoverCrop(source.Size, new Size(width, height), face);
            Bitmap fitted = new(width, height, PixelFormat.Format32bppArgb);
            using (Graphics graphics = Graphics.FromImage(fitted))
            {
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.Clear(cornerColor);
                graphics.DrawImage(source, new Rectangle(0, 0, width, height), crop, GraphicsUnit.Pixel);
            }

            if (radius <= 0)
                return fitted;

            Bitmap rounded = new(width, height, PixelFormat.Format32bppArgb);
            using (Graphics graphics = Graphics.FromImage(rounded))
            using (GraphicsPath path = RoundRect(new RectangleF(0.5f, 0.5f, width - 1f, height - 1f), radius))
            using (TextureBrush brush = new(fitted) { WrapMode = WrapMode.Clamp })
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                graphics.Clear(cornerColor);
                graphics.FillPath(brush, path);
            }

            fitted.Dispose();
            return rounded;
        }

        private static GraphicsPath RoundRect(RectangleF bounds, int radius)
        {
            float diameter = Math.Min(radius * 2f, Math.Min(bounds.Width, bounds.Height));
            GraphicsPath path = new();
            path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static Rectangle? TryDetectFace(Image source)
        {
            try
            {
                if (!FaceDetector.IsSupported)
                    return null;

                const int maxSide = 480;
                int larger = Math.Max(source.Width, source.Height);
                float scale = larger > maxSide ? maxSide / (float)larger : 1f;
                using Bitmap sample = scale < 1f
                    ? new Bitmap(source, new Size(
                        Math.Max(1, (int)(source.Width * scale)),
                        Math.Max(1, (int)(source.Height * scale))))
                    : new Bitmap(source);

                using var memory = new MemoryStream();
                sample.Save(memory, ImageFormat.Bmp);
                byte[] bytes = memory.ToArray();
                BitmapBounds? box = Task.Run(() => DetectLargestFaceAsync(bytes)).GetAwaiter().GetResult();
                if (box == null)
                    return null;

                if (scale >= 1f)
                    return ToRectangle(box.Value);

                return new Rectangle(
                    (int)(box.Value.X / scale),
                    (int)(box.Value.Y / scale),
                    Math.Max(1, (int)(box.Value.Width / scale)),
                    Math.Max(1, (int)(box.Value.Height / scale)));
            }
            catch
            {
                return null;
            }
        }

        private static async Task<BitmapBounds?> DetectLargestFaceAsync(byte[] bmpBytes)
        {
            using var randomAccess = new InMemoryRandomAccessStream();
            await randomAccess.WriteAsync(bmpBytes.AsBuffer());
            randomAccess.Seek(0);

            BitmapDecoder decoder = await BitmapDecoder.CreateAsync(randomAccess);
            using SoftwareBitmap software = await decoder.GetSoftwareBitmapAsync();
            using SoftwareBitmap gray = SoftwareBitmap.Convert(software, BitmapPixelFormat.Gray8, BitmapAlphaMode.Premultiplied);

            FaceDetector detector = await FaceDetector.CreateAsync();
            IList<DetectedFace> faces = await detector.DetectFacesAsync(gray);
            if (faces.Count == 0)
                return null;

            return faces
                .OrderByDescending(face => (long)face.FaceBox.Width * face.FaceBox.Height)
                .First()
                .FaceBox;
        }

        private static Rectangle ToRectangle(BitmapBounds box)
            => new((int)box.X, (int)box.Y, (int)box.Width, (int)box.Height);

        /// <summary>
        /// Recorte que cubre el cuadro, sin bandas. Si hay cara, el recorte se corre para centrarla.
        /// </summary>
        private static Rectangle CoverCrop(Size image, Size frame, Rectangle? face)
        {
            double ratio = frame.Width / (double)Math.Max(frame.Height, 1);
            int cropW;
            int cropH;

            if (image.Width / (double)Math.Max(image.Height, 1) > ratio)
            {
                cropH = image.Height;
                cropW = (int)Math.Round(cropH * ratio);
            }
            else
            {
                cropW = image.Width;
                cropH = (int)Math.Round(cropW / ratio);
            }

            cropW = Math.Clamp(cropW, 1, Math.Max(image.Width, 1));
            cropH = Math.Clamp(cropH, 1, Math.Max(image.Height, 1));

            int x = (image.Width - cropW) / 2;
            int y = (image.Height - cropH) / 2;

            if (face.HasValue)
            {
                int centerX = face.Value.X + face.Value.Width / 2;
                int centerY = face.Value.Y + face.Value.Height / 2;
                x = centerX - cropW / 2;
                y = centerY - cropH / 2;
            }

            x = Math.Clamp(x, 0, Math.Max(0, image.Width - cropW));
            y = Math.Clamp(y, 0, Math.Max(0, image.Height - cropH));
            return new Rectangle(x, y, cropW, cropH);
        }
    }
}
