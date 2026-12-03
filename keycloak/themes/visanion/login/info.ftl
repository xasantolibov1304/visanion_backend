<#import "template.ftl" as layout>
<#assign hasActions = requiredActions?? && requiredActions?has_content>
<#assign confirmsEmail = !hasActions && actionUri?has_content>
<@layout.registrationLayout displayMessage=false; section>
    <#if section = "header">
        <#if hasActions>
            <#list requiredActions as reqActionItem>${kcSanitize(msg("requiredAction.${reqActionItem}"))?no_esc}<#sep>, </#sep></#list>
        <#elseif confirmsEmail>
            ${msg("visanionConfirmEmailHeader")}
        <#else>
            ${message.summary}
        </#if>
    <#elseif section = "form">
    <div id="kc-info-message">
        <#if hasActions || confirmsEmail>
            <p class="instruction visanion-info-text">${message.summary}</p>
        </#if>
        <#if !skipLink??>
            <div class="visanion-info-actions">
            <#if pageRedirectUri?has_content>
                <a class="${properties.kcButtonPrimaryClass} ${properties.kcButtonBlockClass}" href="${pageRedirectUri}">${msg("visanionBackToVisanion")}</a>
            <#elseif confirmsEmail>
                <a class="${properties.kcButtonPrimaryClass} ${properties.kcButtonBlockClass}" href="${actionUri}">${msg("visanionConfirmEmailButton")}</a>
            <#elseif actionUri?has_content>
                <a class="${properties.kcButtonPrimaryClass} ${properties.kcButtonBlockClass}" href="${actionUri}">${msg("visanionContinue")}</a>
            <#elseif (client.baseUrl)?has_content>
                <a class="${properties.kcButtonPrimaryClass} ${properties.kcButtonBlockClass}" href="${client.baseUrl}">${msg("visanionBackToVisanion")}</a>
            </#if>
            </div>
        </#if>
    </div>
    </#if>
</@layout.registrationLayout>
