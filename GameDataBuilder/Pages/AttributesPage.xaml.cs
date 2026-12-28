using CommunityToolkit.Mvvm.ComponentModel;
using EFModeling.EntityProperties.FluentAPI.Required;
using GameDataBuilder.Pages;
using GameDataBuilder.Views;
using Microsoft.EntityFrameworkCore;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Windows.Input;
using System.Xml.Linq;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.Storage;
using Windows.UI;
using Windows.UI.WebUI;
using WinRT;
using static System.Net.Mime.MediaTypeNames;
using CommunityToolkit.Mvvm.Input;
using System.ComponentModel;
using Microsoft.Xaml.Interactivity;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using ABI.Windows.Foundation;
using GameDataBuilder.Controls;
using CommunityToolkit.WinUI.Animations;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace GameDataBuilder.Pages
{
    public class AttributeTreeItem : ObservableObject
    {
        public enum AttributeTreeTypeEnum
        {
            Type, 
            Group, 
            Attribute
        }   
        public enum StateEnum
        {
            Error,
            Warning,
            Disabled,
            Hidden
        }
        public string Name { get; set; }
        public AttributeTreeTypeEnum Type { get; set; }
        public ICollection<AttributeTreeItem> children { get; set; } = new ObservableCollection<AttributeTreeItem>();
        public AttributeTypeDefModel? typeModel { get; set; }
        public AttributeModel? attModel { get; set; }

        public bool IsFiltered(AttributeSearchFilter filter)
        {
            bool ret = false;
            if (filter.isFiltered)
            {
                if (attModel != null)
                {
                    if (attModel.Name == filter.filterTxt || filter.filterTxt.Length == 0)
                        ret = true;
                    if (!ret)
                    {
                        if(attModel.Alias != null)
                        {
                            Name = attModel.Name;
                            foreach (AliasDefModel alias in attModel.Alias)
                            {
                                if (alias.Name.Contains(filter.filterTxt))
                                {
                                    Name = "("+ alias.Name +") " + attModel.Name;
                                    break;
                                }
                            }
                        }
                    }
                    if (!ret)
                    {
                        if (attModel.Tags != null)
                        {
                            Name = attModel.Name;
                            foreach (TagDefModel tags in attModel.Tags)
                            {
                                if (tags.Name.Contains(filter.filterTxt))
                                {
                                    Name = "(" + tags.Name + ") " + attModel.Name;
                                    break;
                                }
                            }
                        }
                    }
                    if (filter.containerList.Count > 0 && !filter.containerList.Contains(attModel.DataContainer))
                        ret = false;
                    if (filter.typeList.Count > 0 && !filter.typeList.Contains(attModel.AttributeType))
                        ret = false;
                }
                if (typeModel != null)
                {
                    if (typeModel.Name == filter.filterTxt || filter.filterTxt.Length == 0)
                        ret = true;
                    if (filter.typeList.Count > 0 && !filter.typeList.Contains(typeModel))
                        ret = false;
                }
            }
            else
                return true;
            return ret;
        }
    }
    public sealed partial class AttributesPage : Page
    {
        public AttributesView attributesView = new AttributesView();
        private MainPage mainPage => MainPage.Current;
        public static AttributesPage Current { get; set; }

        public AttributesPage()
        {
            InitializeComponent();
            Current = this;
        }
        private void ShowMenu(UIElement sender, ContextRequestedEventArgs args)
        {
            FlyoutShowOptions myOption = new FlyoutShowOptions();
            myOption.ShowMode = FlyoutShowMode.Standard;
            AttributeInListFlyout.ShowAt(sender, myOption);
        }   
        public void Fly_ConfirmDelete_Clicked(object sender, RoutedEventArgs e)
        {
            var root = sender as AppBarButton;
            var _r = root.DataContext as TreeViewNode;
            var att = _r.Content as AttributeModel;

            //create history event
            if (att != null)
            {
                attributesView.DeleteAttribute(att);
            }
        }
        public void Fly_CopyAttribute_Clicked(object sender, RoutedEventArgs e)
        {
            var root = sender as AppBarButton;
            var _r = root.DataContext as TreeViewNode;
            if (_r.Content is AttributeTypeDefModel)
            {
                // create new attribute of this type

            }
            else if (_r.Content is AttributeModel)
            {
                // create new attribute from this attribute, append to name 

            }
        }
        public void Fly_OpenAttribute_Clicked(object sender, RoutedEventArgs e)
        {
            var root = sender as AppBarButton;
            var _r = root.DataContext as AttributeTreeItem;
            var att = _r.attModel;
            attributesView.OpenAttributeTabView(att);
        }
        private void TabView_AddButtonClick(TabView sender, object args)
        {
            AttributeModel _a = new AttributeModel
            {
                Name = "New_Attribute",
                IsActive = 1,
                AttributeType = mainPage.mainView.attTypeDefs.First(),
                DataContainer = mainPage.mainView.activeContainer,
                Val = new ValueModel(),
                Localization = new LocalizationModel { Language = mainPage.mainView.languageDefs.First() },
                Tracks = new ObservableCollection<AttributeTrackModel>(),
                Alias = new ObservableCollection<AliasDefModel>(),
                Tags = new ObservableCollection<TagDefModel>(),
            };
            /*
            if (args is AttributeModel)
            {
                _a = (AttributeModel)args;
            }
            */
            attributesView.OpenAttributeTabView(_a);
        }
        private void TabView_TabCloseRequested(TabView sender, TabViewTabCloseRequestedEventArgs args)
        {
            AttributeDetailView adv = args.Tab.DataContext as AttributeDetailView;
            if (adv != null)
            {
                //adv.Clean();
                attributesView.openAttributeTabs.Remove(adv);
            }
            else
                Debug.WriteLine(args.Tab.DataContext);
        }
        public void Btn_AttributeListClearFilter_Click(object sender, RoutedEventArgs e)
        {
            attributesView.attributeListFilter.Clear();
            ListBox_TypeFilter.SelectedIndex = -1;
            ListBox_ContFilter.SelectedIndex = -1;
        }      
        public void FilterList_SelectChanged(object sender, SelectionChangedEventArgs e)
        {
            attributesView.UpdateFilterSelections(sender as ListBox);
        }
        public void ChangeTabIndex(int index)
        {
            TabView_AttributeDetail.SelectedIndex = -1;
            TabView_AttributeDetail.SelectedIndex = index;
        }
        public void ChangeTabIndex(AttributeModel att)
        {
            TabView_AttributeDetail.SelectedIndex = -1;
            TabView_AttributeDetail.SelectedIndex = attributesView.GetTabIndexOfAttribute(att);
        }
        public void ChangeTabIndex(AttributeDetailView adv)
        {
            TabView_AttributeDetail.SelectedIndex = -1;
            TabView_AttributeDetail.SelectedIndex = attributesView.GetTabIndex(adv);
        }
        public void FocusCurrentTabIndex()
        {
            TabView_AttributeDetail.Focus(FocusState.Programmatic);
        }
        public void AttributeList_DoubleTap(object sender, DoubleTappedRoutedEventArgs e)
        {
            var root = sender as TreeView;
            Debug.WriteLine(e.OriginalSource.ToString());
            var _r = root.SelectedItem as AttributeTreeItem;
            var att = _r.attModel;
            if(att == null)
            {
                att = new AttributeModel
                {
                    Name = "New_" + _r.typeModel.Name,
                    IsActive = 1,
                    AttributeType = _r.typeModel,
                    DataContainer = mainPage.mainView.activeContainer,
                    Val = new ValueModel(),
                    Localization = new LocalizationModel { Language = mainPage.mainView.languageDefs.First() },
                    Tracks = new ObservableCollection<AttributeTrackModel>(),
                    Alias = new ObservableCollection<AliasDefModel>(),
                    Tags = new ObservableCollection<TagDefModel>(),
                };
            }
            if (attributesView.GetTabIndexOfAttribute(att) == -1)
            {
                attributesView.OpenAttributeTabView(att);
                return;
            }
            else
                ChangeTabIndex(att);
        }
        public void Txt_AttributeListTextFilter_Changed(object sender, TextChangedEventArgs e)
        {
            //var obj = sender as TextBox;
            //attributesView.treeFilterTxt = obj.Text;
        }
        public void Btn_AttributeListFilter_Checked(object sender, RoutedEventArgs e)
        {
            AttributeContextPopup.IsOpen = true;
            attributesView.isShowFilter = true;
        }
        public void Btn_AttributeListFilter_Unchecked(object sender, RoutedEventArgs e)
        {
            AttributeContextPopup.IsOpen = false;
            attributesView.isShowFilter = false;
        }
        public void AttListFlyoutClosed(object sender, object e)
        {
            Btn_AttributeListFilter.IsChecked = false;
        }

        public void TabView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            TabView tv = (TabView)sender;
            Debug.WriteLine(tv.SelectedItem);
            AttributeDetailView adv = (AttributeDetailView)tv.SelectedItem;
            //ChangeTabIndex(adv);
            if(adv != null) 
                adv.frame.Navigate(typeof(AttributeDetailPage), adv);
        }
    }

    public class DeleteAttribute : ICommand
    {
        public event EventHandler CanExecuteChanged;

        public bool CanExecute(object parameter)
        {
            return true;
        }
        public void Execute(object parameter)
        {
            // Perform the logic to "favorite" an item.
            //(parameter as PodcastObject).IsFavorite = true;
        }
    }

    public partial class ExplorerItemTemplateSelector : DataTemplateSelector
    {
        public DataTemplate AttributeTypeItemTemplate { get; set; }
        public DataTemplate AttributeItemTemplate { get; set; } 

        protected override DataTemplate SelectTemplateCore(object item)
        {
            // Cast the item to the ExplorerItem type.
            var attTreeItem = (AttributeTreeItem)item;

            // Return the appropriate template: FolderTemplate for folders, FileTemplate for files.
            return attTreeItem.Type == AttributeTreeItem.AttributeTreeTypeEnum.Type
                ? AttributeTypeItemTemplate
                : AttributeItemTemplate;
        }

    }
}