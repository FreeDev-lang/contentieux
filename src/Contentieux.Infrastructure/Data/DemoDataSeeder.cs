using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Infrastructure.Data;

/// <summary>
/// Seeds rich bilingual demo/business data for local integration testing.
/// Runs after the core seeder, only against a real (non in-memory) provider,
/// and only when no cases exist yet. Safe to leave in: it is idempotent.
/// </summary>
public static class DemoDataSeeder
{
    public static async Task SeedAsync(ContentieuxDbContext context)
    {
        var isInMemory = context.Database.ProviderName?.Contains("InMemory", StringComparison.OrdinalIgnoreCase) == true;
        if (isInMemory) return;
        if (await context.Cases.AnyAsync()) return;

        var now = DateTime.UtcNow;
        DateTime D(int days) => now.AddDays(days);
        int dim = DateTime.DaysInMonth(now.Year, now.Month);
        DateTime Month(int day, int hour = 9) =>
            new(now.Year, now.Month, Math.Min(day, dim), hour, 0, 0, DateTimeKind.Utc);

        var admin = await context.Users.FirstAsync(u => u.Username == "admin");
        var adminId = admin.UserId;
        var central = await context.Directions.FirstAsync(d => d.DirectionCode == "CENTRAL");

        // --- Extra directions ---
        var dirOran = new Direction { DirectionName = "Direction de wilaya — Oran", DirectionCode = "ORAN", Wilaya = "Oran", IsCentral = false, IsActive = true, CreatedAt = now };
        var dirCons = new Direction { DirectionName = "Direction de wilaya — Constantine", DirectionCode = "CONS", Wilaya = "Constantine", IsCentral = false, IsActive = true, CreatedAt = now };
        await context.Directions.AddRangeAsync(dirOran, dirCons);

        // --- Courts ---
        var courts = new List<Court>
        {
            new() { CourtName = "Tribunal de Sidi M'Hamed (Alger)", CourtType = CourtType.Tribunal, City = "Alger", IsActive = true },
            new() { CourtName = "Cour d'appel d'Alger", CourtType = CourtType.CourAppel, City = "Alger", IsActive = true },
            new() { CourtName = "Cour Suprême", CourtType = CourtType.CourSupreme, City = "Alger", IsActive = true },
            new() { CourtName = "Tribunal administratif d'Oran", CourtType = CourtType.TribunalAdmin, City = "Oran", IsActive = true },
            new() { CourtName = "Tribunal de Constantine", CourtType = CourtType.Tribunal, City = "Constantine", IsActive = true },
        };
        await context.Courts.AddRangeAsync(courts);

        // --- Categories ---
        var cats = new List<CaseCategory>
        {
            new() { CategoryName = "Biens Wakf / Foncier", Description = "Litiges sur les biens habous", IsActive = true },
            new() { CategoryName = "Baux et loyers", IsActive = true },
            new() { CategoryName = "Marchés publics", IsActive = true },
            new() { CategoryName = "Litiges administratifs", IsActive = true },
            new() { CategoryName = "Recouvrement de créances", IsActive = true },
        };
        await context.CaseCategories.AddRangeAsync(cats);

        // --- Parties ---
        var parties = new List<Party>
        {
            new() { PartyType = PartyType.PersonneMorale, FullName = "EURL Constructions El Baraka", RcNumber = "16/00-1234567 B 19", Address = "Hydra, Alger", Phone = "+213 21 60 11 22", Email = "contact@elbaraka.dz", CreatedAt = now, UpdatedAt = now },
            new() { PartyType = PartyType.PersonnePhysique, FullName = "Mohamed Larbi Saïdi", Nin = "109820345678901234", Address = "Bab El Oued, Alger", Phone = "+213 661 23 45 67", CreatedAt = now, UpdatedAt = now },
            new() { PartyType = PartyType.PersonneMorale, FullName = "SARL Immobilière Es-Salam", RcNumber = "31/00-7654321 B 11", Address = "Es Senia, Oran", Email = "info@essalam.dz", CreatedAt = now, UpdatedAt = now },
            new() { PartyType = PartyType.PersonnePhysique, FullName = "Fatima Zohra Benali", Nin = "208760123456789012", Address = "El Khroub, Constantine", Phone = "+213 770 98 76 54", CreatedAt = now, UpdatedAt = now },
            new() { PartyType = PartyType.PersonneMorale, FullName = "Entreprise Nationale des Travaux Publics", RcNumber = "16/00-9988776 B 02", Address = "Kouba, Alger", CreatedAt = now, UpdatedAt = now },
            new() { PartyType = PartyType.PersonnePhysique, FullName = "Ahmed Tahar Boudiaf", Nin = "107730555444333222", Address = "Tlemcen", Phone = "+213 555 11 22 33", CreatedAt = now, UpdatedAt = now },
            new() { PartyType = PartyType.PersonneMorale, FullName = "Coopérative Agricole El Nour", RcNumber = "25/00-1122334 B 07", Address = "Sétif", CreatedAt = now, UpdatedAt = now },
            new() { PartyType = PartyType.PersonnePhysique, FullName = "Yacine Mansouri", Nin = "110900777888999000", Address = "Ouargla", Phone = "+213 698 44 55 66", CreatedAt = now, UpdatedAt = now },
        };
        await context.Parties.AddRangeAsync(parties);

        // --- Intermediaries ---
        var inter = new List<Intermediary>
        {
            new() { IntermediaryType = IntermediaryType.Avocat, FullName = "Maître Karim Hadj Slimane", LicenseNumber = "AV-ALG-2014-0231", Speciality = "Droit administratif", BarAssociation = "Barreau d'Alger", Phone = "+213 21 74 88 99", Email = "k.hadjslimane@avocat.dz", IsActive = true, CreatedAt = now, UpdatedAt = now },
            new() { IntermediaryType = IntermediaryType.Avocat, FullName = "Maître Nadia Cherif", LicenseNumber = "AV-ALG-2009-0117", Speciality = "Droit foncier", BarAssociation = "Barreau d'Alger", Phone = "+213 21 23 45 67", Email = "n.cherif@avocat.dz", IsActive = true, CreatedAt = now, UpdatedAt = now },
            new() { IntermediaryType = IntermediaryType.Huissier, FullName = "Maître Brahim Oualid", LicenseNumber = "HU-ORN-2012-0044", Speciality = "Significations", Phone = "+213 41 33 22 11", Email = "b.oualid@huissier.dz", IsActive = true, CreatedAt = now, UpdatedAt = now },
            new() { IntermediaryType = IntermediaryType.Huissier, FullName = "Maître Souad Lamri", LicenseNumber = "HU-CST-2016-0098", Phone = "+213 31 90 80 70", Email = "s.lamri@huissier.dz", IsActive = true, CreatedAt = now, UpdatedAt = now },
            new() { IntermediaryType = IntermediaryType.Expert, FullName = "Dr. Rachid Benkhelifa", LicenseNumber = "EX-ALG-2018-0303", Speciality = "Expertise immobilière", Phone = "+213 21 55 66 77", Email = "r.benkhelifa@expert.dz", IsActive = true, CreatedAt = now, UpdatedAt = now },
            new() { IntermediaryType = IntermediaryType.Expert, FullName = "Dr. Leïla Hamdi", LicenseNumber = "EX-ALG-2020-0412", Speciality = "Expertise comptable", Phone = "+213 21 88 99 00", Email = "l.hamdi@expert.dz", IsActive = false, CreatedAt = now, UpdatedAt = now },
        };
        await context.Intermediaries.AddRangeAsync(inter);

        await context.SaveChangesAsync();

        // --- Cases (with nested parties/intermediaries/hearings/etc.) ---
        var dirs = new[] { central.DirectionId, dirOran.DirectionId, dirCons.DirectionId };

        Case NewCase(string reference, string title, string description, CaseStatus status, CaseNature nature,
            int catIdx, int courtIdx, OurRole role, decimal? stake, int filingDaysAgo, int dirIdx) =>
            new()
            {
                ReferenceNumber = reference,
                Title = title,
                Description = description,
                Status = status,
                CaseNature = nature,
                FilingDate = D(-filingDaysAgo),
                CategoryId = cats[catIdx].CategoryId,
                CourtId = courts[courtIdx].CourtId,
                DirectionId = dirs[dirIdx],
                OurRole = role,
                FinancialStake = stake,
                CreatedBy = adminId,
                AssignedTo = adminId,
                CreatedAt = D(-filingDaysAgo),
                UpdatedAt = now,
            };

        var c1 = NewCase("AFF-2025-0001", "MARW c/ EURL El Baraka — récupération terrain wakf", "Litige portant sur l'occupation illégale d'un terrain habous à Hydra par l'EURL El Baraka. Demande d'expulsion et de dommages.", CaseStatus.En_Audience, CaseNature.PremiereInstance, 0, 0, OurRole.Demandeur, 45_000_000m, 210, 0);
        c1.CaseParties.Add(new CaseParty { PartyId = parties[0].PartyId, RoleInCase = RoleInCase.Defendeur, CreatedAt = now });
        c1.CaseIntermediaries.Add(new CaseIntermediary { IntermediaryId = inter[1].IntermediaryId, RoleInCase = IntermediaryRole.AvocatPrincipal, AssignedDate = D(-200), CreatedAt = now });
        c1.CaseIntermediaries.Add(new CaseIntermediary { IntermediaryId = inter[4].IntermediaryId, RoleInCase = IntermediaryRole.ExpertDesigne, AssignedDate = D(-90), CreatedAt = now });
        c1.Hearings.Add(new Hearing { HearingDate = D(-60), HearingType = HearingType.PremiereComparution, CourtRoom = "Salle 3", Outcome = HearingOutcome.Renvoi, OutcomeNotes = "Renvoi pour conclusions de la partie adverse.", CreatedBy = adminId, CreatedAt = now, UpdatedAt = now });
        c1.Hearings.Add(new Hearing { HearingDate = Month(8, 10), HearingType = HearingType.Plaidoirie, CourtRoom = "Salle 3", CreatedBy = adminId, CreatedAt = now, UpdatedAt = now });
        c1.Hearings.Add(new Hearing { HearingDate = D(9), HearingType = HearingType.Plaidoirie, CourtRoom = "Salle 5", CreatedBy = adminId, CreatedAt = now, UpdatedAt = now });
        c1.Deadlines.Add(new Deadline { DeadlineType = DeadlineType.Appel, StartDate = D(-2), DurationDays = 30, EndDate = D(5), Status = DeadlineStatus.Actif, Notes = "Délai d'appel — affaire El Baraka", CreatedAt = now });
        c1.Invoices.Add(new Invoice { InvoiceNumber = "FAC-2025-0001", IntermediaryId = inter[1].IntermediaryId, InvoiceDate = D(-40), AmountHt = 200_000m, TaxAmount = 38_000m, AmountTtc = 238_000m, InvoiceType = InvoiceType.Honoraires, Description = "Honoraires phase 1", Status = InvoiceStatus.Soumise, CreatedBy = adminId, CreatedAt = D(-40), UpdatedAt = now });
        c1.Correspondences.Add(new Correspondence { Direction = CorrespondenceDirection.Sortante, CorrespondenceDate = D(-50), Subject = "Mise en demeure d'évacuation", Recipient = "EURL El Baraka", DeliveryMethod = DeliveryMethod.Recommande, TrackingNumber = "RC1234567DZ", CreatedBy = adminId, CreatedAt = now });
        c1.LegalServings.Add(new LegalServing { IntermediaryId = inter[2].IntermediaryId, ServingType = ServingType.Domicile, ServingDate = D(-48), ServedTo = "EURL El Baraka", ServedDocument = "Mise en demeure", IsSuccessful = true, TriggersDeadline = false, PvNumber = "PV-2025-0102", CreatedBy = adminId, CreatedAt = now });

        var c2 = NewCase("AFF-2025-0002", "MARW c/ M. Saïdi — arriérés de loyer local habous", "Recouvrement d'arriérés de loyer sur un local commercial habous à Bab El Oued.", CaseStatus.Ouverte, CaseNature.PremiereInstance, 1, 0, OurRole.Demandeur, 1_800_000m, 35, 0);
        c2.CaseParties.Add(new CaseParty { PartyId = parties[1].PartyId, RoleInCase = RoleInCase.Defendeur, CreatedAt = now });
        c2.CaseIntermediaries.Add(new CaseIntermediary { IntermediaryId = inter[0].IntermediaryId, RoleInCase = IntermediaryRole.AvocatPrincipal, AssignedDate = D(-30), CreatedAt = now });
        c2.Hearings.Add(new Hearing { HearingDate = D(14), HearingType = HearingType.PremiereComparution, CourtRoom = "Salle 1", CreatedBy = adminId, CreatedAt = now, UpdatedAt = now });
        c2.Deadlines.Add(new Deadline { DeadlineType = DeadlineType.Opposition, StartDate = D(-1), DurationDays = 10, EndDate = D(3), Status = DeadlineStatus.Actif, Notes = "Délai d'opposition", CreatedAt = now });

        var c3 = NewCase("AFF-2025-0003", "SARL Es-Salam c/ MARW — marché de réhabilitation mosquée", "Contestation par le titulaire du marché de la résiliation d'un contrat de réhabilitation.", CaseStatus.Expertise, CaseNature.PremiereInstance, 2, 3, OurRole.Defendeur, 92_000_000m, 150, 1);
        c3.CaseParties.Add(new CaseParty { PartyId = parties[2].PartyId, RoleInCase = RoleInCase.Demandeur, CreatedAt = now });
        c3.CaseIntermediaries.Add(new CaseIntermediary { IntermediaryId = inter[0].IntermediaryId, RoleInCase = IntermediaryRole.AvocatPrincipal, AssignedDate = D(-140), CreatedAt = now });
        c3.CaseIntermediaries.Add(new CaseIntermediary { IntermediaryId = inter[4].IntermediaryId, RoleInCase = IntermediaryRole.ExpertDesigne, AssignedDate = D(-60), CreatedAt = now });
        c3.Hearings.Add(new Hearing { HearingDate = D(-30), HearingType = HearingType.Expertise, Outcome = HearingOutcome.ExpertiseOrdonnee, OutcomeNotes = "Expertise technique ordonnée.", CreatedBy = adminId, CreatedAt = now, UpdatedAt = now });
        c3.Hearings.Add(new Hearing { HearingDate = Month(22, 11), HearingType = HearingType.Renvoi, CourtRoom = "Salle A", CreatedBy = adminId, CreatedAt = now, UpdatedAt = now });
        c3.Invoices.Add(new Invoice { InvoiceNumber = "FAC-2025-0002", IntermediaryId = inter[4].IntermediaryId, InvoiceDate = D(-25), AmountHt = 450_000m, TaxAmount = 85_500m, AmountTtc = 535_500m, InvoiceType = InvoiceType.Expertise, Status = InvoiceStatus.Validee, ValidatedBy = adminId, ValidatedAt = D(-20), CreatedBy = adminId, CreatedAt = D(-25), UpdatedAt = now });

        var c4 = NewCase("AFF-2024-0044", "MARW c/ Benali — occupation sans droit ni titre", "Action en expulsion d'un logement de fonction d'imam.", CaseStatus.Jugee, CaseNature.PremiereInstance, 0, 4, OurRole.Demandeur, 3_200_000m, 320, 2);
        c4.CaseParties.Add(new CaseParty { PartyId = parties[3].PartyId, RoleInCase = RoleInCase.Defendeur, CreatedAt = now });
        c4.CaseIntermediaries.Add(new CaseIntermediary { IntermediaryId = inter[1].IntermediaryId, RoleInCase = IntermediaryRole.AvocatPrincipal, AssignedDate = D(-300), CreatedAt = now });
        c4.Hearings.Add(new Hearing { HearingDate = D(-45), HearingType = HearingType.PrononceJugement, Outcome = HearingOutcome.JugementPrononce, OutcomeNotes = "Jugement favorable au MARW.", CreatedBy = adminId, CreatedAt = now, UpdatedAt = now });
        c4.Judgment = new Judgment { JudgmentDate = D(-45), JudgmentNumber = "JUG-2025-0188", DecisionSummary = "Le tribunal ordonne l'expulsion de la défenderesse et la condamne aux dépens ainsi qu'au versement de 3 200 000 DA au titre des indemnités d'occupation.", Result = JudgmentResult.Favorable, FinancialImpactType = FinancialImpactType.Reception, Amount = 3_200_000m, NotificationDate = D(-30), IsContradictory = true, IsExecutable = true, CreatedBy = adminId, CreatedAt = now, UpdatedAt = now };
        c4.Deadlines.Add(new Deadline { DeadlineType = DeadlineType.Execution, StartDate = D(-30), DurationDays = 30, EndDate = D(18), Status = DeadlineStatus.Actif, Notes = "Délai d'exécution du jugement", CreatedAt = now });
        c4.Invoices.Add(new Invoice { InvoiceNumber = "FAC-2025-0003", IntermediaryId = inter[1].IntermediaryId, InvoiceDate = D(-60), AmountHt = 150_000m, TaxAmount = 28_500m, AmountTtc = 178_500m, InvoiceType = InvoiceType.Honoraires, Status = InvoiceStatus.Payee, ValidatedBy = adminId, ValidatedAt = D(-55), PaidAt = D(-40), PaymentReference = "VIR-2025-7741", CreatedBy = adminId, CreatedAt = D(-60), UpdatedAt = now });

        var c5 = NewCase("AFF-2024-0051", "ENTP c/ MARW — litige marché ravalement", "Appel interjeté par l'ENTP contre le jugement de première instance.", CaseStatus.Appel, CaseNature.Appel, 2, 1, OurRole.Defendeur, 120_000_000m, 280, 0);
        c5.CaseParties.Add(new CaseParty { PartyId = parties[4].PartyId, RoleInCase = RoleInCase.Demandeur, CreatedAt = now });
        c5.CaseIntermediaries.Add(new CaseIntermediary { IntermediaryId = inter[0].IntermediaryId, RoleInCase = IntermediaryRole.AvocatPrincipal, AssignedDate = D(-100), CreatedAt = now });
        c5.Hearings.Add(new Hearing { HearingDate = D(21), HearingType = HearingType.Plaidoirie, CourtRoom = "Chambre civile", CreatedBy = adminId, CreatedAt = now, UpdatedAt = now });
        c5.Deadlines.Add(new Deadline { DeadlineType = DeadlineType.Cassation, StartDate = D(-10), DurationDays = 60, EndDate = D(50), Status = DeadlineStatus.Actif, Notes = "Délai de pourvoi", CreatedAt = now });
        c5.Invoices.Add(new Invoice { InvoiceNumber = "FAC-2025-0004", IntermediaryId = inter[0].IntermediaryId, InvoiceDate = D(-15), AmountHt = 300_000m, TaxAmount = 57_000m, AmountTtc = 357_000m, InvoiceType = InvoiceType.Honoraires, Status = InvoiceStatus.Soumise, CreatedBy = adminId, CreatedAt = D(-15), UpdatedAt = now });

        var c6 = NewCase("AFF-2025-0007", "MARW c/ Boudiaf — recouvrement créance Wakf", "Recouvrement de créance issue d'un bail emphytéotique sur bien habous.", CaseStatus.En_Audience, CaseNature.PremiereInstance, 4, 0, OurRole.Demandeur, 6_700_000m, 80, 0);
        c6.CaseParties.Add(new CaseParty { PartyId = parties[5].PartyId, RoleInCase = RoleInCase.Defendeur, CreatedAt = now });
        c6.CaseIntermediaries.Add(new CaseIntermediary { IntermediaryId = inter[1].IntermediaryId, RoleInCase = IntermediaryRole.AvocatPrincipal, AssignedDate = D(-70), CreatedAt = now });
        c6.Hearings.Add(new Hearing { HearingDate = Month(15, 9), HearingType = HearingType.Plaidoirie, CourtRoom = "Salle 2", CreatedBy = adminId, CreatedAt = now, UpdatedAt = now });
        c6.Correspondences.Add(new Correspondence { Direction = CorrespondenceDirection.Entrante, CorrespondenceDate = D(-20), ReceivedDate = D(-19), Subject = "Réponse de la partie adverse", Sender = "Cabinet Boudiaf", DeliveryMethod = DeliveryMethod.MainPropre, CreatedBy = adminId, CreatedAt = now });
        c6.Invoices.Add(new Invoice { InvoiceNumber = "FAC-2025-0005", IntermediaryId = inter[2].IntermediaryId, InvoiceDate = D(-10), AmountHt = 60_000m, TaxAmount = 11_400m, AmountTtc = 71_400m, InvoiceType = InvoiceType.Signification, Status = InvoiceStatus.Rejetee, RejectionReason = "Pièce justificative manquante.", CreatedBy = adminId, CreatedAt = D(-10), UpdatedAt = now });

        var c7 = NewCase("AFF-2025-0011", "Coopérative El Nour c/ MARW — contestation décision", "Recours pour excès de pouvoir contre une décision de reprise de terrain.", CaseStatus.Ouverte, CaseNature.PremiereInstance, 3, 3, OurRole.Defendeur, null, 18, 1);
        c7.CaseParties.Add(new CaseParty { PartyId = parties[6].PartyId, RoleInCase = RoleInCase.Demandeur, CreatedAt = now });
        c7.Hearings.Add(new Hearing { HearingDate = D(28), HearingType = HearingType.PremiereComparution, CreatedBy = adminId, CreatedAt = now, UpdatedAt = now });

        var c8 = NewCase("AFF-2023-0098", "MARW c/ Mansouri — affaire clôturée", "Litige réglé à l'amiable, dossier clôturé.", CaseStatus.Cloturee, CaseNature.PremiereInstance, 1, 4, OurRole.Demandeur, 900_000m, 500, 2);
        c8.ClosedAt = D(-120);
        c8.CaseParties.Add(new CaseParty { PartyId = parties[7].PartyId, RoleInCase = RoleInCase.Defendeur, CreatedAt = now });
        c8.Deadlines.Add(new Deadline { DeadlineType = DeadlineType.Appel, StartDate = D(-160), DurationDays = 30, EndDate = D(-130), Status = DeadlineStatus.Expire, Notes = "Délai expiré", CreatedAt = now });

        var c9 = NewCase("AFF-2024-0072", "MARW c/ Es-Salam — signification jugement", "Exécution d'un jugement définitif favorable.", CaseStatus.Jugee, CaseNature.PremiereInstance, 0, 1, OurRole.Demandeur, 15_500_000m, 240, 0);
        c9.CaseParties.Add(new CaseParty { PartyId = parties[2].PartyId, RoleInCase = RoleInCase.Defendeur, CreatedAt = now });
        c9.CaseIntermediaries.Add(new CaseIntermediary { IntermediaryId = inter[3].IntermediaryId, RoleInCase = IntermediaryRole.HuissierSignification, AssignedDate = D(-50), CreatedAt = now });
        c9.Judgment = new Judgment { JudgmentDate = D(-70), JudgmentNumber = "JUG-2025-0090", DecisionSummary = "Condamnation de la SARL Es-Salam au paiement de 15 500 000 DA.", Result = JudgmentResult.Favorable, FinancialImpactType = FinancialImpactType.Reception, Amount = 15_500_000m, IsContradictory = true, IsExecutable = true, CreatedBy = adminId, CreatedAt = now, UpdatedAt = now };
        c9.LegalServings.Add(new LegalServing { IntermediaryId = inter[3].IntermediaryId, ServingType = ServingType.Personnelle, ServingDate = D(-15), ServedTo = "SARL Es-Salam", ServedDocument = "Jugement JUG-2025-0090", IsSuccessful = false, FailureReason = "Destinataire absent à l'adresse.", TriggersDeadline = true, PvNumber = "PV-2025-0211", CreatedBy = adminId, CreatedAt = now });
        c9.Deadlines.Add(new Deadline { DeadlineType = DeadlineType.Execution, StartDate = D(-40), DurationDays = 30, EndDate = D(-2), Status = DeadlineStatus.Traite, TreatedDate = D(-3), Notes = "Exécution effectuée", CreatedAt = now });

        var c10 = NewCase("AFF-2022-0210", "MARW — dossier archivé", "Affaire ancienne archivée pour référence.", CaseStatus.Archivee, CaseNature.Cassation, 4, 2, OurRole.Defendeur, 2_000_000m, 800, 0);
        c10.ArchivedAt = D(-200);

        var cases = new[] { c1, c2, c3, c4, c5, c6, c7, c8, c9, c10 };
        await context.Cases.AddRangeAsync(cases);
        await context.SaveChangesAsync();

        // --- Contracts (intermediary-level) ---
        var contracts = new List<Contract>
        {
            new() { IntermediaryId = inter[0].IntermediaryId, ContractNumber = "CTR-2024-001", ContractType = ContractType.ConventionCadre, StartDate = D(-365), EndDate = D(365), FeeType = FeeType.Forfait, FeeAmount = 1_200_000m, Description = "Convention-cadre représentation contentieux", IsActive = true, CreatedBy = adminId, CreatedAt = now },
            new() { IntermediaryId = inter[1].IntermediaryId, ContractNumber = "CTR-2024-002", ContractType = ContractType.MandatPonctuel, StartDate = D(-200), EndDate = D(-10), FeeType = FeeType.ParAffaire, FeeAmount = 250_000m, Description = "Mandat affaire El Baraka", IsActive = false, CreatedBy = adminId, CreatedAt = now },
            new() { IntermediaryId = inter[2].IntermediaryId, ContractNumber = "CTR-2025-003", ContractType = ContractType.MandatPonctuel, StartDate = D(-90), FeeType = FeeType.Horaire, FeeAmount = 5_000m, Description = "Significations diverses", IsActive = true, CreatedBy = adminId, CreatedAt = now },
            new() { IntermediaryId = inter[4].IntermediaryId, ContractNumber = "CTR-2025-004", ContractType = ContractType.Marche, StartDate = D(-120), EndDate = D(240), FeeType = FeeType.ParAffaire, FeeAmount = 400_000m, Description = "Expertises immobilières", IsActive = true, CreatedBy = adminId, CreatedAt = now },
        };
        await context.Contracts.AddRangeAsync(contracts);

        // --- Templates ---
        var templates = new List<Template>
        {
            new() { TemplateName = "Mise en demeure d'évacuation", TemplateCategory = TemplateCategory.MiseEnDemeure, Content = "Objet: Mise en demeure...\nMonsieur/Madame {{nom_partie}},\nNous vous mettons en demeure d'évacuer le bien sis {{adresse}} ...", Placeholders = "[\"{{nom_partie}}\",\"{{adresse}}\",\"{{date}}\"]", IsActive = true, CreatedBy = adminId, CreatedAt = now, UpdatedAt = now },
            new() { TemplateName = "Procuration spéciale avocat", TemplateCategory = TemplateCategory.Procuration, Content = "Je soussigné, représentant du MARW, donne pouvoir à Maître {{nom_avocat}} ...", Placeholders = "[\"{{nom_avocat}}\",\"{{reference_affaire}}\"]", IsActive = true, CreatedBy = adminId, CreatedAt = now, UpdatedAt = now },
            new() { TemplateName = "Requête introductive d'instance", TemplateCategory = TemplateCategory.Requete, Content = "A Monsieur le Président du Tribunal de {{juridiction}} ...", Placeholders = "[\"{{juridiction}}\",\"{{nom_partie}}\",\"{{objet}}\",\"{{montant}}\"]", IsActive = true, CreatedBy = adminId, CreatedAt = now, UpdatedAt = now },
            new() { TemplateName = "Mémoire en défense", TemplateCategory = TemplateCategory.Memoire, Content = "Mémoire en défense pour le compte du MARW dans l'affaire {{reference_affaire}} ...", Placeholders = "[\"{{reference_affaire}}\",\"{{moyens}}\"]", IsActive = true, CreatedBy = adminId, CreatedAt = now, UpdatedAt = now },
        };
        await context.Templates.AddRangeAsync(templates);

        // --- Notifications for the admin user ---
        var notifs = new List<Notification>
        {
            new() { UserId = adminId, CaseId = c2.CaseId, NotificationType = NotificationType.DeadlineAlert, Title = "Délai critique — Opposition", Message = "Le délai d'opposition de l'affaire AFF-2025-0002 expire dans 3 jours.", Severity = NotificationSeverity.Critical, IsRead = false, LinkUrl = "/affaires/" + c2.CaseId, CreatedAt = D(0) },
            new() { UserId = adminId, CaseId = c1.CaseId, NotificationType = NotificationType.DeadlineAlert, Title = "Délai d'appel proche", Message = "Le délai d'appel de l'affaire AFF-2025-0001 expire dans 5 jours.", Severity = NotificationSeverity.Warning, IsRead = false, CreatedAt = D(0) },
            new() { UserId = adminId, CaseId = c1.CaseId, NotificationType = NotificationType.HearingReminder, Title = "Audience à venir", Message = "Plaidoirie prévue pour AFF-2025-0001 dans 9 jours (Salle 5).", Severity = NotificationSeverity.Info, IsRead = false, CreatedAt = D(-1) },
            new() { UserId = adminId, CaseId = c1.CaseId, NotificationType = NotificationType.InvoiceToValidate, Title = "Facture à valider", Message = "La facture FAC-2025-0001 (238 000 DA) est en attente de validation.", Severity = NotificationSeverity.Warning, IsRead = false, CreatedAt = D(-2) },
            new() { UserId = adminId, CaseId = c5.CaseId, NotificationType = NotificationType.InvoiceToValidate, Title = "Facture à valider", Message = "La facture FAC-2025-0004 (357 000 DA) est en attente de validation.", Severity = NotificationSeverity.Info, IsRead = true, ReadAt = D(-3), CreatedAt = D(-4) },
            new() { UserId = adminId, NotificationType = NotificationType.System, Title = "Bienvenue", Message = "Le jeu de données de démonstration a été chargé avec succès.", Severity = NotificationSeverity.Info, IsRead = true, ReadAt = D(-6), CreatedAt = D(-7) },
        };
        await context.Notifications.AddRangeAsync(notifs);

        // --- Activity log entries ---
        var logs = new List<ActivityLog>
        {
            new() { UserId = adminId, Action = AuditAction.Login, EntityType = "User", EntityId = adminId, Description = "Connexion administrateur", IpAddress = "10.0.0.12", CreatedAt = D(0) },
            new() { UserId = adminId, Action = AuditAction.Create, EntityType = "Case", EntityId = c2.CaseId, Description = "Création affaire AFF-2025-0002", IpAddress = "10.0.0.12", CreatedAt = D(-35) },
            new() { UserId = adminId, Action = AuditAction.StatusChange, EntityType = "Case", EntityId = c1.CaseId, Description = "Statut → En audience", IpAddress = "10.0.0.12", CreatedAt = D(-60) },
            new() { UserId = adminId, Action = AuditAction.Update, EntityType = "Invoice", EntityId = c3.Invoices.First().InvoiceId, Description = "Validation facture FAC-2025-0002", IpAddress = "10.0.0.12", CreatedAt = D(-20) },
        };
        await context.ActivityLogs.AddRangeAsync(logs);

        await context.SaveChangesAsync();
    }
}
