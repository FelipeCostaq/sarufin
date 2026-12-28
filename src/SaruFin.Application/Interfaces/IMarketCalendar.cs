namespace SaruFin.Application.Interfaces;

public interface IMarketCalendar
{
    bool IsOpen(DateTime utcNow);
}