namespace MyMauiApp.Services.Interfaces.Astronomy;

public interface ILatLongService
{
    Task<(double Latitude, double Longitude)> GetLatLong();
}