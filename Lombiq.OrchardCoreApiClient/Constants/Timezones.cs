using NodaTime.TimeZones;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Lombiq.OrchardCoreApiClient.Constants;

public static class Timezones
{
    private static readonly Lazy<IList<string>> _timezoneIds = new(GetTimeZoneIds);
    public static IList<string> TimezoneIds => _timezoneIds.Value;

    public static IList<string> GetTimeZoneIds() => TzdbDateTimeZoneSource.Default
        .ZoneLocations?
        .Select(timeZone => timeZone.ZoneId)
        .ToList() ?? [];
}
