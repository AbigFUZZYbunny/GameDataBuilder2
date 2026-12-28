using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using GameDataBuilder.Views;
using EFModeling.EntityProperties.FluentAPI.Required;

namespace GameDataBuilder.Controls
{
    /*public class MultiSelectView : BaseBind
    {
        private ObservableCollection<object>? selectedItemsList;
        public ObservableCollection<object>? SelectedItemsList
        {
            get { return selectedItemsList; }
            set
            {
                SetProperty(ref selectedItemsList, value);
            }
        }
    }
    public class MultiSelectListBox : ListBox
    {
        public MultiSelectListBox()
        {
            SelectionChanged += MultiSelectListBox_SelectionChanged;
        }

        
        public static MultiSelectView selItemsList = new MultiSelectView { SelectedItemsList = new ObservableCollection<object>() };

        private bool internalSet = false;
        private void BackSelectItems()
        {
            if (internalSet)
            {
                //reset internaltrigger to await an external change
                internalSet = false;
                return;
            }

            foreach (var item in Items)
            {
                if (item is ListBoxItem _item)
                {
                    if (selItemsList.SelectedItemsList.Contains(_item.DataContext))
                        _item.IsSelected = true;
                    else _item.IsSelected = false;
                }

            }
        }

        void MultiSelectListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //this call came from the list box selection being changed, do not need to update the selected items
            internalSet = true;

            MultiSelectListBox root = (MultiSelectListBox)sender;
            selItemsList.SelectedItemsList = new ObservableCollection<object>(root.SelectedItems);
        }

        /*
        private static void OnBindableSelectedItemsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is MultiSelectListBox listBox)
                listBox.SetSelectedItems(listBox.SelectedItemsList);
        }
        private void SetSelectedItems()
        {

        }

        public ICollection SelectedItemsList
        {
            get { return (ICollection)GetValue(SelectedItemsListProperty); }
            set { SetValue(SelectedItemsListProperty, value); }
        }

        public static readonly DependencyProperty SelectedItemsListProperty =
           DependencyProperty.Register(nameof(SelectedItemsList), 
               typeof(IEnumerable), typeof(MultiSelectListBox), 
               new PropertyMetadata(default(IEnumerable)

                   ));
        
    }*/
}
