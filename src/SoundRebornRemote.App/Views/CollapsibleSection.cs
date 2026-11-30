using Microsoft.Maui.Controls.Shapes;

namespace SoundRebornRemote.App.Views;

/// <summary>
/// Une rubrique repliable des Réglages : le titre, une flèche à droite, et le
/// contenu en dessous, affiché ou caché d'un appui sur le titre ou la flèche.
/// L'état (ouvert ou replié) est retenu pour les prochains lancements, rubrique
/// par rubrique (<see cref="Key"/>). Repliée par défaut : la page reste courte.
///
/// Le contenu est un enfant direct d'un VerticalStackLayout : caché, il ne prend
/// aucune place (posé dans un ContentView, Android en gardait la place).
/// </summary>
[ContentProperty(nameof(Body))]
public sealed class CollapsibleSection : ContentView
{
    private const string PreferencePrefix = "settings.expanded.";

    /// <summary>Flèche vers le bas (repliée) ; tournée d'un demi-tour quand la rubrique est ouverte.</summary>
    private const string ChevronData = "M6,9 L12,15 L18,9";

    public static readonly BindableProperty TitleProperty = BindableProperty.Create(
        nameof(Title), typeof(string), typeof(CollapsibleSection), "",
        propertyChanged: (bindable, _, value) => ((CollapsibleSection)bindable)._title.Text = value as string ?? "");

    public static readonly BindableProperty TitleStyleKeyProperty = BindableProperty.Create(
        nameof(TitleStyleKey), typeof(string), typeof(CollapsibleSection), "SectionLabel",
        propertyChanged: (bindable, _, value) => ((CollapsibleSection)bindable).ApplyTitleStyle(value as string));

    public static readonly BindableProperty TitleTransformProperty = BindableProperty.Create(
        nameof(TitleTransform), typeof(TextTransform), typeof(CollapsibleSection), TextTransform.Uppercase,
        propertyChanged: (bindable, _, value) => ((CollapsibleSection)bindable)._title.TextTransform = (TextTransform)value);

    public static readonly BindableProperty KeyProperty = BindableProperty.Create(
        nameof(Key), typeof(string), typeof(CollapsibleSection), "",
        propertyChanged: (bindable, _, _) => ((CollapsibleSection)bindable).RestoreState());

    public static readonly BindableProperty IsExpandedProperty = BindableProperty.Create(
        nameof(IsExpanded), typeof(bool), typeof(CollapsibleSection), false,
        propertyChanged: (bindable, _, _) => ((CollapsibleSection)bindable).OnExpandedChanged());

    public static readonly BindableProperty BodyProperty = BindableProperty.Create(
        nameof(Body), typeof(View), typeof(CollapsibleSection), null,
        propertyChanged: (bindable, oldValue, newValue) => ((CollapsibleSection)bindable).PlaceBody(oldValue as View, newValue as View));

    public static readonly BindableProperty AccessoryProperty = BindableProperty.Create(
        nameof(Accessory), typeof(View), typeof(CollapsibleSection), null,
        propertyChanged: (bindable, oldValue, newValue) => ((CollapsibleSection)bindable).PlaceAccessory(oldValue as View, newValue as View));

    public static readonly BindableProperty SpacingProperty = BindableProperty.Create(
        nameof(Spacing), typeof(double), typeof(CollapsibleSection), 8d,
        propertyChanged: (bindable, _, value) => ((CollapsibleSection)bindable)._stack.Spacing = (double)value);

    private readonly VerticalStackLayout _stack;
    private readonly Grid _header;
    private readonly Label _title;
    private readonly Microsoft.Maui.Controls.Shapes.Path _chevron;

    /// <summary>Vrai pendant la relecture de l'état retenu : rien à réenregistrer.</summary>
    private bool _restoring;

