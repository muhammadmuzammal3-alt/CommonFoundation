using CF.Shared.Models.Models.Base;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.Shared.Models.Helpers
{
    public class FilterDataExist
    {
        public static FilterDataModelBase FilterDataExistOrNot(string filterData)
        {
            if (string.IsNullOrWhiteSpace(filterData)) return null;

            var model = JsonConvert.DeserializeObject<FilterDataModelBase>(Base64Decode(filterData));

            if (model.Ids != null) return model;

            return null;
        }

        public static string Base64Decode(string base64EncodedData)
        {
            var base64EncodedBytes = System.Convert.FromBase64String(base64EncodedData);
            return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
        }

        public static string DeserializeObject(string jsonObject)
        {
            if (string.IsNullOrWhiteSpace(jsonObject)) return null;

            var model = JsonConvert.DeserializeObject<DescriptionModel>(jsonObject);

            if (model.Description != null) return model.Description;

            return null;
        }
    }
}
