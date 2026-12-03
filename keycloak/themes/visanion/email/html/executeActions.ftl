<#import "template.ftl" as layout>
<#assign passwordOnly = (requiredActions?? && requiredActions?size == 1 && requiredActions?seq_contains("UPDATE_PASSWORD"))>
<#assign actionsText><#if requiredActions??><#list requiredActions as action>${msg("requiredAction.${action}")}<#sep>, </#sep></#list></#if></#assign>
<#if passwordOnly>
<@layout.emailLayout title=msg("visanionResetTitle") button=msg("visanionResetButton") link=link; section>
<#if section = "body">
<@layout.paragraph msg("visanionResetIntro") />
<#elseif section = "after">
<@layout.paragraph msg("visanionLinkExpires", linkExpirationFormatter(linkExpiration)) />
<@layout.paragraph msg("visanionResetIgnore") />
</#if>
</@layout.emailLayout>
<#else>
<@layout.emailLayout title=msg("visanionActionsTitle") button=msg("visanionActionsButton") link=link; section>
<#if section = "body">
<@layout.paragraph msg("visanionActionsIntro", actionsText) />
<#elseif section = "after">
<@layout.paragraph msg("visanionLinkExpires", linkExpirationFormatter(linkExpiration)) />
<@layout.paragraph msg("visanionActionsIgnore") />
</#if>
</@layout.emailLayout>
</#if>
