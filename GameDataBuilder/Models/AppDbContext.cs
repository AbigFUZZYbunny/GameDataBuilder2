using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using GameDataBuilder.Pages;
using GameDataBuilder.Views;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Windows.UI;

namespace EFModeling.EntityProperties.FluentAPI.Required
{
    internal class AppDbContext : DbContext
    {
        private MainView mainView => MainPage.Current.mainView;

        public DbSet<AttributeModel> Attributes { get; set; }
        public DbSet<AttributeTrackModel> AttributeTracks { get; set; }
        public DbSet<AttributeGroupModel> AttributeGroups { get; set; }
        public DbSet<ModifierModel> Modifiers { get; set; }
        //public DbSet<ModifierChangesModel> ModifiersChanges { get; set; }
        public DbSet<TriggerModel> Triggers { get; set; }
        public DbSet<PawnModel> Pawns { get; set; }
        public DbSet<PawnSlotModel> PawnSlots { get; set; }
        public DbSet<ActionModel> Actions { get; set; }
        public DbSet<ScopeModel> Scopes { get; set; }
        public DbSet<AttributeTypeDefModel> DefinesAttributeTypes { get; set; }
        public DbSet<PawnTypeDefModel> DefinesPawnTypes { get; set; }
        public DbSet<TriggerGroupTypeDefModel> DefinesTriggerGroupTypes { get; set; }
        public DbSet<TriggerActionTypeDefModel> DefinesTriggerActionTypes { get; set; }
        public DbSet<LanguageDefModel> DefinesLanguages { get; set; }
        public DbSet<AnimStateModel> DefinesAnimStates { get; set; }
        public DbSet<TagDefModel> Tags { get; set; }
        public DbSet<AliasDefModel> Alias { get; set; }
        public DbSet<ScopeTypeDefModel> DefinesScopeTypes { get; set; }
        public DbSet<GeneTypeDefModel> DefinesGeneTypes { get; set; }
        public DbSet<DataContainerModel> DataContainers { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder
                //.UseLazyLoadingProxies()
                .UseSqlite("Data source=" + mainView.File.Save_Path + "\\" + mainView.modName + ".db")
                .EnableSensitiveDataLogging()
                .UseSeeding((context, _) => {
                    var newDefines = context.Set<PawnTypeDefModel>().FirstOrDefault();
                    if (newDefines == null)
                    {
                        context.Set<AttributeTypeDefModel>().Add(new AttributeTypeDefModel { Name = "Resource", ToolTip = "a trackable resource... health, stamina, mana, etc..." });
                        context.Set<AttributeTypeDefModel>().Add(new AttributeTypeDefModel { Name = "Trait", ToolTip = "things one might be known for or by... fame, accomplishment, physical attribute (beautiful, herculean, etc...), disability, etc..." });
                        context.Set<AttributeTypeDefModel>().Add(new AttributeTypeDefModel { Name = "Stat", ToolTip = "base stat... strength, agility, endurance, etc..." });
                        context.Set<AttributeTypeDefModel>().Add(new AttributeTypeDefModel { Name = "Skill", ToolTip = "trackable experience as skill level... ie... Smithing" });
                        context.Set<AttributeTypeDefModel>().Add(new AttributeTypeDefModel { Name = "Mastery", ToolTip = "detailed skills... ie... Blacksmithing, Weaponsmithing, Armorsmithing, etc..." });
                        context.Set<AttributeTypeDefModel>().Add(new AttributeTypeDefModel { Name = "Effect", ToolTip = "an effect which is applied to the pawn... burning, frozen, slowed, charmed, etc..." });
                        context.Set<AttributeTypeDefModel>().Add(new AttributeTypeDefModel { Name = "Relation", ToolTip = "trackable relation levels and types between pawns... friend, lover, master, pet, slave, etc..." });
                        context.Set<PawnTypeDefModel>().Add(new PawnTypeDefModel { Name = "Character", ToolTip = "intelligent humanoids, those of playable or near-playable races... human, elf, angel, demon, god, android, goblin, orc, troll, etc..." });
                        context.Set<PawnTypeDefModel>().Add(new PawnTypeDefModel { Name = "Item", ToolTip = "inatimate objects, placed or minified" });
                        context.Set<PawnTypeDefModel>().Add(new PawnTypeDefModel { Name = "Plant", ToolTip = "plants, things that progressively grow in certain conditions... trees, bushes, crops, etc..." });
                        context.Set<PawnTypeDefModel>().Add(new PawnTypeDefModel { Name = "Animal", ToolTip = "non-humanoid natural animals" });
                        context.Set<PawnTypeDefModel>().Add(new PawnTypeDefModel { Name = "Monster", ToolTip = "unnatural animals" });
                        context.Set<PawnTypeDefModel>().Add(new PawnTypeDefModel { Name = "Group", ToolTip = "a group or organization in which pawns can have relations with" });
                        context.Set<PawnTypeDefModel>().Add(new PawnTypeDefModel { Name = "Environment", ToolTip = "environmental objects... fire emitter, gas emitter, fluid emitter, lights, etc..." });
                        context.Set<PawnTypeDefModel>().Add(new PawnTypeDefModel { Name = "World", ToolTip = "land data..." });
                        context.Set<TriggerGroupTypeDefModel>().Add(new TriggerGroupTypeDefModel { Name = "OR", ToolTip = "are any of the checks true" });
                        context.Set<TriggerGroupTypeDefModel>().Add(new TriggerGroupTypeDefModel { Name = "AND", ToolTip = "are all of the checks true" });
                        context.Set<TriggerGroupTypeDefModel>().Add(new TriggerGroupTypeDefModel { Name = "NOR", ToolTip = "are none of the checks true" });
                        context.Set<TriggerGroupTypeDefModel>().Add(new TriggerGroupTypeDefModel { Name = "NAND", ToolTip = "are any of the checks false" });
                        context.Set<TriggerActionTypeDefModel>().Add(new TriggerActionTypeDefModel { Name = ">", ToolTip = "scope value is greater than check value" });
                        context.Set<TriggerActionTypeDefModel>().Add(new TriggerActionTypeDefModel { Name = ">=", ToolTip = "scope value is greater than or equal to check value" });
                        context.Set<TriggerActionTypeDefModel>().Add(new TriggerActionTypeDefModel { Name = "==", ToolTip = "scope value is equal to check value" });
                        context.Set<TriggerActionTypeDefModel>().Add(new TriggerActionTypeDefModel { Name = "<=", ToolTip = "scope value is less than or equal to check value" });
                        context.Set<TriggerActionTypeDefModel>().Add(new TriggerActionTypeDefModel { Name = "<", ToolTip = "scope value is less than check value" });
                        //context.Set<ScopeDefModel>().Add(new ScopeDefModel { Name = "SELF", ToolTip = "references self" });
                        //context.Set<ScopeDefModel>().Add(new ScopeDefModel { Name = "ROOT", ToolTip = "references root parent if one exists, otherwise highest level parent, otherwise self" });
                        //context.Set<ScopeDefModel>().Add(new ScopeDefModel { Name = "PAWN", ToolTip = "references a specified pawn, or list of pawns" });
                        context.Set<LanguageDefModel>().Add(new LanguageDefModel { Name = "en_us", ToolTip = "English_US" });
                        context.Set<GeneTypeDefModel>().Add(new GeneTypeDefModel { Name = "A", Strength = 1 });
                        context.Set<GeneTypeDefModel>().Add(new GeneTypeDefModel { Name = "B", Strength = 0.9 });
                        context.Set<GeneTypeDefModel>().Add(new GeneTypeDefModel { Name = "C", Strength = 0.8 });
                        context.Set<GeneTypeDefModel>().Add(new GeneTypeDefModel { Name = "D", Strength = 0.7 });
                        context.Set<GeneTypeDefModel>().Add(new GeneTypeDefModel { Name = "E", Strength = 0.6 });
                        context.Set<GeneTypeDefModel>().Add(new GeneTypeDefModel { Name = "a", Strength = 0.1 });
                        context.Set<GeneTypeDefModel>().Add(new GeneTypeDefModel { Name = "b", Strength = 0.2 });
                        context.Set<GeneTypeDefModel>().Add(new GeneTypeDefModel { Name = "c", Strength = 0.3 });
                        context.Set<GeneTypeDefModel>().Add(new GeneTypeDefModel { Name = "d", Strength = 0.4 });
                        context.Set<GeneTypeDefModel>().Add(new GeneTypeDefModel { Name = "e", Strength = 0.5 });
                        context.Set<DataContainerModel>().Add(new DataContainerModel { Name = "Main" });
                        context.Set<ScopeTypeDefModel>().Add(new ScopeTypeDefModel { Name = "Self" });
                        context.Set<ScopeTypeDefModel>().Add(new ScopeTypeDefModel { Name = "Group Trigger" });
                        context.Set<ScopeTypeDefModel>().Add(new ScopeTypeDefModel { Name = "First Trigger" });
                        context.SaveChanges();
                    }
                })
                .UseAsyncSeeding(async (context, _, cancellationToken) => {
                    var newDefines = await context.Set<AttributeTypeDefModel>().FirstOrDefaultAsync(c => c.ID == 0, cancellationToken);
                    if (newDefines == null)
                    {
                        context.Set<AttributeTypeDefModel>().Add(new AttributeTypeDefModel { Name = "Resource", ToolTip = "a trackable resource... health, stamina, mana, etc..." });
                        context.Set<AttributeTypeDefModel>().Add(new AttributeTypeDefModel { Name = "Trait" });
                        context.Set<AttributeTypeDefModel>().Add(new AttributeTypeDefModel { Name = "Stat", ToolTip = "base stat... strength, agility, endurance, etc..." });
                        context.Set<AttributeTypeDefModel>().Add(new AttributeTypeDefModel { Name = "Skill", ToolTip = "trackable experience as skill level... ie... Smithing" });
                        context.Set<AttributeTypeDefModel>().Add(new AttributeTypeDefModel { Name = "Mastery", ToolTip = "detailed skills... ie... Blacksmithing, Weaponsmithing, Armorsmithing, etc..." });
                        context.Set<AttributeTypeDefModel>().Add(new AttributeTypeDefModel { Name = "Effect", ToolTip = "an effect which is applied to the pawn... burning, frozen, slowed, charmed, etc..." });
                        context.Set<AttributeTypeDefModel>().Add(new AttributeTypeDefModel { Name = "Relation", ToolTip = "trackable relation levels and types between pawns... friend, lover, master, pet, slave, etc..." });
                        context.Set<PawnTypeDefModel>().Add(new PawnTypeDefModel { Name = "Character", ToolTip = "intelligent humanoids, those of playable or near-playable races... human, elf, angel, demon, god, android, goblin, orc, troll, etc..." });
                        context.Set<PawnTypeDefModel>().Add(new PawnTypeDefModel { Name = "Item", ToolTip = "inatimate objects, placed or minified" });
                        context.Set<PawnTypeDefModel>().Add(new PawnTypeDefModel { Name = "Plant", ToolTip = "plants, things that progressively grow in certain conditions... trees, bushes, crops, etc... " });
                        context.Set<PawnTypeDefModel>().Add(new PawnTypeDefModel { Name = "Animal", ToolTip = "non-humanoid natural animals" });
                        context.Set<PawnTypeDefModel>().Add(new PawnTypeDefModel { Name = "Monster", ToolTip = "unnatural animals" });
                        context.Set<PawnTypeDefModel>().Add(new PawnTypeDefModel { Name = "Group", ToolTip = "a group or organization in which pawns can have relations with" });
                        context.Set<PawnTypeDefModel>().Add(new PawnTypeDefModel { Name = "Environment", ToolTip = "environmental objects... fire emitter, gas emitter, fluid emitter, lights, etc..." });
                        context.Set<PawnTypeDefModel>().Add(new PawnTypeDefModel { Name = "World", ToolTip = "land data... " });
                        context.Set<TriggerGroupTypeDefModel>().Add(new TriggerGroupTypeDefModel { Name = "OR", ToolTip = "are any of the checks true" });
                        context.Set<TriggerGroupTypeDefModel>().Add(new TriggerGroupTypeDefModel { Name = "AND", ToolTip = "are all of the checks true" });
                        context.Set<TriggerGroupTypeDefModel>().Add(new TriggerGroupTypeDefModel { Name = "NOR", ToolTip = "are none of the checks true" });
                        context.Set<TriggerGroupTypeDefModel>().Add(new TriggerGroupTypeDefModel { Name = "NAND", ToolTip = "are any of the checks false" });
                        context.Set<TriggerActionTypeDefModel>().Add(new TriggerActionTypeDefModel { Name = ">", ToolTip = "scope value is greater than check value" });
                        context.Set<TriggerActionTypeDefModel>().Add(new TriggerActionTypeDefModel { Name = ">=", ToolTip = "scope value is greater than or equal to check value" });
                        context.Set<TriggerActionTypeDefModel>().Add(new TriggerActionTypeDefModel { Name = "==", ToolTip = "scope value is equal to check value" });
                        context.Set<TriggerActionTypeDefModel>().Add(new TriggerActionTypeDefModel { Name = "<=", ToolTip = "scope value is less than or equal to check value" });
                        context.Set<TriggerActionTypeDefModel>().Add(new TriggerActionTypeDefModel { Name = "<", ToolTip = "scope value is less than check value" });
                        //context.Set<ScopeDefModel>().Add(new ScopeDefModel { Name = "@SELF@", ToolTip = "references self" });
                        //context.Set<ScopeDefModel>().Add(new ScopeDefModel { Name = "@ROOT@", ToolTip = "references root, parent if one exists, otherwise self" });
                        //context.Set<ScopeDefModel>().Add(new ScopeDefModel { Name = "@PAWN@", ToolTip = "references a specified pawn, or list of pawns" });
                        context.Set<LanguageDefModel>().Add(new LanguageDefModel { Name = "en_us", ToolTip = "English_US" });
                        context.Set<GeneTypeDefModel>().Add(new GeneTypeDefModel { Name = "A", Strength = 1 });
                        context.Set<GeneTypeDefModel>().Add(new GeneTypeDefModel { Name = "B", Strength = 0.9 });
                        context.Set<GeneTypeDefModel>().Add(new GeneTypeDefModel { Name = "C", Strength = 0.8 });
                        context.Set<GeneTypeDefModel>().Add(new GeneTypeDefModel { Name = "D", Strength = 0.7 });
                        context.Set<GeneTypeDefModel>().Add(new GeneTypeDefModel { Name = "E", Strength = 0.6 });
                        context.Set<GeneTypeDefModel>().Add(new GeneTypeDefModel { Name = "a", Strength = 0.1 });
                        context.Set<GeneTypeDefModel>().Add(new GeneTypeDefModel { Name = "b", Strength = 0.2 });
                        context.Set<GeneTypeDefModel>().Add(new GeneTypeDefModel { Name = "c", Strength = 0.3 });
                        context.Set<GeneTypeDefModel>().Add(new GeneTypeDefModel { Name = "d", Strength = 0.4 });
                        context.Set<GeneTypeDefModel>().Add(new GeneTypeDefModel { Name = "e", Strength = 0.5 });
                        context.Set<DataContainerModel>().Add(new DataContainerModel { Name = "Main" });
                        context.Set<ScopeTypeDefModel>().Add(new ScopeTypeDefModel { Name = "Self" });
                        context.Set<ScopeTypeDefModel>().Add(new ScopeTypeDefModel { Name = "Group Trigger" });
                        context.Set<ScopeTypeDefModel>().Add(new ScopeTypeDefModel { Name = "First Trigger" });
                        await context.SaveChangesAsync(cancellationToken);
                    }
                });
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

        }
    }

