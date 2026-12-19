using System.Windows.Input;

namespace SoundRebornRemote.App.Views;

/// <summary>
/// Une molette de volume qu'on tourne du doigt, pour le mode « écran ».
///
/// L'arc couvre 270° : 0 % en bas à gauche, 100 % en bas à droite, comme un bouton
/// de chaîne hi-fi. La molette suit la ROTATION du doigt (l'angle parcouru depuis
/// le dernier point), et non sa position absolue : poser le doigt n'importe où ne
/// fait donc jamais sauter le volume, et un tour complet ne passe pas de 100 à 0.
/// Un appui bref au centre, sans tourner, coupe ou rend le son.
///
/// En version compacte (<see cref="IsCompact"/>), la molette ne fait que montrer
/// le volume : elle ne tourne pas, et un appui n'importe où lance
/// <see cref="TapCommand"/> — dans le mode écran, l'agrandir.
/// </summary>
public sealed class VolumeKnob : GraphicsView
{
    /// <summary>Course de l'arc, en degrés.</summary>
    private const float Sweep = 270f;

    /// <summary>Déplacement du doigt, en points, au-delà duquel ce n'est plus un appui.</summary>
    private const float TapSlop = 12f;

    public static readonly BindableProperty ValueProperty = BindableProperty.Create(
        nameof(Value), typeof(double), typeof(VolumeKnob), 0d, BindingMode.TwoWay,
        coerceValue: (_, value) => Math.Clamp((double)value, 0d, 100d),
        propertyChanged: (bindable, _, _) => ((VolumeKnob)bindable).OnValueChangedFromOutside());

    public static readonly BindableProperty IsMutedProperty = BindableProperty.Create(
        nameof(IsMuted), typeof(bool), typeof(VolumeKnob), false,
        propertyChanged: (bindable, _, _) => ((VolumeKnob)bindable).Invalidate());

    public static readonly BindableProperty MutedTextProperty = BindableProperty.Create(
        nameof(MutedText), typeof(string), typeof(VolumeKnob), "",
        propertyChanged: (bindable, _, _) => ((VolumeKnob)bindable).Invalidate());

    public static readonly BindableProperty TapCommandProperty = BindableProperty.Create(
        nameof(TapCommand), typeof(ICommand), typeof(VolumeKnob));

    public static readonly BindableProperty IsCompactProperty = BindableProperty.Create(
        nameof(IsCompact), typeof(bool), typeof(VolumeKnob), false,
        propertyChanged: (bindable, _, _) => ((VolumeKnob)bindable).Invalidate());

    private readonly KnobDrawable _drawable;

    private PointF _start;
    private float _lastAngle;
    private bool _moved;
    private bool _centerTouch;
    private bool _dragging;

    /// <summary>Valeur fine pendant la rotation ; on ne publie que l'entier, quand il change.</summary>
    private double _fine;

    public VolumeKnob()
    {
        _drawable = new KnobDrawable(this);
        Drawable = _drawable;
        BackgroundColor = Colors.Transparent;

        StartInteraction += OnStart;
        DragInteraction += OnDrag;
        EndInteraction += OnEnd;
        CancelInteraction += (_, _) => _dragging = false;
    }

