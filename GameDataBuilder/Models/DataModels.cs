using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using GameDataBuilder;
using System.Numerics;
using Microsoft.EntityFrameworkCore;
using GameDataBuilder.Views;
using Microsoft.EntityFrameworkCore.Infrastructure.Internal;
using System.Diagnostics;
using static System.Reflection.Metadata.BlobBuilder;
using System.Xml.Linq;
using CommunityToolkit.WinUI.Behaviors;

namespace EFModeling.EntityProperties.FluentAPI.Required
{
    public static class PocoLoadingExtensions
    {
        public static TRelated Load<TRelated>(
            this Action<object, string> loader,
            object entity,
            ref TRelated navigationField,
            [CallerMemberName] string navigationName = null)
            where TRelated : class
        {
            loader?.Invoke(entity, navigationName);

            return navigationField;
        }
    }

    [EntityTypeConfiguration(typeof(ValueTypeConfiguration))]
    public class ValueModel : BaseBind
    {
        private double val = 1;
        public double Val { get { return val; } set { SetProperty(ref val, value); } }
        private double max = 1;
        public double Max { get { return max; } set { SetProperty(ref max, value); } }
        private double maxMult = 1;
        public double MaxMult { get { return maxMult; } set { SetProperty(ref maxMult, value); } }
        private double gainMult = 1;
        public double GainMult { get { return gainMult; } set { SetProperty(ref gainMult, value); } }
        private double lossMult = 1;
        public double LossMult { get { return lossMult; } set { SetProperty(ref lossMult, value); } }
    }

    [EntityTypeConfiguration(typeof(LocalizationTypeConfiguration))]
    public class LocalizationModel : BaseBind
    {
        private string name = string.Empty;
        public string Name { get { return name; } set { SetProperty(ref name, value); } }
        private string? abbreviated;
        public string? Abbreviated { get { return abbreviated; } set { SetProperty(ref abbreviated, value); } }
        private string? description;
        public string? Description { get { return description; } set { SetProperty(ref description, value); } }
        private LanguageDefModel language;
        public LanguageDefModel Language { get { return language; } set { SetProperty(ref language, value); } }
    }

    [EntityTypeConfiguration(typeof(TransformTypeConfiguration))]
    public class TransformModel : BaseBind
    {
        public double? LocX { get; set; }
        public double? LocY { get; set; }
        public double? LocZ { get; set; }
        public double? RotX { get; set; }
        public double? RotY { get; set; }
        public double? RotZ { get; set; }
        public double? ScaleX { get; set; }
        public double? ScaleY { get; set; }
        public double? ScaleZ { get; set; }

        public Dictionary<string, double?> GetLoc()
        {
            Dictionary<string, double?> ret = new Dictionary<string, double?>();
            ret.Add("X", LocX);
            ret.Add("Y", LocX);
            ret.Add("Z", LocX);
            return ret;
        }
        public Dictionary<string, double?> GetRot()
        {
            Dictionary<string, double?> ret = new Dictionary<string, double?>();
            ret.Add("X", RotX);
            ret.Add("Y", RotY);
            ret.Add("Z", RotZ);
            return ret;
        }
        public Dictionary<string, double?> GetScale()
        {
            Dictionary<string, double?> ret = new Dictionary<string, double?>();
            ret.Add("X", ScaleX);
            ret.Add("Y", ScaleY);
            ret.Add("Z", ScaleZ);
            return ret;
        }
    }

    [EntityTypeConfiguration(typeof(TimerTypeConfiguration))]
    public class TimerModel : BaseBind
    {
        private double startDelay = 0.0;
        public double StartDelay { get { return startDelay; } set { SetProperty(ref startDelay, value); } }
        private double tickTime = 1.0;
        public double TickTime { get { return tickTime; } set { SetProperty(ref tickTime, value); } }
        private int tickCount = 1;
        public int TickCount { get { return tickCount; } set { SetProperty(ref tickCount, value); } }
        private int tickOnStart = 0;
        public int TickOnStart { get { return tickOnStart; } set { SetProperty(ref tickOnStart, value); } }
    }