    /// <summary>
    /// MODEL DEFINITION CONFIGURATION!!!
    /// </summary>
    public class LocalizationTypeConfiguration : IEntityTypeConfiguration<LocalizationModel>
    {
        public void Configure(EntityTypeBuilder<LocalizationModel> builder)
        {
            builder
                .Property(b => b.Name);
            builder
                .Property(b => b.Abbreviated)
                .HasMaxLength(5);
            builder
                .Property(b => b.Description);
            builder
                .HasOne(b => b.Language)
                .WithMany()
                .HasPrincipalKey(b => b.Name)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }

    public class ValueTypeConfiguration : IEntityTypeConfiguration<ValueModel>
    {
        public void Configure(EntityTypeBuilder<ValueModel> builder)
        {
            builder
                .Property(b => b.Val);
            builder
                .Property(b => b.Max);
            builder
                .Property(b => b.MaxMult);
            builder
                .Property(b => b.GainMult);
            builder
                .Property(b => b.LossMult);
        }
    }

    public class TransformTypeConfiguration : IEntityTypeConfiguration<TransformModel>
    {
        public void Configure(EntityTypeBuilder<TransformModel> builder)
        {
            builder
                .Property(b => b.LocX);
            builder
                .Property(b => b.LocY);
            builder
                .Property(b => b.LocZ);
            builder
                .Property(b => b.RotX);
            builder
                .Property(b => b.RotY);
            builder
                .Property(b => b.RotZ);
            builder
                .Property(b => b.ScaleX);
            builder
                .Property(b => b.ScaleY);
            builder
                .Property(b => b.ScaleZ);
        }
    }

