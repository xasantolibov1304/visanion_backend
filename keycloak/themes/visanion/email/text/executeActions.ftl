<#ftl output_format="plainText">
<#assign passwordOnly = (requiredActions?? && requiredActions?size == 1 && requiredActions?seq_contains("UPDATE_PASSWORD"))>
<#assign actionsText><#if requiredActions??><#list requiredActions as action>${msg("requiredAction.${action}")}<#sep>, </#sep></#list></#if></#assign>
<#if passwordOnly>
${msg("visanionResetTitle")}

${msg("visanionResetIntro")}

${link}

${msg("visanionLinkExpires", linkExpirationFormatter(linkExpiration))}

${msg("visanionResetIgnore")}
<#else>
${msg("visanionActionsTitle")}

${msg("visanionActionsIntro", actionsText)}

${link}

${msg("visanionLinkExpires", linkExpirationFormatter(linkExpiration))}

${msg("visanionActionsIgnore")}
</#if>

--
${msg("visanionFooter")}
