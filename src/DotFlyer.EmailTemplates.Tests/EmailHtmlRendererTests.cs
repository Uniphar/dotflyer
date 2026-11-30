namespace DotFlyer.EmailTemplates.Tests
{
    [TestClass, TestCategory("Unit")]
    public class EmailHtmlRendererTests
    {
        private ServiceProvider _provider = null!;
        private string _outputDirectory = null!;

        [TestInitialize]
        public void Init()
        {
            var services = new ServiceCollection();
            services.AddLogging();
            services.AddEmailTemplates();

            _provider = services.BuildServiceProvider();

            _outputDirectory = Path.Combine(Environment.CurrentDirectory, "TestOutputs");
            Directory.CreateDirectory(_outputDirectory);
        }

        [TestCleanup]
        public void Cleanup()
        {
            _provider.Dispose();
        }

        [TestMethod]
        public async Task RenderAsync_ManualSecretRotation_ShouldRenderTemplateSuccessfully()
        {
            var renderer = _provider.GetRequiredService<EmailHtmlRenderer>();

            var model = new ManualSecretRotationModel
            {
                SecretName = "DbPassword",
                ResourceName = "sqlserver1",
                KeyVaults = new List<string>
                {
                    "https://kv1.vault.local",
                    "https://kv2.vault.local"
                },
                OldSecretDeletionDateUtc = DateTime.UtcNow.AddDays(7),
                PwPushUrl = "https://pwpush.local/p/abcdefg",
                PwPushExpiresAfterViews = 5,
                PwPushExpiresInDays = 3,
                Environment = "prod"
            };
            var message = new EmailMessage
            {
                Subject = "Manual Secret Rotation Required",
                Body = "Fallback body",
                TemplateModel = model,
                TemplateId = EmailTemplateIds.ManualSecretRotation,
                From = new Contact { Email = "sender@test.local", Name = "Sender" },
                To = [new Contact { Email = "to@test.local", Name = "To" }]
            };

            var html = await renderer.RenderAsync(message);

            Assert.IsFalse(string.IsNullOrWhiteSpace(html));
            StringAssert.Contains(html, model.ResourceName);
            StringAssert.Contains(html, model.SecretName);
            StringAssert.Contains(html, model.PwPushUrl);

            await WriteHtmlToFile("ManualSecretRotation.html", html);
        }

        [TestMethod]
        public async Task RenderAsync_ManualEntraAppSecretRotation_ShouldRenderTemplateSuccessfully()
        {
            var renderer = _provider.GetRequiredService<EmailHtmlRenderer>();

            var model = new ManualEntraAppSecretRotationModel
            {
                TenantId = Guid.NewGuid().ToString(),
                AppId = Guid.NewGuid().ToString(),
                SecretName = "ServicePrincipalSecret",
                ResourceName = "my-app-registration",
                KeyVaults = new List<string>
                {
                    "https://kv1.vault.local",
                    "https://kv2.vault.local"
                },
                OldSecretDeletionDateUtc = DateTime.UtcNow.AddDays(7),
                PwPushUrl = "https://pwpush.local/p/xyz123",
                PwPushExpiresAfterViews = 5,
                PwPushExpiresInDays = 3,
                Environment = "test"
            };
            var message = new EmailMessage
            {
                Subject = "Manual Entra App Secret Rotation Required",
                Body = "Fallback body",
                TemplateModel = model,
                TemplateId = EmailTemplateIds.ManualEntraAppSecretRotation,
                From = new Contact { Email = "sender@test.local", Name = "Sender" },
                To = [new Contact { Email = "to@test.local", Name = "To" }]
            };

            var html = await renderer.RenderAsync(message);

            Assert.IsFalse(string.IsNullOrWhiteSpace(html));
            StringAssert.Contains(html, model.TenantId);
            StringAssert.Contains(html, model.AppId);
            StringAssert.Contains(html, model.ResourceName);
            StringAssert.Contains(html, model.SecretName);
            StringAssert.Contains(html, model.PwPushUrl);

            await WriteHtmlToFile("ManualEntraAppSecretRotation.html", html);
        }

        [TestMethod]
        public async Task RenderAsync_NewEmployeeOnboarding_ShouldRenderTemplateSuccessfully()
        {
            var renderer = _provider.GetRequiredService<EmailHtmlRenderer>();

            var model = new NewEmployeeOnboardingModel
            {
                FirstName = "Jane",
                UserPrincipalName = "jane+qa&security@example.com",
                PwPushUrl = "https://pwpush.local/p/onboard1",
                PwPushExpiresAfterViews = 5,
                PwPushExpiresInHours = 3,
                Environment = "prod"
            };
            var message = new EmailMessage
            {
                Subject = "Your Microsoft 365 Work Account Is Ready",
                Body = "Fallback body",
                TemplateModel = model,
                TemplateId = EmailTemplateIds.NewEmployeeOnboarding,
                From = new Contact { Email = "sender@test.local", Name = "Sender" },
                To = [new Contact { Email = "to@test.local", Name = "To" }]
            };

            var html = await renderer.RenderAsync(message);

            Assert.IsFalse(string.IsNullOrWhiteSpace(html));
            StringAssert.Contains(html, model.FirstName);
            StringAssert.Contains(html, HtmlEncoder.Default.Encode(model.UserPrincipalName));
            StringAssert.Contains(html, model.PwPushUrl);
            StringAssert.Contains(html, "Temporary passcode delivery link:");
            StringAssert.Contains(html, $"Link valid for {model.PwPushExpiresInHours} hours or {model.PwPushExpiresAfterViews} views (whichever comes first).");
            StringAssert.Contains(html, "href=\"https://support.microsoft.com/en-us/authenticator/download-microsoft-authenticator\"");
            StringAssert.Contains(html, "Temporary Access Pass");
            StringAssert.Contains(html, "Create your passkey");
            StringAssert.Contains(html, "Sign in with your passkey");
            Assert.IsFalse(html.Contains("mysignins.microsoft.com"), "Passkey setup happens in Authenticator, not on the Security info page");

            await WriteHtmlToFile("NewEmployeeOnboarding.html", html);
        }

        [TestMethod]
        public async Task RenderAsync_NoTemplate_ShouldReturnBody()
        {
            var renderer = _provider.GetRequiredService<EmailHtmlRenderer>();

            var message = new EmailMessage
            {
                Subject = "Test",
                Body = "This is a plain email without template",
                From = new Contact { Email = "sender@test.local", Name = "Sender" },
                To = [new Contact { Email = "to@test.local", Name = "To" }]
            };

            var html = await renderer.RenderAsync(message);

            Assert.IsFalse(string.IsNullOrWhiteSpace(html));
            StringAssert.Contains(html, "This is a plain email without template");
        }

        [TestMethod]
        public async Task RenderAsync_ManualSecretRotation_WithoutTemplateId_ShouldFallbackToBody()
        {
            var renderer = _provider.GetRequiredService<EmailHtmlRenderer>();

            var model = new ManualSecretRotationModel
            {
                SecretName = "DbPassword-AutoResolved",
                ResourceName = "sqlserver1",
                KeyVaults = new List<string>
                {
                    "https://kv1.vault.local",
                    "https://kv2.vault.local"
                },
                OldSecretDeletionDateUtc = DateTime.UtcNow.AddDays(7),
                PwPushUrl = "https://pwpush.local/p/xyz123",
                PwPushExpiresAfterViews = 5,
                PwPushExpiresInDays = 3
            };
            var message = new EmailMessage
            {
                Subject = "Manual Secret Rotation Required (Auto-Resolved)",
                Body = "Fallback body",
                // TemplateId is NOT set - should fallback to Body
                TemplateModel = model,
                From = new Contact { Email = "sender@test.local", Name = "Sender" },
                To = [new Contact { Email = "to@test.local", Name = "To" }]
            };

            var html = await renderer.RenderAsync(message);

            Assert.IsFalse(string.IsNullOrWhiteSpace(html));
            StringAssert.Contains(html, message.Body);

            await WriteHtmlToFile("ManualSecretRotation_Fallback.html", html);
        }

        [TestMethod]
        public async Task RenderAsync_WithInvalidTemplateId_ShouldFallbackToJson()
        {
            var renderer = _provider.GetRequiredService<EmailHtmlRenderer>();

            var testModel = new { Test = "test", Property = "value" };
            var message = new EmailMessage
            {
                Subject = "Invalid Template Test",
                Body = "Fallback body if template fails",
                From = new Contact { Email = "sender@test.local", Name = "Sender" },
                To = [new Contact { Email = "to@test.local", Name = "To" }],
                TemplateId = "Unknown",
                TemplateModel = testModel
            };

            var html = await renderer.RenderAsync(message);

            Assert.IsFalse(string.IsNullOrWhiteSpace(html));
            // When an invalid template is provided and TemplateModel is set,
            // the service should serialize the TemplateModel to JSON
            var expectedJson = JsonSerializer.Serialize(testModel);
            Assert.AreEqual(expectedJson, html);
        }

        [TestMethod]
        public async Task RenderAsync_WithInvalidTemplateIdAndNoModel_ShouldFallbackToBody()
        {
            var renderer = _provider.GetRequiredService<EmailHtmlRenderer>();

            var message = new EmailMessage
            {
                Subject = "Invalid Template Test",
                Body = "Fallback body if template fails",
                From = new Contact { Email = "sender@test.local", Name = "Sender" },
                To = [new Contact { Email = "to@test.local", Name = "To" }],
                TemplateId = "Unknown",
                TemplateModel = null
            };

            var html = await renderer.RenderAsync(message);

            Assert.IsFalse(string.IsNullOrWhiteSpace(html));
            // When an invalid template is provided and TemplateModel is null,
            // the service should fall back to Body
            Assert.AreEqual(message.Body, html);
        }

        private async Task WriteHtmlToFile(string fileName, string html)
        {
            var filePath = Path.Combine(_outputDirectory, fileName);
            await File.WriteAllTextAsync(filePath, html);
            Assert.IsTrue(File.Exists(filePath), $"Expected output file to exist: {filePath}");
        }
    }
}
