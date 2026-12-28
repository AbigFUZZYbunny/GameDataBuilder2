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
using GameDataBuilder.Views;
using System.Diagnostics;
using EFModeling.EntityProperties.FluentAPI.Required;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace GameDataBuilder.Pages
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        public MainView mainView { get; set; } = new MainView();
        public static MainPage Current { get; set; }
        public MainPage()
        {
            this.InitializeComponent();
            Current = this;
            mainView.ContentFrameMain = this.ContentFrameMain;
        }

        private void NavMain_Loaded(object sender, RoutedEventArgs e)
        {
            ContentFrameMain.Navigate(typeof(NewLoadPage));
        }

        private void NavMain_ItemInvoked(NavigationView sender,
                                         NavigationViewItemInvokedEventArgs args)
        {
           /* if (args.InvokedItemContainer != null && args.InvokedItemContainer.Tag != null)
            {
                Debug.Write("NavMain_ItemInvoked: " + sender.ToString() + "; " + args.InvokedItemContainer.Tag.ToString());

                Type navPageType = Type.GetType(args.InvokedItemContainer.Tag.ToString());
                //App.Navi.NavMain_Navigate(navPageType, args.RecommendedNavigationTransitionInfo);
            }*/
        }

        private double NavMainCompactModeThresholdWidth { get { return NavMain.CompactModeThresholdWidth; } }

        private void NavMainFooterControl_Expanding(NavigationView sender, NavigationViewItemExpandingEventArgs args)
        {
            /* To fix NavigationView footer menu item expanding behaviour *//*
            var item = args.ExpandingItem as NavigationViewItem;
            if (sender.FooterMenuItems.Contains(item))
            {
                if (sender.Margin.Bottom > 0)
                {
                    sender.Margin = new(0, 0, 0, 0);
                }
                else
                {
                    sender.Margin = new(0, 0, 0, 1);
                }
            }*/
        }
        private void NavMainFooterControl_Collapsed(NavigationView sender, NavigationViewItemCollapsedEventArgs args)
        {
            /* To fix NavigationView footer menu item expanding behaviour *//*
            var item = args.CollapsedItem as NavigationViewItem;
            if (sender.FooterMenuItems.Contains(item))
            {
                if (sender.Margin.Bottom > 0)
                {
                    sender.Margin = new(0, 0, 0, 0);
                }
                else
                {
                    sender.Margin = new(0, 0, 0, 1);
                }
            }*/
        }
        public void NavMainEnabled()
        {
            NavMain.Header = mainView.modName;
            NavMain.PaneTitle = mainView.modName;
            foreach (NavigationViewItem item in NavMain.MenuItems)
            {
                item.IsEnabled = true;
                if (item.MenuItems.Count > 0)
                {
                    foreach (NavigationViewItem _item in item.MenuItems)
                    {
                        item.IsEnabled = true;
                    }
                }
            }
            NavMain.SelectedItem = NavMain.MenuItems.ElementAt(0);
        }

        public void ClearFocus()
        {
            BlankFrame.Focus(FocusState.Programmatic);
        }
    }
}
