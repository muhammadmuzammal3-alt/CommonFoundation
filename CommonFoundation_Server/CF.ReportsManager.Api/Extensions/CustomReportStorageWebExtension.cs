using CF.Domain.Core;
using CF.ReportsManager.Api.PredefinedReport;
using CF.ReportsManager.Api.Services.Reports;
using DevExpress.DataAccess.Wizard.Services;
using DevExpress.XtraReports.UI;
using DevExpress.XtraReports.Web.Extensions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;

namespace CF.ReportsManager.Api.Services
{
    public class CustomReportStorageWebExtension : ReportStorageWebExtension
    {
        readonly string ReportDirectory;
        const string FileExtension = ".repx";
        private CFDbContext DbContext { get; set; }
        private IConnectionProviderService _connectionProviderService;
        private IReportService _reportService;
        private IConfiguration _configuration;
        public CustomReportStorageWebExtension(CFDbContext dbContext,
           IConnectionProviderService connectionProviderService,
             IReportService reportService,
            IConfiguration configuration,
            IWebHostEnvironment env,
            IHttpContextAccessor accessor)
        {
            _connectionProviderService = connectionProviderService;
            _reportService = reportService;
            _configuration = configuration;
            this.DbContext = dbContext;
           
            ReportDirectory = Path.Combine(env.ContentRootPath, "PredefinedReport");
            if (!Directory.Exists(ReportDirectory))
            {
                Directory.CreateDirectory(ReportDirectory);
            }
          
        }

        public override bool CanSetData(string url)
        {
            // Determines whether or not it is possible to store a report by a given URL. 
            // For instance, make the CanSetData method return false for reports that should be read-only in your storage. 
            // This method is called only for valid URLs (i.e., if the IsValidUrl method returned true) before the SetData method is called.

            return true;
        }

        public override bool IsValidUrl(string url)
        {
            // Determines whether or not the URL passed to the current Report Storage is valid. 
            // For instance, implement your own logic to prohibit URLs that contain white spaces or some other special characters. 
            // This method is called before the CanSetData and GetData methods.

            return true;
        }

        public override byte[] GetData(string url)
        {
            // Uses a specified URL to return report layout data stored within a report storage medium.
            // This method is called if the **IsValidUrl** method returns **true**.
            // You can use the **GetData** method to process report parameters sent from the client
            // if the parameters are included in the report URL's query string.
            // CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;

            int reportId = 0;

            if (url.Contains('|'))
            {
                var splitUrl = url.Split("|");

                _ = int.TryParse(splitUrl[0], out reportId);
                var culture = splitUrl[1];

                CultureInfo currentCulture = new CultureInfo(culture);

                CultureInfo.CurrentCulture = currentCulture;
                CultureInfo.CurrentUICulture = currentCulture;
                CultureInfo.DefaultThreadCurrentCulture = currentCulture;
            }
            else
            {
                _ = int.TryParse(url, out reportId);
            }

            var reportData = DbContext.Reports.FirstOrDefault(x => x.Id == reportId);

            if (reportData != null)
            {
                var getBytes = Encoding.UTF8.GetBytes(reportData.XmlContent);

                return getBytes;
            }

            throw new DevExpress.XtraReports.Web.ClientControls.FaultException(
                string.Format("Could not find report '{0}'.", reportId));
        }

        public override Dictionary<string, string> GetUrls()
        {
            // Returns a dictionary of the existing report URLs and display names. 
            // This method is called when running the Report Designer, 
            // before the Open Report and Save Report dialogs are shown and after a new report is saved to a storage.

            //return Directory.GetFiles(ReportDirectory, "*" + FileExtension)
            //                         .Select(Path.GetFileNameWithoutExtension)
            //                         .ToDictionary(x => x);
            return null;
        }

        public override void SetData(XtraReport report, string url)
        {
            // Stores the specified report to a Report Storage using the specified URL. 
            // This method is called only after the IsValidUrl and CanSetData methods are called.
            // report.SaveLayoutToXml(Path.Combine(ReportDirectory, url + FileExtension));
        }

        public override string SetNewData(XtraReport report, string defaultUrl)
        {
            // Stores the specified report using a new URL. 
            // The IsValidUrl and CanSetData methods are never called before this method. 
            // You can validate and correct the specified URL directly in the SetNewData method implementation 
            // and return the resulting URL used to save a report in your storage.
            // SetData(report, defaultUrl);

            return defaultUrl;
        }
    }
}
