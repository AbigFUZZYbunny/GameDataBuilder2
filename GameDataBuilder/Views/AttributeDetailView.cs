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
using GameDataBuilder.Controls;

namespace GameDataBuilder.Views
{
    public class AttributeDetailView : BaseBind
    {
        public MainView mainView => MainPage.Current.mainView;
        public AttributesView attributeView => AttributesPage.Current.attributesView;
        private AttributeModel _attribute;
        public AttributeModel attribute {
            get { return _attribute; }
            set
            {
                SetProperty(ref _attribute, value);
            }
        }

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

        private ObservableCollection<ErrorObject> _errors = new ObservableCollection<ErrorObject>();
        public ObservableCollection<ErrorObject> errors
        {
            get { return _errors; }
            set
            {
                SetProperty(ref _errors, value);
                if (_errors.Count !> 0) errorVisibility = Visibility.Visible;
                else errorVisibility = Visibility.Collapsed;
            }
        }

        private Visibility _errorVisibility;
        public Visibility errorVisibility
        {
            get { return _errorVisibility; }
            set { SetProperty(ref _errorVisibility, value); }
        }

        public AttributeDetailView()
        {

        }

        public void Config()
        {
            if (attribute.IsActive == 1)
                _attributeIsActive = true;
            else _attributeIsActive = false;
            foreach (AttributeTrackModel atm in attribute.Tracks)
            {
                AttributeTrackView atv = new AttributeTrackView(atm, this);
                atv.Config();
                _attributeTrackView.Add(atv);
            }

            frame.Navigate(typeof(AttributeDetailPage), this);
        }

        public void AttributeLoaded()
        {

        }

        public void Clean()
        {
            frame.Content = null;
        }

        private bool _attributeIsActive;
        public bool attributeIsActive
        {
            get { return _attributeIsActive; }
            set
            {
                SetProperty(ref _attributeIsActive, value);
                if (attributeIsActive)
                    attribute.IsActive = 1;
                else attribute.IsActive = 0;
                //AttributeUpdated();
            }
        }
        private ObservableCollection<AttributeTrackView> _attributeTrackView = new ObservableCollection<AttributeTrackView>();
        public ObservableCollection<AttributeTrackView> attributeTrackView
        {
            get { return _attributeTrackView; }
            set
            {
                SetProperty(ref _attributeTrackView, value);
            }
        }
        public AttributeTrackView AddAttributeTrack
        {
            set
            {
                attributeTrackView.Add(value);
            }
        }
    }
}
