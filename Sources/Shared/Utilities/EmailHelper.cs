using System.Text.RegularExpressions;

namespace Shared.Utilities;

public static partial class EmailHelper
{
    [GeneratedRegex(@"[^a-zA-Z0-9._]")]
    private static partial Regex EmailToUsernameRegex();

    public static string EmailToUsername(this string email)
    {
        return EmailToUsernameRegex().Replace("" + email.Split('@')[0], "");
    }

    public static string GenerateVerificationWithLink(string receiptName, string title, string content, string verificationLink, string caution = "")
    {
        string emailTemplate = $@"
            <style>
                body {{
                    font-family: Arial, sans-serif;
                    background-color: #f0f3ff;
                    margin: 0;
                    padding: 0;
                }}
                .container {{
                    width: 100%;
                    max-width: 512px;
                    margin: 0 auto;
                    background-color: #f0f3ff;
                    padding: 20px;
                    border-radius: 16px;
                }}
                .header {{
                    text-align: center;
                    padding-bottom: 16px;
                }}
                .content {{
                    font-size: 16px;
                    line-height: 1.6;
                    color: #344155;
                }}
                .button {{
                    display: inline-block;
                    background-color: #79688e;
                    color: #f0f3ff;
                    padding: 8px 16px;
                    text-align: center;
                    border-radius: 8px;
                    text-decoration: none;
                    margin: 16px 0;
                }}
                .footer {{
                    text-align: center;
                    font-size: 12px;
                    color: #344155;
                    padding-top: 16px;
                }}
            </style>
            <div class='container'>
                <div class='content'>
                    <h1>{title}</h1>
                    <p>{(string.IsNullOrEmpty(receiptName) ? "" : $"Hi {receiptName},")}</p>
                    <p>{content}</p>
                    <a href='{verificationLink}' class='button'>Verify</a>
                    {(string.IsNullOrEmpty(caution) ? "<br/>" : $"<p>{caution}</p>")}
                    <p>Best regards,<br>Lanvender</p>
                </div>
                <div class='footer'>
                    <p>&copy;2025 Lanvender. All rights reserved.</p>
                </div>
            </div>
        ";
        return emailTemplate;
    }

    public static string GenerateVerificationWithCode(string receiptName, string title, string content, string code, string caution = "")
    {
        string emailTemplate = $@"
            <style>
                body {{
                    font-family: Arial, sans-serif;
                    background-color: #f0f3ff;
                    margin: 0;
                    padding: 0;
                }}
                .container {{
                    width: 100%;
                    max-width: 512px;
                    margin: 0 auto;
                    background-color: #f0f3ff;
                    padding: 20px;
                    border-radius: 16px;
                }}
                .header {{
                    text-align: center;
                    padding-bottom: 16px;
                }}
                .content {{
                    font-size: 16px;
                    line-height: 1.6;
                    color: #344155;
                }}
                .code {{
                    font-size: 32px;
                    background-color: #79688e;
                    color: #f0f3ff;
                    padding: 8px 16px;
                    text-align: center;
                    border-radius: 8px;
                    margin: 24px 0;
                }}
                .footer {{
                    text-align: center;
                    font-size: 12px;
                    color: #344155;
                    padding-top: 16px;
                }}
            </style>
            <div class='container'>
                <div class='content'>
                    <h1>{title}</h1>
                    <p>{(string.IsNullOrEmpty(receiptName) ? "" : $"Hi {receiptName},")}</p>
                    <p>{content}</p>
                    <code class='code'>{code}</code>
                    {(string.IsNullOrEmpty(caution) ? "<br/>" : $"<p>{caution}</p>")}
                    <p>Best regards,<br>Lanvender</p>
                </div>
                <div class='footer'>
                    <p>&copy;2025 Lanvender. All rights reserved.</p>
                </div>
            </div>
        ";
        return emailTemplate;
    }
}
