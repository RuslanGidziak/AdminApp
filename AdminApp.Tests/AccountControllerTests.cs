using AdminApp.BLL;
using AdminApp.BLL.Interfaces;
using AdminApp.Web.Controllers;
using AdminApp.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;
using Moq;
using NUnit.Framework;

namespace AdminApp.Tests;

[TestFixture]
public class AccountControllerTests
{
    private Mock<IAccountService> _accountService = null!;
    private FakeLogger<AccountController> _logger = null!;
    private AccountController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        _accountService = new Mock<IAccountService>();
        _logger = new FakeLogger<AccountController>();
        _controller = new AccountController(_accountService.Object, _logger);
        TestHelpers.Attach(_controller, "u-1", "taras@test.com", AppRoles.User);

        var url = new Mock<IUrlHelper>();
        url.Setup(u => u.IsLocalUrl(It.IsAny<string?>()))
            .Returns((string? s) => s != null && s.StartsWith('/'));
        _controller.Url = url.Object;
    }

    [TearDown]
    public void TearDown()
    {
        _controller.Dispose();
    }

    [Test]
    public async Task Login_InvalidModel_ReturnsViewWithoutCallingService()
    {
        _controller.ModelState.AddModelError("Email", "Введіть email.");

        var result = await _controller.Login(new LoginViewModel());

        Assert.That(result, Is.TypeOf<ViewResult>());
        _accountService.Verify(s => s.LoginAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>()), Times.Never);
    }

    [Test]
    public async Task Login_Success_RedirectsHome()
    {
        _accountService.Setup(s => s.LoginAsync("ruslan@admin.com", "Admin123", false)).ReturnsAsync(LoginResult.Success);

        var result = await _controller.Login(new LoginViewModel { Email = "ruslan@admin.com", Password = "Admin123" });

        var redirect = (RedirectToActionResult)result;
        Assert.That(redirect.ActionName, Is.EqualTo("Index"));
        Assert.That(redirect.ControllerName, Is.EqualTo("Home"));
    }

    [Test]
    public async Task Login_WrongPassword_ShowsErrorAndLogsWarningWithoutPassword()
    {
        _accountService.Setup(s => s.LoginAsync("taras@test.com", "wrong-pass", false))
            .ReturnsAsync(LoginResult.InvalidCredentials);

        var result = await _controller.Login(new LoginViewModel { Email = "taras@test.com", Password = "wrong-pass" });

        Assert.That(result, Is.TypeOf<ViewResult>());
        Assert.That(_controller.ModelState.IsValid, Is.False);
        Assert.That(_logger.LatestRecord.Level, Is.EqualTo(LogLevel.Warning));
        Assert.That(_logger.LatestRecord.Message, Does.Not.Contain("wrong-pass"));
    }

    [Test]
    public async Task Login_BlockedUser_ShowsErrorAndLogsWarning()
    {
        _accountService.Setup(s => s.LoginAsync("olena@test.com", "User123", false)).ReturnsAsync(LoginResult.NotActive);

        var result = await _controller.Login(new LoginViewModel { Email = "olena@test.com", Password = "User123" });

        Assert.That(result, Is.TypeOf<ViewResult>());
        Assert.That(_logger.LatestRecord.Level, Is.EqualTo(LogLevel.Warning));
        Assert.That(_logger.LatestRecord.GetStructuredStateValue("Email"), Is.EqualTo("olena@test.com"));
    }

    [Test]
    public async Task Register_Valid_RedirectsToLogin()
    {
        var result = await _controller.Register(new RegisterViewModel
        {
            Email = "new@test.com", FullName = "Новий", Password = "Pass123", ConfirmPassword = "Pass123"
        });

        Assert.That(((RedirectToActionResult)result).ActionName, Is.EqualTo(nameof(AccountController.Login)));
        _accountService.Verify(s => s.RegisterAsync("new@test.com", "Новий", "Pass123"), Times.Once);
    }

    [Test]
    public async Task Register_DuplicateEmail_ReturnsViewWithError()
    {
        _accountService.Setup(s => s.RegisterAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
            .ThrowsAsync(new BusinessRuleException("Email уже зареєстровано."));

        var result = await _controller.Register(new RegisterViewModel
        {
            Email = "x@test.com", FullName = "X X", Password = "Pass123", ConfirmPassword = "Pass123"
        });

        Assert.That(result, Is.TypeOf<ViewResult>());
        Assert.That(_controller.ModelState.IsValid, Is.False);
    }

    [Test]
    public async Task Logout_SignsOut()
    {
        await _controller.Logout();

        _accountService.Verify(s => s.LogoutAsync(), Times.Once);
    }

    [Test]
    public void AccessDenied_UserWithoutRole_IsLogged()
    {
        var result = _controller.AccessDenied("/Admin");

        Assert.That(result, Is.TypeOf<ViewResult>());
        Assert.That(_logger.LatestRecord.Level, Is.EqualTo(LogLevel.Warning));
        Assert.That(_logger.LatestRecord.GetStructuredStateValue("User"), Is.EqualTo("taras@test.com"));
        Assert.That(_logger.LatestRecord.GetStructuredStateValue("Path"), Is.EqualTo("/Admin"));
    }
}