    [EntityTypeConfiguration(typeof(ActionTypeConfiguration))]
    public class ActionModel : BaseBind
    {
        private int id;
        public int ID { get { return id; } set { SetProperty(ref id, value); } }

        private string name = string.Empty;
        public string Name { get { return name; } set { SetProperty(ref name, value); } }

        private LocalizationModel localization = new LocalizationModel();
        public LocalizationModel Localization { get { return localization; } set { SetProperty(ref localization, value); } }

        private TriggerModel? trigger = new TriggerModel();
        public TriggerModel? Trigger { get { return trigger; } set { SetProperty(ref trigger, value); } }

        private AnimStateModel? animState;
        public AnimStateModel? AnimState { get { return animState; } set { SetProperty(ref animState, value); } }
        }

    [EntityTypeConfiguration(typeof(AttributeTypeConfiguration))]
    public partial class AttributeModel : BaseBind
    {
        public AttributeModel() { }
        private AttributeModel(Action<object, string> lazyLoader)
        {
            LazyLoader = lazyLoader;
        }
        private Action<object, string> LazyLoader { get; set; }

        private int id;
        public int ID { get { return id; } set { SetProperty(ref id, value); } }
        private string name = string.Empty;
        public string Name { get { return name; } set { SetProperty(ref name, value); } }
        private int isActive;
        public int IsActive 
        { 
            get { return isActive; } 
            set 
            { 
                SetProperty(ref isActive, value);
                isActiveBool = GetIsActive();
            } 
        }
        public bool GetIsActive() { if(isActive == 0) return false; else return true; }
        private bool _isActiveBool;
        public bool isActiveBool 
        { 
            get { return _isActiveBool; } 
            set 
            { 
                SetProperty(ref _isActiveBool, value);
                if (!value) IsActive = 0; else IsActive = 1; 
            } 
        }
        private AttributeTypeDefModel attributeType;
        public AttributeTypeDefModel AttributeType { get { return attributeType; } set { SetProperty(ref attributeType, value); } }
        private ValueModel val;
        public ValueModel Val { get { return val; } set { SetProperty(ref val, value); } }
        private DataContainerModel dataContainer;
        public DataContainerModel DataContainer { get { return dataContainer; } set { SetProperty(ref dataContainer, value); } }
        private AttributeModel? parent;
        public AttributeModel? Parent { get { return parent; } set { SetProperty(ref parent, value); } }
        private LocalizationModel localization;
        public LocalizationModel Localization { get { return localization; } set { SetProperty(ref localization, value); } }

        private ObservableCollection<AttributeTrackModel> tracks;
        public ObservableCollection<AttributeTrackModel> Tracks
        {
            get => LazyLoader.Load(this, ref tracks);
            set { SetProperty(ref tracks, value); }
        }

        private ObservableCollection<AliasDefModel> alias;
        public ObservableCollection<AliasDefModel> Alias
        {
            get => LazyLoader.Load(this, ref alias);
            set { SetProperty(ref alias, value); }
        }

        private ObservableCollection<TagDefModel> tags;
        public ObservableCollection<TagDefModel> Tags 
        { 
            get => LazyLoader.Load(this, ref tags);
            set { SetProperty(ref tags, value); }
        }
    }

    [EntityTypeConfiguration(typeof(ScopeTypeConfiguration))]
    public class ScopeModel : BaseBind
    {
        public ScopeModel() { }
        private ScopeModel(Action<object, string> lazyLoader)
        {
            LazyLoader = lazyLoader;
        }
        private Action<object, string> LazyLoader { get; set; }

        private int id;
        public int ID { get { return id; } set { SetProperty(ref id, value); } }
        private string name = string.Empty;
        public string Name { get { return name; } set { SetProperty(ref name, value); } }
        
        private ScopeTypeDefModel scopeType;
        public ScopeTypeDefModel ScopeType { get { return scopeType; } set { SetProperty(ref scopeType, value); } }
        
