using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace HOUR_Zadanie.Models
{
    /// <summary>
    /// dto
    /// </summary>
    public class TravelOrderModelView
    {
        public string? Id {get; set; }

        [Required]
        public DateTime Created { get; set; } = DateTime.Today;


        [Required]
        public string? StartCityId { get; set; } = null;
        public string? StartCityCountry { get; set; } = string.Empty;
        public string? StartCityName { get; set; } = string.Empty;
        public string? StartCityLatitude { get; set; } = string.Empty;
        public string? StartCityLongitude { get; set; } = string.Empty;

        [Required]
        public string? EndCityId { get; set; }=null;
        public string? EndCityCountry { get; set; } = string.Empty;
        public string? EndCityName { get; set; } = string.Empty;
        public string? EndCityLatitude { get; set; } = string.Empty;
        public string? EndCityLongitude { get; set; } = string.Empty;

        [Required]
        public string? EmployeeId { get; set; }=null;

        [Required]
        [StringLength(10, ErrorMessage = "Id is too long.")]
        public string? PersonalNumber { get; set; } = string.Empty;
        public string? FirstName { get; set; }
        public string? Surname { get; set; } = string.Empty;
        public DateOnly? BirthDatum { get; set; }
        public string? BirthNumber { get; set; } = string.Empty;

        [Required]
        [BindProperty]
        public DateTime Started { get; set; } = DateTime.Today;
        
        [BindProperty]
        public TimeOnly StartedTime { get; set; } = TimeOnly.FromTimeSpan(DateTime.Now.TimeOfDay);

        [Required]
        [BindProperty]
        public DateTime Ended { get; set; } = DateTime.Today;

        [BindProperty]
        public TimeOnly EndedTime { get; set; } = TimeOnly.FromTimeSpan(DateTime.Now.TimeOfDay);
        public bool Car { get; set; }
        public bool Bus { get; set; }
        public bool PublicTransport { get; set; }
        public bool OnFoot { get; set; }
        public bool Train { get; set; }
        public bool Taxi { get; set; }
        public bool Airplane { get; set; }

        [Required]
        [BindProperty]
        public string Status { get; set; } = "Vytvorený";
    }
}
