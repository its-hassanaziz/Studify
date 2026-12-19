using System.Net;
using System.Text;
using Microsoft.Extensions.Options;
using Studify.Common;
using Studify.Common.Settings;
using Studify.Models;
using Studify.Services.Interfaces;

namespace Studify.Services;

public class EmailTemplateService : IEmailTemplateService
{
    private const string LiveFallbackUrl = "https://studifyapp.runasp.net";
    private readonly IOptionsMonitor<EmailSettings> _settingsMonitor;

    public EmailTemplateService(IOptionsMonitor<EmailSettings> settingsMonitor)
    {
        _settingsMonitor = settingsMonitor;
    }

    private string BaseUrl
    {
        get
        {
            var configured = _settingsMonitor.CurrentValue.AppBaseUrl?.Trim().TrimEnd('/');
            return string.IsNullOrWhiteSpace(configured) ? LiveFallbackUrl : configured;
        }
    }

    private string AssetBaseUrl =>
        BaseUrl.Contains("localhost", StringComparison.OrdinalIgnoreCase) ||
        BaseUrl.Contains("127.0.0.1", StringComparison.OrdinalIgnoreCase)
            ? LiveFallbackUrl
            : BaseUrl;

    public string Welcome(User user)
    {
        var fullName = WebUtility.HtmlEncode(user.FullName);
        var firstName = WebUtility.HtmlEncode(GetFirstName(user.FullName));
        var browseUrl = $"{BaseUrl}/scholarships";
        var dashboardUrl = $"{BaseUrl}/student-dashboard";

        var body = $"""
            <p style="margin:0 0 14px 0;font-size:15px;line-height:1.65;color:#273b33;">
                Hi <strong>{fullName}</strong>, your Studify student account is now active. You have full access to verified international scholarships, deadline tracking, and tailored funding alerts.
            </p>

            <table role="presentation" cellpadding="0" cellspacing="0" width="100%" style="margin:18px 0 22px 0;border:1px solid #e4dccd;border-top:3px solid #df8618;border-radius:10px;background-color:#fcfbf8;border-collapse:separate;">
                <tr>
                    <td style="padding:16px 20px;border-bottom:1px solid #ede7db;">
                        <table role="presentation" cellpadding="0" cellspacing="0" width="100%">
                            <tr>
                                <td width="34" valign="top" style="font-size:13px;font-weight:800;color:#df8618;padding-top:2px;">01</td>
                                <td valign="top">
                                    <div style="font-size:14px;font-weight:700;color:#113227;margin-bottom:2px;">Filter &amp; Discover Awards</div>
                                    <div style="font-size:13px;line-height:1.5;color:#52665f;">Browse verified scholarships by destination country, degree level, field of study, funding coverage, and language test.</div>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td style="padding:16px 20px;border-bottom:1px solid #ede7db;">
                        <table role="presentation" cellpadding="0" cellspacing="0" width="100%">
                            <tr>
                                <td width="34" valign="top" style="font-size:13px;font-weight:800;color:#df8618;padding-top:2px;">02</td>
                                <td valign="top">
                                    <div style="font-size:14px;font-weight:700;color:#113227;margin-bottom:2px;">Bookmark &amp; Subscribe to Updates</div>
                                    <div style="font-size:13px;line-height:1.5;color:#52665f;">Keep private checklist notes and click <em>Get Scholarship Updates</em> for 7, 3, and 1-day deadline reminders.</div>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td style="padding:16px 20px;">
                        <table role="presentation" cellpadding="0" cellspacing="0" width="100%">
                            <tr>
                                <td width="34" valign="top" style="font-size:13px;font-weight:800;color:#df8618;padding-top:2px;">03</td>
                                <td valign="top">
                                    <div style="font-size:14px;font-weight:700;color:#113227;margin-bottom:2px;">Tailor New-Award Alert Rules</div>
                                    <div style="font-size:13px;line-height:1.5;color:#52665f;">Customize matching criteria in your Student Dashboard to get notified whenever relevant new scholarships launch.</div>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>

            {RenderActionRow(
                ("Explore Scholarships", browseUrl, true),
                ("Open Student Dashboard", dashboardUrl, false))}
            """;

        return RenderLayout(
            preheader: "Your Studify student account is active — start discovering verified scholarships.",
            eyebrow: "Account Activated",
            headline: $"Welcome to {AppConstants.AppName}, {firstName}",
            badgeText: "Student Portal",
            contentHtml: body);
    }

