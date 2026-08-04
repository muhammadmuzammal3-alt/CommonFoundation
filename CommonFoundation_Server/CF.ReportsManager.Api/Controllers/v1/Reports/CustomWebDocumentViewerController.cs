using DevExpress.AspNetCore.Reporting.WebDocumentViewer;
using DevExpress.AspNetCore.Reporting.WebDocumentViewer.Native.Services;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;

namespace CF.ReportsManager.Api.Controllers.v1
{
    public class CustomWebDocumentViewerController : WebDocumentViewerController
    {
        public CustomWebDocumentViewerController(IWebDocumentViewerMvcControllerService controllerService)
                                                                                : base(controllerService)
        {
        }

        public override async Task<IActionResult> Invoke()
        {
            return await base.Invoke();
        }
    }
}
