# DotFlyer EmailTemplates

Razor Component Library containing email templates for DotFlyer. It provides reusable Razor components that render HTML email templates using server-side rendering.

## Usage:

1. Create an email message with a template:
   ```csharp
   var emailMessage = new EmailMessage
   {
       Subject = "Manual Secret Rotation",
       TemplateId = EmailTemplateId.ManualSecretRotation,
       TemplateModel = new ManualSecretRotationModel
       {
           Title = "Manual Secret Rotation",
           ResourceName = "AzureKeyVault1",
           SecretName = "secret1"
       }
   };
   ```

1. Send the email:
   ```csharp
   await emailSender.SendAsync(emailMessage);
   ```

The DotFlyer API will render the specified template with the provided model and send the email.

## Available Templates

- `EmailTemplateIds.ManualSecretRotation` - Manual secret rotation template
- `EmailTemplateIds.NewEmployeeOnboarding` - New employee onboarding email with temporary passcode delivery link and Microsoft Authenticator passkey setup steps

Templates are stored as Razor components in the `Components/` folder.

## Local preview

With the .NET 11 SDK installed, run from the repository root:

```sh
dotnet run --project src/DotFlyer.EmailTemplates.Preview
```

Open the localhost URL printed by the app and select a template from the dropdown to preview it in the iframe. No email is sent, and no backend services or cloud credentials are required. This app is for local development only, not deployment.

Templates are discovered from compiled components with a `Model` parameter; rebuild and restart after adding a template. Models use empty strings and string collections rather than realistic sample data, so conditional sections can be hidden and dates and numbers retain their defaults. Existing logo URLs require network access.
