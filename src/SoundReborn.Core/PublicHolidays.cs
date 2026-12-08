namespace SoundReborn.Core;

/// <summary>
/// Les jours fériés NATIONAUX de quelques pays, calculés sur place (rien n'est
/// demandé à internet) : les dates fixes, et celles qui suivent Pâques (lundi de
/// Pâques, Ascension, lundi de Pentecôte…). Les jours propres à une région, un
/// canton ou un Land n'y sont pas.
///
/// Un réveil manqué un jour de travail est pire qu'un réveil un jour de congé :
/// un jour que beaucoup travaillent quand même (lundi de Pentecôte en France,
/// 5 mai aux Pays-Bas hors années lustrales) n'est pas dans la liste.
/// </summary>
public static class PublicHolidays
{
    /// <summary>Les pays connus, par leur code ISO à deux lettres.</summary>
    public static IReadOnlyList<string> Countries { get; } = new[]
    {
        "BE", "FR", "LU", "CH", "NL", "DE", "AT", "ES", "IT", "GB", "US",
    };

    /// <summary>Vrai pour un pays de la liste.</summary>
    public static bool IsKnown(string? country)
        => !string.IsNullOrWhiteSpace(country) && Countries.Contains(country.Trim().ToUpperInvariant());

    /// <summary>Les jours fériés d'une année, triés. Vide pour un pays inconnu.</summary>
    public static IReadOnlyList<DateOnly> For(string? country, int year)
    {
        if (!IsKnown(country) || year < 1900 || year > 2999)
        {
            return Array.Empty<DateOnly>();
        }

        var easter = EasterSunday(year);
        DateOnly E(int offset) => easter.AddDays(offset);
        DateOnly D(int month, int day) => new(year, month, day);

        var days = country!.Trim().ToUpperInvariant() switch
        {
            "BE" => new List<DateOnly>
            {
                D(1, 1), E(1), D(5, 1), E(39), E(50), D(7, 21), D(8, 15), D(11, 1), D(11, 11), D(12, 25),
            },
            "FR" => new List<DateOnly>
            {
                D(1, 1), E(1), D(5, 1), D(5, 8), E(39), D(7, 14), D(8, 15), D(11, 1), D(11, 11), D(12, 25),
            },
            "LU" => new List<DateOnly>
            {
                D(1, 1), E(1), D(5, 1), D(5, 9), E(39), E(50), D(6, 23), D(8, 15), D(11, 1), D(12, 25), D(12, 26),
            },
            // Fériés dans la plupart des cantons (le 1er août partout).
            "CH" => new List<DateOnly>
            {
                D(1, 1), E(-2), E(1), E(39), E(50), D(8, 1), D(12, 25), D(12, 26),
            },
            "NL" => NetherlandsDays(year, E),
            "DE" => new List<DateOnly>
            {
                D(1, 1), E(-2), E(1), D(5, 1), E(39), E(50), D(10, 3), D(12, 25), D(12, 26),
            },
            "AT" => new List<DateOnly>
            {
                D(1, 1), D(1, 6), E(1), D(5, 1), E(39), E(50), E(60), D(8, 15), D(10, 26), D(11, 1), D(12, 8), D(12, 25), D(12, 26),
            },
            "ES" => new List<DateOnly>
            {
                D(1, 1), D(1, 6), E(-2), D(5, 1), D(8, 15), D(10, 12), D(11, 1), D(12, 6), D(12, 8), D(12, 25),
            },
            "IT" => ItalyDays(year, E),
            "GB" => EnglandDays(year, E),
            "US" => UnitedStatesDays(year),
            _ => new List<DateOnly>(),
        };

        return days.Distinct().OrderBy(d => d).ToList();
    }

    /// <summary>
    /// Les jours fériés entre deux dates, bornes comprises. Les années voisines sont
    /// calculées aussi : un 1er janvier américain observé le 31 décembre tombe juste.
    /// </summary>
    public static IReadOnlyList<DateOnly> Between(string? country, DateOnly from, DateOnly to)
    {
        if (to < from)
        {
            return Array.Empty<DateOnly>();
        }

        var result = new List<DateOnly>();

        for (var year = from.Year - 1; year <= to.Year + 1; year++)
        {
            result.AddRange(For(country, year).Where(d => d >= from && d <= to));
        }

        return result.Distinct().OrderBy(d => d).ToList();
    }

    /// <summary>Dimanche de Pâques, calendrier grégorien (algorithme de Meeus, Jones et Butcher).</summary>
    public static DateOnly EasterSunday(int year)
    {
        var a = year % 19;
        var b = year / 100;
        var c = year % 100;
        var d = b / 4;
        var e = b % 4;
        var f = (b + 8) / 25;
        var g = (b - f + 1) / 3;
        var h = ((19 * a) + b - d - g + 15) % 30;
        var i = c / 4;
        var k = c % 4;
        var l = (32 + (2 * e) + (2 * i) - h - k) % 7;
        var m = (a + (11 * h) + (22 * l)) / 451;
        var month = (h + l - (7 * m) + 114) / 31;
        var day = ((h + l - (7 * m) + 114) % 31) + 1;
        return new DateOnly(year, month, day);
    }