    public string SubscriptionConfirmed(User user, Scholarship scholarship)
    {
        var name = WebUtility.HtmlEncode(user.FullName);
        var title = WebUtility.HtmlEncode(scholarship.Title);
        var scholarshipUrl = $"{BaseUrl}/scholarships/{scholarship.Id}";
        var manageUrl = $"{BaseUrl}/student-dashboard?tab=subscriptions";

        var ledger = RenderFactTable(
            ("Award", scholarship.Title),
            ("Institution", scholarship.UniversityName),
            ("Destination", scholarship.Country),
            ("Degree &amp; Funding", $"{scholarship.DegreeLevel} • {scholarship.ScholarshipType}"),
            ("Deadline", $"{scholarship.Deadline:dd MMM yyyy}"));

        var body = $"""
            <p style="margin:0 0 14px 0;font-size:15px;line-height:1.65;color:#273b33;">
                Hi <strong>{name}</strong>, you are now subscribed to automated deadline reminders (7, 3, and 1 day before closing) and official curator announcements for this scholarship.
            </p>

            {ledger}

            {RenderActionRow(
                ("View Scholarship Details", scholarshipUrl, true),
                ("Manage Subscriptions", manageUrl, false))}
            """;

        return RenderLayout(
            preheader: $"Tracking active for {scholarship.Title} (Deadline: {scholarship.Deadline:dd MMM yyyy}).",
            eyebrow: "Subscription Confirmed",
            headline: title,
            badgeText: "Alerts Active",
            contentHtml: body);
    }

    public string DeadlineReminder(User user, Scholarship scholarship, int daysLeft)
    {
        var name = WebUtility.HtmlEncode(user.FullName);
        var title = WebUtility.HtmlEncode(scholarship.Title);
        var scholarshipUrl = $"{BaseUrl}/scholarships/{scholarship.Id}";
        var safeOfficialUrl = SanitizeHttpUrl(scholarship.OfficialLink) ?? scholarshipUrl;
        var dayText = daysLeft <= 1 ? "1 day remaining" : $"{daysLeft} days remaining";

        var countdownBox = $"""
            <table role="presentation" cellpadding="0" cellspacing="0" width="100%" style="margin:14px 0 18px 0;background-color:#fef6e7;border:1px solid #f0d2a0;border-left:4px solid #df8618;border-radius:10px;">
                <tr>
                    <td style="padding:14px 18px;">
                        <div style="font-size:11px;font-weight:800;letter-spacing:0.8px;text-transform:uppercase;color:#a85b04;margin-bottom:4px;">Application Window Closing Soon</div>
                        <div style="font-size:20px;font-weight:800;color:#113227;">{dayText} &mdash; Closes {scholarship.Deadline:dd MMM yyyy 'at' HH:mm 'UTC'}</div>
                    </td>
                </tr>
            </table>
            """;

        var ledger = RenderFactTable(
            ("Institution", scholarship.UniversityName),
            ("Destination", scholarship.Country),
            ("Degree &amp; Funding", $"{scholarship.DegreeLevel} • {scholarship.ScholarshipType}"),
            ("Official Deadline", $"{scholarship.Deadline:dd MMM yyyy, HH:mm} UTC"));

        var body = $"""
            <p style="margin:0 0 12px 0;font-size:15px;line-height:1.65;color:#273b33;">
                Hi <strong>{name}</strong>, this is an automated reminder that applications for <strong>{title}</strong> are closing shortly. Make sure all required documents are uploaded before the cutoff.
            </p>

            {countdownBox}
            {ledger}

            {RenderActionRow(
                ("Apply on Official Portal", safeOfficialUrl, true),
                ("Review on Studify", scholarshipUrl, false))}
            """;

        return RenderLayout(
            preheader: $"{dayText} to apply for {scholarship.Title}.",
            eyebrow: daysLeft <= 1 ? "Final Day Reminder" : "Deadline Reminder",
            headline: title,
            badgeText: daysLeft <= 1 ? "Closing Tomorrow" : $"{daysLeft} Days Left",
            contentHtml: body);
    }

