using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationModels;

namespace ARSystem.Web.Middleware
{
    public class SubAreaRouteConvention : IApplicationModelConvention
    {
        public void Apply(ApplicationModel application)
        {
            foreach (var controller in application.Controllers)
            {
                var areaAttr = controller.Attributes.OfType<AreaAttribute>().FirstOrDefault();
                var subAreaAttr = controller.Attributes.OfType<SubAreaAttribute>().FirstOrDefault();

                if (areaAttr != null && subAreaAttr != null)
                {
                    var area = areaAttr.RouteValue;
                    var subarea = subAreaAttr.Name;
                    var controllerName = controller.ControllerName;

                    controller.Selectors.Clear();

                    controller.Selectors.Add(new SelectorModel
                    {
                        AttributeRouteModel = new AttributeRouteModel
                        {
                            Template = $"{area}/{subarea}/{controllerName}/[action]"
                        }
                    });
                    controller.Selectors.Add(new SelectorModel
                    {
                        AttributeRouteModel = new AttributeRouteModel
                        {
                            Template = $"{area}/{subarea}/{controllerName}"
                        }
                    });
                }
            }
        }
    }
}