        private DataContainerModel dataContainer;
        public DataContainerModel DataContainer { get { return dataContainer; } set { SetProperty(ref dataContainer, value); } }

        private TriggerModel? trigger;
        public TriggerModel? Trigger { get { return trigger; } set { SetProperty(ref trigger, value); } }
    }

    [EntityTypeConfiguration(typeof(AttributeTrackTypeConfiguration))]
    public class AttributeTrackModel : BaseBind
    {
        public AttributeTrackModel() { }
        private AttributeTrackModel(Action<object, string> lazyLoader)
        {
            LazyLoader = lazyLoader;
        }
        private Action<object, string> LazyLoader { get; set; }

        private int id;
        public int ID { get { return id; } set { SetProperty(ref id, value); } }

        private string name = "New_Attribute_Track";
        public string Name { get { return name; } set { SetProperty(ref name, value); } }

        private int isLocal = 1;
        public int IsLocal { get { return isLocal; } set { SetProperty(ref isLocal, value); } }

        private int isRecurring = 0;
        public int IsRecurring { get { return isRecurring; } set { SetProperty(ref isRecurring, value); } }

        private int level = 1;
        public int Level { get { return level; } set { SetProperty(ref level, value); } }

        private TriggerModel? trigger;
        public TriggerModel? Trigger { get { return trigger; } set { SetProperty(ref trigger, value); } }

        private ObservableCollection<ActionModel> actions;
        public ObservableCollection<ActionModel> Actions
        {
            get => LazyLoader.Load(this, ref actions);
            set { SetProperty(ref actions, value); }
        }

        private TimerModel? tickTimer;
        public TimerModel? TickTimer { get { return tickTimer; } set { SetProperty(ref tickTimer, value); } }

        private ObservableCollection<ModifierModel> modifiers = new ObservableCollection<ModifierModel>();
        public ObservableCollection<ModifierModel> Modifiers
        {
            get => LazyLoader.Load(this, ref modifiers);
            set { SetProperty(ref modifiers, value); }
        }
    }

    // Attribute Groups are a separate entity that holds Attribute references heirarchically by name
    [EntityTypeConfiguration(typeof(AttributeGroupTypeConfiguration))]
    public class AttributeGroupModel : BaseBind
    {
        public AttributeGroupModel() { }
        private AttributeGroupModel(Action<object, string> lazyLoader)
        {
            LazyLoader = lazyLoader;
        }
        private Action<object, string> LazyLoader { get; set; }

        private int id;
        public int ID { get { return id; } set { SetProperty(ref id, value); } }

        private string name = "New_Attribute_Group";
        public string Name { get { return name; } set { SetProperty(ref name, value); } }

        private ObservableCollection<AttributeGroupPriorityModel> attributePriorities;
        public ObservableCollection<AttributeGroupPriorityModel> AttributePriorities
        {
            get => LazyLoader.Load(this, ref attributePriorities);
            set { SetProperty(ref attributePriorities, value); }
        }

        private ObservableCollection<AliasDefModel> alias;
        public ObservableCollection<AliasDefModel> Alias
        {
            get => LazyLoader.Load(this, ref alias);
            set { SetProperty(ref alias, value); }
        }
    }

    [EntityTypeConfiguration(typeof(AttributeGroupPriorityTypeConfiguration))]
    public class AttributeGroupPriorityModel : BaseBind
    {
        private int id;
        public int ID { get { return id; } set { SetProperty(ref id, value); } }

        private AttributeModel att = new AttributeModel();
        public AttributeModel Att { get { return att; } set { SetProperty(ref att, value); } }

        private int level = 0;
        public int Level { get { return level; } set { SetProperty(ref level, value); } }
    }

    [EntityTypeConfiguration(typeof(ModifierTypeConfiguration))]
    public class ModifierModel : BaseBind
    {
        public ModifierModel() { }
        private ModifierModel(Action<object, string> lazyLoader)
        {
            LazyLoader = lazyLoader;
        }
        private Action<object, string> LazyLoader { get; set; }

