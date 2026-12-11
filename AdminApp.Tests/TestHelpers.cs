using System.Security.Claims;
using AdminApp.BLL.Mapping;
using AdminApp.Web.Mapping;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace AdminApp.Tests;

internal static class TestHelpers
{
    public static IMapper CreateMapper()
    {
        return new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<EntityToDtoProfile>();
                cfg.AddProfile<DtoToViewModelProfile>();
            }, NullLoggerFactory.Instance)
            .CreateMapper();
    }

    // Імітує користувача, що увійшов, і TempData
    public static void Attach(Controller controller, string userId, string email, string role)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId),
            new(ClaimTypes.Name, email),
            new(ClaimTypes.Role, role)
        };
        var httpContext = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(claims, "Test")) };
        controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
        controller.TempData = new TempDataDictionary(httpContext, Mock.Of<ITempDataProvider>());
    }
}
