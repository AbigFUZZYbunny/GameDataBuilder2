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


namespace GameDataBuilder.Views
{
    public class TriggersView : BaseBind
    {
        private bool isConfigured = false;
        public MainView mainView => MainPage.Current.mainView;
        //public TriggersPage attPage => TriggersPage.Current;

        public TriggersView()
        {
            /*
            _treeFilterTypes = new ObservableCollection<AttributeTypeDefModel>();
            _treeFilterContainers = new ObservableCollection<DataContainerModel>();
            _treeFilterTxt = string.Empty;
            _treeFilterActive = false;
            _treeFilterGroups = false;
            _openAttributeTabs = new ObservableCollection<AttributeDetailView>();
            _nodeItems = new ObservableCollection<AttributeTreeItem>();
            _isFiltered = false;

            isConfigured = true;
            CheckIsFiltered();
            */
        }

        private bool _isFiltered;
        public bool isFiltered
        {
            get { return _isFiltered; }
            set 
            {                 
                SetProperty(ref _isFiltered, value); 
                if(_isFiltered)
                    clearFilterVisibility = Visibility.Visible;
                else clearFilterVisibility = Visibility.Collapsed;
            }
        }
        private Visibility _clearFilterVisibility;
        public Visibility clearFilterVisibility
        {
            get { return _clearFilterVisibility; }
            set { SetProperty(ref _clearFilterVisibility, value); }
        }
        private bool _isShowFilter;
        public bool isShowFilter
        {
            get { return _isShowFilter; }
            set
            {
                SetProperty(ref _isShowFilter, value);
                if (_isShowFilter)
                    showFilterVisibility = Visibility.Visible;
                else showFilterVisibility = Visibility.Collapsed;
            }
        }
        private Visibility _showFilterVisibility;
        public Visibility showFilterVisibility
        {
            get { return _showFilterVisibility; }
            set { SetProperty(ref _showFilterVisibility, value); }
        }
        //bindings for filter values used in filtering the Tree List
        private string _treeFilterTxt;
        public string treeFilterTxt
        {
            get { return _treeFilterTxt; }
            set
            {
                SetProperty(ref _treeFilterTxt, value);
                CheckIsFiltered();
            }
        }
        private bool _treeFilterActive;
        public bool treeFilterActive
        {
            get { return _treeFilterActive; }
            set
            {
                SetProperty(ref _treeFilterActive, value);
                CheckIsFiltered();
            }
        }
        private bool _treeFilterGroups;
        public bool treeFilterGroups
        {
            get { return _treeFilterGroups; }
            set
            {
                SetProperty(ref _treeFilterGroups, value);
                CheckIsFiltered();
            }
        }
        private ObservableCollection<AttributeTypeDefModel> _treeFilterTypes;
        public ObservableCollection<AttributeTypeDefModel> treeFilterTypes
        {
            get { return _treeFilterTypes; }
            set
            {
                SetProperty(ref _treeFilterTypes, value);
                CheckIsFiltered();
            }
        }
        private ObservableCollection<DataContainerModel> _treeFilterContainers;
        public ObservableCollection<DataContainerModel> treeFilterContainers
        {
            get { return _treeFilterContainers; }
            set
            {
                SetProperty(ref _treeFilterContainers, value);
                CheckIsFiltered();
            }
        }
        private ObservableCollection<AttributeDetailView> _openAttributeTabs;
        public ObservableCollection<AttributeDetailView> openAttributeTabs
        {
            get { return _openAttributeTabs; }
            set { SetProperty(ref _openAttributeTabs, value); }
        }
        private ObservableCollection<AttributeTreeItem> _nodeItems;
        public ObservableCollection<AttributeTreeItem> nodeItems
        {
            get { return _nodeItems; }
            set { SetProperty(ref _nodeItems, value); }
        }
        public void CheckIsFiltered()
        {
            if (!isConfigured)
                return;

            if (_treeFilterContainers.Count > 0 ||
                _treeFilterTypes.Count > 0 ||
                _treeFilterActive ||
                _treeFilterTxt.Length > 0)
            {
                isFiltered = true;
            }
            else isFiltered = false;

            UpdateAttributeList();
        }
        public void UpdateAttributeList()
        {
            ObservableCollection<AttributeTreeItem> items = new ObservableCollection<AttributeTreeItem>();

            foreach (AttributeTypeDefModel _type in mainView.Context.DefinesAttributeTypes)
            {
                if (!_treeFilterTypes.Contains(_type) && _treeFilterTypes.Count > 0)
                    continue;

                Debug.WriteLine("Creating Att Type Node: " + _type.Name);

                AttributeTreeItem treeItem = new AttributeTreeItem();
                treeItem.Name = _type.Name;
                treeItem.Type = AttributeTreeItem.AttributeTreeTypeEnum.Type;
                treeItem.typeModel = _type;
                items.Add(treeItem);

                /*if (!mainView.Context.Attributes.Any(b => b.Attribute_Type == _type))
                    continue;*/

                ObservableCollection<AttributeTreeItem> attNodes = new ObservableCollection<AttributeTreeItem>();

                mainView.Context.Attributes.Where(a => a.AttributeType == _type).ToList().ForEach(a =>
                {
                    bool _aliasContains = false;
                    if (a.Alias != null)
                    {
                        foreach (AliasDefModel alias in a.Alias)
                        {
                            if (alias.Name.Contains(treeFilterTxt))
                            {
                                _aliasContains = true;
                                break;
                            }
                        }
                    }

                    if (!isFiltered || ((treeFilterContainers.Contains(a.DataContainer) || treeFilterContainers.Count == 0)
                    && ((treeFilterActive == true && a.IsActive > 0) || treeFilterActive == false)
                    && a.Name.Contains(treeFilterTxt) || _aliasContains || treeFilterTxt.Length == 0))
                    {
                        if (a.Parent == null)
                        {
                            Debug.WriteLine("Attribute " + a.Name);

                            AttributeTreeItem _treeItem = new AttributeTreeItem();
                            _treeItem.Name = _aliasContains ? "(alias) " + a.Name : a.Name;
                            _treeItem.Type = AttributeTreeItem.AttributeTreeTypeEnum.Attribute;
                            _treeItem.attModel = a;

                            treeItem.children.Add(_treeItem);

                            /*
                            // This is for parent attribute functionality
                            if (mainView.Context.Attributes.Where(b => b.Parent == a).Any())
                            {
                                attNodes.Add(_treeItem);
                            }
                            */
                        }
                    }
                });
                nodeItems.Replace(items);
            }
            /*
            ObservableCollection<AttributeTreeItem> items = new ObservableCollection<AttributeTreeItem>();
            //attributeListNodes.Clear();

            foreach (AttributeTypeDefModel _type in mainView.Context.DefinesAttributeTypes)
            {
                if (!_treeFilterTypes.Contains(_type) && _treeFilterTypes.Count > 0)
                    continue;

                Debug.WriteLine("Creating Att Type Node: " + _type.Name);

                AttributeTreeItem treeItem = new AttributeTreeItem();
                treeItem.Name = _type.Name;
                treeItem.Type = AttributeTreeItem.AttributeTreeTypeEnum.Type;
                treeItem.typeModel = _type;
                items.Add(treeItem);

                if (!mainView.Context.Attributes.Any(b => b.Attribute_Type == _type))
                    continue;

                List<AttributeModel> _attModels = new List<AttributeModel>();

                mainView.Context.Attributes.Where(a => a.Attribute_Type == _type).ToList().ForEach(a =>
                {
                    bool _aliasContains = false;
                    if (a.Alias != null)
                    {
                        foreach (AliasDefModel alias in a.Alias)
                        {
                            if (alias.Name.Contains(treeFilterTxt))
                            {
                                _aliasContains = true;
                                break;
                            }
                        }
                    }

                    if (!isFiltered || ((treeFilterContainers.Contains(a.Data_Container) || treeFilterContainers.Count == 0)
                    && ((treeFilterActive == true && a.Is_Active > 0) || treeFilterActive == false)
                    && a.Name.Contains(treeFilterTxt) || _aliasContains || treeFilterTxt.Length == 0))
                    {
                        _attModels.Add(a);
                    }
                });

                ICollection<AttributeTreeItem> attNodes = new List<AttributeTreeItem>();

                foreach (AttributeModel att in _attModels)
                {
                    if (att.Parent == null)
                    {
                        Debug.WriteLine("Attribute " + att.Name);

                        AttributeTreeItem _treeItem = new AttributeTreeItem();
                        _treeItem.Name = att.Name;
                        _treeItem.Type = AttributeTreeItem.AttributeTreeTypeEnum.Attribute;
                        _treeItem.attModel = att;

                        treeItem.children.Add(_treeItem);

                        if (mainView.Context.Attributes.Where(b => b.Parent == att).Any())
                        {
                            attNodes.Add(_treeItem);
                        }
                    }
                    //_attModels.Remove(att);
                }
                while (attNodes.Count > 0)
                {
                    foreach (AttributeTreeItem _n in treeItem.children)
                    {
                        foreach (AttributeModel att in _attModels)
                        {
                            if (_n.attModel == att.Parent)
                            {
                                Debug.WriteLine("Creating Child Att Node: " + att.Name + "; For Parent: " + att.Parent.Name);
                                AttributeTreeItem _treeItem = new AttributeTreeItem();
                                _treeItem.Name = att.Name;
                                _treeItem.Type = AttributeTreeItem.AttributeTreeTypeEnum.Attribute;
                                _treeItem.attModel = att;

                                _n.children.Add(_treeItem);
                                if (mainView.Context.Attributes.Where(b => b.Parent == att).Any())
                                {
                                    attNodes.Add(_treeItem);
                                }
                            }
                        }
                    }
                }
                if (attNodes.Count > 0)
                {
                    //there are leftover attributes in which their parent categorization couldn't be made
                    //handle those here to ensure they are still listed
                }
            }
            nodeItems.Replace(items);
            */
        }
        public void OpenAttributeTabView(AttributeModel _att)
        {
            AttributeDetailView adv = new AttributeDetailView();
            adv.attribute = _att;
            adv.Config();
            _openAttributeTabs.Add(adv);
            //attPage.ChangeTabIndex(_att);
        }
        public void deleteAttribute(AttributeModel att)
        {
            mainView.History.Execute(new DeleteAttributeCommand(att));
            UpdateAttributeList();
        }
        public void UpdateContainerFilter(ObservableCollection<DataContainerModel> sender)
        {
            Debug.WriteLine("Update Container Filter");
            ObservableCollection<DataContainerModel> n = new ObservableCollection<DataContainerModel>();
            foreach (DataContainerModel item in sender)
            {
                n.Add(item);
            }
            treeFilterContainers.Replace(n);
        }
        public void UpdateTypeFilter(ObservableCollection<AttributeTypeDefModel> sender)
        {
            Debug.WriteLine("Update Type Filter");
            ObservableCollection<AttributeTypeDefModel> n = new ObservableCollection<AttributeTypeDefModel>();
            foreach (AttributeTypeDefModel item in sender)
            {
                n.Add(item);
            }
            treeFilterTypes.Replace(n);
        }       
        public void UpdateFilterSelections(ListBox sender)
        {
            var i = sender.SelectedItem;
            if(i == null && sender.SelectedItems.Count == 0)
            {
                if (sender.DataContext is DataContainerModel)
                {
                    ObservableCollection<DataContainerModel> ret = new ObservableCollection<DataContainerModel>();
                    UpdateContainerFilter(ret);
                }
                else if (sender.DataContext is AttributeTypeDefModel)
                {
                    ObservableCollection<AttributeTypeDefModel> ret = new ObservableCollection<AttributeTypeDefModel>();
                    UpdateTypeFilter(ret);
                }
            }
            else if (i is DataContainerModel)
            {
                ObservableCollection<DataContainerModel> ret = new ObservableCollection<DataContainerModel>();
                foreach (DataContainerModel item in sender.SelectedItems)
                {
                    Debug.WriteLine(item.Name);
                    ret.Add(item);
                }
                UpdateContainerFilter(ret);
            }
            else if (i is AttributeTypeDefModel)
            {
                ObservableCollection<AttributeTypeDefModel> ret = new ObservableCollection<AttributeTypeDefModel>();
                foreach (AttributeTypeDefModel item in sender.SelectedItems)
                {
                    Debug.WriteLine(item.Name);
                    ret.Add(item);
                }
                UpdateTypeFilter(ret);
            }
        }
        public void ClearAllAttListFilters()
        {
            _treeFilterActive = false;
            _treeFilterContainers.Clear();
            _treeFilterTxt = string.Empty;
            _treeFilterTypes.Clear();
            CheckIsFiltered();
        }
        public int GetTabIndexOfAttribute(AttributeModel att)
        {
            foreach(AttributeDetailView det in openAttributeTabs)
            {
                if(det.attribute == att)
                {
                    return openAttributeTabs.IndexOf(det);
                }
            }
            return -1;
        }
    }
}
