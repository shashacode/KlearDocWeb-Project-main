using System;
using System.Net.Mail; // For MailAddress class for validation example
using System.Web; // For HttpUtility.HtmlEncode (if in web context) or use a library for robust encoding

// For robust HTML encoding if not in a web context, you might use a library like HtmlAgilityPack or AntiXSS.
// For simplicity, this example will use HttpUtility.HtmlEncode, assuming a context where it's available.
// If not, replace with a suitable encoding method.

public static class KlearDocEmailTemplates
{
    // Basic configuration - ideally, these would come from a config file or service
    private const string CompanyName = "KlearDoc";
    private const string CompanyAddress = "123 Innovation Drive, Tech City, TX 75001";
    private const string CompanyWebsiteUrl = "https://kleardoc.onrender.com"; // Replace with actual URL
    private const string LogoUrl = "https://res.cloudinary.com/richkazz/image/upload/v1748567563/kleardoc-logo_w8ckyw.jpg"; // Replace with actual URL to your logo
    private const string VerificationPageBaseUrl = "https://kleardoc.onrender.com/challenge"; // Base URL for the challenge page

    public static string GenerateVerificationRequestEmail(
        string recipientName,
        string kdid,
        string requestingService,
        string actionDescription,
        string verificationToken // Optional: If your challenge URL needs a unique token beyond KDID
    )
    {
        // Validate inputs (basic examples)
        if (string.IsNullOrWhiteSpace(recipientName)) throw new ArgumentNullException(nameof(recipientName));
        if (string.IsNullOrWhiteSpace(kdid)) throw new ArgumentNullException(nameof(kdid));
        if (string.IsNullOrWhiteSpace(requestingService)) throw new ArgumentNullException(nameof(requestingService));
        if (string.IsNullOrWhiteSpace(actionDescription)) throw new ArgumentNullException(nameof(actionDescription));

        // Encode dynamic content to prevent XSS if it's ever rendered in a browser from a "view email" link
        string safeRecipientName = HttpUtility.HtmlEncode(recipientName);
        string safeRequestingService = HttpUtility.HtmlEncode(requestingService);
        string safeActionDescription = HttpUtility.HtmlEncode(actionDescription);
        string safeKdid = HttpUtility.HtmlEncode(kdid); // KDID is likely numeric, but good practice

        // Construct the verification URL
        // Example: https://app.kleardoc.com/challenge/1234567890?service=RequestingServiceName&token=XYZ
        string verificationUrl = $"{VerificationPageBaseUrl}/{Uri.EscapeDataString(kdid)}?service={Uri.EscapeDataString(requestingService)}";
        if (!string.IsNullOrWhiteSpace(verificationToken))
        {
            verificationUrl += $"&token={Uri.EscapeDataString(verificationToken)}";
        }

        // CSS should be inlined for maximum email client compatibility
        // Online tools can help with inlining CSS automatically from a <style> block.
        // For this example, critical styles are inlined directly.
        string htmlBody = $@"
<!DOCTYPE html>
<html lang=""en"">
<head>
    <meta charset=""UTF-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
    <title>Action Required: Verify Your Identity with {CompanyName}</title>
    <style>
        body {{
            margin: 0;
            padding: 0;
            background-color: #f4f7f6;
            font-family: Arial, sans-serif;
            line-height: 1.6;
            color: #333333;
        }}
        .email-container {{
            max-width: 600px;
            margin: 20px auto;
            background-color: #ffffff;
            border: 1px solid #dddddd;
            border-radius: 8px;
            overflow: hidden; /* Ensures border-radius clips content */
        }}
        .email-header {{
            background-color: #007bff; /* KlearDoc Primary Blue */
            padding: 20px;
            text-align: center;
        }}
        .email-header img {{
            max-width: 150px;
            height: auto;
        }}
        .email-body {{
            padding: 25px 30px;
        }}
        .email-body h1 {{
            color: #007bff;
            font-size: 22px;
            margin-top: 0;
            margin-bottom: 15px;
        }}
        .email-body p {{
            margin-bottom: 15px;
            font-size: 16px;
        }}
        .highlight {{
            color: #0056b3; /* Darker Blue */
            font-weight: bold;
        }}
        .button-container {{
            text-align: center;
            margin: 25px 0;
        }}
        .button {{
            background-color: #007bff; /* Primary Blue */
            color: #ffffff !important; /* Important for overriding client styles */
            padding: 12px 25px;
            text-decoration: none !important; /* Important for overriding client styles */
            border-radius: 5px;
            font-size: 16px;
            font-weight: bold;
            display: inline-block;
            border: none;
            cursor: pointer;
        }}
        .email-footer {{
            background-color: #f4f7f6;
            padding: 20px 30px;
            text-align: center;
            font-size: 12px;
            color: #777777;
            border-top: 1px solid #dddddd;
        }}
        .email-footer p {{
            margin: 5px 0;
        }}
        .email-footer a {{
            color: #007bff;
            text-decoration: none;
        }}
        /* Responsive styles are harder with inline CSS, but some basics: */
        @media screen and (max-width: 600px) {{
            .email-container {{
                width: 100% !important;
                margin: 0 auto !important;
                border-radius: 0 !important;
            }}
            .email-body {{
                padding: 20px 15px !important;
            }}
        }}
    </style>
</head>
<body style=""margin: 0; padding: 0; background-color: #f4f7f6; font-family: Arial, sans-serif; line-height: 1.6; color: #333333;"">
    <table role=""presentation"" border=""0"" cellpadding=""0"" cellspacing=""0"" width=""100%"" style=""background-color: #f4f7f6;"">
        <tr>
            <td>
                <div class=""email-container"" style=""max-width: 600px; margin: 20px auto; background-color: #ffffff; border: 1px solid #dddddd; border-radius: 8px; overflow: hidden;"">
                    <!-- Header -->
                    <div class=""email-header"" style=""background-color: #007bff; padding: 20px; text-align: center;"">
                        <a href=""{HttpUtility.HtmlAttributeEncode(CompanyWebsiteUrl)}"" target=""_blank"">
                            <img src=""{LogoUrl}"" alt=""{CompanyName} Logo"" style=""max-width: 150px; height: auto; border:0;"">
                        </a>
                    </div>

                    <!-- Body -->
                    <div class=""email-body"" style=""padding: 25px 30px;"">
                        <h1 style=""color: #007bff; font-size: 22px; margin-top: 0; margin-bottom: 15px;"">Action Required: Verify Your Identity</h1>
                        <p style=""margin-bottom: 15px; font-size: 16px;"">Hello {safeRecipientName},</p>
                        <p style=""margin-bottom: 15px; font-size: 16px;"">
                            The service <strong style=""color: #0056b3; font-weight: bold;"">{safeRequestingService}</strong> has requested an action that requires you to confirm your identity using your {CompanyName} ID ({safeKdid}).
                        </p>
                        <p style=""margin-bottom: 15px; font-size: 16px;"">
                            <strong>Action details:</strong> {safeActionDescription}
                        </p>
                        <p style=""margin-bottom: 15px; font-size: 16px;"">
                            To proceed, please click the button below to complete a quick face verification. This ensures that only you can authorize this action.
                        </p>
                        
                        <div class=""button-container"" style=""text-align: center; margin: 25px 0;"">
                            <!-- The Button -->
                            <a href=""{HttpUtility.HtmlAttributeEncode(verificationUrl)}"" target=""_blank"" class=""button"" style=""background-color: #007bff; color: #ffffff !important; padding: 12px 25px; text-decoration: none !important; border-radius: 5px; font-size: 16px; font-weight: bold; display: inline-block; border: none; cursor: pointer;"">
                                Verify My Identity
                            </a>
                        </div>

                        <p style=""margin-bottom: 15px; font-size: 16px;"">If you did not request this action or if you believe this is suspicious, please ignore this email or contact our support team immediately at <a href=""mailto:support@kleardoc.com"" style=""color: #007bff; text-decoration: none;"">support@kleardoc.com</a>.</p>
                        <p style=""margin-bottom: 15px; font-size: 16px;"">The verification link is valid for a limited time.</p> 
                        <p style=""margin-bottom: 15px; font-size: 16px;"">Thank you,<br>The {CompanyName} Team</p>
                    </div>

                    <!-- Footer -->
                    <div class=""email-footer"" style=""background-color: #f4f7f6; padding: 20px 30px; text-align: center; font-size: 12px; color: #777777; border-top: 1px solid #dddddd;"">
                        <p style=""margin: 5px 0;"">© {DateTime.Now.Year} {CompanyName}. All rights reserved.</p>
                        <p style=""margin: 5px 0;"">{HttpUtility.HtmlEncode(CompanyAddress)}</p>
                        <p style=""margin: 5px 0;"">
                            <a href=""{HttpUtility.HtmlAttributeEncode(CompanyWebsiteUrl)}"" target=""_blank"" style=""color: #007bff; text-decoration: none;"">Visit our website</a> | 
                            <a href=""{HttpUtility.HtmlAttributeEncode(CompanyWebsiteUrl)}/privacy"" target=""_blank"" style=""color: #007bff; text-decoration: none;"">Privacy Policy</a>
                        </p>
                    </div>
                </div>
            </td>
        </tr>
    </table>
</body>
</html>
";
        return htmlBody;
    }

