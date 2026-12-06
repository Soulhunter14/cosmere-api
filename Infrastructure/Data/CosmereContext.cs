using Messages.Database.Entities;
using Messages.Worlds;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class CosmereContext(DbContextOptions<CosmereContext> options) : DbContext(options)
{
    public DbSet<UserEntity> Users { get; set; }
    public DbSet<CampaignEntity> Campaigns { get; set; }
    public DbSet<CampaignMemberEntity> CampaignMembers { get; set; }
    public DbSet<CharacterEntity> Characters { get; set; }
    public DbSet<MetaEntity> Metas { get; set; }
    public DbSet<CharacterRespuestaEntity> CharacterRespuestas { get; set; }
    public DbSet<GlobalNpcEntity> GlobalNpcs { get; set; }
    public DbSet<NpcNoteEntity> NpcNotes { get; set; }
    public DbSet<SessionEntity> Sessions { get; set; }
    public DbSet<SessionProposalEntity> SessionProposals { get; set; }
    public DbSet<ProposalDateEntity> ProposalDates { get; set; }
    public DbSet<ProposalVoteEntity> ProposalVotes { get; set; }
    public DbSet<NoteEntity> Notes { get; set; }
    public DbSet<WeaponCatalogEntity> WeaponCatalog { get; set; }
    public DbSet<ArmorCatalogEntity> ArmorCatalog { get; set; }
    public DbSet<GearItemEntity> GearItems { get; set; }
    public DbSet<CatalogOptionEntity> CatalogOptions { get; set; }
    public DbSet<LockedDayEntity> LockedDays { get; set; }
    public DbSet<DiaryEntryEntity> DiaryEntries { get; set; }
    public DbSet<DiceRollEntity> DiceRolls { get; set; }
    public DbSet<GmScreenEntity> GmScreens { get; set; }
    public DbSet<BookChapterEntity> BookChapters { get; set; }
    public DbSet<CrewSheetEntity> CrewSheets { get; set; }
    public DbSet<GlobalNpcImageEntity> GlobalNpcImages { get; set; }
    public DbSet<EncyclopediaOriginalEntity> EncyclopediaOriginals { get; set; }
    public DbSet<CampaignImageEntity> CampaignImages { get; set; }
    public DbSet<SessionTranscriptLineEntity> SessionTranscriptLines { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // CampaignMember composite key
        modelBuilder.Entity<CampaignMemberEntity>()
            .HasKey(m => new { m.CampaignId, m.UserId });

        // Campaign → GM User
        modelBuilder.Entity<CampaignEntity>()
            .HasOne(c => c.GmUser)
            .WithMany()
            .HasForeignKey(c => c.GmUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Campaign → Members
        modelBuilder.Entity<CampaignMemberEntity>()
            .HasOne(m => m.Campaign)
            .WithMany(c => c.Members)
            .HasForeignKey(m => m.CampaignId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<CampaignMemberEntity>()
            .HasOne(m => m.User)
            .WithMany(u => u.CampaignMemberships)
            .HasForeignKey(m => m.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Campaign → Characters
        modelBuilder.Entity<CharacterEntity>()
            .HasOne(c => c.Campaign)
            .WithMany(c => c.Characters)
            .HasForeignKey(c => c.CampaignId)
            .OnDelete(DeleteBehavior.Cascade);

        // Character → Metas
        modelBuilder.Entity<MetaEntity>()
            .HasOne(m => m.Character)
            .WithMany(c => c.Metas)
            .HasForeignKey(m => m.CharacterId)
            .OnDelete(DeleteBehavior.Cascade);

        // Campaign → NpcNotes
        modelBuilder.Entity<NpcNoteEntity>()
            .HasOne(n => n.Campaign)
            .WithMany()
            .HasForeignKey(n => n.CampaignId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<NpcNoteEntity>()
            .HasOne(n => n.Author)
            .WithMany()
            .HasForeignKey(n => n.AuthorId)
            .OnDelete(DeleteBehavior.Cascade);

        // Campaign → Sessions
        modelBuilder.Entity<SessionEntity>()
            .HasOne(s => s.Campaign)
            .WithMany(c => c.Sessions)
            .HasForeignKey(s => s.CampaignId)
            .OnDelete(DeleteBehavior.Cascade);

        // Campaign → SessionProposals
        modelBuilder.Entity<SessionProposalEntity>()
            .HasOne(p => p.Campaign)
            .WithMany(c => c.Proposals)
            .HasForeignKey(p => p.CampaignId)
            .OnDelete(DeleteBehavior.Cascade);

        // SessionProposal → PromotedSession (optional, no cascade to avoid cycle)
        modelBuilder.Entity<SessionProposalEntity>()
            .HasOne(p => p.PromotedSession)
            .WithMany()
            .HasForeignKey(p => p.PromotedSessionId)
            .OnDelete(DeleteBehavior.SetNull)
            .IsRequired(false);

        // SessionProposal → ProposalDates
        modelBuilder.Entity<ProposalDateEntity>()
            .HasOne(d => d.Proposal)
            .WithMany(p => p.ProposedDates)
            .HasForeignKey(d => d.ProposalId)
            .OnDelete(DeleteBehavior.Cascade);

        // ProposalDate → Session created when that date (or slot) is promoted (optional, no cascade)
        modelBuilder.Entity<ProposalDateEntity>()
            .HasOne(d => d.Session)
            .WithMany()
            .HasForeignKey(d => d.SessionId)
            .OnDelete(DeleteBehavior.SetNull)
            .IsRequired(false);

        // ProposalDate → ProposalVotes
        modelBuilder.Entity<ProposalVoteEntity>()
            .HasOne(v => v.ProposalDate)
            .WithMany(d => d.Votes)
            .HasForeignKey(v => v.ProposalDateId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ProposalVoteEntity>()
            .HasOne(v => v.User)
            .WithMany()
            .HasForeignKey(v => v.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Unique vote per user per date
        modelBuilder.Entity<ProposalVoteEntity>()
            .HasIndex(v => new { v.ProposalDateId, v.UserId })
            .IsUnique();

        // Character → Owner (optional)
        modelBuilder.Entity<CharacterEntity>()
            .HasOne<UserEntity>()
            .WithMany()
            .HasForeignKey(c => c.OwnerId)
            .OnDelete(DeleteBehavior.SetNull)
            .IsRequired(false);

        // Campaign → Notes
        modelBuilder.Entity<NoteEntity>()
            .HasOne(n => n.Campaign)
            .WithMany()
            .HasForeignKey(n => n.CampaignId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<NoteEntity>()
            .HasOne(n => n.FromUser)
            .WithMany()
            .HasForeignKey(n => n.FromUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<NoteEntity>()
            .HasOne(n => n.ToUser)
            .WithMany()
            .HasForeignKey(n => n.ToUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // InviteCode unique index
        modelBuilder.Entity<CampaignEntity>()
            .HasIndex(c => c.InviteCode)
            .IsUnique();

        // User username unique index
        modelBuilder.Entity<UserEntity>()
            .HasIndex(u => u.Username)
            .IsUnique();

        // Catalog world filters (M3, AddWorldToCatalog): objects are filtered by World and options by (World, Category);
        // the options index replaces the former category-only index.
        modelBuilder.Entity<WeaponCatalogEntity>()
            .HasIndex(w => w.World);

        modelBuilder.Entity<ArmorCatalogEntity>()
            .HasIndex(a => a.World);

        modelBuilder.Entity<GearItemEntity>()
            .HasIndex(g => g.World);

        modelBuilder.Entity<CatalogOptionEntity>()
            .HasIndex(o => new { o.World, o.Category });

        // Global NPC world filter (M5, AddWorldToGlobalNpcs): the list is filtered by the world of the campaign.
        modelBuilder.Entity<GlobalNpcEntity>()
            .HasIndex(n => n.World);

        // Campaign → LockedDays
        modelBuilder.Entity<LockedDayEntity>()
            .HasOne(l => l.Campaign)
            .WithMany()
            .HasForeignKey(l => l.CampaignId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<LockedDayEntity>()
            .HasOne(l => l.User)
            .WithMany()
            .HasForeignKey(l => l.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // One lock per user per date per campaign
        modelBuilder.Entity<LockedDayEntity>()
            .HasIndex(l => new { l.CampaignId, l.UserId, l.Date })
            .IsUnique();

        // Campaign → DiaryEntries
        modelBuilder.Entity<DiaryEntryEntity>()
            .HasOne(d => d.Campaign)
            .WithMany()
            .HasForeignKey(d => d.CampaignId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<DiaryEntryEntity>()
            .HasIndex(d => new { d.CampaignId, d.Number })
            .IsUnique();

        modelBuilder.Entity<DiaryEntryEntity>()
            .HasIndex(d => new { d.CampaignId, d.Slug })
            .IsUnique();

        // Campaign → DiceRolls
        modelBuilder.Entity<DiceRollEntity>()
            .HasOne(r => r.Campaign)
            .WithMany()
            .HasForeignKey(r => r.CampaignId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<DiceRollEntity>()
            .HasIndex(r => new { r.CampaignId, r.CreatedAt });

        // Database defaults for the world-specific columns. EF does not read the C# initializers when it generates a
        // migration, so the default is declared here: existing rows (and clients that never send the column) stay on
        // Stormlight. Later migrations add their own lines to this block.
        modelBuilder.Entity<CampaignEntity>()
            .Property(c => c.World)
            .HasDefaultValue(WorldIds.Stormlight);

        // Nacidos de la bruma (M2, AddCharacterMistbornFields): existing characters get empty metalborn data.
        modelBuilder.Entity<CharacterEntity>().Property(c => c.CaminoMetal).HasDefaultValue("");
        modelBuilder.Entity<CharacterEntity>().Property(c => c.CaminoInicial).HasDefaultValue("");
        modelBuilder.Entity<CharacterEntity>().Property(c => c.Poderes).HasDefaultValue("[]");
        modelBuilder.Entity<CharacterEntity>().Property(c => c.Recursos).HasDefaultValue("{}");
        modelBuilder.Entity<CharacterEntity>().Property(c => c.Bendiciones).HasDefaultValueSql("'{}'");
        // Legado (AddCharacterLegado): existing characters have none.
        modelBuilder.Entity<CharacterEntity>().Property(c => c.Legado).HasDefaultValue("");
        // Respuestas del legado (AddCharacterLegadoRespuestas): existing characters have none.
        modelBuilder.Entity<CharacterEntity>().Property(c => c.LegadoRespuestas).HasDefaultValueSql("'{}'");

        // Catalog (M3, AddWorldToCatalog): existing objects and options stay on Stormlight; the migration itself moves the
        // options shared by every world to 'cosmere'.
        modelBuilder.Entity<WeaponCatalogEntity>().Property(w => w.World).HasDefaultValue(WorldIds.Stormlight);
        modelBuilder.Entity<ArmorCatalogEntity>().Property(a => a.World).HasDefaultValue(WorldIds.Stormlight);
        modelBuilder.Entity<GearItemEntity>().Property(g => g.World).HasDefaultValue(WorldIds.Stormlight);
        modelBuilder.Entity<CatalogOptionEntity>().Property(o => o.World).HasDefaultValue(WorldIds.Stormlight);

        // Global NPCs (M5, AddWorldToGlobalNpcs): the adversaries already stored (Caminapiedras) stay on Stormlight.
        modelBuilder.Entity<GlobalNpcEntity>().Property(n => n.World).HasDefaultValue(WorldIds.Stormlight);

        // Hemalurgia (M6, AddCharacterClavos): existing characters have no hemalurgic spikes.
        modelBuilder.Entity<CharacterEntity>().Property(c => c.Clavos).HasDefaultValue("[]");
        // Creación guiada (AddCreacionGuiada): las campañas nacen sin abrirla y las fichas que ya existen cuentan como creadas.
        modelBuilder.Entity<CampaignEntity>().Property(c => c.CreacionPaso).HasDefaultValue(0);
        modelBuilder.Entity<CharacterEntity>().Property(c => c.CreacionCompletada).HasDefaultValue(true);
        modelBuilder.Entity<CharacterEntity>().Property(c => c.CreacionDatos).HasDefaultValue("{}");
        // Pasos cambiables (AddCreacionCambiables): de inicio el director no permite cambiar ningún paso ya respondido.
        modelBuilder.Entity<CampaignEntity>().Property(c => c.CreacionCambiables).HasDefaultValueSql("'{}'");

        // Muerte (AddCharacterMuerte): existing characters are alive and have no stored gear.
        modelBuilder.Entity<CharacterEntity>().Property(c => c.Muerto).HasDefaultValue(false);
        modelBuilder.Entity<CharacterEntity>().Property(c => c.CausaMuerte).HasDefaultValue("");
        modelBuilder.Entity<CharacterEntity>().Property(c => c.EquipoAlMorir).HasDefaultValue("{}");

        // Proposal slots (AddProposalDateSlots): each proposed date is resolved on its own; existing dates start pending and
        // the migration backfills the ones of proposals already resolved.
        modelBuilder.Entity<ProposalDateEntity>().Property(d => d.Status).HasDefaultValue("Pending");

        // Pantalla del director (AddGmScreens): one JSON document per campaign, deleted with it. The key is the campaign id
        // (never generated); Version is a concurrency token so two simultaneous saves of the same version cannot both win.
        modelBuilder.Entity<GmScreenEntity>().HasKey(g => g.CampaignId);
        modelBuilder.Entity<GmScreenEntity>().Property(g => g.CampaignId).ValueGeneratedNever();
        modelBuilder.Entity<GmScreenEntity>()
            .HasOne(g => g.Campaign)
            .WithOne()
            .HasForeignKey<GmScreenEntity>(g => g.CampaignId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<GmScreenEntity>().Property(g => g.State).HasDefaultValue("{}");
        modelBuilder.Entity<GmScreenEntity>().Property(g => g.Version).IsConcurrencyToken();
        // La mesa (AddGmScreenMesa): existing screens have nothing projected to the players yet.
        modelBuilder.Entity<GmScreenEntity>().Property(g => g.Mesa).HasDefaultValue("{}");

        // Libro original (AddBookChapters): the chapters of the adventure book uploaded by the GM, one per number and campaign,
        // deleted with it
        modelBuilder.Entity<BookChapterEntity>().HasIndex(c => new { c.CampaignId, c.Number }).IsUnique();
        modelBuilder.Entity<BookChapterEntity>()
            .HasOne(c => c.Campaign)
            .WithMany()
            .HasForeignKey(c => c.CampaignId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<BookChapterEntity>().Property(c => c.Md).HasDefaultValue("");

        // La banda (AddCrewSheets): the crew sheet of a campaign as one JSON document plus the GM's private part, one row per
        // campaign, deleted with it. As in GmScreens, the key is the campaign id and Version is a concurrency token. SharedWith
        // (bigint[]) lists the players who may read it.
        modelBuilder.Entity<CrewSheetEntity>().HasKey(c => c.CampaignId);
        modelBuilder.Entity<CrewSheetEntity>().Property(c => c.CampaignId).ValueGeneratedNever();
        modelBuilder.Entity<CrewSheetEntity>()
            .HasOne(c => c.Campaign)
            .WithOne()
            .HasForeignKey<CrewSheetEntity>(c => c.CampaignId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<CrewSheetEntity>().Property(c => c.State).HasDefaultValue("{}");
        modelBuilder.Entity<CrewSheetEntity>().Property(c => c.GmState).HasDefaultValue("{}");
        modelBuilder.Entity<CrewSheetEntity>().Property(c => c.SharedWith).HasDefaultValueSql("'{}'");
        modelBuilder.Entity<CrewSheetEntity>().Property(c => c.Version).IsConcurrencyToken();

        // Fichas del libro (AddGlobalNpcImages): an adversary's stat block and tactics as its book prints them, one image per kind,
        // deleted with the adversary. In a table of their own, so listing the catalog never loads the images.
        modelBuilder.Entity<GlobalNpcImageEntity>().HasIndex(i => new { i.GlobalNpcId, i.Kind }).IsUnique();
        modelBuilder.Entity<GlobalNpcImageEntity>()
            .HasOne(i => i.GlobalNpc)
            .WithMany()
            .HasForeignKey(i => i.GlobalNpcId)
            .OnDelete(DeleteBehavior.Cascade);

        // Originales de la enciclopedia (AddEncyclopediaOriginals): the book's text and mini-PDF of each encyclopedia entry, one row
        // per world, section and key, shared by every campaign of the world. Md and Pdf are null until uploaded.
        modelBuilder.Entity<EncyclopediaOriginalEntity>().HasIndex(o => new { o.World, o.Section, o.Key }).IsUnique();

        // Imagenes de la mesa (AddCampaignImages): what the GM shows to the players at the table, deleted with the campaign. In a
        // table of their own, so listing them never loads the bytes.
        modelBuilder.Entity<CampaignImageEntity>().HasIndex(i => i.CampaignId);
        modelBuilder.Entity<CampaignImageEntity>()
            .HasOne(i => i.Campaign)
            .WithMany()
            .HasForeignKey(i => i.CampaignId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<CampaignImageEntity>().Property(i => i.Name).HasMaxLength(120);

        // Transcripción (AddSessionTranscript): lines heard on the session's call and notes taken from them, read in order of
        // their id and deleted with the campaign. A sender's key is unique per campaign, so a line sent twice is stored once.
        modelBuilder.Entity<SessionTranscriptLineEntity>().HasIndex(l => new { l.CampaignId, l.Id });
        modelBuilder.Entity<SessionTranscriptLineEntity>().HasIndex(l => new { l.CampaignId, l.Clave }).IsUnique().HasFilter("\"Clave\" IS NOT NULL");
        modelBuilder.Entity<SessionTranscriptLineEntity>()
            .HasOne(l => l.Campaign)
            .WithMany()
            .HasForeignKey(l => l.CampaignId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<SessionTranscriptLineEntity>().Property(l => l.Tipo).HasMaxLength(10);
        modelBuilder.Entity<SessionTranscriptLineEntity>().Property(l => l.Quien).HasMaxLength(80).HasDefaultValue("");
        modelBuilder.Entity<SessionTranscriptLineEntity>().Property(l => l.Etiqueta).HasMaxLength(40).HasDefaultValue("");
        modelBuilder.Entity<SessionTranscriptLineEntity>().Property(l => l.Texto).HasMaxLength(4000);
        modelBuilder.Entity<SessionTranscriptLineEntity>().Property(l => l.Estado).HasMaxLength(12).HasDefaultValue("");
        modelBuilder.Entity<SessionTranscriptLineEntity>().Property(l => l.Clave).HasMaxLength(120);

        // Respuestas del personaje (AddSesionCreacionYRespuestas): el registro genérico de preguntas y respuestas de la creación guiada
        // y de las decisiones de la mesa, una fila por pregunta y personaje (clave única), borradas con él.
        modelBuilder.Entity<CharacterRespuestaEntity>().HasIndex(r => new { r.CharacterId, r.Clave }).IsUnique();
        modelBuilder.Entity<CharacterRespuestaEntity>()
            .HasOne(r => r.Character)
            .WithMany(c => c.Respuestas)
            .HasForeignKey(r => r.CharacterId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<CharacterRespuestaEntity>().Property(r => r.Detalle).HasDefaultValue("{}");
        // Lo hecho al aplicar (AddRespuestaAplicado): existing rows have nothing recorded.
        modelBuilder.Entity<CharacterRespuestaEntity>().Property(r => r.Aplicado).HasDefaultValue("{}");
        // Sesión de creación (misma migración): las campañas existentes la tienen pendiente.
        modelBuilder.Entity<CampaignEntity>().Property(c => c.SesionCreacionEstado).HasDefaultValue(Messages.Creacion.SesionCreacionEstados.Pendiente);
        modelBuilder.Entity<CampaignEntity>().Property(c => c.SesionCreacionGuion).HasDefaultValue("");
        modelBuilder.Entity<CampaignEntity>().Property(c => c.SesionCreacionMesaId).HasDefaultValue("");
        // Pericias (AddCharacterPericias): existing sheets have none.
        modelBuilder.Entity<CharacterEntity>().Property(c => c.Pericias).HasDefaultValueSql("'{}'");
    }
}
