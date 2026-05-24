using Contentieux.Application.Features.Templates.Dtos;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;

namespace Contentieux.Application.Features.Templates;

internal static class TemplateMapper
{
    public static TemplateDto ToDto(Template template)
    {
        return new TemplateDto
        {
            TemplateId = template.TemplateId,
            TemplateName = template.TemplateName,
            TemplateCategory = template.TemplateCategory.ToString(),
            Content = template.Content,
            Placeholders = template.Placeholders,
            IsActive = template.IsActive,
            CreatedByName = template.CreatedByUser.FullName,
            CreatedAt = template.CreatedAt
        };
    }
}

internal static class TemplateGenerator
{
    public static string Generate(Template template, Case caseEntity)
    {
        var demandeurs = string.Join(", ", caseEntity.CaseParties
            .Where(cp => cp.RoleInCase == RoleInCase.Demandeur)
            .Select(cp => cp.Party.FullName));

        var defendeurs = string.Join(", ", caseEntity.CaseParties
            .Where(cp => cp.RoleInCase == RoleInCase.Defendeur)
            .Select(cp => cp.Party.FullName));

        var avocats = string.Join(", ", caseEntity.CaseIntermediaries
            .Where(ci => ci.RoleInCase is IntermediaryRole.AvocatPrincipal or IntermediaryRole.AvocatAdverse)
            .Select(ci => ci.Intermediary.FullName));

        var replacements = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["{{reference_number}}"] = caseEntity.ReferenceNumber,
            ["{{title}}"] = caseEntity.Title,
            ["{{demandeur}}"] = demandeurs,
            ["{{defendeur}}"] = defendeurs,
            ["{{avocat}}"] = avocats,
            ["{{date}}"] = DateTime.UtcNow.ToString("dd/MM/yyyy"),
            ["{{juridiction}}"] = caseEntity.Court.CourtName
        };

        var result = template.Content;

        foreach (var (placeholder, value) in replacements)
        {
            result = result.Replace(placeholder, value, StringComparison.OrdinalIgnoreCase);
        }

        return result;
    }
}
