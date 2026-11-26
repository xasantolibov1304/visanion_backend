namespace Visanion.Modules.Users.Domain.Onboardings;

using Visanion.Common.Domain;

public static class OnboardingErrors
{
    public static readonly Error NotFound = Error.NotFound(
        "Onboarding.NotFound",
        en: "You have not filled in the questionnaire for this visa yet.",
        uz: "Siz bu viza uchun so'rovnomani hali to'ldirmagansiz.",
        ru: "Вы ещё не заполнили анкету для этой визы.");

    public static readonly Error AnswerRequired = Error.Problem(
        "Onboarding.AnswerRequired",
        en: "Please answer this question.",
        uz: "Iltimos, bu savolga javob bering.",
        ru: "Пожалуйста, ответьте на этот вопрос.");

    public static readonly Error AnswerUnknown = Error.Problem(
        "Onboarding.AnswerUnknown",
        en: "This question is not part of the questionnaire for this visa.",
        uz: "Bu savol ushbu viza so'rovnomasiga kirmaydi.",
        ru: "Этого вопроса нет в анкете для этой визы.");

    public static readonly Error AnswerInvalid = Error.Problem(
        "Onboarding.AnswerInvalid",
        en: "The answer has the wrong format. Enter a number, a date as YYYY-MM-DD, or yes/no as the question asks.",
        uz: "Javob formati noto'g'ri. Savolga qarab son, YYYY-MM-DD ko'rinishidagi sana yoki ha/yo'q kiriting.",
        ru: "Неверный формат ответа. Введите число, дату в виде ГГГГ-ММ-ДД или да/нет, как требует вопрос.");

    public static readonly Error AnswerTooLong = Error.Problem(
        "Onboarding.AnswerTooLong",
        en: "One of the answers is too long. Please shorten it.",
        uz: "Javoblardan biri juda uzun. Iltimos, qisqartiring.",
        ru: "Один из ответов слишком длинный. Пожалуйста, сократите его.");
}
