namespace CityBike.Core;

public class AgeValidator
{
    public const int AdultAge = 18;

    public bool IsAdult(DateOnly birthDate, DateOnly today)
    {
        int age = today.Year - birthDate.Year;

        // Har personen inte fyllt år än i år är hen ett år yngre.
        if (birthDate > today.AddYears(-age))
        {
            age--;
        }

        return age >= AdultAge;
    }
}