        private int id;
        public int ID { get { return id; } set { SetProperty(ref id, value); } }

        private string name = "New_Modifier";
        public string Name { get { return name; } set { SetProperty(ref name, value); } }

        private int isActive = 0;
        public int IsActive { get { return isActive; } set { SetProperty(ref isActive, value); } }
        public bool Is_Active { 
            get { if (IsActive == 0) { return false; } else { return true; } } 
            set { if (value) { IsActive = 1; } else { IsActive = 0; } }
        }

        private DataContainerModel dataContainer = new DataContainerModel();
        public DataContainerModel DataContainer { get { return dataContainer; } set { SetProperty(ref dataContainer, value); } }

        private ObservableCollection<ModifierChangesModel> modifications = new ObservableCollection<ModifierChangesModel>();
        public ObservableCollection<ModifierChangesModel> Modifications
        {
            get => LazyLoader.Load(this, ref modifications);
            set { SetProperty(ref modifications, value); }
        }

        private LocalizationModel localization = new LocalizationModel();
        public LocalizationModel Localization { get { return localization; } set { SetProperty(ref localization, value); } }

        private TriggerModel? trigger;
        public TriggerModel? Trigger { get { return trigger; } set { SetProperty(ref trigger, value); } }
    }

    [EntityTypeConfiguration(typeof(ModifierChangesTypeConfiguration))]
    public class ModifierChangesModel : BaseBind
    {
        private int id;
        public int ID { get { return id; } set { SetProperty(ref id, value); } }

        private ValueModel val = new ValueModel();
        public ValueModel Val { get { return val; } set { SetProperty(ref val, value); } }

        private AttributeModel att = new AttributeModel();
        public AttributeModel Att { get { return att; } set { SetProperty(ref att, value); } }

        private ScopeModel scope = new ScopeModel();
        public ScopeModel Scope { get { return scope; } set { SetProperty(ref scope, value); } }
        //public ModifierModel Modifier { get; set; }
    }

    [EntityTypeConfiguration(typeof(TriggerTypeConfiguration))]
    public class TriggerModel : BaseBind
    {
        public TriggerModel() { }
        private TriggerModel(Action<object, string> lazyLoader)
        {
            LazyLoader = lazyLoader;
        }
        private Action<object, string> LazyLoader { get; set; }

        private int id;
        public int ID
        {
            get { return id; }
            set { SetProperty(ref id, value); }
        }

        private string name;
        public string Name
        {
            get { return name; }
            set { SetProperty(ref name, value); }
        }

        private int isActive;
        public int IsActive
        {
            get { return isActive; }
            set { SetProperty(ref isActive, value); }
        }

        private DataContainerModel dataContainer;
        public DataContainerModel DataContainer
        {
            get { return dataContainer; }
            set { SetProperty(ref dataContainer, value); }
        }

        private LocalizationModel localization;
        public LocalizationModel Localization
        {
            get { return localization; }
            set { SetProperty(ref localization, value); }
        }

        private ObservableCollection<TriggerGroupModel> triggerGroups;
        public ObservableCollection<TriggerGroupModel> TriggerGroups
        {
            get => LazyLoader.Load(this, ref triggerGroups);
            set { SetProperty(ref triggerGroups, value); }
        }
    }

    [EntityTypeConfiguration(typeof(TriggerGroupTypeConfiguration))]
    public class TriggerGroupModel : BaseBind
    {
        public TriggerGroupModel() { }
        private TriggerGroupModel(Action<object, string> lazyLoader)
        {
            LazyLoader = lazyLoader;
        }

        private Action<object, string> LazyLoader { get; set; }

        private TriggerGroupTypeDefModel triggerCheckType;
        public TriggerGroupTypeDefModel TriggerCheckType
        {
            get { return triggerCheckType; }
            set { SetProperty(ref triggerCheckType, value); }
        }