    public class TimerTypeConfiguration : IEntityTypeConfiguration<TimerModel>
    {
        public void Configure(EntityTypeBuilder<TimerModel> builder)
        {
            builder
                .Property(b => b.TickCount)
                .IsRequired();
            builder
                .Property(b => b.TickTime)
                .IsRequired();
            builder
                .Property(b => b.StartDelay);
            builder
                .Property(b => b.TickOnStart);
        }
    }

    public class ActionTypeConfiguration : IEntityTypeConfiguration<ActionModel>
    {
        public void Configure(EntityTypeBuilder<ActionModel> builder)
        {
            builder
                .Property(b => b.ID)
                .IsRequired();
            builder
                .HasOne(b => b.AnimState)
                .WithMany()
                .HasPrincipalKey(b => b.ID)
                .OnDelete(DeleteBehavior.SetNull);
            builder
                .HasOne(b => b.Trigger)
                .WithMany()
                .HasPrincipalKey(b => b.ID)
                .OnDelete(DeleteBehavior.SetNull);
            builder
                .OwnsOne(b => b.Localization, od => { od.ToTable("ActionLocalization"); });
        }
    }

    public class AttributeTypeConfiguration : IEntityTypeConfiguration<AttributeModel>
    {
        public void Configure(EntityTypeBuilder<AttributeModel> builder)
        {
            builder
                .Property(b => b.ID)
                .ValueGeneratedOnAdd()
                .IsRequired();
            builder
                .Property(b => b.Name);
            builder
                .Property(b => b.IsActive);
            builder
                .OwnsOne(b => b.Val, od =>
                {
                    od.ToTable("AttributeValues");
                });
            builder
                .HasOne(b => b.DataContainer)
                .WithMany()
                .HasPrincipalKey(b => b.Name)
                .OnDelete(DeleteBehavior.SetNull);
            builder
                .HasOne(b => b.AttributeType)
                .WithMany()
                .HasPrincipalKey(b => b.ID)
                .OnDelete(DeleteBehavior.SetNull);
            builder
                .HasOne(b => b.Parent)
                .WithMany()
                .HasPrincipalKey(b => b.ID)
                .OnDelete(DeleteBehavior.SetNull);
            builder
                .HasMany(b => b.Tracks)
                .WithMany()
                .UsingEntity(
                    "AttributeTrackMap");/*,
                    l => l.HasOne(typeof(AttributeModel)).WithMany().HasForeignKey("Attribute_ID").HasPrincipalKey(nameof(AttributeModel.ID)),
                    r => r.HasOne(typeof(AttributeTrackModel)).WithMany().HasForeignKey("Track_ID").HasPrincipalKey(nameof(AttributeTrackModel.ID)),
                    j => j.HasKey("Attribute_ID", "Track_ID"));*/
            builder
                .OwnsOne(b => b.Localization, od => {
                    od.ToTable("AttributeLocalizations");
                });
            builder
                .HasMany(b => b.Alias)
                .WithMany()
                .UsingEntity(
                    "AttributeAlias");/*,
                    l => l.HasOne(typeof(AttributeModel)).WithMany().HasForeignKey("Attribute_ID").HasPrincipalKey(nameof(AttributeModel.ID)),
                    r => r.HasOne(typeof(AliasDefModel)).WithMany().HasForeignKey("Alias_ID").HasPrincipalKey(nameof(AliasDefModel.ID)),
                    j => j.HasKey("Attribute_ID", "Alias_ID"));*/
            builder
                .HasMany(b => b.Tags)
                .WithMany()
                .UsingEntity(
                    "AttributeTags");/*,
                    l => l.HasOne(typeof(AttributeModel)).WithMany().HasForeignKey("Attribute_ID").HasPrincipalKey(nameof(AttributeModel.ID)),
                    r => r.HasOne(typeof(TagDefModel)).WithMany().HasForeignKey("Tag_ID").HasPrincipalKey(nameof(TagDefModel.ID)),
                    j => j.HasKey("Attribute_ID", "Tag_ID"));*/
        }
    }

