using GameDataBuilder.Pages;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.UI.Xaml;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime;
using System.Collections.ObjectModel;
using EFModeling.EntityProperties.FluentAPI.Required;
using System.Security.Cryptography.X509Certificates;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.Query.Internal.ExpressionTreeFuncletizer;
using System.Xml.Linq;
using Windows.Data.Xml.Dom;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using Windows.ApplicationModel.Resources.Core;
using Microsoft.UI.System;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using System.Drawing;
using static GameDataBuilder.Pages.AttributeTreeItem;
using Microsoft.UI.Xaml.Data;
using System.Runtime.InteropServices;

namespace GameDataBuilder.Views
{
    public class TriggerDetailView : BaseBind
    {
        public MainView mainView => MainPage.Current.mainView;
        //public TriggersView triggerView => TriggersPage.Current.triggersView;
        private TriggerModel _trigger;
        public TriggerModel trigger
        {
            get { return _trigger; }
            set
            {
                SetProperty(ref _trigger, value);
            }
        }

        public bool isLoaded = false;

        private bool _isValid;
        public bool isValid
        {
            get { return _isValid; }
            set 
            { 
                SetProperty(ref _isValid, value);
                if (!_isValid) errorVisibility = Visibility.Visible;
                else errorVisibility = Visibility.Collapsed;
            }
        }

        public Frame frame = new Frame();

        public ObservableCollection<ErrorObject> error = new ObservableCollection<ErrorObject>();

        private Visibility _errorVisibility;
        public Visibility errorVisibility
        {
            get { return _errorVisibility; }
            set { SetProperty(ref _errorVisibility, value); }
        }


        public TriggerDetailView()
        {

        }

        public void Config()
        {
            /*
            _attributeName = attribute.Name;
            if (attribute.Is_Active == 1)
                _attributeIsActive = true;
            else _attributeIsActive = false;
            _attributeType = attribute.Attribute_Type;
            _attributeContainer = attribute.Data_Container;
            _attributeValue = attribute.Val;
            _val = attribute.Val.Val;
            _max_value = attribute.Val.Max;
            _max_mult = attribute.Val.Max_Mult;
            _gain_mult = attribute.Val.Gain_Mult;
            _loss_mult = attribute.Val.Loss_Mult;
            _maxValueMult = _max_value * _max_mult;
            _attributeParent = attribute.Parent;
            _attributeAlias = attribute.Alias;
            _attributeTags = attribute.Tags;
            _attributeTracks = attribute.Tracks;
            _attributeTrackView = new ObservableCollection<AttributeTrackView>();
            foreach (AttributeTrackModel atm in _attributeTracks)
            {
                AttributeTrackView atv = new AttributeTrackView(atm, this);
                atv.Config();
                AddAttributeTrack = atv;
            }
            frame.Navigate(typeof(AttributeDetailPage), this);
            */
        }