    public static string GeneratePlainTextVerificationRequestEmail(
        string recipientName,
        string kdid,
        string requestingService,
        string actionDescription,
        string verificationToken // Optional
    )
    {
        // Basic validation
        if (string.IsNullOrWhiteSpace(recipientName)) throw new ArgumentNullException(nameof(recipientName));
        // ... (add other validations as in HTML version)

        string verificationUrl = $"{VerificationPageBaseUrl}/{Uri.EscapeDataString(kdid)}?service={Uri.EscapeDataString(requestingService)}";
        if (!string.IsNullOrWhiteSpace(verificationToken))
        {
            verificationUrl += $"&token={Uri.EscapeDataString(verificationToken)}";
        }

        return $@"
Hello {recipientName},

Action Required: Verify Your Identity with {CompanyName}

The service ""{requestingService}"" has requested an action that requires you to confirm your identity using your {CompanyName} ID ({kdid}).

Action details: {actionDescription}

To proceed, please complete a quick face verification. This ensures that only you can authorize this action.
Please visit the following link to verify:
{verificationUrl}

If you did not request this action or if you believe this is suspicious, please ignore this email or contact our support team immediately at support@kleardoc.com.

The verification link is valid for a limited time.

Thank you,
The {CompanyName} Team

---
© {DateTime.Now.Year} {CompanyName}. All rights reserved.
{CompanyAddress}
Visit our website: {CompanyWebsiteUrl}
Privacy Policy: {CompanyWebsiteUrl}/privacy
";
    }


