using EFModeling.EntityProperties.FluentAPI.Required;
using GameDataBuilder.Views;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using System.Collections.ObjectModel;
using System.Diagnostics;
using Microsoft.UI.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.EntityFrameworkCore.Query;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace GameDataBuilder.Pages
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    /// 
    public class AttTrackExpander : Expander
    {
        protected override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            ToggleButton tb = GetTemplateChild("ExpanderHeader") as ToggleButton;
            if (tb != null)
                tb.Loaded += TbLoaded;
        }
        private void TbLoaded(object sender, RoutedEventArgs e)
        {
            ToggleButton tb = (ToggleButton)sender;
            tb.Padding = new Thickness(0, 0, 16, 0);
            tb.Loaded -= TbLoaded;

            ContentPresenter cp = FindVisualDescendent<ContentPresenter>(tb);
            Border border = FindVisualDescendent<Border>(tb);
            if (cp != null && border != null)
            {
                border.Visibility = Visibility.Collapsed;
            }
        }
        private static T FindVisualDescendent<T>(DependencyObject visual) where T : DependencyObject
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(visual); i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(visual, i);
                if (child != null)
                {
                    T correctlyTyped = child as T;
                    if (correctlyTyped != null)
                        return correctlyTyped;

                    T descendent = FindVisualChild<T>(child);
                    if (descendent != null)
                        return descendent;
                }
            }

            return null;
        }
        private static T FindVisualChild<T>(DependencyObject visual) where T : DependencyObject
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(visual); i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(visual, i);
                if (child != null)
                {
                    T correctlyTyped = child as T;
                    if (correctlyTyped != null)
                        return correctlyTyped;
                }
            }

            return null;
        }
    }

    public sealed partial class AttributeDetailPage : Page
    {
        public AttributesView attributesView => AttributesPage.Current.attributesView;

        public AttributeDetailView attributeDetailView = new AttributeDetailView();
        public MainPage mainPage => MainPage.Current;

        public AttributeDetailPage()
        {
            this.InitializeComponent();
        }
        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            AttributeDetailView adv = e.Parameter as AttributeDetailView;
            attributeDetailView.attribute = adv.attribute;
            attributeDetailView = adv;
            Debug.WriteLine("Opening Attribute: " + attributeDetailView.attribute.Name);
            if (adv.attribute == null)
                return;
            //  attributesView.attPage.ChangeTabIndex(attributeDetailView.attribute);
        }

        private void TxtBox_AttributeName_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!attributesView.mainView.validator.NameInputChanged(sender, e))
                return;

            attributeDetailView.isValid = AttributeNameValidator(sender as TextBox);
            //ShowValidation(true);
            if (!attributeDetailView.isValid)
            {
                ShowValidation(true);
                Check_OverwriteAttributeName.IsChecked = false;
                return;
            }
            //attributeDetailView.isLoaded = true;
        }
        private bool AttributeNameValidator(TextBox sender)
        {
            //if (!attributeDetailView.isLoaded) return true;
            string _t = sender.Text;
            if (_t.Length == 0)
            {
                for (int i = attributeDetailView.errors.Count - 1; i >= 0; i--)
                {
                    if (attributeDetailView.errors[i].errorType == ErrorObject.errorTypeEnum.Name)
                        attributeDetailView.errors.RemoveAt(i);
                }
                attributeDetailView.errors.Add(new ErrorObject { error="Name cannot be empty!!!", errorType = ErrorObject.errorTypeEnum.Name });

                return false;
            }
            if(mainPage.mainView.Context.Attributes.Any(a=>a.Name == _t && a.ID != attributeDetailView.attribute.ID))
            {
                for (int i = attributeDetailView.errors.Count - 1; i >= 0; i--)
                {
                    if (attributeDetailView.errors[i].errorType == ErrorObject.errorTypeEnum.Name)
                        attributeDetailView.errors.RemoveAt(i);
                }
                attributeDetailView.errors.Add(new ErrorObject { error = "An Attribute with this name already exists!!!", errorType = ErrorObject.errorTypeEnum.Name });
                
                return false;
            }
            for(int i = attributeDetailView.errors.Count - 1; i >= 0; i--)
            {
                if (attributeDetailView.errors[i].errorType == ErrorObject.errorTypeEnum.Name)
                    attributeDetailView.errors.RemoveAt(i);
            }
            return true;
        }
        private void TxtBox_KeyDown(object sender, KeyRoutedEventArgs e)
        {
            TextBox t = (TextBox)sender;
            if (e.Key == Windows.System.VirtualKey.Escape)
            {
                t.Text = String.Empty;
                mainPage.ClearFocus();
                e.Handled = true;
            }
            if(e.Key == Windows.System.VirtualKey.Enter)
            {
                mainPage.ClearFocus();
                e.Handled = true;
            }             
        }
        private void ShowValidation(bool isTransient)
        {
            //if (!attributeDetailView.isLoaded) return;

            bool hasNameError = false;
            bool hasTypeError = false;
            bool hasContainerError = false;

            if (attributeDetailView.errors.Count > 0)
            {
                foreach(var item in attributeDetailView.errors)
                {
                    switch (item.errorType)
                    {
                        case ErrorObject.errorTypeEnum.Name:
                            hasNameError = true;
                            break;
                        case ErrorObject.errorTypeEnum.Type:
                            hasTypeError = true;
                            break;
                        case ErrorObject.errorTypeEnum.Container:
                            hasContainerError = true;
                            break;
                    }
                }
            }

            if (hasNameError) Popup_AttributeName_WarningPop.IsOpen = true;
            else Popup_AttributeName_WarningPop.IsOpen = false;

            if (hasTypeError) Popup_AttributeType_WarningPop.IsOpen = true;
            else Popup_AttributeType_WarningPop.IsOpen = false;

            if (hasContainerError) Popup_AttributeContainer_WarningPop.IsOpen = true;
            else Popup_AttributeContainer_WarningPop.IsOpen = false;
        }       
        private void TxtBox_Alias_TextChanged(object sender, TextChangedEventArgs e)
        {
            TextBox t = sender as TextBox;
            if (!attributesView.mainView.validator.NameInputChanged(sender, e))
                return;
        }
        private void TxtBox_Tags_TextChanged(object sender, TextChangedEventArgs e)
        {
            TextBox t = sender as TextBox;
            if (!attributesView.mainView.validator.NameInputChanged(sender, e))
                return;
        }
        private void CB_Validated_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ComboBox cb = sender as ComboBox;
            if (cb.DataContext is AttributeTypeDefModel)
            {
                if (cb.SelectedItem == null)
                {
                    attributeDetailView.errors.Add(new ErrorObject { errorType = ErrorObject.errorTypeEnum.Type });
                    Popup_AttributeType_WarningPop.IsOpen = true;
                }
                else
                {
                    for (int i = attributeDetailView.errors.Count - 1; i >= 0; i--)
                    {
                        if (attributeDetailView.errors[i].errorType == ErrorObject.errorTypeEnum.Type)
                            attributeDetailView.errors.RemoveAt(i);
                    }
                    Popup_AttributeType_WarningPop.IsOpen = false;
                }
            }
            else if (cb.DataContext is DataContainerModel)
            {
                if (cb.SelectedItem == null) 
                { 
                    attributeDetailView.errors.Add(new ErrorObject { errorType = ErrorObject.errorTypeEnum.Container });
                    Popup_AttributeContainer_WarningPop.IsOpen = true;
                }
                else
                {
                    for (int i = attributeDetailView.errors.Count - 1; i >= 0; i--)
                    {
                        if (attributeDetailView.errors[i].errorType == ErrorObject.errorTypeEnum.Container)
                            attributeDetailView.errors.RemoveAt(i);
                    }
                    Popup_AttributeContainer_WarningPop.IsOpen = false;
                }
            }
        }
        private void txtBox_tagLostFocus(object sender, RoutedEventArgs e)
        {
            TextBox t = sender as TextBox;
            if (t.Text.Length != 0)
            {
                TagDefModel _t = new TagDefModel();
                _t.Name = t.Text;
                t.Text = string.Empty;
                if (attributeDetailView.attribute.Tags == null)
                {
                    ObservableCollection<TagDefModel> _a = new ObservableCollection<TagDefModel>();
                    _a.Add(_t);
                    attributeDetailView.attribute.Tags = _a;
                    return;
                }
                if (attributeDetailView.attribute.Tags.Count > 0)
                {
                    foreach (TagDefModel a in attributeDetailView.attribute.Tags)
                    {
                        if (a.Name == _t.Name)
                        {
                            LstBox_AttributeTags.SelectedItems.Clear();
                            LstBox_AttributeTags.SelectedItems.Add(a);
                            return;
                        }
                    }
                }
                attributeDetailView.attribute.Tags.Add(_t);
            }
        }
        private void txtBox_aliasLostFocus(object sender, RoutedEventArgs e)
        {
            TextBox t = sender as TextBox;
            if (t.Text.Length != 0)
            {
                AliasDefModel _t = new AliasDefModel();
                _t.Name = t.Text;
                t.Text = string.Empty;
                if (attributeDetailView.attribute.Alias == null)
                {
                    ObservableCollection<AliasDefModel> _a = new ObservableCollection<AliasDefModel>();
                    _a.Add(_t);
                    attributeDetailView.attribute.Alias = _a;
                    return;
                }
                if (attributeDetailView.attribute.Alias.Count > 0)
                {
                    foreach (AliasDefModel a in attributeDetailView.attribute.Alias)
                    {
                        if (a.Name == _t.Name)
                        {
                            LstBox_AttributeAlias.SelectedItems.Clear();
                            LstBox_AttributeAlias.SelectedItems.Add(a);
                            return;
                        }
                    }
                }
                attributeDetailView.attribute.Alias.Add(_t);
            }
        }
        private void LstBox_KeyDown(object sender, KeyRoutedEventArgs e)
        {
            ListBox lb = sender as ListBox;
            if (e.Key == Windows.System.VirtualKey.Delete && lb.SelectedItems.Count > 0)
            {
                int x = lb.SelectedItems.Count;
                for (int i = 0; i < x; i++)
                {
                    if (lb.SelectedItems[0] is AliasDefModel) 
                        attributeDetailView.attribute.Alias.Remove(lb.SelectedItems[0] as AliasDefModel);
                    else if (lb.SelectedItems[0] is TagDefModel)
                        attributeDetailView.attribute.Tags.Remove(lb.SelectedItems[0] as TagDefModel);
                }
                e.Handled = true;
            }
        }
        private void Btn_AppendAttributeName_Clicked(object sender, RoutedEventArgs e)
        {

        }
        private void Track_Collapsed(object sender, ExpanderCollapsedEventArgs e)
        {
            Expander root = sender as Expander;
            AttributeTrackView ati = root.DataContext as AttributeTrackView;
            ati.isEditing = false;
        }
        private void Track_Expanded(object sender, ExpanderExpandingEventArgs e)
        {
            Expander root = sender as Expander;
            AttributeTrackView ati = root.DataContext as AttributeTrackView;
            ati.isEditing = true;
        }
        private void Btn_AddNewTrack_Clicked(object sender, RoutedEventArgs e)
        {
            //Debug.WriteLine("AddNewTrack_Clicked");
            AttributeTrackView atv = new AttributeTrackView(attributeDetailView);
            atv.Config();
            attributeDetailView.AddAttributeTrack = atv;
        }
        private void Btn_AttributeTrackExport_Click(object sender, RoutedEventArgs e)
        {
            Button root = sender as Button;
            AttributeTrackView atv = root.DataContext as AttributeTrackView;
            atv.isLocal = false;
            attributeDetailView.attributeTrackView.Remove(atv);
            attributeDetailView.attributeTrackView.Add(atv);
            root.DataContext = atv;
        }
    }
    public partial class TrackItemTemplateSelector : DataTemplateSelector
    {
        public DataTemplate AttributeTrackTemplateItem { get; set; }
        public DataTemplate AttributeTrackGlobalTemplateItem { get; set; }

        protected override DataTemplate SelectTemplateCore(object item)
        {
            //Debug.WriteLine(item);
            // Cast the item to the ExplorerItem type.
            var atv = (AttributeTrackView)item;

            // Return the appropriate template: FolderTemplate for folders, FileTemplate for files.
            return atv.isLocal
                ? AttributeTrackTemplateItem
                : AttributeTrackGlobalTemplateItem;
        }
    }
}
