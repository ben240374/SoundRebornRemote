using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SoundReborn.Core;
using SoundReborn.Core.Models;
using SoundRebornRemote.App.Services;

namespace SoundRebornRemote.App.ViewModels;

/// <summary>
/// Les jours sans réveil d'une enceinte (« skipDates » du document des réveils) :
/// aucun réveil de cette enceinte ne sonne ces jours-là. L'agent ne garde que des
/// dates précises, 120 au plus sur un agent récent.
///
/// L'écran ajoute une date, une période (en ne gardant, si on veut, que certains
/// jours de la semaine) et les jours fériés d'un pays. Les jours fériés sont tenus
/// à jour tout seuls : à chaque lecture des réveils, ceux des douze prochains mois
/// sont ajoutés. Les dates passées sont retirées à chaque enregistrement.
///
/// Le téléphone retient, pour chaque enceinte, le pays choisi, les jours fériés
/// qu'il a ajoutés lui-même (pour les retirer si on décoche) et ceux que
/// l'utilisateur a retirés de la liste (pour ne pas les remettre).
/// </summary>
public sealed partial class AlarmsViewModel
{
    /// <summary>L'heure du téléphone ; remplaçable pour les essais.</summary>
    public static Func<DateTime> Now { get; set; } = () => DateTime.Now;

    private const string HolidayCountryKey = "alarm_holiday_country_";
    private const string HolidayAddedKey = "alarm_holiday_added_";
    private const string HolidayDeclinedKey = "alarm_holiday_declined_";

    /// <summary>Vrai pendant que l'écran est rempli depuis le document : les cases ne déclenchent rien.</summary>
    private bool _applyingSkipDays;

    private readonly List<string> _holidayCountries = new();

    /// <summary>L'agent connaît les jours sans réveil : le bloc s'affiche.</summary>
    [ObservableProperty]
    private bool _skipDaysAvailable;

    public ObservableCollection<SkipDayRow> SkipRows { get; } = new();

    [ObservableProperty]
    private bool _hasSkipRows;

    /// <summary>« 12 jours sur 120 au plus ».</summary>
    [ObservableProperty]
    private string _skipCountText = "";

    /// <summary>
    /// Nullable comme le veut le DatePicker de MAUI 10 ; vide, c'est aujourd'hui.
    /// </summary>
    [ObservableProperty]
    private DateTime? _skipFrom = DateTime.Today;

    [ObservableProperty]
    private DateTime? _skipTo = DateTime.Today;

    [ObservableProperty]
    private bool _skipOnMonday = true;

    [ObservableProperty]
    private bool _skipOnTuesday = true;

    [ObservableProperty]
    private bool _skipOnWednesday = true;

    [ObservableProperty]
    private bool _skipOnThursday = true;

    [ObservableProperty]
    private bool _skipOnFriday = true;

    [ObservableProperty]
    private bool _skipOnSaturday = true;

    [ObservableProperty]
    private bool _skipOnSunday = true;

    /// <summary>« lun. 20 juil. 2026 → ven. 24 juil. 2026 : 5 jours », avant d'ajouter.</summary>
    [ObservableProperty]
    private string _skipPreview = "";

    /// <summary>Une période de plusieurs jours : les cases des jours de la semaine servent.</summary>
    [ObservableProperty]
    private bool _isSkipRange;

    public ObservableCollection<string> HolidayCountryLabels { get; } = new();

    [ObservableProperty]
    private int _holidayCountryIndex = -1;

    /// <summary>Les jours fériés du pays choisi sont ajoutés et tenus à jour.</summary>
    [ObservableProperty]
    private bool _holidaysOn;

    partial void OnSkipFromChanged(DateTime? value)
    {
        if (value is { } from && (SkipTo is not { } to || to.Date < from.Date))
        {
            SkipTo = from.Date;
        }

        UpdateSkipPreview();
    }

    partial void OnSkipToChanged(DateTime? value)
    {
        // Une fin avant le début : le début la suit, la période reste dans l'ordre.
        if (value is { } to && SkipFrom is { } from && to.Date < from.Date)
        {
            SkipFrom = to.Date;
        }

        UpdateSkipPreview();
    }