    public string ScholarshipUpdate(User user, Scholarship scholarship, ScholarshipUpdate update)
    {
        var name = WebUtility.HtmlEncode(user.FullName);
        var title = WebUtility.HtmlEncode(scholarship.Title);
        var updateTitle = WebUtility.HtmlEncode(update.Title);
        var updateMsg = WebUtility.HtmlEncode(update.Message);
        var updateType = WebUtility.HtmlEncode(update.UpdateType);
        var scholarshipUrl = $"{BaseUrl}/scholarships/{scholarship.Id}";

        var announcementCard = $"""
            <table role="presentation" cellpadding="0" cellspacing="0" width="100%" style="margin:16px 0 20px 0;background-color:#fcfbf8;border:1px solid #e4dccd;border-left:4px solid #113227;border-radius:10px;">
                <tr>
                    <td style="padding:18px 20px;">
                        <div style="display:inline-block;padding:3px 10px;border-radius:999px;background-color:#fef3df;color:#9a5506;font-size:11px;font-weight:800;letter-spacing:0.6px;text-transform:uppercase;margin-bottom:8px;">
                            {updateType}
                        </div>
                        <div style="font-size:17px;font-weight:800;color:#113227;margin-bottom:8px;">{updateTitle}</div>
                        <div style="font-size:14px;line-height:1.65;color:#2c423a;margin-bottom:12px;">{updateMsg}</div>
                        <div style="font-size:13px;color:#52665f;border-top:1px solid #ede7db;padding-top:10px;">
                            <strong>Scholarship:</strong> {title}<br />
                            <strong>Current Deadline:</strong> {scholarship.Deadline:dd MMM yyyy}
                        </div>
                    </td>
                </tr>
            </table>
            """;

        var body = $"""
            <p style="margin:0 0 12px 0;font-size:15px;line-height:1.65;color:#273b33;">
                Hi <strong>{name}</strong>, our curation team published an official update on a scholarship you are following:
            </p>

            {announcementCard}

            {RenderActionRow(
                ("Review Updated Scholarship", scholarshipUrl, true),
                ("View Notification History", $"{BaseUrl}/student-dashboard?tab=notifications", false))}
            """;

        return RenderLayout(
            preheader: $"{update.UpdateType} update for {scholarship.Title}: {update.Title}",
            eyebrow: "Curator Announcement",
            headline: updateTitle,
            badgeText: updateType,
            contentHtml: body);
    }

    public string NewScholarship(User user, Scholarship scholarship)
    {
        var name = WebUtility.HtmlEncode(user.FullName);
        var title = WebUtility.HtmlEncode(scholarship.Title);
        var scholarshipUrl = $"{BaseUrl}/scholarships/{scholarship.Id}";
        var alertsUrl = $"{BaseUrl}/student-dashboard?tab=alerts";

        var ledger = RenderFactTable(
            ("Host University", scholarship.UniversityName),
            ("Country", scholarship.Country),
            ("Degree Level", scholarship.DegreeLevel),
            ("Field of Study", scholarship.FieldOfStudy),
            ("Funding Type", scholarship.ScholarshipType),
            ("Application Deadline", $"{scholarship.Deadline:dd MMM yyyy}"));

        var body = $"""
            <p style="margin:0 0 14px 0;font-size:15px;line-height:1.65;color:#273b33;">
                Hi <strong>{name}</strong>, a newly published scholarship matching your profile or alert rules is now open for applications on {AppConstants.AppName}.
            </p>

            {ledger}

            {RenderActionRow(
                ("View Full Details", scholarshipUrl, true),
                ("Customize Alert Rules", alertsUrl, false))}
            """;

        return RenderLayout(
            preheader: $"New match: {scholarship.Title} ({scholarship.Country}) — due {scholarship.Deadline:dd MMM yyyy}.",
            eyebrow: "New Matching Opportunity",
            headline: title,
            badgeText: scholarship.ScholarshipType,
            contentHtml: body);
    }

