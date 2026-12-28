using EFModeling.EntityProperties.FluentAPI.Required;
using GameDataBuilder.Views;
using GameDataBuilder;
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
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI;
using WinRT;
using static System.Net.Mime.MediaTypeNames;
using System.Xml.Linq;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace GameDataBuilder.Pages
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class NewLoadPage : Page
    {
        public bool IsValid = false;
        private MainView mainView => MainPage.Current.mainView;
        private NewLoadView newLoadView = new NewLoadView { isValid = false };
        public static NewLoadPage Current { get; set; }

        public NewLoadPage()
        {
            Current = this;
            UpdateFileEntries();
            this.InitializeComponent();
        }

        private void UpdateFileEntries()
        {
            newLoadView.fileEntries = mainView.File.GetSavedFiles();
        }

        // New Mod Section
        public bool NewModValidator(TextBox sender)
        {
            string _t = sender.Text;

            if (_t.Length == 0)
            {
                TxtBox_ValidationTxt.Text = "Name cannot be empty!!!";
                Check_OverwriteNewMod.Visibility = Visibility.Collapsed;
                Btn_AppendNewMod.Visibility = Visibility.Collapsed;
                return false;
            }

            foreach (SavedFileModel fe in newLoadView.fileEntries) 
            {
                if (fe.FileName == _t)
                {
                    TxtBox_ValidationTxt.Text = "A Mod with this name already exists!!!";
                    Check_OverwriteNewMod.Visibility = Visibility.Visible;
                    Btn_AppendNewMod.Visibility = Visibility.Visible;
                    return false;
                }
            };

            return true;
        }
        private void ShowValidation(bool isTransient)
        {
            FlyoutShowOptions myOption = new FlyoutShowOptions();
            myOption.ShowMode = isTransient ? FlyoutShowMode.Transient : FlyoutShowMode.Standard;
            Validation_NewModName.ShowAt(TxtBox_NewModName, myOption);
        }
        private void TxtBox_NewModName_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!mainView.validator.NameInputChanged(sender, e))
                return;

            newLoadView.isValid = NewModValidator(sender as TextBox);

            if (!newLoadView.isValid)
            {
                ShowValidation(true);
                Check_OverwriteNewMod.IsChecked = false;
            }
            else
                Validation_NewModName.Hide();
        }
        private void Check_OverwriteNewMod_Checked(object sender, RoutedEventArgs e)
        {
            newLoadView.isValid = true;
        }
        private void Check_OverwriteNewMod_Unchecked(object sender, RoutedEventArgs e)
        {
            newLoadView.isValid = NewModValidator(TxtBox_NewModName);
        }
        private void Btn_AppendNewMod_Clicked(object sender, RoutedEventArgs e)
        {
            string _s = mainView.File.GetAppendedModName(TxtBox_NewModName.Text);
            TxtBox_NewModName.Text = _s;
        }

        private void LoadMod_DoubleTapped(object sender, DoubleTappedRoutedEventArgs e)
        {
            ItemContainer root = sender as ItemContainer;
            var _r = root.DataContext as SavedFileModel;
            mainView.modName = _r.FileName;
            newLoadView.LoadMod();
        }

        public bool LoadingMod()
        {
            Btn_LoadSelectedMod.IsEnabled = false;
            Btn_DeleteSelectedMod.IsEnabled = false;
            Btn_CreateNewMod.IsEnabled = false;
            return true;
        }

        public void Btn_CreateNewMod_Clicked(object sender, RoutedEventArgs e)
        {
            mainView.modName = TxtBox_NewModName.Text;
            mainView.File.CreateDirectories();
            newLoadView.NewMod();
        }

        // Load Mod Section
        private void View_LoadModNames_SelectionChanged(object sender, ItemsViewSelectionChangedEventArgs e)
        {
            if (View_LoadModNames.SelectedItems.Count == 1)
            {
                Btn_LoadSelectedMod.IsEnabled = true;
                Btn_DeleteSelectedMod.IsEnabled = true;
                Btn_DeleteSelectedMod.Content = "Delete Selected Mod";
            }
            else if(View_LoadModNames.SelectedItems.Count > 1)
            {
                Btn_LoadSelectedMod.IsEnabled = false;
                Btn_DeleteSelectedMod.IsEnabled = true;
                Btn_DeleteSelectedMod.Content = "Delete Selected Mods";
            }
            else
            {
                Btn_LoadSelectedMod.IsEnabled = false;
                Btn_DeleteSelectedMod.IsEnabled = false;
                Btn_DeleteSelectedMod.Content = "Delete Selected Mod";
            }
        }
        private void View_LoadModNames_LostFocus(object sender, RoutedEventArgs e)
        {
            View_LoadModNames.DeselectAll();
            Btn_LoadSelectedMod.IsEnabled = false;
            Btn_DeleteSelectedMod.IsEnabled = false;
        }
        public void Btn_LoadSelectedMod_Clicked(object sender, RoutedEventArgs e)
        {
            SavedFileModel sf = View_LoadModNames.SelectedItem as SavedFileModel;
            mainView.modName = sf.FileName;
            newLoadView.LoadMod();
        }
        public void Btn_DeleteSelectedMod_Clicked(object sender, RoutedEventArgs e)
        {
            foreach (var item in View_LoadModNames.SelectedItems)
            {
                if (item is SavedFileModel)
                {
                    SavedFileModel _i = (SavedFileModel)item;
                    if(newLoadView.DeleteSelectedMod(_i))
                    {
                        Btn_LoadSelectedMod.IsEnabled = false;
                        Btn_DeleteSelectedMod.IsEnabled = false;
                    }
                }
            }
            newLoadView.fileEntries.Clear();
            UpdateFileEntries();
            //string name = ListBox_LoadModNames.SelectedItem.ToString();
        }

        public void SetDebugText(string text)
        {
            Txt_Output_Debug.Text = text;
        }
    }
}
