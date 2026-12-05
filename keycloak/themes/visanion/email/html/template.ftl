<#macro emailLayout title="" button="" link="">
<!DOCTYPE html>
<html lang="${locale.language}" dir="${(ltr)?then('ltr','rtl')}">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<meta name="color-scheme" content="light">
<title><#if title?has_content>${title}<#else>${realmName!"VISANION"}</#if></title>
</head>
<body style="margin:0;padding:0;background-color:#f6f8fc;font-family:-apple-system,'Segoe UI',Roboto,'Helvetica Neue',Arial,sans-serif;color:#33415c;">
<table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" style="background-color:#f6f8fc;">
  <tr>
    <td align="center" style="padding:32px 16px;">
      <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" style="max-width:560px;">
        <tr>
          <td align="center" style="padding:0 0 24px 0;font-size:22px;font-weight:700;letter-spacing:3px;color:#1f47c2;">VISANION</td>
        </tr>
        <tr>
          <td style="background-color:#ffffff;border:1px solid #e8ecf3;border-radius:20px;padding:40px 36px;">
            <#if title?has_content>
            <h1 style="margin:0 0 16px 0;font-size:22px;line-height:30px;font-weight:700;color:#0e1b33;">${title}</h1>
            </#if>
            <#if button?has_content && link?has_content>
            <#nested "body">
            <table role="presentation" cellpadding="0" cellspacing="0" border="0" style="margin:28px 0;">
              <tr>
                <td align="center" bgcolor="#1f47c2" style="border-radius:12px;">
                  <a href="${link}" target="_blank" style="display:inline-block;padding:14px 28px;font-size:16px;font-weight:600;color:#ffffff;text-decoration:none;border-radius:12px;">${button}</a>
                </td>
              </tr>
            </table>
            <#nested "after">
            <p style="margin:24px 0 0 0;font-size:13px;line-height:20px;color:#64708a;">${msg("visanionLinkFallback")}<br><a href="${link}" target="_blank" style="color:#1f47c2;word-break:break-all;">${link}</a></p>
            <#else>
            <div style="font-size:15px;line-height:24px;color:#33415c;"><#nested></div>
            </#if>
          </td>
        </tr>
        <tr>
          <td align="center" style="padding:24px 16px 0 16px;font-size:12px;line-height:18px;color:#64708a;">${msg("visanionFooter")}</td>
        </tr>
      </table>
    </td>
  </tr>
</table>
</body>
</html>
</#macro>

<#macro paragraph text>
<p style="margin:0 0 12px 0;font-size:15px;line-height:24px;color:#33415c;">${text}</p>
</#macro>
