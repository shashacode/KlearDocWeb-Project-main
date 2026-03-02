using System;
using System.Web; // For HttpUtility.HtmlEncode

namespace Core.Helpers
{
    public class AuthEmailTemplates
    {
        // --- Configuration ---
        private const string APP_NAME = "TestmeQA AI";
        private const string APP_URL = "https://www.testmeqa.com"; // Your main website URL
        private const string APP_LOGO_URL = "https://res.cloudinary.com/richkazz/image/upload/v1748196227/app-icon_hp4zdb.jpg"; // Stable URL
        private const string SUPPORT_EMAIL = "support@testmeqa.com";
        private const string COMPANY_ADDRESS = "123 AI Street, Innovation City, World"; // Optional, but adds legitimacy

        // --- Base HTML Structure ---
        private static string GetBaseTemplate(string title, string preheader, string contentBody, string footerReasonText = null)
        {
            // Preheader text is hidden in the email client's preview but read by spam filters.
            // Keep it short and relevant to the email's content.
            string safeTitle = HttpUtility.HtmlEncode(title);
            string safePreheader = HttpUtility.HtmlEncode(preheader);

            return $@"
<!DOCTYPE html>
<html lang=""en"">
<head>
    <meta charset=""UTF-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
    <meta http-equiv=""X-UA-Compatible"" content=""IE=edge"">
    <title>{safeTitle}</title>
    <style>
        body {{
            font-family: Arial, 'Helvetica Neue', Helvetica, sans-serif;
            line-height: 1.6;
            color: #333333;
            margin: 0 !important;
            padding: 0 !important;
            width: 100% !important;
            -webkit-text-size-adjust: 100%;
            -ms-text-size-adjust: 100%;
            background-color: #f4f4f4;
        }}
        .email-container {{
            max-width: 600px;
            margin: 0 auto;
            background-color: #ffffff;
        }}
        .header {{
            background-color: #0F172A; /* Dark Blue-Gray */
            padding: 20px;
            text-align: center;
        }}
        .logo {{
            max-width: 70px;
            height: auto;
            margin-bottom: 10px;
        }}
        .app-name {{
            font-size: 24px;
            font-weight: bold;
            color: #ffffff;
            margin: 0;
        }}
        .content {{
            padding: 20px 30px;
            color: #333333;
        }}
        .content h2 {{
            color: #1E3A8A; /* Dark Blue */
            margin-top: 0;
        }}
        .button-container {{
             text-align: center;
             margin: 25px 0;
        }}
        .button {{
            display: inline-block;
            background-color: #2563EB; /* Blue */
            color: #ffffff !important; /* Important for link styling */
            padding: 12px 25px;
            text-decoration: none !important; /* Important for link styling */
            border-radius: 5px;
            font-weight: bold;
            font-size: 16px;
            border: none;
            cursor: pointer;
        }}
        .button:hover {{
            background-color: #1D4ED8; /* Darker Blue */
        }}
        .code-box {{
            background-color: #e9ecef;
            border: 1px solid #ced4da;
            border-radius: 5px;
            padding: 15px;
            text-align: center;
            margin: 20px 0;
        }}
        .verification-code {{
            font-size: 28px;
            font-weight: bold;
            color: #1E3A8A; /* Dark Blue */
            letter-spacing: 3px;
            font-family: 'Courier New', Courier, monospace;
        }}
        .footer {{
            background-color: #E2E8F0; /* Light Gray-Blue */
            padding: 20px;
            text-align: center;
            font-size: 12px;
            color: #4A5568; /* Gray */
        }}
        .footer a {{
            color: #2563EB; /* Blue */
            text-decoration: none;
        }}
        .footer a:hover {{
            text-decoration: underline;
        }}
        .warning, .success, .info {{
            border-left-width: 4px;
            border-left-style: solid;
            padding: 12px;
            margin: 20px 0;
            border-radius: 4px;
        }}
        .warning {{
            border-left-color: #F59E0B; /* Amber */
            background-color: #FFFBEB;
            color: #B45309;
        }}
        .success {{
            border-left-color: #10B981; /* Emerald */
            background-color: #F0FDF4;
            color: #047857;
        }}
        .info {{
            border-left-color: #3B82F6; /* Blue */
            background-color: #EFF6FF;
            color: #1E40AF;
        }}
        .hidden-preheader {{
            display: none !important;
            visibility: hidden;
            opacity: 0;
            color: transparent;
            height: 0;
            width: 0;
            font-size: 1px;
            line-height: 1px;
            mso-hide: all; /* For Outlook */
        }}

        /* Responsive adjustments */
        @media screen and (max-width: 600px) {{
            .content {{ padding: 20px 15px; }}
        }}
    </style>
</head>
<body>
    <div class=""hidden-preheader"">{safePreheader}</div>
    <table role=""presentation"" border=""0"" cellpadding=""0"" cellspacing=""0"" width=""100%"" style=""background-color: #f4f4f4;"">
        <tr>
            <td>
                <div class=""email-container"">
                    <!-- Header -->
                    <div class=""header"">
                        <img src=""{APP_LOGO_URL}"" alt=""{HttpUtility.HtmlEncode(APP_NAME)} Logo"" class=""logo"">
                        <h1 class=""app-name"">{HttpUtility.HtmlEncode(APP_NAME)}</h1>
                    </div>

                    <!-- Content -->
                    <div class=""content"">
                        {contentBody}
                    </div>

                    <!-- Footer -->
                    <div class=""footer"">
                        {(string.IsNullOrEmpty(footerReasonText) ? "" : $"<p>{HttpUtility.HtmlEncode(footerReasonText)}</p>")}
                        <p>
                            Need help? Contact us at <a href=""mailto:{SUPPORT_EMAIL}"">{SUPPORT_EMAIL}</a><br>
                            © {DateTime.Now.Year} {HttpUtility.HtmlEncode(APP_NAME)}. All rights reserved.<br>
                            {HttpUtility.HtmlEncode(COMPANY_ADDRESS)}<br>
                            <a href=""{APP_URL}/privacy-policy"" target=""_blank"">Privacy Policy</a> | <a href=""{APP_URL}/terms-of-service"" target=""_blank"">Terms of Service</a>
                        </p>
                    </div>
                </div>
            </td>
        </tr>
    </table>
</body>
</html>";
        }