    private string RenderLayout(
        string preheader,
        string eyebrow,
        string headline,
        string badgeText,
        string contentHtml)
    {
        var safePreheader = WebUtility.HtmlEncode(preheader);
        var safeEyebrow = WebUtility.HtmlEncode(eyebrow);
        var safeBadge = WebUtility.HtmlEncode(badgeText);
        var logoUrl = $"{AssetBaseUrl}/images/brand/studify-logo.png";
        var iconUrl = $"{AssetBaseUrl}/images/brand/studify-icon.png";

        return $"""
            <!DOCTYPE html>
            <html lang="en">
            <head>
                <meta charset="utf-8" />
                <meta name="viewport" content="width=device-width, initial-scale=1.0" />
                <title>{headline}</title>
            </head>
            <body style="margin:0;padding:0;background-color:#f3efe6;font-family:'Plus Jakarta Sans','Segoe UI',Arial,sans-serif;color:#122620;-webkit-font-smoothing:antialiased;">
                <div style="display:none;max-height:0;overflow:hidden;opacity:0;color:transparent;mso-hide:all;">
                    {safePreheader}
                </div>

                <table role="presentation" cellpadding="0" cellspacing="0" width="100%" style="background-color:#f3efe6;padding:28px 14px;">
                    <tr>
                        <td align="center">
                            <table role="presentation" cellpadding="0" cellspacing="0" width="600" style="max-width:600px;width:100%;background-color:#ffffff;border:1px solid #e2dacb;border-radius:16px;overflow:hidden;">

                                <!-- Clean Studify Navbar Header -->
                                <tr>
                                    <td style="background-color:#ffffff;padding:18px 28px;border-bottom:1px solid #ece5d8;">
                                        <table role="presentation" cellpadding="0" cellspacing="0" width="100%">
                                            <tr>
                                                <td align="left" valign="middle">
                                                    <a href="{BaseUrl}/" style="text-decoration:none;display:inline-block;">
                                                        <img src="{logoUrl}" alt="{AppConstants.AppName}" height="34" style="display:block;height:34px;width:auto;border:0;" />
                                                    </a>
                                                </td>
                                                <td align="right" valign="middle">
                                                    <span style="display:inline-block;padding:5px 12px;border-radius:999px;background-color:#f8f4ec;border:1px solid #e2dacb;color:#113227;font-size:11px;font-weight:700;letter-spacing:0.4px;">
                                                        {safeBadge}
                                                    </span>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>

                                <!-- Deep Forest Editorial Banner -->
                                <tr>
                                    <td style="background-color:#113227;padding:26px 28px;border-bottom:4px solid #df8618;">
                                        <div style="font-size:11px;font-weight:700;letter-spacing:1.4px;text-transform:uppercase;color:#f4c273;margin-bottom:8px;">
                                            {safeEyebrow}
                                        </div>
                                        <h1 style="margin:0;font-size:22px;font-weight:800;line-height:1.28;color:#ffffff;">
                                            {headline}
                                        </h1>
                                    </td>
                                </tr>

                                <!-- Main Body -->
                                <tr>
                                    <td style="padding:28px 28px 26px 28px;background-color:#ffffff;">
                                        {contentHtml}
                                    </td>
                                </tr>

                                <!-- Grounded Studify Footer -->
                                <tr>
                                    <td style="background-color:#fcfbf8;border-top:1px solid #e8e1d4;padding:20px 28px;">
                                        <table role="presentation" cellpadding="0" cellspacing="0" width="100%">
                                            <tr>
                                                <td valign="middle" width="38">
                                                    <img src="{iconUrl}" alt="" width="28" height="28" style="display:block;width:28px;height:28px;border:0;" />
                                                </td>
                                                <td valign="middle">
                                                    <div style="font-size:13px;font-weight:700;color:#113227;">{AppConstants.AppName} &mdash; Verified Global Scholarships</div>
                                                    <div style="font-size:12px;color:#5d6f68;margin-top:2px;">Direct official university links &amp; automated intake reminders</div>
                                                </td>
                                            </tr>
                                        </table>

                                        <div style="margin-top:14px;padding-top:12px;border-top:1px solid #ebe4d7;font-size:12px;line-height:1.7;color:#5d6f68;">
                                            <a href="{BaseUrl}/scholarships" style="color:#113227;font-weight:700;text-decoration:none;">Browse Scholarships</a>
                                            &nbsp;&bull;&nbsp;
                                            <a href="{BaseUrl}/student-dashboard" style="color:#113227;font-weight:700;text-decoration:none;">Student Dashboard</a>
                                            &nbsp;&bull;&nbsp;
                                            <a href="{BaseUrl}/student-dashboard?tab=notifications" style="color:#113227;font-weight:700;text-decoration:none;">Notifications</a>
                                            &nbsp;&bull;&nbsp;
                                            <a href="{BaseUrl}/student-dashboard?tab=alerts" style="color:#113227;font-weight:700;text-decoration:none;">Alert Preferences</a>
                                        </div>
                                    </td>
                                </tr>

                            </table>
                        </td>
                    </tr>
                </table>
            </body>
            </html>
            """;
    }