    // Example of how you might send the email using System.Net.Mail
    // You would typically use a more robust email sending service/library in production.
    public static void SendEmail(
        string toEmail,
        string subject,
        string htmlBody,
        string textBody
    // SmtpClient smtpClient // Configured SmtpClient instance passed in
    )
    {
        // Basic email validation
        try
        {
            var _ = new MailAddress(toEmail);
        }
        catch (FormatException)
        {
            throw new ArgumentException("Invalid 'toEmail' format.", nameof(toEmail));
        }

        // using (var mailMessage = new MailMessage())
        // {
        //     mailMessage.From = new MailAddress("noreply@kleardoc.com", CompanyName); // Replace with your verified sender
        //     mailMessage.To.Add(toEmail);
        //     mailMessage.Subject = subject;
        //     mailMessage.Body = textBody; // Set plain text body first
        //     mailMessage.IsBodyHtml = false;

        //     // Add HTML view
        //     AlternateView htmlView = AlternateView.CreateAlternateViewFromString(htmlBody, null, "text/html");
        //     mailMessage.AlternateViews.Add(htmlView);

        //     // try
        //     // {
        //     //    smtpClient.Send(mailMessage);
        //     // }
        //     // catch (Exception ex)
        //     // {
        //     //    Console.WriteLine($"Error sending email: {ex.ToString()}");
        //     //    // Log error appropriately
        //     //    throw; // Re-throw or handle
        //     // }
        // }
        Console.WriteLine($"---- SENDING EMAIL TO: {toEmail} ----");
        Console.WriteLine($"Subject: {subject}");
        Console.WriteLine("---- HTML BODY ----");
        Console.WriteLine(htmlBody);
        Console.WriteLine("---- TEXT BODY ----");
        Console.WriteLine(textBody);
        Console.WriteLine("---- END EMAIL ----");
    }
}