    private static List<DateOnly> NetherlandsDays(int year, Func<int, DateOnly> e)
    {
        // Jour du Roi : le 27 avril, ou le 26 quand le 27 est un dimanche.
        var kingsDay = new DateOnly(year, 4, 27);

        if (kingsDay.DayOfWeek == DayOfWeek.Sunday)
        {
            kingsDay = kingsDay.AddDays(-1);
        }

        var days = new List<DateOnly>
        {
            new(year, 1, 1), e(1), kingsDay, e(39), e(50), new(year, 12, 25), new(year, 12, 26),
        };

        // Le 5 mai n'est chômé par la plupart que les années lustrales (2025, 2030…).
        if (year % 5 == 0)
        {
            days.Add(new DateOnly(year, 5, 5));
        }

        return days;
    }

    private static List<DateOnly> ItalyDays(int year, Func<int, DateOnly> e)
    {
        var days = new List<DateOnly>
        {
            new(year, 1, 1), new(year, 1, 6), e(1), new(year, 4, 25), new(year, 5, 1), new(year, 6, 2),
            new(year, 8, 15), new(year, 11, 1), new(year, 12, 8), new(year, 12, 25), new(year, 12, 26),
        };

        // Saint François d'Assise, de nouveau fête nationale depuis 2026 (loi 151/2025).
        if (year >= 2026)
        {
            days.Add(new DateOnly(year, 10, 4));
        }

        return days;
    }

    /// <summary>
    /// Angleterre et pays de Galles : un jour férié qui tombe un samedi ou un dimanche
    /// est reporté au premier jour de semaine libre qui suit (Noël un samedi : lundi
    /// 27 et mardi 28).
    /// </summary>
    private static List<DateOnly> EnglandDays(int year, Func<int, DateOnly> e)
    {
        var days = new List<DateOnly>();
        AddWithSubstitute(days, new DateOnly(year, 1, 1));
        days.Add(e(-2));
        days.Add(e(1));
        days.Add(NthWeekday(year, 5, DayOfWeek.Monday, 1));
        days.Add(LastWeekday(year, 5, DayOfWeek.Monday));
        days.Add(LastWeekday(year, 8, DayOfWeek.Monday));
        AddWithSubstitute(days, new DateOnly(year, 12, 25));
        AddWithSubstitute(days, new DateOnly(year, 12, 26));
        return days;
    }

    private static void AddWithSubstitute(List<DateOnly> days, DateOnly day)
    {
        while (day.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday || days.Contains(day))
        {
            day = day.AddDays(1);
        }

        days.Add(day);
    }

    /// <summary>
    /// Jours fériés fédéraux, au jour où ils sont chômés : un samedi passe au vendredi
    /// d'avant, un dimanche au lundi d'après.
    /// </summary>
    private static List<DateOnly> UnitedStatesDays(int year)
    {
        static DateOnly Observed(DateOnly day) => day.DayOfWeek switch
        {
            DayOfWeek.Saturday => day.AddDays(-1),
            DayOfWeek.Sunday => day.AddDays(1),
            _ => day,
        };

        return new List<DateOnly>
        {
            Observed(new DateOnly(year, 1, 1)),
            NthWeekday(year, 1, DayOfWeek.Monday, 3),
            NthWeekday(year, 2, DayOfWeek.Monday, 3),
            LastWeekday(year, 5, DayOfWeek.Monday),
            Observed(new DateOnly(year, 6, 19)),
            Observed(new DateOnly(year, 7, 4)),
            NthWeekday(year, 9, DayOfWeek.Monday, 1),
            NthWeekday(year, 10, DayOfWeek.Monday, 2),
            Observed(new DateOnly(year, 11, 11)),
            NthWeekday(year, 11, DayOfWeek.Thursday, 4),
            Observed(new DateOnly(year, 12, 25)),
        };
    }

    /// <summary>Le n-ième jour donné du mois (le 3e lundi de janvier…).</summary>
    private static DateOnly NthWeekday(int year, int month, DayOfWeek weekday, int n)
    {
        var day = new DateOnly(year, month, 1);

        while (day.DayOfWeek != weekday)
        {
            day = day.AddDays(1);
        }

        return day.AddDays(7 * (n - 1));
    }

    /// <summary>Le dernier jour donné du mois (le dernier lundi de mai…).</summary>
    private static DateOnly LastWeekday(int year, int month, DayOfWeek weekday)
    {
        var day = new DateOnly(year, month, DateTime.DaysInMonth(year, month));

        while (day.DayOfWeek != weekday)
        {
            day = day.AddDays(-1);
        }

        return day;
    }
}