    public class AttributeTrackTypeConfiguration : IEntityTypeConfiguration<AttributeTrackModel>
    {
        public void Configure(EntityTypeBuilder<AttributeTrackModel> builder)
        {
            builder
                .Property(b => b.ID)
                .IsRequired()
                .ValueGeneratedOnAdd();
            builder
                .Property(b => b.IsRecurring)
                .IsRequired();
            builder
                .Property(b => b.Level)
                .IsRequired();
            builder
                .HasOne(b => b.Trigger)
                .WithMany()
                .HasPrincipalKey(b => b.ID)
                .OnDelete(DeleteBehavior.SetNull);
            builder
                .HasMany(b => b.Actions)
                .WithMany()
                .UsingEntity(
                    "AttributeTrackActions");
            builder
                .OwnsOne(b => b.TickTimer, od => { od.ToTable("AttributeTrackTimers"); });
            builder
                .HasMany(b => b.Modifiers)
                .WithMany()
                .UsingEntity(
                    "AttributeTrackModifiers");
        }
    }

    public class AttributeGroupTypeConfiguration : IEntityTypeConfiguration<AttributeGroupModel>
    {
        public void Configure(EntityTypeBuilder<AttributeGroupModel> builder)
        {
            builder
                .Property(b => b.ID)
                .IsRequired()
                .ValueGeneratedOnAdd();
            builder
                .HasMany(b => b.Alias)
                .WithOne();
            builder
                .HasMany(b => b.AttributePriorities)
                .WithOne();
        }
    }
    public class AttributeGroupPriorityTypeConfiguration : IEntityTypeConfiguration<AttributeGroupPriorityModel>
    {
        public void Configure(EntityTypeBuilder<AttributeGroupPriorityModel> builder)
        {
            builder
                .Property(b => b.ID)
                .IsRequired()
                .ValueGeneratedOnAdd();
            builder
                .HasOne(b => b.Att)
                .WithMany()
                .HasPrincipalKey(b => b.ID)
                .OnDelete(DeleteBehavior.SetNull);
            builder
                .Property(b => b.Level)
                .IsRequired();
        }
    }