        // --- Specific Email Templates ---

        public static string GetWelcomeEmail(string userName, string confirmationUrl)
        {
            string safeUserName = HttpUtility.HtmlEncode(userName);
            var content = $@"
                <h2>Welcome to {HttpUtility.HtmlEncode(APP_NAME)}, {safeUserName}!</h2>
                <p>Thank you for joining our AI-powered QA community! We're excited to help you on your quality assurance journey.</p>
                
                <div class=""info"">
                    <strong>You're almost ready to get started!</strong><br>
                    Please confirm your email address to activate your account and unlock all features.
                </div>

                <div class=""button-container"">
                    <a href=""{confirmationUrl}"" class=""button"">Confirm Email Address</a>
                </div>

                <p><strong>What's Next?</strong></p>
                <ul>
                    <li>Explore AI-driven test scenario generation.</li>
                    <li>Practice with realistic interview simulations.</li>
                    <li>Improve your technical English communication.</li>
                </ul>

                <div class=""warning"">
                    This confirmation link is valid for 24 hours.
                </div>
                <p style=""font-size: 0.9em; color: #555;"">If the button above doesn't work, copy and paste this link into your browser:<br>{confirmationUrl}</p>";

            return GetBaseTemplate($"Welcome to {APP_NAME}!",
                                   $"Confirm your email for {APP_NAME} to get started.",
                                   content,
                                   $"You received this email because you signed up for an account on {APP_NAME}.");
        }

        public static string GetEmailConfirmationEmail(string userName, string confirmationUrl)
        {
            string safeUserName = HttpUtility.HtmlEncode(userName);
            var content = $@"
                <h2>Confirm Your Email Address</h2>
                <p>Hi {safeUserName},</p>
                <p>Please confirm your email address to complete your {HttpUtility.HtmlEncode(APP_NAME)} account setup or to verify a recent change.</p>

                <div class=""button-container"">
                    <a href=""{confirmationUrl}"" class=""button"">Confirm Email Address</a>
                </div>

                <div class=""warning"">
                    If you didn't create an account or request this confirmation with {HttpUtility.HtmlEncode(APP_NAME)}, please ignore this email. This link is valid for 24 hours.
                </div>
                <p style=""font-size: 0.9em; color: #555;"">If the button above doesn't work, copy and paste this link into your browser:<br>{confirmationUrl}</p>";

            return GetBaseTemplate("Confirm Your Email for " + APP_NAME,
                                   "Action required: Confirm your email address.",
                                   content,
                                   $"You received this email to confirm an action on your {APP_NAME} account.");
        }

