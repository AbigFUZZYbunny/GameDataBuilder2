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
using GameDataBuilder.Controls;
using System.Runtime.InteropServices;
using Microsoft.UI.Xaml.Input;

namespace GameDataBuilder.Views
{
    public class AttributeTrackView : BaseBind
    {
        public MainView mainView => MainPage.Current.mainView;
        public AttributeDetailView attributeDetailView;

        private AttributeTrackModel _attributeTrack;
        public AttributeTrackModel attributeTrack
        {
            get { return _attributeTrack; }
            set 
            { 
                SetProperty(ref _attributeTrack, value);
            }
        }

        public AttributeTrackView(AttributeDetailView adv)
        {
            attributeDetailView = adv;
            _attributeTrack = new AttributeTrackModel();
            _attributeTrack.Name = "_localAttributeTrack";
        }

        public AttributeTrackView(AttributeTrackModel atm, AttributeDetailView adv)
        {
            attributeTrack = atm;
            attributeDetailView = adv;
        }

        private bool _isValid = true;
        private bool _isLocal;
        public bool isLocal 
        { 
            get { return _isLocal; } 
            set 
            { 
                SetProperty(ref _isLocal, value);
                if (_isLocal)
                    attributeTrack.IsLocal = 1;
                else
                    attributeTrack.IsLocal = 0;
                exportIcon = _isLocal ? "&#xE898;" : "&#xE8C8;";
                AttributeTrackUpdated();
                UpdateHeaderText();
            } 
        }

        public bool isNotLocal { get { return !_isLocal; } set { SetProperty(ref _isLocal, !value); } }
        private bool _canExport;
        public bool canExport 
        { 
            get { return _canExport; }
            set
            {
                SetProperty(ref _canExport, value);
            }
        }

        private bool _isEditing;
        public bool isEditing
        {
            get { return _isEditing; }
            set
            {
                SetProperty(ref _isEditing, value);
                if (_isEditing)
                {
                    isEditorVisible = Visibility.Visible;
                    isEditorCollapsed = Visibility.Collapsed;
                }
                else
                {
                    isEditorVisible = Visibility.Collapsed;
                    isEditorCollapsed = Visibility.Visible;
                }
            }
        }
        private Visibility _isEditorVisible;
        public Visibility isEditorVisible
        {
            get { return _isEditorVisible; }
            set 
            {
                SetProperty(ref _isEditorVisible, value);
            }
        }
        private Visibility _isEditorCollapsed;
        public Visibility isEditorCollapsed
        {
            get { return _isEditorCollapsed; }
            set { SetProperty(ref _isEditorCollapsed, value); }
        }

        private string _headerNameText;
        public string headerNameText
        {
            get { return _headerNameText; }
            set
            {
                SetProperty(ref _headerNameText, value);
            }
        }
        private string _headerText;
        public string headerText
        {
            get { return _headerText; }
            set
            { 
                SetProperty(ref _headerText, value); 
            }
        }
        private string _exportStatusText;
        public string exportStatusText
        {
            get { return _exportStatusText; }
            set
            {
                SetProperty(ref _exportStatusText, value);
            }
        }
        private string _exportIcon;
        public string exportIcon
        {
            get { return _exportIcon; }
            set
            {
                SetProperty(ref _exportIcon, value);
            }
        }

        public void UpdateHeaderText()
        {            
            string ht = isRecurring ? 
                "Occurs every " + attributeTrack.Level + " levels" : 
                "Occurs once at level " + attributeTrack.Level;
            headerText = ht;
            string htn = isLocal ? "(local) " + attributeTrack.Name : attributeTrack.Name;
            headerNameText = htn;
        }

        public void Config()
        {
            _trackName = attributeTrack.Name;
            isRecurringInt = attributeTrack.IsRecurring;
            _level = attributeTrack.Level;
            isEditing = false;
            _canExport = false;
            if (attributeTrack.IsLocal == 1)
            {
                isLocal = true;
                canExport = true;
            }
            else
            {
                isLocal = false;
                canExport = false;
            }
            UpdateHeaderText();
        }

        public bool AttributeTrackUpdated()
        {
            if (!_isValid)
                return false;

            /*
            //see if attribute exists in db
            AttributeTrackModel? _att = mainView.Context.AttributeTracks.SingleOrDefault(a => a.Name == attributeTrack.Name);
            if (_att != null)
            {
                canExport = false;
                //attributeTrack = _att;
            }
            else
            {
                canExport = true;
            }
            */

            return true;
        }
        
        private string _trackName;
        public string trackName
        {
            get { return _trackName; }
            set
            {
                SetProperty(ref _trackName, value);
                attributeTrack.Name = _trackName;
                AttributeTrackUpdated();
                UpdateHeaderText();
            }
        }        

        private bool _isRecurring;
        public bool isRecurring
        {
            get { return _isRecurring; }
            set
            {
                SetProperty(ref _isRecurring, value);
                if (_isRecurring)
                    attributeTrack.IsRecurring = 1;
                else attributeTrack.IsRecurring = 0;
                AttributeTrackUpdated();
                UpdateHeaderText();
            }
        }
        public int isRecurringInt
        {
            set
            {
                if (value == 1)
                    isRecurring = true;
                else
                    isRecurring = false;
            }
        }

        private int _level;
        public int level
        {
            get { return _level; }
            set
            {
                SetProperty(ref _level, value);
                attributeTrack.Level = _level;
                AttributeTrackUpdated();
                UpdateHeaderText();
            }
        }

        private ObservableCollection<ActionModel> _actions;
        public ObservableCollection<ActionModel> actions
        {
            get { return _actions; }
            set
            {
                SetProperty(ref _actions, value);
                ObservableCollection<ActionModel> ret = _actions;
                attributeTrack.Actions.Replace(_actions);
                AttributeTrackUpdated();
            }
        }

        
        public void TxtBox_TrackName_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!mainView.validator.NameInputChanged(sender, e))
                return;

            //bool isValid = TrackNameValidator(sender as TextBox);
            bool isValid = true;
            if (!isValid)
            {
                //ShowValidation(true);
                //Check_OverwriteAttributeName.IsChecked = false;

                return;
            }

            //Validation_NewAttributeName.Hide();
        }
        private void TxtBox_KeyDown(object sender, KeyRoutedEventArgs e)
        {
            if (e.Key == Windows.System.VirtualKey.Enter)
            {
                mainView.mainPage.ClearFocus();
                e.Handled = true;
            }
        }
        /*
        private bool TrackNameValidator(TextBox sender)
        {
            string _t = sender.Text;

            if (_t.Length == 0)
            {
                TxtBox_ValidationTxt.Text = "Name cannot be empty!!!";
                Check_OverwriteAttributeName.Visibility = Visibility.Collapsed;
                Btn_AppendAttributeName.Visibility = Visibility.Collapsed;
                return false;
            }

            foreach (AttributeModel att in attributesView.mainView.Context.Attributes.ToList())
            {
                if (att.Name == _t)
                {
                    TxtBox_ValidationTxt.Text = "An Attribute with this name already exists!!!";
                    Check_OverwriteAttributeName.Visibility = Visibility.Visible;
                    Btn_AppendAttributeName.Visibility = Visibility.Visible;
                    return false;
                }
            }

            return true;
        }
        */
    }
}