    public class ModifierTypeConfiguration : IEntityTypeConfiguration<ModifierModel>
    {
        public void Configure(EntityTypeBuilder<ModifierModel> builder)
        {
            builder
                .Property(b => b.ID)
                .IsRequired()
                .ValueGeneratedOnAdd();
            builder
                .Property(b => b.Name)
                .IsRequired();
            builder
                .Property(b => b.IsActive)
                .IsRequired();
            builder
                .OwnsOne(b => b.Localization, od => { od.ToTable("ModifierLocalization"); });
            builder
                .HasOne(b => b.DataContainer)
                .WithMany()
                .HasPrincipalKey(b => b.Name)
                .OnDelete(DeleteBehavior.SetNull);
            builder
                .HasMany(b => b.Modifications)
                .WithOne();
            builder
                .HasOne(b => b.Trigger)
                .WithMany()
                .HasPrincipalKey(b => b.ID)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }

    public class ModifierChangesTypeConfiguration : IEntityTypeConfiguration<ModifierChangesModel>
    {
        public void Configure(EntityTypeBuilder<ModifierChangesModel> builder)
        {
            builder
                .Property(b => b.ID)
                .IsRequired();
            builder
                .OwnsOne(b => b.Val, od => { od.ToTable("ModificationValues"); });
            builder
                .HasOne(b => b.Att)
                .WithMany()
                .HasPrincipalKey(b => b.ID)
                .OnDelete(DeleteBehavior.SetNull);
            builder
                .HasOne(b => b.Scope)
                .WithMany()
                .HasPrincipalKey(b => b.Name)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }

    public class TriggerTypeConfiguration : IEntityTypeConfiguration<TriggerModel>
    {
        public void Configure(EntityTypeBuilder<TriggerModel> builder)
        {
            builder
                .Property(b => b.ID)
                .IsRequired()
                .ValueGeneratedOnAdd();
            builder
                .Property(b => b.Name)
                .IsRequired();
            builder
                .Property(b => b.IsActive)
                .IsRequired();
            builder
                .OwnsOne(b => b.Localization, od => { od.ToTable("TriggerLocalization"); });
            builder
                .HasOne(b => b.DataContainer)
                .WithMany()
                .HasPrincipalKey(b => b.Name)
                .OnDelete(DeleteBehavior.SetNull);
            builder.
                OwnsMany(b => b.TriggerGroups, od => { od.ToTable("TriggerGroups"); });
        }
    }

    public class TriggerGroupTypeConfiguration : IEntityTypeConfiguration<TriggerGroupModel>
    {
        public void Configure(EntityTypeBuilder<TriggerGroupModel> builder)
        {
            builder
                .HasOne(b => b.TriggerCheckType)
                .WithMany()
                .HasPrincipalKey(b => b.Name)
                .OnDelete(DeleteBehavior.SetNull);
            builder
                .OwnsMany(b => b.TriggerChecks, od => { od.ToTable("TriggerChecks"); });
            /*
            builder
                .HasMany(b => b.Trigger_Checks)
                .WithMany()
                .UsingEntity(
                    "TriggerGroupChecks",
                    l => l.HasOne(typeof(TriggerGroupModel)).WithMany().HasForeignKey("Trigger_Group_ID").HasPrincipalKey(nameof(TriggerGroupModel.ID)),
                    r => r.HasOne(typeof(TriggerCheckModel)).WithMany().HasForeignKey("Trigger_Check_ID").HasPrincipalKey(nameof(TriggerCheckModel.ID)),
                    j => j.HasKey("Trigger_Group_ID", "Trigger_Check_ID"));
            */
        }
    }

    public class TriggerCheckTypeConfiguration : IEntityTypeConfiguration<TriggerCheckModel>
    {
        public void Configure(EntityTypeBuilder<TriggerCheckModel> builder)
        {
            builder
                .HasOne(b => b.ActionType)
                .WithMany()
                .HasPrincipalKey(b => b.ID)
                .OnDelete(DeleteBehavior.SetNull);
            builder
                .OwnsOne(b => b.Val, od => { od.ToTable("TriggerCheckValues"); });
            builder
                .HasOne(b => b.Att)
                .WithMany()
                .HasPrincipalKey(b => b.ID)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }

    public class PawnTypeConfiguration : IEntityTypeConfiguration<PawnModel>
    {
        public void Configure(EntityTypeBuilder<PawnModel> builder)
        {
            builder
                .Property(b => b.ID)
                .IsRequired()
                .ValueGeneratedOnAdd();
            builder
                .Property(b => b.Name)
                .IsRequired();
            builder
                .Property(b => b.IsActive)
                .IsRequired();
            builder
                .HasOne(b => b.Extends)
                .WithMany()
                .HasPrincipalKey(b => b.ID)
                .OnDelete(DeleteBehavior.SetNull);
            builder
                .OwnsOne(b => b.Localization, od => { od.ToTable("PawnLocalizations"); });
            builder
                .HasOne(b => b.DataContainer)
                .WithMany()
                .HasPrincipalKey(b => b.Name)
                .OnDelete(DeleteBehavior.SetNull);
            builder
                .HasOne(b => b.PawnType)
                .WithMany()
                .HasPrincipalKey(b => b.Name)
                .OnDelete(DeleteBehavior.SetNull);
            builder
                .HasMany(b => b.Attributes)
                .WithMany()
                .UsingEntity(
                    "PawnAttributeLevels",
                    l => l.HasOne(typeof(PawnModel)).WithMany().HasForeignKey("Pawn_ID").HasPrincipalKey(nameof(PawnModel.ID)),
                    r => r.HasOne(typeof(PawnAttributeModel)).WithMany().HasForeignKey("Pawn_Attribute_ID").HasPrincipalKey(nameof(PawnAttributeModel.ID)),
                    j => j.HasKey("Pawn_ID", "Pawn_Attribute_ID"));
        }
    }