        public static string GetEmailVerificationCodeEmail(string userName, string verificationCode)
        {
            string safeUserName = HttpUtility.HtmlEncode(userName);
            string safeVerificationCode = HttpUtility.HtmlEncode(verificationCode);
            var content = $@"
                <h2>Your Verification Code</h2>
                <p>Hi {safeUserName},</p>
                <p>Use the following verification code to confirm your action on {HttpUtility.HtmlEncode(APP_NAME)}:</p>

                <div class=""code-box"">
                    <div class=""verification-code"">{safeVerificationCode}</div>
                </div>

                <div class=""warning"">
                    This code expires in 10 minutes. Do not share this code with anyone.
                </div>
                <p>If you didn't request this code, please ignore this email or contact support if you have concerns.</p>";

            return GetBaseTemplate("Your " + APP_NAME + " Verification Code",
                                   $"Your verification code is {safeVerificationCode}.",
                                   content,
                                   $"You received this email because a verification code was requested for your {APP_NAME} account.");
        }

        public static string GetPasswordResetEmail(string userName, string resetUrl)
        {
            string safeUserName = HttpUtility.HtmlEncode(userName);
            var content = $@"
                <h2>Reset Your Password</h2>
                <p>Hi {safeUserName},</p>
                <p>We received a request to reset your {HttpUtility.HtmlEncode(APP_NAME)} password. Click the button below to set a new password:</p>

                <div class=""button-container"">
                    <a href=""{resetUrl}"" class=""button"">Reset Password</a>
                </div>

                <div class=""warning"">
                    This link expires in 1 hour. If you didn't request this password reset, please ignore this email. Your current password will remain unchanged.
                </div>
                <p style=""font-size: 0.9em; color: #555;"">If the button above doesn't work, copy and paste this link into your browser:<br>{resetUrl}</p>";

            return GetBaseTemplate("Password Reset Request for " + APP_NAME,
                                   "Reset your password for " + APP_NAME + ".",
                                   content,
                                   $"You received this email because a password reset was requested for your {APP_NAME} account.");
        }

        public static string GetPasswordResetConfirmationEmail(string userName)
        {
            string safeUserName = HttpUtility.HtmlEncode(userName);
            var content = $@"
                <h2>Password Successfully Reset</h2>
                <p>Hi {safeUserName},</p>
                
                <div class=""success"">
                    Your password for {HttpUtility.HtmlEncode(APP_NAME)} has been successfully reset.
                </div>

                <p>You can now sign in to your account with your new password.</p>
                <div class=""button-container"">
                    <a href=""{APP_URL}/login"" class=""button"">Sign In to Your Account</a>
                </div>

                <div class=""warning"">
                    If you did not make this change, please contact our support team immediately at <a href=""mailto:{SUPPORT_EMAIL}"">{SUPPORT_EMAIL}</a>.
                </div>";

            return GetBaseTemplate("Password Reset Successful for " + APP_NAME,
                                   "Your " + APP_NAME + " password has been changed.",
                                   content,
                                   $"You received this email to confirm that your {APP_NAME} password was reset.");
        }

        // Simplified Login Notification
        public static string GetLoginNotificationEmail(string userName, string deviceInfo, string location, DateTime loginTime)
        {
            string safeUserName = HttpUtility.HtmlEncode(userName);
            var content = $@"
                <h2>New Sign-In Detected</h2>
                <p>Hi {safeUserName},</p>
                <p>We detected a sign-in to your {HttpUtility.HtmlEncode(APP_NAME)} account with the following details:</p>

                <div class=""info"" style=""padding: 15px; background-color: #f8f9fa; border-left: 4px solid #adb5bd;"">
                    <strong>Time:</strong> {loginTime:MMM dd, yyyy 'at' h:mm tt UTC}<br>
                    <strong>Device:</strong> {HttpUtility.HtmlEncode(deviceInfo ?? "Unknown device")}<br>
                    <strong>Approximate Location:</strong> {HttpUtility.HtmlEncode(location ?? "Unknown location")}
                </div>

                <p><strong>If this was you,</strong> you can safely ignore this email.</p>
                <p><strong>If this wasn't you,</strong> please secure your account immediately by resetting your password. You can do this by visiting our website and clicking ""Forgot Password"" on the login page. Also, consider enabling two-factor authentication if available.</p>
                
                <div class=""warning"">
                    For your security, never share your password or verification codes.
                </div>";

            return GetBaseTemplate("New Sign-In to " + APP_NAME,
                                   "A new sign-in to your " + APP_NAME + " account was detected.",
                                   content,
                                   $"You received this email as a security notification for your {APP_NAME} account.");
        }


        // --- Add other templates (AccountSecurityAlert, TwoFactorSetup, etc.) here, following the simplified structure. ---
        // For brevity, I'll omit repeating all of them, but apply the same simplification principles:
        // - Clear H2 title
        // - Concise paragraph text
        // - Use .info, .success, or .warning boxes appropriately
        // - Clear button for CTA
        // - Plain text link fallback
        // - Relevant preheader and footer reason text

