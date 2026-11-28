namespace Visanion.Modules.Audit.Application.AuditEntries.RecordAuditEntry;

using FluentValidation;

internal sealed class RecordAuditEntryCommandValidator : AbstractValidator<RecordAuditEntryCommand>
{
    public RecordAuditEntryCommandValidator()
    {
        RuleFor(x => x.EntryId).NotEmpty();
        RuleFor(x => x.AdminId).NotEmpty();
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.ResourceId).NotEmpty();
        RuleFor(x => x.SourceModule).NotEmpty().MaximumLength(AuditEntryLimits.SourceModuleMaxLength);
        RuleFor(x => x.Resource).NotEmpty().MaximumLength(AuditEntryLimits.ResourceMaxLength);
    }
}