    public class PawnAttributeTypeConfiguration : IEntityTypeConfiguration<PawnAttributeModel>
    {
        public void Configure(EntityTypeBuilder<PawnAttributeModel> builder)
        {
            builder
                .Property(b => b.ID)
                .IsRequired()
                .ValueGeneratedOnAdd();
            builder
                .HasOne(b => b.Att)
                .WithMany()
                .HasPrincipalKey(b => b.ID)
                .OnDelete(DeleteBehavior.SetNull);
            builder
                .OwnsOne(b => b.Val, od => { od.ToTable("PawnAttributeValues"); });
        }
    }

    public class PawnSlotTypeConfiguration : IEntityTypeConfiguration<PawnSlotModel>
    {
        public void Configure(EntityTypeBuilder<PawnSlotModel> builder)
        {
            builder
                .Property(b => b.ID)
                .IsRequired()
                .ValueGeneratedOnAdd();
            builder
                .Property(b => b.Name)
                .IsRequired();
            builder
                .OwnsOne(b => b.Localization, od => { od.ToTable("PawnSlotLocalizaion"); });
            builder
                .HasOne(b => b.DataContainer)
                .WithMany()
                .HasPrincipalKey(b => b.Name)
                .OnDelete(DeleteBehavior.SetNull);
            builder
                .HasOne(b => b.Extends)
                .WithMany()
                .HasPrincipalKey(b => b.ID)
                .OnDelete(DeleteBehavior.SetNull);
            builder
                .HasMany(b => b.RemovalModifiers)
                .WithMany()
                .UsingEntity(
                    "PawnSlotModifiers");
            builder
                .HasMany(b => b.InstallationModifiers)
                .WithMany()
                .UsingEntity(
                    "PawnSlotModifiers");
            /*builder
                .HasOne(b => b.Allowed_Types)
                .WithMany()
                .HasPrincipalKey(b => b.Name)
                .OnDelete(DeleteBehavior.SetNull);
            builder
                .HasOne(b => b.Allowed_Tags)
                .WithMany()
                .HasPrincipalKey(b => b.Name)
                .OnDelete(DeleteBehavior.SetNull);
            builder
                .HasOne(b => b.Disallowed_Types)
                .WithMany()
                .HasPrincipalKey(b => b.Name)
                .OnDelete(DeleteBehavior.SetNull);
            builder
                .HasOne(b => b.Disallowed_Tags)
                .WithMany()
                .HasPrincipalKey(b => b.Name)
                .OnDelete(DeleteBehavior.SetNull);
            */
        }
    }

    public class GeneTypeDefTypeConfiguration : IEntityTypeConfiguration<GeneTypeDefModel>
    {
        public void Configure(EntityTypeBuilder<GeneTypeDefModel> builder)
        {
            builder
                .Property(b => b.ID)
                .IsRequired()
                .ValueGeneratedOnAdd();
            builder
                .Property(b => b.Name)
                .IsRequired();
            builder
                .Property(b => b.Strength);
        }
    }

    public class ScopeTypeConfiguration : IEntityTypeConfiguration<ScopeModel>
    {
        public void Configure(EntityTypeBuilder<ScopeModel> builder)
        {
            builder
                .Property(b => b.ID)
                .IsRequired()
                .ValueGeneratedOnAdd();
            builder
                .Property(b => b.Name)
                .IsRequired();
            builder
                .HasOne(b => b.DataContainer)
                .WithMany()
                .HasPrincipalKey(b => b.Name)
                .OnDelete(DeleteBehavior.SetNull);
            builder
                .HasOne(b => b.Trigger)
                .WithMany()
                .HasPrincipalKey(b => b.ID)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }

    public class StringDefTypeConfiguration : IEntityTypeConfiguration<StringDefModel>
    {
        public void Configure(EntityTypeBuilder<StringDefModel> builder)
        {
            builder
                .Property(b => b.ID)
                .IsRequired()
                .ValueGeneratedOnAdd();
            builder
                .Property(b => b.Name)
                .IsRequired();
            builder
                .Property(b => b.ToolTip);
        }
    }

    public class PawnTypeDefTypeConfiguration : IEntityTypeConfiguration<PawnTypeDefModel>
    {
        public void Configure(EntityTypeBuilder<PawnTypeDefModel> builder)
        {
            builder
                .Property(b => b.ID)
                .IsRequired()
                .ValueGeneratedOnAdd();
            builder
                .Property(b => b.Name)
                .IsRequired();
            builder
                .Property(b => b.ToolTip);
        }
    }

