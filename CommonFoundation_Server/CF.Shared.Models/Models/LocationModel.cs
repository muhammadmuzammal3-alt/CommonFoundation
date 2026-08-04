using CF.Shared.Models.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CF.Shared.Models
{
    /// <summary>
    /// The location model object.
    /// </summary>
    public class LocationModel
    {
        /// <summary>
        /// Gets or sets the id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets the location name.
        /// </summary>
        public string Name
        {
            get
            {
                if (Address?.Name != null)
                    return Address?.Name;
                else return "";
            }
        }

        /// <summary>
        /// Gets or sets the street name.
        /// </summary>
        public string StreetName
        {
            get
            {
                return Address?.StreetName;
            }
        }

        /// <summary>
        /// Gets or sets the street number.
        /// </summary>
        public string StreetNumber
        {
            get
            {
                return Address?.StreetNumber;
            }
        }

        /// <summary>
        /// Gets or sets the post code.
        /// </summary>
        public string? PostCode
        {
            get
            {
                return Address?.PostCode;
            }
        }

        /// <summary>
        /// Gets or sets the city Name.
        /// </summary>
        public string CityName
        {
            get
            {
                return Address?.CityName;
            }
        }

        /// <summary>
        /// Gets or sets the city Name.
        /// </summary>
        public string? CountryName
        {
            get
            {
                return Address?.City?.Country?.Name;
            }
        }

        /// <summary>
        /// Gets or sets the city Name.
        /// </summary>
        public string? CountryCode
        {
            get
            {
                return Address?.City?.Country?.Code;
            }
        }

        /// <summary>
        /// Gets or sets the organization id.
        /// </summary>
        public int? OrganizationId { get; set; }

        /// <summary>
        /// Gets or sets the address id.
        /// </summary>
        public int? AddressId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether active or not.
        /// </summary>
        public bool? IsActive { get; set; }

        /// <summary>
        /// Gets or sets the organization.
        /// </summary>
        public LocationOrganizationModel Organization { get; set; }

        /// <summary>
        /// Gets or sets the address.
        /// </summary>
        [Required]
        public AddressModel Address { get; set; }

        /// <summary>
        /// Gets or sets the holiday profile id.
        /// </summary>
        public int? HolidayProfileId { get; set; }

        /// <summary>
        /// Gets or sets the working schedule id.
        /// </summary>
        public int? WorkingScheduleId { get; set; }

        /// <summary>
        /// ContactIds
        /// </summary>
        public List<int> ContactIds { get; set; }

        /// <summary>
        /// Gets or sets the holiday profile.
        /// </summary>
        public HolidayProfileReadModel HolidayProfile { get; set; }

        /// <summary>
        /// Gets or sets the working schedule.
        /// </summary>
        public WorkingScheduleReadModel WorkingSchedule { get; set; }
    }

    /// <summary>
    /// The location organization Model.
    /// </summary>
    public class LocationOrganizationModel : IdNameModelBase { }
}
