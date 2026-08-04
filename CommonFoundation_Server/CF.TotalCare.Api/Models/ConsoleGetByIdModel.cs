using CF.Shared.Models;
using System.Collections.Generic;

namespace CF.TotalCare.Api.Models
{
    /// <summary>
    /// This class is use as a data transfer object 
    /// when retriving console.
    /// </summary>
    public class ConsoleGetByIdModel : ConsoleBaseModel
    {
        /// <summary>
        /// Gets or sets the Id.
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the ViewType.
        /// </summary>
        public ViewTypeModel ViewType { get; set; }


        /// <summary>
        /// Gets or sets the ColourB.
        /// </summary>
        public string ColourB { get; set; }

        /// <summary>
        /// Gets or sets the GlobalMessage.
        /// </summary>
        public List<GlobalMessagesModel> GlobalMessage { get; set; }=new List<GlobalMessagesModel>();

        /// <summary>
        /// Gets or sets the GlobalCategory.
        /// </summary>
        public List<GlobalCategoryModel> GlobalCategory { get; set; }=new List<GlobalCategoryModel>();

        /// <summary>
        /// Gets or sets the Location.
        /// </summary>
        public List<LocationModel> Location { get; set; }

        /// <summary>
        /// Gets or sets the ServicePoints.
        /// </summary>
        public List<ServicePointModel> ServicePoints { get; set; }

        /// <summary>
        /// Gets or sets the ServicePointGroup.
        /// </summary>
        public List<ServicePointGroupModel> ServicePointGroup { get; set; }

        /// <summary>
        /// Gets or sets the OperationalStatus.
        /// </summary>
        public List<OperationalStatusModel> OperationalStatus { get; set; }= new List<OperationalStatusModel>();
    }
}
