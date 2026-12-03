<#import "template.ftl" as layout>
<@layout.emailLayout title=msg("visanionResetTitle") button=msg("visanionResetButton") link=link; section>
<#if section = "body">
<@layout.paragraph msg("visanionResetIntro") />
<#elseif section = "after">
<@layout.paragraph msg("visanionLinkExpires", linkExpirationFormatter(linkExpiration)) />
<@layout.paragraph msg("visanionResetIgnore") />
</#if>
</@layout.emailLayout>
