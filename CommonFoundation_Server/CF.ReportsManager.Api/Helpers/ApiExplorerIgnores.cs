using Microsoft.AspNetCore.Mvc.ApplicationModels;

namespace CF.ReportsManager.Api.Helpers
{
    public class ApiExplorerIgnores : IActionModelConvention
    {
        public void Apply(ActionModel action)
        {
            if (action.Controller.ControllerName.Equals("CustomWebDocumentViewer"))
                action.ApiExplorer.IsVisible = false;
        }
    }
}
