using CF.ReportsManager.Api.PredefinedReport;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using DevExpress.XtraReports.Web.WebDocumentViewer;
using System;
using System.Globalization;
using System.Threading;

namespace CF.ReportsManager.Api.Services.Reports.Impl
{
    public class MyOperationLogger : WebDocumentViewerOperationLogger
    {
        public override Action BuildStarting(string reportId, XtraReport report, ReportBuildProperties buildProperties)
        {
            var currentCulture = Thread.CurrentThread.CurrentCulture;
            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
            XtraReport localizedReport = report;  ///chng this

            localizedReport.ApplyLocalization(new CultureInfo("el-GR"));
            localizedReport.CreateDocument();
            return null;
        }
    }
}