        private ObservableCollection<TriggerCheckModel> triggerChecks;
        public ObservableCollection<TriggerCheckModel> TriggerChecks
        {
            get => LazyLoader.Load(this, ref triggerChecks);
            set { SetProperty(ref triggerChecks, value); }
        }
    }

    [EntityTypeConfiguration(typeof(TriggerCheckTypeConfiguration))]
    public class TriggerCheckModel : BaseBind
    {
        private TriggerActionTypeDefModel actionType;
        public TriggerActionTypeDefModel ActionType 
        {
            get { return actionType; }
            set { SetProperty(ref actionType, value); }
        }

        private ValueModel val;
        public ValueModel Val
        {
            get { return val; }
            set { SetProperty(ref val, value); }
        }

        private AttributeModel att;
        public AttributeModel Att
        {
            get { return att; }
            set { SetProperty(ref att, value); }
        }
    }

    [EntityTypeConfiguration(typeof(PawnTypeConfiguration))]
    public class PawnModel : BaseBind
    {
        public PawnModel() { }
        private PawnModel(Action<object, string> lazyLoader)
        {
            LazyLoader = lazyLoader;
        }
        private Action<object, string> LazyLoader { get; set; }

        private int id;
        public int ID { get { return id; } set { SetProperty(ref id, value); } }

        private string name = "New_Pawn";
        public string Name { get { return name; } set { SetProperty(ref name, value); } }

        private int isActive = 0;
        public int IsActive { get; set; }

        private PawnModel? extends;
        public PawnModel? Extends { get { return extends; } set { SetProperty(ref extends, value); } }

        private DataContainerModel dataContainer;
        public DataContainerModel DataContainer { get { return dataContainer; } set { SetProperty(ref dataContainer, value); } }

        private LocalizationModel localization = new LocalizationModel();
        public LocalizationModel Localization { get { return localization; } set { SetProperty(ref localization, value); } }

        private PawnTypeDefModel pawnType;
        public PawnTypeDefModel PawnType { get { return pawnType; } set { SetProperty(ref pawnType, value); } }

        private ObservableCollection<PawnAttributeModel> attributes;
        public ObservableCollection<PawnAttributeModel> Attributes
        {
            get => LazyLoader.Load(this, ref attributes);
            set { SetProperty(ref attributes, value); }
        }

        private ObservableCollection<PawnSlotModel> slots = new ObservableCollection<PawnSlotModel>();
        public ObservableCollection<PawnSlotModel> Slots
        {
            get => LazyLoader.Load(this, ref slots);
            set { SetProperty(ref slots, value); }
        }
    }

    [EntityTypeConfiguration(typeof(PawnAttributeTypeConfiguration))]
    public class PawnAttributeModel : BaseBind
    {
        private int id;
        public int ID { get { return id; } set { SetProperty(ref id, value); } }

        private AttributeModel att = new AttributeModel();
        public AttributeModel Att { get { return att; } set { SetProperty(ref att, value); } }

        private ValueModel val = new ValueModel();
        public ValueModel Val { get { return val; } set { SetProperty(ref val, value); } }
    }

    [EntityTypeConfiguration(typeof(PawnSlotTypeConfiguration))]
    public class PawnSlotModel : BaseBind
    {
        public PawnSlotModel() { }
        private PawnSlotModel(Action<object, string> lazyLoader)
        {
            LazyLoader = lazyLoader;
        }
        private Action<object, string> LazyLoader { get; set; }

        private int id;
        public int ID { get { return id; } set { SetProperty(ref id, value); } }

        private string name = "New_Pawn_Slot";
        public string Name { get { return name; } set { SetProperty(ref name, value); } }

        private PawnSlotModel? extends;
        public PawnSlotModel? Extends { get { return extends; } set { SetProperty(ref extends, value); } }

        private ObservableCollection<TriggerModel> allowedTriggers = new ObservableCollection<TriggerModel>();
        public ObservableCollection<TriggerModel> AllowedTriggers
        {
            get => LazyLoader.Load(this, ref allowedTriggers);
            set { SetProperty(ref allowedTriggers, value); }
        }

