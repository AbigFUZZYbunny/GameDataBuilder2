using EFModeling.EntityProperties.FluentAPI.Required;
using GameDataBuilder.Pages;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace GameDataBuilder.Views
{
    public class NewLoadView : BaseBind
    {
        private bool _isValid;
        public bool isValid
        {
            get { return _isValid; }
            set
            {
                SetProperty(ref _isValid, value);
            }
        }
        private ObservableCollection<SavedFileModel> _fileEntries;
        public ObservableCollection<SavedFileModel> fileEntries
        {
            get { return _fileEntries; }
            set
            {
                SetProperty(ref _fileEntries, value);
            }
        }

        public MainView mainView => MainPage.Current.mainView;
        public NewLoadPage newLoadPage => NewLoadPage.Current;

        public void NewMod()
        {
            newLoadPage.LoadingMod();
            mainView.Context = new AppDbContext();
            mainView.Context.Database.EnsureDeleted();
            mainView.Context.Database.EnsureCreated();

            mainView.UpdateDefines();
            mainView.activeContainer = mainView.Context.DataContainers.First();

            mainView.NavMain_Navigate(typeof(AttributesPage), null);
        }
        public void LoadMod()
        {
            newLoadPage.LoadingMod();
            mainView.Context = new AppDbContext();
            mainView.Context.Database.EnsureCreated();

            mainView.UpdateDefines();
            mainView.activeContainer = mainView.Context.DataContainers.First();

            //Load the mod editor window
            mainView.NavMain_Navigate(typeof(AttributesPage), null);
        }
        public bool DeleteSelectedMod(SavedFileModel item)
        {
            return mainView.File.DeleteMod(item);
        }
        public NewLoadView()
        {

        }
    }
}
