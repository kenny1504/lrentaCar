using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;
using LRentACar.Core;

namespace LRentACar.Infrastructure;

internal static class ReservationEmailTemplate
{
    // Email clients cannot consume the site's Tailwind sheet. These inline fallbacks
    // mirror its approved ink/brand/surface/soft/line/muted tokens (see DESIGN.md).
    private const string Font = "font-family:'Public Sans','Segoe UI',Arial,sans-serif;";
    private const string Cell = Font + "font-size:16px;line-height:24px;word-wrap:break-word;overflow-wrap:anywhere;";

    public static string Render(ReservationEmailContent content, BusinessSettings business, Uri publicBaseUri)
    {
        var language = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "en" ? "en" : "es";
        var logo = Uri.TryCreate(business.LogoPath, UriKind.Absolute, out var configuredLogo)
            && configuredLogo.Scheme == Uri.UriSchemeHttps && configuredLogo.UserInfo.Length == 0
            ? configuredLogo.AbsoluteUri : new Uri(publicBaseUri, "/images/logo.png").AbsoluteUri;
        var details = Rows(content.Details, false);
        var pricing = Rows(content.Pricing, true);
        var notices = string.Concat(content.Notices.Select(notice =>
            $"<p style=\"margin:12px 0 0;{Cell}font-size:14px;line-height:21px;color:#4f5963;\">{Encode(notice)}</p>"));
        var reviewUrl = Encode(content.ReviewUrl);
        return $$"""
            <!doctype html>
            <html lang="{{language}}" xmlns="http://www.w3.org/1999/xhtml" xmlns:o="urn:schemas-microsoft-com:office:office">
            <head>
              <meta charset="utf-8">
              <meta name="viewport" content="width=device-width, initial-scale=1">
              <meta name="x-apple-disable-message-reformatting">
              <meta name="color-scheme" content="light">
              <meta name="supported-color-schemes" content="light">
              <title>{{Encode(content.Subject)}}</title>
              <!--[if mso]><noscript><xml><o:OfficeDocumentSettings><o:PixelsPerInch>96</o:PixelsPerInch></o:OfficeDocumentSettings></xml></noscript><![endif]-->
              <style>
                body,table,td,a { -webkit-text-size-adjust:100%; -ms-text-size-adjust:100%; }
                table,td { mso-table-lspace:0; mso-table-rspace:0; }
                a:focus-visible { outline:2px solid #151515; outline-offset:4px; }
                @media only screen and (max-width:480px) {
                  .outer-pad { padding:12px 8px !important; }
                  .content-pad { padding-left:20px !important; padding-right:20px !important; }
                  .field-label,.field-value,.price-label,.price-value { display:block !important; width:auto !important; text-align:left !important; }
                  .field-label,.price-label { padding-bottom:2px !important; border-bottom:0 !important; }
                  .field-value,.price-value { padding-top:0 !important; }
                  .heading { font-size:24px !important; line-height:30px !important; }
                  .review-button { display:block !important; padding-left:12px !important; padding-right:12px !important; }
                }
              </style>
            </head>
            <body style="margin:0;padding:0;background-color:#f3f5f6;color:#151515;{{Font}}">
              <div style="display:none;font-size:1px;line-height:1px;max-height:0;max-width:0;opacity:0;overflow:hidden;mso-hide:all;">{{Encode(content.Subject)}}</div>
              <table role="presentation" width="100%" border="0" cellpadding="0" cellspacing="0" style="width:100%;table-layout:fixed;background-color:#f3f5f6;border-collapse:collapse;">
                <tr><td align="center" class="outer-pad" style="padding:24px 12px;">
                  <!--[if mso]><table role="presentation" width="600" align="center" border="0" cellpadding="0" cellspacing="0"><tr><td><![endif]-->
                  <table role="presentation" width="100%" border="0" cellpadding="0" cellspacing="0" style="width:100%;max-width:600px;table-layout:fixed;background-color:#ffffff;border:1px solid #dde2e5;border-collapse:collapse;">
                    <tr><td class="content-pad" bgcolor="#151515" style="padding:16px 32px;background-color:#151515;border-bottom:4px solid #f4e500;">
                      <img src="{{Encode(logo)}}" alt="{{Encode(business.Name)}}" width="144" height="72" style="display:block;width:144px;max-width:100%;height:auto;border:0;color:#ffffff;{{Font}}font-size:18px;line-height:24px;">
                    </td></tr>
                    <tr><td class="content-pad" style="padding:28px 32px 24px;">
                      <h1 class="heading" style="margin:0 0 12px;{{Font}}font-size:28px;line-height:34px;font-weight:700;color:#151515;">{{Text("Heading")}}</h1>
                      <p style="margin:0 0 20px;{{Cell}}color:#4f5963;">{{Text("Introduction")}}</p>
                      <table role="presentation" width="100%" border="0" cellpadding="0" cellspacing="0" style="width:100%;table-layout:fixed;border-collapse:collapse;background-color:#f3f5f6;">
                        <tr>
                          <td style="padding:12px 16px;{{Cell}}font-size:14px;color:#4f5963;">{{Text("ReferenceLabel")}}</td>
                          <td align="right" style="padding:12px 16px;{{Cell}}font-weight:700;">{{Encode(content.Number)}}</td>
                        </tr>
                      </table>
                    </td></tr>
                    <tr><td class="content-pad" style="padding:0 32px 24px;">
                      <h2 style="margin:0 0 8px;{{Font}}font-size:18px;line-height:26px;font-weight:700;">{{Text("DetailsHeading")}}</h2>
                      <table width="100%" border="0" cellpadding="0" cellspacing="0" style="width:100%;table-layout:fixed;border-collapse:collapse;">{{details}}</table>
                    </td></tr>
                    <tr><td class="content-pad" style="padding:0 32px 24px;">
                      <h2 style="margin:0 0 12px;{{Font}}font-size:18px;line-height:26px;font-weight:700;">{{Text("PricingHeading")}}</h2>
                      <table role="presentation" width="100%" border="0" cellpadding="0" cellspacing="0" style="width:100%;table-layout:fixed;background-color:#f3f5f6;border:1px solid #dde2e5;border-collapse:collapse;">
                        <tr><td style="padding:8px 16px;">
                          <table width="100%" border="0" cellpadding="0" cellspacing="0" style="width:100%;table-layout:fixed;border-collapse:collapse;">{{pricing}}</table>
                        </td></tr>
                      </table>
                      {{notices}}
                    </td></tr>
                    <tr><td class="content-pad" style="padding:0 32px 28px;">
                      <table role="presentation" border="0" cellpadding="0" cellspacing="0" width="100%" style="width:100%;border-collapse:collapse;">
                        <tr><td style="padding-bottom:16px;">
                          <table role="presentation" width="100%" border="0" cellpadding="0" cellspacing="0" style="width:100%;border-collapse:collapse;"><tr>
                            <td align="center" bgcolor="#f4e500" style="background-color:#f4e500;border-radius:8px;mso-padding-alt:14px 24px;">
                              <a class="review-button" href="{{reviewUrl}}" style="display:block;padding:14px 24px;{{Cell}}font-weight:700;color:#151515;text-align:center;text-decoration:none;border-radius:8px;">{{Text("ReviewButton")}}</a>
                            </td>
                          </tr></table>
                        </td></tr>
                        <tr><td style="{{Cell}}font-size:13px;line-height:20px;color:#4f5963;">
                          {{Text("FallbackLink")}}<br>
                          <a href="{{reviewUrl}}" style="color:#151515;text-decoration:underline;word-break:break-all;overflow-wrap:anywhere;">{{reviewUrl}}</a>
                        </td></tr>
                      </table>
                    </td></tr>
                    <tr><td class="content-pad" style="padding:18px 32px;background-color:#f3f5f6;border-top:1px solid #dde2e5;">
                      <p style="margin:0;{{Cell}}font-size:13px;line-height:20px;color:#4f5963;">{{Text("Footer", business.Name)}}</p>
                    </td></tr>
                  </table>
                  <!--[if mso]></td></tr></table><![endif]-->
                </td></tr>
              </table>
            </body>
            </html>
            """;
    }

