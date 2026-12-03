namespace Visanion.Modules.Interviews.Domain.SocketTickets;

using Visanion.Common.Domain;

public static class SocketTicketErrors
{
    public static readonly Error Invalid = Error.Problem(
        "SocketTicket.Invalid",
        en: "The connection ticket is invalid or has expired. Request a new ticket and connect again.",
        uz: "Ulanish chiptasi yaroqsiz yoki muddati o'tgan. Yangi chipta oling va qayta ulaning.",
        ru: "Билет подключения недействителен или истёк. Получите новый билет и подключитесь снова.");

    public static readonly Error UnknownPurpose = Error.Problem(
        "SocketTicket.UnknownPurpose",
        en: "Choose what the connection is for: a live interview or a feedback discussion.",
        uz: "Ulanish nima uchun ekanini tanlang: jonli intervyu yoki feedback muhokamasi.",
        ru: "Укажите, для чего нужно подключение: живое интервью или обсуждение отзыва.");
}