    partial void OnSkipOnMondayChanged(bool value) => UpdateSkipPreview();

    partial void OnSkipOnTuesdayChanged(bool value) => UpdateSkipPreview();

    partial void OnSkipOnWednesdayChanged(bool value) => UpdateSkipPreview();

    partial void OnSkipOnThursdayChanged(bool value) => UpdateSkipPreview();

    partial void OnSkipOnFridayChanged(bool value) => UpdateSkipPreview();

    partial void OnSkipOnSaturdayChanged(bool value) => UpdateSkipPreview();

    partial void OnSkipOnSundayChanged(bool value) => UpdateSkipPreview();

    partial void OnHolidaysOnChanged(bool value)
    {
        if (!_applyingSkipDays)
        {
            _ = SetHolidaysAsync(value ? SelectedHolidayCountry() : null);
        }
    }

    partial void OnHolidayCountryIndexChanged(int value)
    {
        if (!_applyingSkipDays && HolidaysOn)
        {
            _ = SetHolidaysAsync(SelectedHolidayCountry());
        }
    }

    // ---------------------------------------------------------------- Affichage

    /// <summary>Remplit le bloc depuis le document lu ou enregistré.</summary>
    private void ApplySkipDays(StrAlarmDocument document)
    {
        _applyingSkipDays = true;

        try
        {
            SkipDaysAvailable = document.SupportsSkipDates;

            var today = Today();
            var added = ReadDates(HolidayAddedKey);
            var dates = document.SkipDates.Where(d => d >= today).ToList();

            SkipRows.Clear();

            foreach (var row in GroupSkipDates(dates, added))
            {
                SkipRows.Add(row);
            }

            HasSkipRows = SkipRows.Count > 0;
            SkipCountText = Localization.Get("L_SkipCount", dates.Count, document.MaxSkipDates);

            BuildHolidayCountries();
            var country = ReadHolidayCountry();
            HolidaysOn = country is not null;
            HolidayCountryIndex = Math.Max(0, _holidayCountries.IndexOf(country ?? DefaultHolidayCountry()));

            if (SkipFrom is not { } from || from.Date < today.ToDateTime(TimeOnly.MinValue))
            {
                SkipFrom = today.ToDateTime(TimeOnly.MinValue);
            }
        }
        finally
        {
            _applyingSkipDays = false;
        }

        UpdateSkipPreview();
    }

    /// <summary>Les pays connus, rangés par ordre alphabétique dans la langue de l'application.</summary>
    private void BuildHolidayCountries()
    {
        var countries = PublicHolidays.Countries
            .Select(code => (Code: code, Name: CountryName(code)))
            .OrderBy(c => c.Name, StringComparer.Create(Localization.CultureOf(Localization.Current), true))
            .ToList();

        _holidayCountries.Clear();
        _holidayCountries.AddRange(countries.Select(c => c.Code));

        HolidayCountryLabels.Clear();

        foreach (var (_, name) in countries)
        {
            HolidayCountryLabels.Add(name);
        }
    }

    private static string CountryName(string code) => code switch
    {
        "BE" => Localization.Get("L_CtryBE"),
        "FR" => Localization.Get("L_CtryFR"),
        "LU" => Localization.Get("L_CtryLU"),
        "CH" => Localization.Get("L_CtryCH"),
        "NL" => Localization.Get("L_CtryNL"),
        "DE" => Localization.Get("L_CtryDE"),
        "AT" => Localization.Get("L_CtryAT"),
        "ES" => Localization.Get("L_CtryES"),
        "IT" => Localization.Get("L_CtryIT"),
        "GB" => Localization.Get("L_CtryGB"),
        "US" => Localization.Get("L_CtryUS"),
        _ => code,
    };

    private string? SelectedHolidayCountry()
        => HolidayCountryIndex >= 0 && HolidayCountryIndex < _holidayCountries.Count
            ? _holidayCountries[HolidayCountryIndex]
            : DefaultHolidayCountry();