    private static string RenderFactTable(params (string Label, string Value)[] rows)
    {
        var sb = new StringBuilder();
        sb.Append("""<table role="presentation" cellpadding="0" cellspacing="0" width="100%" style="margin:16px 0 22px 0;background-color:#fcfbf8;border:1px solid #e4dccd;border-top:3px solid #df8618;border-radius:10px;border-collapse:separate;">""");

        for (var i = 0; i < rows.Length; i++)
        {
            var isLast = i == rows.Length - 1;
            var borderStyle = isLast ? "" : "border-bottom:1px solid #ede7db;";
            var safeValue = WebUtility.HtmlEncode(rows[i].Value);

            sb.Append($"""
                <tr>
                    <td width="38%" valign="top" style="padding:11px 16px;{borderStyle}font-size:12px;font-weight:700;text-transform:uppercase;letter-spacing:0.5px;color:#5b6e67;">
                        {rows[i].Label}
                    </td>
                    <td width="62%" valign="top" style="padding:11px 16px;{borderStyle}font-size:14px;font-weight:600;color:#113227;">
                        {safeValue}
                    </td>
                </tr>
                """);
        }

        sb.Append("</table>");
        return sb.ToString();
    }

    private static string RenderActionRow(params (string Label, string Url, bool Primary)[] buttons)
    {
        var sb = new StringBuilder();
        sb.Append("""<table role="presentation" cellpadding="0" cellspacing="0" style="margin-top:6px;"><tr>""");

        for (var i = 0; i < buttons.Length; i++)
        {
            var (label, url, primary) = buttons[i];
            var paddingRight = i < buttons.Length - 1 ? "padding-right:10px;" : "";
            var btnStyle = primary
                ? "display:inline-block;padding:12px 22px;background-color:#113227;color:#ffffff;text-decoration:none;border-radius:999px;font-weight:700;font-size:14px;"
                : "display:inline-block;padding:11px 20px;background-color:#ffffff;color:#113227;border:1.5px solid #d5cbb9;text-decoration:none;border-radius:999px;font-weight:700;font-size:14px;";

            sb.Append($"""
                <td style="{paddingRight}padding-bottom:6px;">
                    <a href="{WebUtility.HtmlEncode(url)}" style="{btnStyle}">{WebUtility.HtmlEncode(label)}</a>
                </td>
                """);
        }

        sb.Append("</tr></table>");
        return sb.ToString();
    }

    private static string GetFirstName(string? fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName)) return "Scholar";
        return fullName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries)[0];
    }

    private static string? SanitizeHttpUrl(string? rawUrl)
    {
        if (string.IsNullOrWhiteSpace(rawUrl)) return null;
        return Uri.TryCreate(rawUrl.Trim(), UriKind.Absolute, out var uri) &&
               (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp)
            ? uri.ToString()
            : null;
    }
}