    private static string Rows(IReadOnlyList<ReservationEmailRow> rows, bool pricing)
    {
        var html = new StringBuilder();
        foreach (var row in rows)
        {
            var labelClass = pricing ? "price-label" : "field-label";
            var valueClass = pricing ? "price-value" : "field-value";
            var size = row.Highlight ? "font-size:18px;font-weight:700;color:#151515;" : "color:#151515;";
            html.Append($"<tr><th scope=\"row\" width=\"{(pricing ? 52 : 34)}%\" align=\"left\" valign=\"top\" class=\"{labelClass}\" style=\"padding:12px 12px 12px 0;border-bottom:1px solid #dde2e5;{Cell}font-size:14px;font-weight:{(row.Highlight ? 700 : 400)};color:#4f5963;\">{Encode(row.Label)}</th>")
                .Append($"<td valign=\"top\" align=\"{(pricing ? "right" : "left")}\" class=\"{valueClass}\" style=\"padding:12px 0;border-bottom:1px solid #dde2e5;{Cell}{size}\">{EncodeMultiline(row.Value)}</td></tr>");
        }
        return html.ToString();
    }

    private static string Encode(string text) => HtmlEncoder.Default.Encode(text);
    private static string EncodeMultiline(string text) => string.Join("<br>", text.ReplaceLineEndings("\n").Split('\n').Select(Encode));
    private static string Text(string key, params object[] arguments) => Encode(ReservationEmailMessage.Get(key, arguments));
}