        public static string GetAccountDeletionConfirmationEmail(string userName, string confirmationUrl)
        {
            string safeUserName = HttpUtility.HtmlEncode(userName);
            var content = $@"
                <h2>Confirm Account Deletion</h2>
                <p>Hi {safeUserName},</p>
                <p>We received a request to delete your {HttpUtility.HtmlEncode(APP_NAME)} account. This action is permanent and cannot be undone.</p>

                <div class=""warning"">
                    <strong>Important: If you proceed, all your data, projects, and history associated with this account will be permanently deleted. This action cannot be reversed.</strong>
                </div>

                <p>To confirm that you wish to permanently delete your account, click the button below:</p>
                <div class=""button-container"">
                    <a href=""{confirmationUrl}"" class=""button"" style=""background-color: #DC2626;"">Confirm Account Deletion</a>
                </div>
                 <p style=""font-size: 0.9em; color: #555;"">If the button above doesn't work, copy and paste this link into your browser:<br>{confirmationUrl}</p>

                <div class=""info"">
                    <strong>If you did not request this or have changed your mind,</strong> simply ignore this email. Your account will remain active. This confirmation link is valid for 24 hours.
                </div>";

            return GetBaseTemplate("Confirm Account Deletion for " + APP_NAME,
                                   "Action required: Confirm deletion of your " + APP_NAME + " account.",
                                   content,
                                   $"You received this email because an account deletion was requested for {APP_NAME}.");
        }
    }

    // (EmailTemplateData and EmailTemplateType remain the same)
    // Helper class for email template data
    public class EmailTemplateData
    {
        public string UserName { get; set; }
        public string Email { get; set; } // Often useful for display or logging
        public string ConfirmationUrl { get; set; }
        public string VerificationCode { get; set; }
        public string ResetUrl { get; set; }
        public string DeviceInfo { get; set; }
        public string Location { get; set; }
        public DateTime LoginTime { get; set; }
        public string Reason { get; set; } // For security alerts, etc.
        public string NewEmail { get; set; } // For email change
        public string UnlockUrl { get; set; } // For account lock
        public string SetupUrl { get; set; } // For 2FA
    }

    // Email template types enum
    public enum EmailTemplateType
    {
        Welcome,
        EmailConfirmation, // General purpose confirmation
        EmailVerificationCode,
        PasswordReset,
        PasswordResetConfirmation,
        AccountSecurityAlert, // You'll need to define this template
        TwoFactorSetup, // You'll need to define this template
        LoginNotification,
        AccountDeletionConfirmation,
        EmailChangeConfirmation // You'll need to define this template
    }

    // Main email service class (remains the same)
    public class AuthEmailService
    {
        public static string GenerateEmail(EmailTemplateType templateType, EmailTemplateData data)
        {
            return templateType switch
            {
                EmailTemplateType.Welcome => AuthEmailTemplates.GetWelcomeEmail(data.UserName, data.ConfirmationUrl),
                EmailTemplateType.EmailConfirmation => AuthEmailTemplates.GetEmailConfirmationEmail(data.UserName, data.ConfirmationUrl),
                EmailTemplateType.EmailVerificationCode => AuthEmailTemplates.GetEmailVerificationCodeEmail(data.UserName, data.VerificationCode),
                EmailTemplateType.PasswordReset => AuthEmailTemplates.GetPasswordResetEmail(data.UserName, data.ResetUrl),
                EmailTemplateType.PasswordResetConfirmation => AuthEmailTemplates.GetPasswordResetConfirmationEmail(data.UserName),
                // Add cases for AccountSecurityAlert, TwoFactorSetup, EmailChangeConfirmation once templates are defined
                // Example: EmailTemplateType.AccountSecurityAlert => AuthEmailTemplates.GetAccountSecurityAlertEmail(data.UserName, data.UnlockUrl, data.Reason),
                EmailTemplateType.LoginNotification => AuthEmailTemplates.GetLoginNotificationEmail(data.UserName, data.DeviceInfo, data.Location, data.LoginTime),
                EmailTemplateType.AccountDeletionConfirmation => AuthEmailTemplates.GetAccountDeletionConfirmationEmail(data.UserName, data.ConfirmationUrl),
                // Example: EmailTemplateType.EmailChangeConfirmation => AuthEmailTemplates.GetEmailChangeConfirmationEmail(data.UserName, data.NewEmail, data.ConfirmationUrl),
                _ => throw new ArgumentException($"Invalid email template type or template not yet implemented: {templateType}")
            };
        }
    }
}