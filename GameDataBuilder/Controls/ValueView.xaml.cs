using EFModeling.EntityProperties.FluentAPI.Required;
using GameDataBuilder.Pages;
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

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace GameDataBuilder.Controls
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class ValueView : Grid
    {
        public AttributeDetailPage Att;

        public ValueView()
        {
            this.InitializeComponent();
        }
        public void BindControls()
        {
            /*TxtBox_Value.DataContext = Att.Attribute.Value;
            TxtBox_Value.Value = Att.Attribute.Value.Val;

            TxtBox_MaxValue.DataContext = Att.Attribute.Value;
            TxtBox_MaxValue.Value = Att.Attribute.Value.Max;

            TxtBox_MaxValueMult.DataContext = Att.Attribute.Value;
            TxtBox_MaxValueMult.Value = Att.Attribute.Value.Max_Mult;

            TxtBox_LossMult.DataContext = Att.Attribute.Value;
            TxtBox_LossMult.Value = Att.Attribute.Value.Loss_Mult;

            TxtBox_GainMult.DataContext = Att.Attribute.Value;
            TxtBox_GainMult.Value = Att.Attribute.Value.Gain_Mult;*/
        }

        private void TxtBox_AttributeValue_InputFinished(object sender, RoutedEventArgs e)
        {
            //Att.UpdateAttribute();
        }
        private void TxtBox_AttributeValue_KeyDown(object sender, KeyRoutedEventArgs e)
        {
            if (sender is NumberBox)
            {
                if (e.Key == Windows.System.VirtualKey.Enter)
                {
                    //TxtBox_AttributeValue_InputFinished(sender, new RoutedEventArgs());
                    //Att.ParentPage.Focus(FocusState.Keyboard);
                }
            }
        }
    }
}