    /// <summary>
    /// Le pays du téléphone s'il est dans la liste ; sinon celui de la langue de
    /// l'application.
    /// </summary>
    private static string DefaultHolidayCountry()
    {
        try
        {
            var region = RegionInfo.CurrentRegion.TwoLetterISORegionName;

            if (PublicHolidays.IsKnown(region))
            {
                return region.ToUpperInvariant();
            }
        }
        catch (Exception)
        {
            // Région inconnue : on prend la langue.
        }

        return Localization.Current switch
        {
            AppLanguage.English => "GB",
            AppLanguage.German => "DE",
            AppLanguage.Dutch => "NL",
            AppLanguage.Spanish => "ES",
            AppLanguage.Italian => "IT",
            _ => "BE",
        };
    }

    /// <summary>
    /// Les jours consécutifs forment une ligne (« lun. 20 juil. → ven. 24 juil. »),
    /// les autres une ligne chacun. Une ligne faite de jours fériés le dit.
    /// </summary>
    public static IReadOnlyList<SkipDayRow> GroupSkipDates(IReadOnlyList<DateOnly> dates, ISet<DateOnly> holidays)
    {
        var rows = new List<SkipDayRow>();
        var sorted = dates.Distinct().OrderBy(d => d).ToList();
        var i = 0;

        while (i < sorted.Count)
        {
            var run = new List<DateOnly> { sorted[i] };

            while (i + 1 < sorted.Count && sorted[i + 1] == sorted[i].AddDays(1))
            {
                i++;
                run.Add(sorted[i]);
            }

            i++;

            var allHolidays = run.All(holidays.Contains);
            var detail = allHolidays
                ? Localization.Get("L_SkipHoliday")
                : run.Count > 1 ? Localization.Get("L_SkipDays", run.Count) : "";

            rows.Add(new SkipDayRow
            {
                Text = run.Count == 1 ? DayText(run[0]) : $"{DayText(run[0])} → {DayText(run[^1])}",
                Detail = detail,
                Dates = run,
            });
        }

        return rows;
    }

    /// <summary>« lun. 25 déc. 2026 », dans la langue de l'application.</summary>
    public static string DayText(DateOnly date)
        => date.ToString("ddd d MMM yyyy", Localization.CultureOf(Localization.Current));

    private void UpdateSkipPreview()
    {
        var from = PickedDate(SkipFrom);
        var to = PickedDate(SkipTo);
        IsSkipRange = to > from;

        if (!IsSkipRange)
        {
            SkipPreview = DayText(from);
            return;
        }

        SkipPreview = Localization.Get("L_SkipPreviewRange", DayText(from), DayText(to), PickedDays(from, to).Count);
    }

    /// <summary>Les dates de la période dont le jour de la semaine est coché ; une date seule, telle quelle.</summary>
    private List<DateOnly> PickedDays(DateOnly from, DateOnly to)
    {
        if (to <= from)
        {
            return new List<DateOnly> { from };
        }

        var days = new List<DateOnly>();

        for (var day = from; day <= to; day = day.AddDays(1))
        {
            var picked = day.DayOfWeek switch
            {
                DayOfWeek.Monday => SkipOnMonday,
                DayOfWeek.Tuesday => SkipOnTuesday,
                DayOfWeek.Wednesday => SkipOnWednesday,
                DayOfWeek.Thursday => SkipOnThursday,
                DayOfWeek.Friday => SkipOnFriday,
                DayOfWeek.Saturday => SkipOnSaturday,
                _ => SkipOnSunday,
            };

            if (picked)
            {
                days.Add(day);
            }
        }

        return days;
    }

    // ---------------------------------------------------------------- Ajouter, retirer

