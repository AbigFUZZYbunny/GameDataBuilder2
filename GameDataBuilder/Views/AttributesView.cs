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


namespace GameDataBuilder.Views
{
    public class AttributesView : BaseBind
    {
        private bool isConfigured = false;
        public MainView mainView => MainPage.Current.mainView;
        public AttributesPage attPage => AttributesPage.Current;

        public AttributeSearchFilter attributeListFilter = new AttributeSearchFilter();

        private ObservableCollection<AttributeDetailView> _openAttributeTabs = new ObservableCollection<AttributeDetailView>();
        public ObservableCollection<AttributeDetailView> openAttributeTabs
        {
            get { return _openAttributeTabs; }
            set { SetProperty(ref _openAttributeTabs, value); }
        }

        private ObservableCollection<AttributeTreeItem> _nodeItems = new ObservableCollection<AttributeTreeItem>();
        public ObservableCollection<AttributeTreeItem> nodeItems
        {
            get { return _nodeItems; }
            set { SetProperty(ref _nodeItems, value); }
        }

        // used to allow visibility of the filter popup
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

        public void UpdateAttributeList()
        {
            ObservableCollection<AttributeTreeItem> items = new ObservableCollection<AttributeTreeItem>();
            /*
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
                            *//*
                        }
                    }
                });
                nodeItems.Replace(items);
            }*/
        }

        public void OpenAttributeTabView(AttributeModel _att)
        {
            AttributeDetailView adv = new AttributeDetailView();
            adv.attribute = _att;
            openAttributeTabs.Add(adv);
            //attPage.ChangeTabIndex(_att);
            adv.Config();
        }

        public void DeleteAttribute(AttributeModel att)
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
            attributeListFilter.containerList = n;
        }
        public void UpdateTypeFilter(ObservableCollection<AttributeTypeDefModel> sender)
        {
            Debug.WriteLine("Update Type Filter");
            ObservableCollection<AttributeTypeDefModel> n = new ObservableCollection<AttributeTypeDefModel>();
            foreach (AttributeTypeDefModel item in sender)
            {
                n.Add(item);
            }
            attributeListFilter.typeList = n;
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
        public int GetTabIndex(AttributeDetailView adv)
        {
            return openAttributeTabs.IndexOf(adv);
        }

        public AttributesView()
        {

        }
    }
}
