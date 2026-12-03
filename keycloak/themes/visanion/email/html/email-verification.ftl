<#import "template.ftl" as layout>
<@layout.emailLayout title=msg("visanionVerifyTitle") button=msg("visanionVerifyButton") link=link; section>
<#if section = "body">
<@layout.paragraph msg("visanionVerifyIntro") />
<#elseif section = "after">
<@layout.paragraph msg("visanionLinkExpires", linkExpirationFormatter(linkExpiration)) />
<@layout.paragraph msg("visanionVerifyIgnore") />
</#if>
</@layout.emailLayout>