    /// <summary>« Ajouter » : la date, ou les jours cochés de la période.</summary>
    [RelayCommand]
    private async Task AddSkipDaysAsync()
    {
        var from = PickedDate(SkipFrom);
        var to = PickedDate(SkipTo);

        if (to < from)
        {
            (from, to) = (to, from);
        }

        if (to < Today())
        {
            IsError = true;
            StatusMessage = Localization.Get("S_SkipPast");
            return;
        }

        if (from < Today())
        {
            from = Today();
        }

        var picked = PickedDays(from, to);

        if (picked.Count == 0)
        {
            IsError = true;
            StatusMessage = Localization.Get("S_SkipNoDay");
            return;
        }

        var saved = await ChangeSkipDatesAsync(
            current => current.Concat(picked),
            Localization.Get("S_SkipAdded", picked.Count)).ConfigureAwait(true);

        if (saved)
        {
            // Une date ajoutée à la main n'est plus « retirée par l'utilisateur ».
            var declined = ReadDates(HolidayDeclinedKey);
            declined.ExceptWith(picked);
            WriteDates(HolidayDeclinedKey, declined);
        }
    }

    /// <summary>La croix d'une ligne : ses dates quittent la liste.</summary>
    [RelayCommand]
    private async Task RemoveSkipRowAsync(SkipDayRow? row)
    {
        if (row is null || row.Dates.Count == 0)
        {
            return;
        }

        var dates = row.Dates.ToHashSet();
        var saved = await ChangeSkipDatesAsync(
            current => current.Where(d => !dates.Contains(d)),
            Localization.Get("S_SkipRemoved", row.Text)).ConfigureAwait(true);

        if (saved)
        {
            // Un jour férié retiré à la main n'est pas remis au prochain renouvellement.
            var added = ReadDates(HolidayAddedKey);
            var declined = ReadDates(HolidayDeclinedKey);
            declined.UnionWith(dates.Where(added.Contains));
            added.ExceptWith(dates);
            WriteDates(HolidayAddedKey, added);
            WriteDates(HolidayDeclinedKey, declined);
            ApplySkipDays(_document!);
        }
    }

    /// <summary>
    /// Coche, décoche ou change de pays : les jours fériés ajoutés par le téléphone
    /// qui ne sont plus voulus partent, ceux du pays choisi pour les douze
    /// prochains mois arrivent. Null : plus de jours fériés.
    /// </summary>
    public async Task SetHolidaysAsync(string? country)
    {
        if (_document is null || _host is null)
        {
            return;
        }

        var ok = await ApplyHolidaysAsync(country, quiet: false).ConfigureAwait(true);

        if (ok)
        {
            WriteHolidayCountry(country);
        }

        if (_document is not null)
        {
            ApplySkipDays(_document);
        }
    }

    /// <summary>À chaque lecture : les jours fériés des douze prochains mois, si le pays est choisi.</summary>
    private async Task RenewHolidaysAsync()
    {
        if (_document is { SupportsSkipDates: true } && ReadHolidayCountry() is { } country)
        {
            await ApplyHolidaysAsync(country, quiet: true).ConfigureAwait(true);
        }
    }

    private async Task<bool> ApplyHolidaysAsync(string? country, bool quiet)
    {
        var today = Today();
        var declined = ReadDates(HolidayDeclinedKey);
        declined.RemoveWhere(d => d < today);

        var wanted = country is null
            ? new HashSet<DateOnly>()
            : PublicHolidays.Between(country, today, today.AddYears(1)).Where(d => !declined.Contains(d)).ToHashSet();

        var added = ReadDates(HolidayAddedKey);
        var newlyAdded = new HashSet<DateOnly>();

        IEnumerable<DateOnly> Transform(IReadOnlyList<DateOnly> current)
        {
            var set = current.ToHashSet();

            // Les jours fériés que le téléphone avait ajoutés et qui ne sont plus voulus.
            set.ExceptWith(added.Where(d => !wanted.Contains(d)));

            newlyAdded.Clear();
            newlyAdded.UnionWith(wanted.Where(d => !set.Contains(d)));
            set.UnionWith(wanted);
            return set;
        }

        var success = country is null
            ? Localization.Get("S_SkipHolidaysOff")
            : Localization.Get(quiet ? "S_SkipHolidaysRenewed" : "S_SkipHolidaysOn", CountryName(country));

        var saved = await ChangeSkipDatesAsync(Transform, success).ConfigureAwait(true);

        if (saved)
        {
            // Retenus : ceux qui restent voulus, et ceux que ce passage a ajoutés.
            added.IntersectWith(wanted);
            added.UnionWith(newlyAdded);
            added.RemoveWhere(d => d < today);
            WriteDates(HolidayAddedKey, added);
            WriteDates(HolidayDeclinedKey, declined);
        }

        return saved;
    }