        private DataContainerModel dataContainer;
        public DataContainerModel DataContainer { get { return dataContainer; } set { SetProperty(ref dataContainer, value); } }

        private LocalizationModel localization = new LocalizationModel();
        public LocalizationModel Localization { get { return localization; } set { SetProperty(ref localization, value); } }

        private PawnModel contentPawn;
        public PawnModel ContentPawn { get { return contentPawn; } set { SetProperty(ref contentPawn, value); } }

        private ObservableCollection<ModifierModel> removalModifiers;
        public ObservableCollection<ModifierModel> RemovalModifiers
        {
            get => LazyLoader.Load(this, ref removalModifiers);
            set { SetProperty(ref removalModifiers, value); }
        }

        private ObservableCollection<ModifierModel> installationModifiers;
        public ObservableCollection<ModifierModel> InstallationModifiers
        {
            get => LazyLoader.Load(this, ref installationModifiers);
            set { SetProperty(ref installationModifiers, value); }
        }
    }

    [EntityTypeConfiguration(typeof(GeneTypeDefTypeConfiguration))]
    public class GeneTypeDefModel : BaseBind
    {
        private int id;
        public int ID { get { return id; } set { SetProperty(ref id, value); } }

        private string name = "New_Gene_Type";
        public string Name { get { return name; } set { SetProperty(ref name, value); } }

        private double strength = 0;
        public double Strength { get { return strength; } set { SetProperty(ref strength, value); } }

        //public string Complimentary { get; set; }
        //public string Supplementary { get; set; }
    }

    [EntityTypeConfiguration(typeof(StringDefTypeConfiguration))]
    public class StringDefModel : BaseBind
    {
        private int id;
        public int ID { get { return id; } set { SetProperty(ref id, value); } }

        private string? name;
        public string? Name { get { return name; } set { SetProperty(ref name, value); } }

        private string? toolTip;
        public string? ToolTip { get { return toolTip; } set { SetProperty(ref toolTip, value); } }

        public StringDefModel ToStringDef()
        {
            StringDefModel ret = new StringDefModel();
            ret.Name = Name;
            ret.ID = ID;
            ret.ToolTip = ToolTip;
            return ret;
        }
    }

    [EntityTypeConfiguration(typeof(PawnTypeDefTypeConfiguration))]
    public class PawnTypeDefModel : StringDefModel { }

    [EntityTypeConfiguration(typeof(AttributeTypeDefTypeConfiguration))]
    public class AttributeTypeDefModel : StringDefModel { }

    [EntityTypeConfiguration(typeof(TriggerGroupTypeDefTypeConfiguration))]
    public class TriggerGroupTypeDefModel : StringDefModel { }

    [EntityTypeConfiguration(typeof(TriggerActionTypeDefTypeConfiguration))]
    public class TriggerActionTypeDefModel : StringDefModel { }

    [EntityTypeConfiguration(typeof(LanguageDefTypeConfiguration))]
    public class LanguageDefModel : StringDefModel { }

    [EntityTypeConfiguration(typeof(TagDefTypeConfiguration))]
    public class TagDefModel : StringDefModel { }

    [EntityTypeConfiguration(typeof(DataContainerTypeConfiguration))]
    public class DataContainerModel : StringDefModel { }

    [EntityTypeConfiguration(typeof(AliasTypeConfiguration))]
    public class AliasDefModel : StringDefModel { }

    [EntityTypeConfiguration(typeof(AnimStateTypeConfiguration))]
    public class AnimStateModel : StringDefModel { }

    [EntityTypeConfiguration(typeof(ScopeDefTypeConfiguration))]
    public class ScopeTypeDefModel : StringDefModel { }

    [EntityTypeConfiguration(typeof(ActionDefTypeConfiguration))]
    public class ActionTypeDefModel : StringDefModel { }

    [EntityTypeConfiguration(typeof(EventDefTypeConfiguration))]
    public class EventTypeDefModel : StringDefModel { }
}