    /// <summary>Le volume, de 0 à 100.</summary>
    public double Value
    {
        get => (double)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>Son coupé : l'arc passe en gris et le centre le dit.</summary>
    public bool IsMuted
    {
        get => (bool)GetValue(IsMutedProperty);
        set => SetValue(IsMutedProperty, value);
    }

    /// <summary>Le mot affiché au centre quand le son est coupé, dans la langue de l'application.</summary>
    public string MutedText
    {
        get => (string)GetValue(MutedTextProperty);
        set => SetValue(MutedTextProperty, value);
    }

    /// <summary>Exécutée par un appui bref au centre (n'importe où en version compacte).</summary>
    public ICommand? TapCommand
    {
        get => (ICommand?)GetValue(TapCommandProperty);
        set => SetValue(TapCommandProperty, value);
    }

    /// <summary>Petite molette qui montre le volume sans le régler : un appui lance <see cref="TapCommand"/>.</summary>
    public bool IsCompact
    {
        get => (bool)GetValue(IsCompactProperty);
        set => SetValue(IsCompactProperty, value);
    }

    private void OnValueChangedFromOutside()
    {
        // Une valeur venue de l'enceinte pendant qu'on tourne ne doit pas faire
        // reculer la molette sous le doigt : la rotation reprend de là où elle est.
        if (!_dragging)
        {
            _fine = Value;
        }

        Invalidate();
    }

    private void OnStart(object? sender, TouchEventArgs e)
    {
        if (e.Touches.Length == 0)
        {
            return;
        }

        var point = e.Touches[0];
        _start = point;
        _lastAngle = AngleOf(point);
        _moved = false;
        _dragging = true;
        _fine = Value;
        _centerTouch = Distance(point, Center) < Radius * 0.55f;
    }

    private void OnDrag(object? sender, TouchEventArgs e)
    {
        if (!_dragging || e.Touches.Length == 0)
        {
            return;
        }

        var point = e.Touches[0];

        if (!_moved && Distance(point, _start) > TapSlop)
        {
            _moved = true;
        }

        // Tout près du centre, l'angle change brutalement pour un rien : on ignore.
        if (Distance(point, Center) < Radius * 0.18f)
        {
            return;
        }

        var angle = AngleOf(point);
        var delta = Normalize(angle - _lastAngle);
        _lastAngle = angle;

        // La petite molette ne se tourne pas : elle s'agrandit d'un appui.
        if (!_moved || IsCompact)
        {
            return;
        }

        _fine = Math.Clamp(_fine + delta / Sweep * 100d, 0d, 100d);
        var rounded = Math.Round(_fine);

        if (Math.Abs(rounded - Value) >= 1d)
        {
            Value = rounded;
        }
    }

    private void OnEnd(object? sender, TouchEventArgs e)
    {
        var tapped = _dragging && !_moved && (_centerTouch || IsCompact) && e.IsInsideBounds;
        _dragging = false;

        if (tapped && TapCommand is { } command && command.CanExecute(null))
        {
            command.Execute(null);
        }
    }

    private PointF Center => new((float)Width / 2f, (float)Height / 2f);

    private float Radius => (float)Math.Min(Width, Height) / 2f;

    /// <summary>Angle du point, en degrés, compté depuis le haut dans le sens des aiguilles d'une montre.</summary>
    private float AngleOf(PointF point)
    {
        var center = Center;
        return (float)(Math.Atan2(point.X - center.X, center.Y - point.Y) * 180d / Math.PI);
    }

    /// <summary>Ramène un écart d'angle entre −180° et 180° : passer par le haut ne compte pas pour un tour.</summary>
    private static float Normalize(float delta)
    {
        while (delta > 180f)
        {
            delta -= 360f;
        }

        while (delta < -180f)
        {
            delta += 360f;
        }

        return delta;
    }

    private static float Distance(PointF a, PointF b)
        => (float)Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y));

    /// <summary>Le dessin de la molette : piste, arc du volume, bouton et valeur au centre.</summary>
    private sealed class KnobDrawable : IDrawable
    {
        private static readonly Color Track = Color.FromArgb("#2E3945");
        private static readonly Color Accent = Color.FromArgb("#2F7FF0");
        private static readonly Color MutedArc = Color.FromArgb("#6B7886");
        private static readonly Color Face = Color.FromArgb("#212A34");
        private static readonly Color Text = Color.FromArgb("#F3F6F9");
        private static readonly Color TextMuted = Color.FromArgb("#9DAAB8");

        private readonly VolumeKnob _owner;

        public KnobDrawable(VolumeKnob owner) => _owner = owner;

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            var size = Math.Min(dirtyRect.Width, dirtyRect.Height);

            if (size <= 10f)
            {
                return;
            }

            var cx = dirtyRect.Center.X;
            var cy = dirtyRect.Center.Y;
            var stroke = size * 0.07f;
            var ring = size / 2f - stroke / 2f - 2f;
            var value = (float)Math.Clamp(_owner.Value, 0d, 100d);
            var start = -Sweep / 2f;
            var end = start + Sweep * value / 100f;

            canvas.StrokeLineCap = LineCap.Round;
            canvas.StrokeSize = stroke;

            // La piste entière, puis la part du volume.
            canvas.StrokeColor = Track;
            canvas.DrawPath(Arc(cx, cy, ring, start, start + Sweep));

            if (value > 0.5f)
            {
                canvas.StrokeColor = _owner.IsMuted ? MutedArc : Accent;
                canvas.DrawPath(Arc(cx, cy, ring, start, end));
            }

            // Le bouton, et son repère à l'angle du volume.
            var face = ring - stroke * 1.4f;
            canvas.FillColor = Face;
            canvas.FillCircle(cx, cy, face);

            var mark = Point(cx, cy, face - stroke * 0.9f, end);
            canvas.FillColor = _owner.IsMuted ? MutedArc : Text;
            canvas.FillCircle(mark.X, mark.Y, stroke * 0.32f);

            canvas.Font = Microsoft.Maui.Graphics.Font.DefaultBold;

            // La petite molette : le nombre seul, en plus grand ; le gris dit la sourdine.
            if (_owner.IsCompact)
            {
                canvas.FontColor = _owner.IsMuted ? TextMuted : Text;
                canvas.FontSize = size * 0.24f;
                canvas.DrawString(((int)Math.Round(value)).ToString(System.Globalization.CultureInfo.InvariantCulture),
                    cx - face, cy - size * 0.15f, face * 2f, size * 0.30f,
                    Microsoft.Maui.Graphics.HorizontalAlignment.Center, Microsoft.Maui.Graphics.VerticalAlignment.Center);
                return;
            }

            // La valeur au centre ; « Muet » au-dessus quand le son est coupé.
            var percent = $"{(int)Math.Round(value)} %";

            if (_owner.IsMuted)
            {
                canvas.FontColor = TextMuted;
                canvas.FontSize = size * 0.10f;
                canvas.DrawString(_owner.MutedText, cx - face, cy - size * 0.17f, face * 2f, size * 0.13f,
                    Microsoft.Maui.Graphics.HorizontalAlignment.Center, Microsoft.Maui.Graphics.VerticalAlignment.Center);
            }

            canvas.FontColor = _owner.IsMuted ? TextMuted : Text;
            canvas.FontSize = size * 0.17f;
            canvas.DrawString(percent, cx - face, cy - size * 0.10f, face * 2f, size * 0.20f,
                Microsoft.Maui.Graphics.HorizontalAlignment.Center, Microsoft.Maui.Graphics.VerticalAlignment.Center);
        }

        /// <summary>L'arc tracé point par point (tous les 2°) : aucune ambiguïté sur le sens des angles.</summary>
        private static PathF Arc(float cx, float cy, float radius, float from, float to)
        {
            var path = new PathF();
            var first = Point(cx, cy, radius, from);
            path.MoveTo(first.X, first.Y);

            for (var angle = from + 2f; angle < to; angle += 2f)
            {
                var p = Point(cx, cy, radius, angle);
                path.LineTo(p.X, p.Y);
            }

            var last = Point(cx, cy, radius, to);
            path.LineTo(last.X, last.Y);
            return path;
        }

        /// <summary>Le point du cercle à cet angle (degrés, depuis le haut, sens horaire).</summary>
        private static PointF Point(float cx, float cy, float radius, float angle)
        {
            var radians = angle * Math.PI / 180d;
            return new PointF(cx + radius * (float)Math.Sin(radians), cy - radius * (float)Math.Cos(radians));
        }
    }
}
