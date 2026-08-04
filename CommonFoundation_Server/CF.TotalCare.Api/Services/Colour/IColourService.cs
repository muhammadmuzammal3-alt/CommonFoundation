using CF.TotalCare.Domain.Entities;

namespace CF.TotalCare.Api.Services.Colour
{
    public interface IColourService
    {
        long AddBackgroundColour(string backgroundColour);

        ColourEntity CreateHexa(string backgroundColour);
    }
}
