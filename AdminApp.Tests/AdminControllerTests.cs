using AdminApp.BLL;
using AdminApp.BLL.DTO;
using AdminApp.BLL.Interfaces;
using AdminApp.Web.Controllers;
using AdminApp.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Testing;
using Moq;
using NUnit.Framework;

namespace AdminApp.Tests;

[TestFixture]
public class AdminControllerTests
{
    private const string AdminId = "admin-1";
    private const string AdminEmail = "ruslan@admin.com";
    private Mock<IUserService> _userService = null!;
    private FakeLogger<AdminController> _logger = null!;
    private AdminController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        _userService = new Mock<IUserService>();
        _logger = new FakeLogger<AdminController>();
        _controller = new AdminController(_userService.Object, TestHelpers.CreateMapper(), _logger);
        TestHelpers.Attach(_controller, AdminId, AdminEmail, AppRoles.Administrator);
    }

    [TearDown]
    public void TearDown()
    {
        _controller.Dispose();
    }

    [Test]
    public void Controller_IsOnlyForAdministrator()
    {
        var attribute = typeof(AdminController)
            .GetCustomAttributes(typeof(AuthorizeAttribute), true)
            .Cast<AuthorizeAttribute>()
            .Single();

        Assert.That(attribute.Roles, Is.EqualTo(AppRoles.Administrator));
    }

    [Test]
    public async Task Index_ReturnsUsersMappedToViewModels()
    {
        var users = new List<UserDto>
        {
            new() { Id = AdminId, Email = AdminEmail, FullName = "Руслан Гідзяк", IsActive = true, IsAdmin = true },
            new() { Id = "u-2", Email = "olena@test.com", FullName = "Олена Коваль", IsActive = false }
        };
        _userService.Setup(s => s.GetUsersAsync(It.IsAny<UserQueryDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(users);

        var result = await _controller.Index(new UsersFilterViewModel(), CancellationToken.None);

        var model = (UserIndexViewModel)((ViewResult)result).Model!;
        Assert.That(model.Users, Has.Count.EqualTo(2));
        Assert.That(model.Users[0].RoleName, Is.EqualTo("Адміністратор"));
        Assert.That(model.Users[1].StatusName, Is.EqualTo("Заблокований"));
        Assert.That(model.CurrentUserId, Is.EqualTo(AdminId));
    }

    [Test]
    public async Task Index_PassesSearchAndSortToService()
    {
        UserQueryDto? query = null;
        _userService.Setup(s => s.GetUsersAsync(It.IsAny<UserQueryDto>(), It.IsAny<CancellationToken>()))
            .Callback<UserQueryDto, CancellationToken>((q, _) => query = q)
            .ReturnsAsync(new List<UserDto>());

        await _controller.Index(new UsersFilterViewModel
        {
            Search = "taras",
            SortBy = UserSortField.FullName,
            Descending = true
        }, CancellationToken.None);

        Assert.That(query!.Search, Is.EqualTo("taras"));
        Assert.That(query.SortBy, Is.EqualTo(UserSortField.FullName));
        Assert.That(query.Descending, Is.True);
    }

    [Test]
    public async Task Activate_ExistingUser_RedirectsWithMessage()
    {
        _userService.Setup(s => s.ActivateAsync("u-2")).ReturnsAsync(true);

        var result = await _controller.Activate("u-2");

        Assert.That(((RedirectToActionResult)result).ActionName, Is.EqualTo(nameof(AdminController.Index)));
        Assert.That(_controller.TempData["StatusMessage"], Is.EqualTo("Обліковий запис активовано."));
        Assert.That(_logger.LatestRecord.GetStructuredStateValue("Admin"), Is.EqualTo(AdminEmail));
    }

    [Test]
    public async Task Activate_MissingUser_ReturnsNotFound()
    {
        _userService.Setup(s => s.ActivateAsync("missing")).ReturnsAsync(false);

        var result = await _controller.Activate("missing");

        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    [Test]
    public async Task Block_PassesCurrentAdminIdToService()
    {
        _userService.Setup(s => s.BlockAsync("u-2", AdminId)).ReturnsAsync(true);

        await _controller.Block("u-2");

        _userService.Verify(s => s.BlockAsync("u-2", AdminId), Times.Once);
        Assert.That(_controller.TempData["StatusMessage"], Is.EqualTo("Обліковий запис заблоковано."));
    }

    [Test]
    public async Task Block_LastAdmin_ShowsError()
    {
        const string error = "У системі має залишитися хоча б один активний адміністратор.";
        _userService.Setup(s => s.BlockAsync("admin-2", AdminId)).ThrowsAsync(new BusinessRuleException(error));

        await _controller.Block("admin-2");

        Assert.That(_controller.TempData["ErrorMessage"], Is.EqualTo(error));
    }
}
