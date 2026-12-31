namespace AsistenciasApp.Views.Registro
{
    // Oscurece la cámara y deja libre un óvalo para el rostro
    public class OvaloRostro : IDrawable
    {
        public void Draw(ICanvas canvas, RectF area)
        {
            float alto = Math.Min(280, area.Height - 170); // en pantallas chicas se encoge
            float ancho = alto * 0.77f;
            var ovalo = new RectF(area.Center.X - ancho / 2, area.Center.Y - alto / 2 + 25, ancho, alto);

            // EvenOdd: donde se enciman las dos figuras no se pinta, y queda el hueco
            var fondo = new PathF();
            fondo.AppendRectangle(area);
            fondo.AppendEllipse(ovalo);
            canvas.FillColor = Color.FromArgb("#99142B3A");
            canvas.FillPath(fondo, WindingMode.EvenOdd);

            canvas.StrokeColor = Color.FromArgb("#00C3CD");
            canvas.StrokeSize = 5;
            canvas.DrawEllipse(ovalo);
        }
    }
}