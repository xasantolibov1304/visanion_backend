namespace Visanion.Modules.Interviews.Domain.Testimonials;

using Visanion.Common.Domain;

public static class TestimonialErrors
{
    public static readonly Error NotFound = Error.NotFound(
        "Testimonial.NotFound",
        en: "The feedback was not found.",
        uz: "Fikr topilmadi.",
        ru: "Отзыв не найден.");

    public static readonly Error InterviewRequired = Error.Conflict(
        "Testimonial.InterviewRequired",
        en: "Finish at least one practice interview before leaving feedback.",
        uz: "Fikr qoldirishdan oldin kamida bitta mashq intervyusini yakunlang.",
        ru: "Чтобы оставить отзыв, сначала завершите хотя бы одно тренировочное интервью.");

    public static readonly Error RatingInvalid = Error.Problem(
        "Testimonial.RatingInvalid",
        en: "Choose a rating from 1 to 5 stars.",
        uz: "1 dan 5 gacha yulduz bilan baho bering.",
        ru: "Выберите оценку от 1 до 5 звёзд.");

    public static readonly Error TextEmpty = Error.Problem(
        "Testimonial.TextEmpty",
        en: "Write a few words about your experience.",
        uz: "Tajribangiz haqida bir necha so'z yozing.",
        ru: "Напишите несколько слов о своём опыте.");

    public static readonly Error TextTooLong = Error.Problem(
        "Testimonial.TextTooLong",
        en: "Keep your feedback to 500 characters or fewer.",
        uz: "Fikringiz 500 ta belgidan oshmasin.",
        ru: "Отзыв должен быть не длиннее 500 символов.");
}
