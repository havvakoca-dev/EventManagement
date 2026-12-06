namespace EventManagement.Client.Helpers;

public static class LocalTime
{
    // The API stores and returns UTC. The JSON may come without the "Z" marker,
    // so we tell .NET explicitly that the value is UTC before converting it.
    public static DateTime ToLocal(DateTime utc) =>
        DateTime.SpecifyKind(utc, DateTimeKind.Utc).ToLocalTime();

    // The date picker gives a local time. Convert it to UTC before sending it to the API.
    public static DateTime ToUtc(DateTime local) =>
        DateTime.SpecifyKind(local, DateTimeKind.Local).ToUniversalTime();
}