    public CollapsibleSection()
    {
        _title = new Label
        {
            HorizontalOptions = LayoutOptions.Fill,
            VerticalOptions = LayoutOptions.Fill,
            VerticalTextAlignment = TextAlignment.Center,
            LineBreakMode = LineBreakMode.WordWrap,
            TextTransform = TextTransform.Uppercase,
        };
        ApplyTitleStyle(TitleStyleKey);

        _chevron = new Microsoft.Maui.Controls.Shapes.Path
        {
            Data = (Geometry?)new PathGeometryConverter().ConvertFromInvariantString(ChevronData),
            StrokeThickness = 2,
            StrokeLineCap = PenLineCap.Round,
            StrokeLineJoin = PenLineJoin.Round,
            Fill = Brush.Transparent,
            Aspect = Stretch.None,
            WidthRequest = 24,
            HeightRequest = 24,
            HorizontalOptions = LayoutOptions.Center,
            VerticalOptions = LayoutOptions.Center,
            InputTransparent = true,
        };
        // Les couleurs de TextMutedLight et TextMutedDark (Colors.xaml), comme les titres.
        _chevron.SetAppTheme<Brush>(Shape.StrokeProperty,
            new SolidColorBrush(Color.FromArgb("#7C8A99")),
            new SolidColorBrush(Color.FromArgb("#6B7886")));

        // Une zone d'appui confortable autour de la flèche.
        var chevronBox = new Grid
        {
            WidthRequest = 36,
            HeightRequest = 32,
            BackgroundColor = Colors.Transparent,
            VerticalOptions = LayoutOptions.Center,
        };
        chevronBox.Add(_chevron);

        _header = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Auto),
                new ColumnDefinition(GridLength.Auto),
            },
            ColumnSpacing = 4,
            MinimumHeightRequest = 32,
        };
        _header.Add(_title, 0, 0);
        _header.Add(chevronBox, 2, 0);

        // L'appui sur le titre ou sur la flèche ouvre ou replie ; un bouton posé
        // entre les deux (Accessory) garde son propre appui.
        var titleTap = new TapGestureRecognizer();
        titleTap.Tapped += OnHeaderTapped;
        _title.GestureRecognizers.Add(titleTap);

        var chevronTap = new TapGestureRecognizer();
        chevronTap.Tapped += OnHeaderTapped;
        chevronBox.GestureRecognizers.Add(chevronTap);

        _stack = new VerticalStackLayout { Spacing = Spacing };
        _stack.Add(_header);
        Content = _stack;

        OnExpandedChanged();
    }

    /// <summary>Le titre de la rubrique (un texte traduit, par DynamicResource).</summary>
    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>Le style du titre, par sa clé dans les ressources (SectionLabel par défaut).</summary>
    public string TitleStyleKey
    {
        get => (string)GetValue(TitleStyleKeyProperty);
        set => SetValue(TitleStyleKeyProperty, value);
    }

    /// <summary>
    /// Les titres des rubriques sont en capitales, comme les autres titres de la
    /// page, quelle que soit l'écriture du texte traduit. « None » garde le texte tel quel.
    /// </summary>
    public TextTransform TitleTransform
    {
        get => (TextTransform)GetValue(TitleTransformProperty);
        set => SetValue(TitleTransformProperty, value);
    }

    /// <summary>Nom de la rubrique, pour retenir son état : « language », « alarms »…</summary>
    public string Key
    {
        get => (string)GetValue(KeyProperty);
        set => SetValue(KeyProperty, value);
    }

    public bool IsExpanded
    {
        get => (bool)GetValue(IsExpandedProperty);
        set => SetValue(IsExpandedProperty, value);
    }

    /// <summary>Le contenu, affiché sous le titre quand la rubrique est ouverte.</summary>
    public View? Body
    {
        get => (View?)GetValue(BodyProperty);
        set => SetValue(BodyProperty, value);
    }

    /// <summary>Un bouton facultatif à droite du titre (« Actualiser »), montré seulement rubrique ouverte.</summary>
    public View? Accessory
    {
        get => (View?)GetValue(AccessoryProperty);
        set => SetValue(AccessoryProperty, value);
    }

    /// <summary>Espace entre le titre et le contenu.</summary>
    public double Spacing
    {
        get => (double)GetValue(SpacingProperty);
        set => SetValue(SpacingProperty, value);
    }

    private void OnHeaderTapped(object? sender, TappedEventArgs e) => IsExpanded = !IsExpanded;

    private void ApplyTitleStyle(string? key)
    {
        if (!string.IsNullOrWhiteSpace(key))
        {
            _title.SetDynamicResource(StyleProperty, key);
        }
    }

    private void RestoreState()
    {
        if (string.IsNullOrWhiteSpace(Key))
        {
            return;
        }

        _restoring = true;

        try
        {
            IsExpanded = Preferences.Default.Get(PreferencePrefix + Key, false);
        }
        catch (Exception)
        {
            // Réglages illisibles : la rubrique reste comme elle est.
        }
        finally
        {
            _restoring = false;
        }
    }

    private void OnExpandedChanged()
    {
        var expanded = IsExpanded;

        if (Body is { } body)
        {
            body.IsVisible = expanded;
        }

        if (Accessory is { } accessory)
        {
            accessory.IsVisible = expanded;
        }

        _chevron.Rotation = expanded ? 180 : 0;

        if (_restoring || string.IsNullOrWhiteSpace(Key))
        {
            return;
        }

        try
        {
            Preferences.Default.Set(PreferencePrefix + Key, expanded);
        }
        catch (Exception)
        {
            // Pas d'enregistrement possible : l'état vaut pour cette fois.
        }
    }

    private void PlaceBody(View? oldBody, View? newBody)
    {
        if (oldBody is not null)
        {
            _stack.Remove(oldBody);
        }

        if (newBody is not null)
        {
            newBody.IsVisible = IsExpanded;
            _stack.Add(newBody);
        }
    }

    private void PlaceAccessory(View? oldAccessory, View? newAccessory)
    {
        if (oldAccessory is not null)
        {
            _header.Remove(oldAccessory);
        }

        if (newAccessory is not null)
        {
            newAccessory.IsVisible = IsExpanded;
            newAccessory.VerticalOptions = LayoutOptions.Center;
            _header.Add(newAccessory, 1, 0);
        }
    }
}