        /*
        public void AttributeLoaded()
        {

        }

        public bool AttributeUpdated()
        {
            if (!isValid)
                return false;

            //see if attribute exists in db
            AttributeModel? _att = mainView.Context.Attributes.SingleOrDefault(a => a.ID == attribute.ID);

            if (_att != null)
            {
                Debug.WriteLine("Update Attribute: " + attributeName);
                mainView.Context.Attributes.Update(attribute);
                mainView.Context.SaveChanges();
                attributeView.UpdateAttributeList();
                return true;
            }

            Debug.WriteLine("Add Attribute: " + attributeName);
            mainView.Context.Attributes.Add(attribute);
            mainView.Context.SaveChanges();
            attribute = mainView.Context.Attributes.Single(a => a.Name == attribute.Name);
            attributeView.UpdateAttributeList();
            return true;
        }
        private string _attributeName;
        public string attributeName
        {
            get { return _attributeName; }
            set
            {
                if (isValid)
                {
                    SetProperty(ref _attributeName, value);
                    attribute.Name = value;
                    AttributeUpdated();
                }
            }
        }
        private bool _attributeIsActive;
        public bool attributeIsActive
        {
            get { return _attributeIsActive; }
            set
            {
                SetProperty(ref _attributeIsActive, value);
                if (attributeIsActive)
                    attribute.Is_Active = 1;
                else attribute.Is_Active = 0;
                AttributeUpdated();
            }
        }
        private AttributeTypeDefModel _attributeType;
        public AttributeTypeDefModel attributeType
        {
            get { return _attributeType; }
            set
            {
                SetProperty(ref _attributeType, value);
                attribute.Attribute_Type = value;
                AttributeUpdated();
            }
        }
        private DataContainerModel _attributeContainer;
        public DataContainerModel attributeContainer
        {
            get { return _attributeContainer; }
            set
            {
                SetProperty(ref _attributeContainer, value);
                attribute.Data_Container = value;
                AttributeUpdated();
            }
        }
        private ValueModel _attributeValue;
        public ValueModel attributeValue
        {
            get { return _attributeValue; }
            set
            {
                SetProperty(ref _attributeValue, value);
                attribute.Val = value;
                AttributeUpdated();
            }
        }
        private double _val;
        public double val
        {
            get { return _val; }
            set {
                if (value > maxValueMult)
                {
                    value = maxValueMult;
                    //AttributesPage
                }
                SetProperty(ref _val, value);
                attribute.Val.Val = value;
                AttributeUpdated();
            }
        }
        private double _max_value;
        public double max_value
        {
            get { return _max_value; }
            set
            {
                SetProperty(ref _max_value, value);
                attribute.Val.Max = _max_value;
                maxValueMult = _max_value * _max_mult;
                if (val > maxValueMult)
                    val = maxValueMult;
                AttributeUpdated();
            }
        }
        private double _max_mult;
        public double max_mult
        {
            get { return _max_mult; }
            set
            {
                attribute.Val.Max_Mult = value;
                SetProperty(ref _max_mult, value);
                maxValueMult = _max_value * _max_mult;
                AttributeUpdated();
            }
        }
        private double _gain_mult;
        public double gain_mult
        {
            get { return _gain_mult; }
            set
            {
                attribute.Val.Gain_Mult = value;
                SetProperty(ref _gain_mult, value);
                AttributeUpdated();
            }
        }
        private double _loss_mult;
        public double loss_mult
        {
            get { return _loss_mult; }
            set
            {
                attribute.Val.Loss_Mult = value;
                SetProperty(ref _loss_mult, value);
                AttributeUpdated();
            }
        }
        private double _maxValueMult;
        public double maxValueMult {
            get { return _maxValueMult; }
            set
            {
                SetProperty(ref _maxValueMult, value);
            }
        }
        private AttributeModel _attributeParent;
        public AttributeModel attributeParent
        {
            get { return _attributeParent; }
            set
            {
                SetProperty(ref _attributeParent, value);
                attribute.Parent = value;
                AttributeUpdated();
            }
        }
        private ObservableCollection<AliasDefModel> _attributeAlias;
        public ObservableCollection<AliasDefModel> attributeAlias
        {
            get { return _attributeAlias; }
            set
            {
                SetProperty(ref _attributeAlias, value);
                attribute.Alias = _attributeAlias;
                AttributeUpdated();
            }
        }
        public AliasDefModel addAlias {
            set
            {
                if (attributeAlias == null)
                    attributeAlias = new ObservableCollection<AliasDefModel>();
                if (!attributeAlias.Contains(value))
                {
                    ObservableCollection<AliasDefModel> t = new ObservableCollection<AliasDefModel>();
                    if (attributeAlias != null)
                        t = attributeAlias;
                    t.Add(value);
                    attributeAlias = t;
                    AttributeUpdated();
                }
            }
        }
        private ObservableCollection<TagDefModel> _attributeTags;
        public ObservableCollection<TagDefModel> attributeTags
        {
            get { return _attributeTags; }
            set
            {
                SetProperty(ref _attributeTags, value);
                attribute.Tags = value;
                AttributeUpdated();
            }
        }
        public TagDefModel addTag
        {
            set
            {
                if (_attributeTags == null)
                {
                    attributeTags = new ObservableCollection<TagDefModel> { value };
                    attribute.Tags = _attributeTags;
                    return;
                }
                attributeTags.Add(value);
                attribute.Tags = _attributeTags;
                AttributeUpdated();
            }
        }
        public TagDefModel removeTag
        {
            set
            {
                if (_attributeTags == null)
                    return;
                attributeTags.Remove(value);
                attribute.Tags = _attributeTags;
                AttributeUpdated();
            }
        }
        private ObservableCollection<AttributeTrackModel> _attributeTracks;
        public ObservableCollection<AttributeTrackModel> attributeTracks
        {
            get { return _attributeTracks; }
            set
            {
                SetProperty(ref _attributeTracks, value);
                attribute.Tracks = value;
                AttributeUpdated();
            }
        }
        private ObservableCollection<AttributeTrackView> _attributeTrackView;
        public ObservableCollection<AttributeTrackView> attributeTrackView
        {
            get { return _attributeTrackView; }
            set
            {
                SetProperty(ref _attributeTrackView, value);
                ObservableCollection<AttributeTrackModel> ret = new ObservableCollection<AttributeTrackModel>();
                foreach (var atv in _attributeTrackView)
                {
                    ret.Add(atv.attributeTrack);
                }
                attributeTracks = ret;
            }
        }
        public AttributeTrackView AddAttributeTrack
        {
            set
            {
                //Debug.WriteLine("AddAttributeTrack");
                ObservableCollection<AttributeTrackView> ret = _attributeTrackView;
                ret.Add(value);
                attributeTrackView = ret;
            }
        }
        */
    }
}
