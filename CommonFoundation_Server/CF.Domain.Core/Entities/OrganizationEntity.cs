using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The organization entity.
    /// </summary>
    public class OrganizationEntity : BaseEntity
    {
        /// <summary>
        /// The fixed organization id.
        /// </summary>
        const int FixedId = 1;

        /// <summary>
        /// Gets or sets the organization type id.
        /// </summary>
        public int OrganizationTypeId { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the address id.
        /// </summary>
        public int AddressId { get; set; }

        /// <summary>
        /// Gets or sets the DateFormat id.
        /// </summary>
        public int DateFormatId { get; set; }

        /// <summary>
        /// Gets or sets the ThousandSeparator id.
        /// </summary>
        public int ThousandSeparatorId { get; set; }

        /// <summary>
        /// Gets or sets the DecimalSeparatorId id.
        /// </summary>
        public int DecimalSeparatorId { get; set; }

        /// <summary>
        /// Gets or sets the phone.
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the ReportHeader1.
        /// </summary>
        public string FilePath { get; set; }

        /// <summary>
        /// Gets or sets the ReportHeader1.
        /// </summary>
        public string ReportHeader1 { get; set; }

        /// <summary>
        /// Gets or sets the ReportHeader2.
        /// </summary>
        public string ReportHeader2 { get; set; }

        /// <summary>
        /// Gets or sets the ReportHeader3.
        /// </summary>
        public string ReportHeader3 { get; set; }

        /// <summary>
        /// Gets or sets the fax.
        /// </summary>
        public string Fax { get; set; }

        /// <summary>
        /// Gets or sets the AllowedDomains.
        /// </summary>
        public string AllowedDomains { get; set; }

        /// <summary>
        /// Gets or sets the organization type of the organization.
        /// </summary>
        public OrganizationTypeEntity OrganizationType { get; set; }

        /// <summary>
        /// Gets or sets DateFormatEntity.
        /// </summary>
        public virtual DateFormatEntity DateFormat { get; set; }

        /// <summary>
        /// Gets or sets the EmailAlert id.
        /// </summary>
        public int? EmailAlertId { get; set; }

        /// <summary>
        /// Gets or sets EmailAlert.
        /// </summary>
        public virtual EmailAlertEntity EmailAlert { get; set; }

        /// <summary>
        /// Gets or sets the SMSAlert id.
        /// </summary>
        public int? SMSAlertId { get; set; }

        /// <summary>
        /// Gets or sets SMSAlert.
        /// </summary>
        public virtual SMSAlertEntity SMSAlert { get; set; }

        /// <summary>
        /// Gets or sets the ViberAlert id.
        /// </summary>
        public int? ViberAlertId { get; set; }

        /// <summary>
        /// Gets or sets ViberAlert.
        /// </summary>
        public virtual ViberAlertEntity ViberAlert { get; set; }

        /// <summary>
        /// Gets or sets ThousandSeparator.
        /// </summary>
        [ForeignKey("ThousandSeparatorId")]
        public virtual ThousandSeparatorEntity ThousandSeparator { get; set; }

        /// <summary>
        /// Gets or sets DecimalSeparator.
        /// </summary>
        [ForeignKey("DecimalSeparatorId")]
        public virtual ThousandSeparatorEntity DecimalSeparator { get; set; }

        /// <summary>
        /// Gets or sets the holiday profiles.
        /// </summary>
        public ICollection<HolidayProfileEntity> HolidayProfiles { get; set; }

        /// <summary>
        /// Gets or sets the locations.
        /// </summary>
        public ICollection<LocationEntity> Locations { get; set; }

        /// <summary>
        /// Gets or sets the users of the Organization.
        /// </summary>
        public ICollection<UserEntity> Users { get; set; }

        /// <summary>
        /// Gets or sets the working schedules.
        /// </summary>
        public ICollection<WorkingScheduleEntity> WorkingSchedules { get; set; }

        /// <summary>
        /// Gets or sets the working schedules.
        /// </summary>
        public ICollection<ContactOrganizationEntity> ContactOrganizations { get; set; }

        /// <summary>
        /// Is entity fixed, user cannot delete a fixed entity.
        /// </summary>
        /// <param name="id">The id.</param>
        /// <returns>A bool.</returns>
        public static bool IsFixed(int id)
        {
            return id == FixedId;
        }

        /// <summary>
        /// Gets the fixed entity id.
        /// </summary>
        /// <returns>An int.</returns>
        public static int GetFixed()
        {
            return FixedId;
        }
    }
}