    /// <summary>
    /// Change la liste par <paramref name="transform"/>, sans les dates passées, et
    /// l'enregistre — refaite sur le document plus récent en cas de conflit. Rien
    /// n'est envoyé quand la liste ne change pas. Vrai si la liste voulue est en
    /// place.
    /// </summary>
    private async Task<bool> ChangeSkipDatesAsync(Func<IReadOnlyList<DateOnly>, IEnumerable<DateOnly>> transform, string success)
    {
        var document = _document;

        if (document is null || !document.SupportsSkipDates)
        {
            return false;
        }

        var today = Today();

        List<DateOnly> Next(StrAlarmDocument doc)
            => transform(doc.SkipDates).Where(d => d >= today).Distinct().OrderBy(d => d).ToList();

        // Rien à changer : aucun envoi, aucun message.
        if (Next(document).SequenceEqual(document.SkipDates))
        {
            return true;
        }

        return await SaveChangeAsync(doc =>
        {
            var next = Next(doc);

            if (next.Count > doc.MaxSkipDates)
            {
                return false;
            }

            doc.SetSkipDates(next);
            return true;
        },
        success,
        Localization.Get("S_SkipTooMany", document.MaxSkipDates)).ConfigureAwait(true);
    }

    private static DateOnly Today() => DateOnly.FromDateTime(Now());

    /// <summary>La date d'un sélecteur ; vide, aujourd'hui.</summary>
    private static DateOnly PickedDate(DateTime? value) => value is { } date ? DateOnly.FromDateTime(date) : Today();

    // ---------------------------------------------------------------- Mémoire du téléphone

    private string? ReadHolidayCountry()
    {
        if (_host is null)
        {
            return null;
        }

        try
        {
            var country = Preferences.Default.Get(HolidayCountryKey + _host, string.Empty);
            return PublicHolidays.IsKnown(country) ? country.ToUpperInvariant() : null;
        }
        catch (Exception)
        {
            return null;
        }
    }

    private void WriteHolidayCountry(string? country)
    {
        if (_host is null)
        {
            return;
        }

        try
        {
            if (country is null)
            {
                Preferences.Default.Remove(HolidayCountryKey + _host);
            }
            else
            {
                Preferences.Default.Set(HolidayCountryKey + _host, country);
            }
        }
        catch (Exception)
        {
            // Sans mémoire, la case sera décochée au prochain passage.
        }
    }

    private HashSet<DateOnly> ReadDates(string key)
    {
        var dates = new HashSet<DateOnly>();

        if (_host is null)
        {
            return dates;
        }

        try
        {
            foreach (var part in Preferences.Default.Get(key + _host, string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries))
            {
                if (DateOnly.TryParseExact(part.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
                {
                    dates.Add(date);
                }
            }
        }
        catch (Exception)
        {
            // Mémoire illisible : on repart de rien.
        }

        return dates;
    }

    private void WriteDates(string key, IEnumerable<DateOnly> dates)
    {
        if (_host is null)
        {
            return;
        }

        try
        {
            Preferences.Default.Set(key + _host, string.Join(",", dates.OrderBy(d => d)
                .Select(d => d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))));
        }
        catch (Exception)
        {
            // Sans mémoire, un jour férié retiré pourra revenir.
        }
    }
}

/// <summary>Une ligne de la liste des jours sans réveil : un jour, ou des jours qui se suivent.</summary>
public sealed class SkipDayRow
{
    /// <summary>« lun. 25 déc. 2026 », ou « lun. 20 juil. 2026 → ven. 24 juil. 2026 ».</summary>
    public string Text { get; init; } = "";

    /// <summary>« 5 jours », « jour férié », ou vide.</summary>
    public string Detail { get; init; } = "";

    public bool HasDetail => Detail.Length > 0;

    public IReadOnlyList<DateOnly> Dates { get; init; } = Array.Empty<DateOnly>();
}