    public class AttributeTypeDefTypeConfiguration : IEntityTypeConfiguration<AttributeTypeDefModel>
    {
        public void Configure(EntityTypeBuilder<AttributeTypeDefModel> builder)
        {
            builder
                .Property(b => b.ID)
                .IsRequired()
                .ValueGeneratedOnAdd();
            builder
                .Property(b => b.Name);
            builder
                .Property(b => b.ToolTip);
        }
    }

    public class TriggerGroupTypeDefTypeConfiguration : IEntityTypeConfiguration<TriggerGroupTypeDefModel>
    {
        public void Configure(EntityTypeBuilder<TriggerGroupTypeDefModel> builder)
        {
            builder
                .Property(b => b.ID)
                .IsRequired()
                .ValueGeneratedOnAdd();
            builder
                .Property(b => b.Name)
                .IsRequired();
            builder
                .Property(b => b.ToolTip);
        }
    }

    public class TriggerActionTypeDefTypeConfiguration : IEntityTypeConfiguration<TriggerActionTypeDefModel>
    {
        public void Configure(EntityTypeBuilder<TriggerActionTypeDefModel> builder)
        {
            builder
                .Property(b => b.ID)
                .IsRequired()
                .ValueGeneratedOnAdd();
            builder
                .Property(b => b.Name)
                .IsRequired();
            builder
                .Property(b => b.ToolTip);
        }
    }

    public class LanguageDefTypeConfiguration : IEntityTypeConfiguration<LanguageDefModel>
    {
        public void Configure(EntityTypeBuilder<LanguageDefModel> builder)
        {
            builder
                .Property(b => b.ID)
                .IsRequired()
                .ValueGeneratedOnAdd();
            builder
                .Property(b => b.Name)
                .IsRequired();
            builder
                .Property(b => b.ToolTip);
        }
    }

    public class TagDefTypeConfiguration : IEntityTypeConfiguration<TagDefModel>
    {
        public void Configure(EntityTypeBuilder<TagDefModel> builder)
        {
            builder
                .Property(b => b.ID)
                .IsRequired()
                .ValueGeneratedOnAdd();
            builder
                .Property(b => b.Name)
                .IsRequired();
            builder
                .Property(b => b.ToolTip);
        }
    }

    public class DataContainerTypeConfiguration : IEntityTypeConfiguration<DataContainerModel>
    {
        public void Configure(EntityTypeBuilder<DataContainerModel> builder)
        {
            builder
                .Property(b => b.ID)
                .IsRequired()
                .ValueGeneratedOnAdd();
            builder
                .Property(b => b.Name);
            builder
                .Property(b => b.ToolTip);
        }
    }

    public class AliasTypeConfiguration : IEntityTypeConfiguration<AliasDefModel>
    {
        public void Configure(EntityTypeBuilder<AliasDefModel> builder)
        {
            builder
                .Property(b => b.ID)
                .IsRequired()
                .ValueGeneratedOnAdd();
            builder
                .Property(b => b.Name)
                .IsRequired();
            builder
                .Property(b => b.ToolTip);
        }
    }

    public class AnimStateTypeConfiguration : IEntityTypeConfiguration<AnimStateModel>
    {
        public void Configure(EntityTypeBuilder<AnimStateModel> builder)
        {
            builder
                .Property(b => b.ID)
                .IsRequired()
                .ValueGeneratedOnAdd();
            builder
                .Property(b => b.Name)
                .IsRequired();
            builder
                .Property(b => b.ToolTip);
        }
    }

    public class ScopeDefTypeConfiguration : IEntityTypeConfiguration<ScopeTypeDefModel>
    {
        public void Configure(EntityTypeBuilder<ScopeTypeDefModel> builder)
        {
            builder
                .Property(b => b.ID)
                .IsRequired()
                .ValueGeneratedOnAdd();
            builder
                .Property(b => b.Name)
                .IsRequired();
            builder
                .Property(b => b.ToolTip);
        }
    }

    public class ActionDefTypeConfiguration : IEntityTypeConfiguration<ActionTypeDefModel>
    {
        public void Configure(EntityTypeBuilder<ActionTypeDefModel> builder)
        {
            builder
                .Property(b => b.ID)
                .IsRequired()
                .ValueGeneratedOnAdd();
            builder
                .Property(b => b.Name)
                .IsRequired();
            builder
                .Property(b => b.ToolTip);
        }
    }

    public class EventDefTypeConfiguration : IEntityTypeConfiguration<EventTypeDefModel>
    {
        public void Configure(EntityTypeBuilder<EventTypeDefModel> builder)
        {
            builder
                .Property(b => b.ID)
                .IsRequired()
                .ValueGeneratedOnAdd();
            builder
                .Property(b => b.Name)
                .IsRequired();
            builder
                .Property(b => b.ToolTip);
        }
    }
}

