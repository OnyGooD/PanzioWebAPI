namespace PanzioWebAPI.Models;

public static class BookingStatuses
{
    public const string Pending = "függő";
    public const string Confirmed = "megerősített";
    public const string CheckedIn = "bejelentkezett";
    public const string CheckedOut = "kijelentkezett";
    public const string Cancelled = "lemondott";

    public static readonly string[] All =
    {
        Pending,
        Confirmed,
        CheckedIn,
        CheckedOut,
        Cancelled
    };
}