namespace HOUR_Zadanie.Models
{
    public record Employee(
        int Id,
        string PersonalNumber,
        string FirstName,
        string Surname,
        DateOnly BirthDatum,
        string? BirthNumber = null
    );
}
