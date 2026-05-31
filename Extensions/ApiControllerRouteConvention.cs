using Microsoft.AspNetCore.Mvc.ApplicationModels;

namespace FlowerShop.Extensions;

public class ApiControllerRouteConvention : IControllerModelConvention
{
    public void Apply(ControllerModel controller)
    {
        if (controller.ControllerName.EndsWith("Api", StringComparison.OrdinalIgnoreCase))
        {
            var cleanName = controller.ControllerName.Substring(0, controller.ControllerName.Length - 3).ToLower();
            foreach (var selector in controller.Selectors)
            {
                if (selector.AttributeRouteModel != null && selector.AttributeRouteModel.Template != null)
                {
                    selector.AttributeRouteModel.Template = selector.AttributeRouteModel.Template.Replace("[controller]", cleanName);
                }
            }
        }
    }
}
