using EFModeling.EntityProperties.FluentAPI.Required;
using GameDataBuilder.Pages;
using GameDataBuilder.Views;
using Microsoft.UI.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Xaml.Controls.Primitives;

namespace GameDataBuilder
{
    public static class ObservableCollectionExtensionMethods
    {
        public static void Replace<T>(this ObservableCollection<T> old, ObservableCollection<T> @new)
        {
            old.Clear();
            foreach (var item in @new)
            {
                old.Add(item);
            }
        }
        public static void Sort<TSource, TKey>(this ObservableCollection<TSource> source, Func<TSource, TKey> keySelector)
        {
            List<TSource> sortedList = source.OrderBy(keySelector).ToList();
            source.Clear();
            foreach (var sortedItem in sortedList)
            {
                source.Add(sortedItem);
            }
        }
    }
}

namespace GameDataBuilder.Views
{
    public class MainView : BaseBind
    {
        public FileManager File { get; private set; } = new FileManager();
        internal AppDbContext Context { get; set; } = new AppDbContext();
        public History History { get; private set; } = new History();

        private bool isLoaded = false;
        public MainPage mainPage => MainPage.Current;

        public Frame ContentFrameMain;

        public InputValidation validator = new InputValidation();

        private string _modName;
        public string modName
        {
            get { return _modName; }
            set
            {
                SetProperty(ref _modName, value);
                if (!isLoaded)
                    EnableNavigationViewList();
            }
        }

        private ObservableCollection<AttributeTypeDefModel> _attTypeDefs;
        public ObservableCollection<AttributeTypeDefModel> attTypeDefs 
        { 
            get { return _attTypeDefs; }
            set
            {
                SetProperty(ref _attTypeDefs, value);

                ObservableCollection<StringDefModel> ret = new ObservableCollection<StringDefModel>();
                foreach (var item in _attTypeDefs)
                {
                    ret.Add(item.ToStringDef());
                }
                stringAttTypeDefs = ret;
            }
        }
        private ObservableCollection<StringDefModel> _stringAttTypeDefs;
        public ObservableCollection<StringDefModel> stringAttTypeDefs
        {
            get { return _stringAttTypeDefs; }
            set
            {
                SetProperty(ref _stringAttTypeDefs, value);
            }
        }
        private ObservableCollection<PawnTypeDefModel> _pawnTypeDefs;
        public ObservableCollection<PawnTypeDefModel> pawnTypeDefs
        {
            get { return _pawnTypeDefs; }
            set
            {
                SetProperty(ref _pawnTypeDefs, value);

                ObservableCollection<StringDefModel> ret = new ObservableCollection<StringDefModel>();
                foreach (var item in _pawnTypeDefs)
                {
                    ret.Add(item.ToStringDef());
                }
                stringPawnTypeDefs = ret;
                //UpdateNavigationViewList();
            }
        }
        private ObservableCollection<StringDefModel> _stringPawnTypeDefs;
        public ObservableCollection<StringDefModel> stringPawnTypeDefs
        {
            get { return _stringPawnTypeDefs; }
            set
            {
                SetProperty(ref _stringPawnTypeDefs, value);
            }
        }
        private ObservableCollection<TriggerGroupTypeDefModel> _triggerGroupTypeDefs;
        public ObservableCollection<TriggerGroupTypeDefModel> triggerGroupTypeDefs
        {
            get { return _triggerGroupTypeDefs; }
            set
            {
                SetProperty(ref _triggerGroupTypeDefs, value);
            }
        }
        private ObservableCollection<TriggerActionTypeDefModel> _triggerActionTypeDefs;
        public ObservableCollection<TriggerActionTypeDefModel> triggerActionTypeDefs
        {
            get { return _triggerActionTypeDefs; }
            set
            {
                SetProperty(ref _triggerActionTypeDefs, value);
            }
        }
        private ObservableCollection<LanguageDefModel> _languageDefs;
        public ObservableCollection<LanguageDefModel> languageDefs
        {
            get { return _languageDefs; }
            set
            {
                SetProperty(ref _languageDefs, value);
            }
        }
        private ObservableCollection<ActionTypeDefModel> _actionTypeDefs;
        public ObservableCollection<ActionTypeDefModel> actionTypeDefs
        {
            get { return _actionTypeDefs; }
            set
            {
                SetProperty(ref _actionTypeDefs, value);
                //UpdateNavigationViewList();
            }
        }
        private ObservableCollection<EventTypeDefModel> _eventTypeDefs;
        public ObservableCollection<EventTypeDefModel> eventTypeDefs
        {
            get { return _eventTypeDefs; }
            set
            {
                SetProperty(ref _eventTypeDefs, value);
                //UpdateNavigationViewList();
            }
        }
        private ObservableCollection<NavigationViewItem> _navViewItems;
        public ObservableCollection<NavigationViewItem> navViewItems
        {
            get { return _navViewItems; }
            set
            {
                SetProperty(ref _navViewItems, value);
            }
        }
        private DataContainerModel _activeContainer;
        public DataContainerModel activeContainer
        {
            get { return _activeContainer; }
            set
            {
                SetProperty(ref _activeContainer, value);
            }
        }
        private ObservableCollection<DataContainerModel> _modules;
        public ObservableCollection<DataContainerModel> modules
        {
            get { return _modules; }
            set
            {
                SetProperty(ref _modules, value);
            }
        }


        private void EnableNavigationViewList()
        {
            mainPage.NavMainEnabled();
            isLoaded = true;
        }
        private void ContentFrame_NavigationFailed(object sender, NavigationFailedEventArgs e)
        {
            throw new Exception("Failed to load Page " + e.SourcePageType.FullName);
        }
        public void RenameMod(string txt)
        {
            if (File.RenameMod(txt))
            {
                Context.Database.EnsureCreated();
            }
        }
        public void NavMain_Navigate( Type navPageType, NavigationTransitionInfo transitionInfo)
        {
            // Get the page type before navigation so you can prevent duplicate
            // entries in the backstack.
            Type preNavPageType = ContentFrameMain.CurrentSourcePageType;

            // Only navigate if the selected page isn't currently loaded.
            if (navPageType is not null && !Type.Equals(preNavPageType, navPageType))
            {
                //Debug.WriteLine("NavMain_Navigate: " + navPageType.ToString());
                ContentFrameMain.Navigate(navPageType, null, transitionInfo);
            }
        }
        public void UpdateDefines()
        {
            if (activeContainer == null)
                activeContainer = Context.DataContainers.First();
            pawnTypeDefs = new ObservableCollection<PawnTypeDefModel>(Context.DefinesPawnTypes.ToList());
            languageDefs = new ObservableCollection<LanguageDefModel>(Context.DefinesLanguages.ToList());
            modules = new ObservableCollection<DataContainerModel>(Context.DataContainers.ToList());
            attTypeDefs = new ObservableCollection<AttributeTypeDefModel>(Context.DefinesAttributeTypes.ToList());
        }
        public MainView() {  }
    }

    public class HistoryAction
    {
        public List<Command> actions = new List<Command>();
    }
    public class History
    {
        public int maxSize = 64;
        private List<HistoryAction> history = new List<HistoryAction>();
        private List<HistoryAction> future = new List<HistoryAction>();

        public History() { }
        public History(int _s) { maxSize = _s; }

        private bool inAction = false;
        private HistoryAction _history;

        public void Undo()
        {
            if (history.Count == 0)
                return;

            future.Insert(0, history[0]);

            foreach (Command com in future[0].actions)
            {
                com.Undo();
            }
            history.RemoveAt(0);
        }
        public void Redo()
        {
            if (future.Count == 0)
                return;

            history.Insert(0, future[0]);

            foreach (Command com in history[0].actions)
            {
                com.Execute();
            }
            future.RemoveAt(0);
        }
        public void Execute(List<Command> _com)
        {
            if (!inAction)
            {
                HistoryAction _a = new HistoryAction();
                _a.actions = _com;
                history.Insert(0, _a);
                if (history.Count > maxSize)
                    history.RemoveAt(history.Count - 1);
                future.Clear();
                return;
            }
            Execute(_com, true);
        }
        public void Execute(List<Command> _com, bool _inAction)
        {
            if (_inAction || inAction)
            {
                inAction = _inAction;
                _history.actions.AddRange(_com);
                if (!inAction)
                {
                    history.Insert(0, _history);
                    _history = new HistoryAction();
                }
                return;
            }
            Execute(_com);
        }
        public void Execute(Command _com)
        {
            if (!inAction)
            {
                HistoryAction _a = new HistoryAction();
                _a.actions.Add(_com);
                history.Insert(0, _a);
                if (history.Count > maxSize)
                    history.RemoveAt(history.Count - 1);
                future.Clear();
                return;
            }
            Execute(_com, true);
        }
        public void Execute(Command _com, bool _inAction)
        {
            if (_inAction || inAction)
            {
                inAction = _inAction;
                _history.actions.Add(_com);
                if (!inAction)
                {
                    history.Insert(0, _history);
                    _history = new HistoryAction();
                }
                return;
            }
            Execute(_com);
        }
        public void Exectue(bool _inAction) { inAction = _inAction; }
        public void StartAction() { inAction = true; }
        public void EndAction() { inAction = false; }
    }
    public abstract class Command
    {
        public abstract void Execute();
        public abstract void Undo();
    }

    /// <summary>
    /// Example: Text Change Command
    /// </summary>
    public class UpdateAttributeCommand : Command
    {
        private AttributeModel _oldAttribute;
        private AttributeModel _newAttribute;
        public MainView mainView => MainPage.Current.mainView;

        public UpdateAttributeCommand(AttributeModel oldAttribute, AttributeModel newAttribute)
        {
            _oldAttribute = oldAttribute;
            _newAttribute = newAttribute;
        }
        public override void Execute()
        {
            mainView.Context.Update(_newAttribute);
            mainView.Context.SaveChanges();
        }
        public override void Undo()
        {
            mainView.Context.Update(_oldAttribute);
            mainView.Context.SaveChanges();
        }
    }
    public class DeleteAttributeCommand : Command
    {
        private AttributeModel _oldAttribute;
        public MainView mainView => MainPage.Current.mainView;

        public DeleteAttributeCommand(AttributeModel oldAttribute)
        {
            _oldAttribute = oldAttribute;
        }
        public override void Execute()
        {
            mainView.Context.Remove(_oldAttribute);
            mainView.Context.SaveChanges();
        }
        public override void Undo()
        {
            mainView.Context.Add(_oldAttribute);
            mainView.Context.SaveChanges();
        }
    }








    public class InputValidation
    {
        public InputValidation() { }
        public MainPage mainPage => MainPage.Current;

        public void HandleGlobalInputs(object sender, KeyRoutedEventArgs e)
        {
            if (e.Key == Windows.System.VirtualKey.Enter)
            {
                mainPage.ClearFocus();
                e.Handled = true;
            }
        }

        public bool NameInputChanged(object sender, TextChangedEventArgs e)
        {
            var regex = new Regex(@"^[a-zA-Z0-9\-._|]+$");
            var root = sender as TextBox;
            var currentPosition = root.SelectionStart - 1;
            var text = root.Text;
            if (text.Length == 0)
                return true;

            string l = text[text.Length - 1].ToString();

            if (!regex.IsMatch(l))
            {
                root.Text = root.Text.Remove(currentPosition, 1);
                root.SelectionStart = currentPosition;
                root.SelectionLength = 0;
                return false;
            }
            return true;
        }
    }
    public class ErrorObject : BaseBind
    {
        public enum errorTypeEnum
        {
            Name, Type, Container, Unknown
        }
        public enum errorCategoryEnum
        {
            Attribute, Entity, Modifier, Trigger, Unknown
        }
        public enum errorLevelEnum
        {
            Disabled, Warning, Error
        }

        private string _error;
        public string error
        {
            get { return _error; }
            set { SetProperty(ref _error, value); }
        }
        private string _errorDetail;
        public string errorDetail
        {
            get { return _errorDetail; }
            set { SetProperty(ref _errorDetail, value); }
        }

        private errorTypeEnum _errorType;
        public errorTypeEnum errorType
        {
            get { return _errorType; }
            set { SetProperty(ref _errorType, value); }
        }

        private errorCategoryEnum _errorCategory;
        public errorCategoryEnum errorCategory
        {
            get { return _errorCategory; }
            set { SetProperty(ref _errorCategory, value); }
        }

        private int _level = 2;
        public int level
        {
            get { return _level; }
            set 
            { 
                SetProperty(ref _level, value);
                errorLevel = (errorLevelEnum)_level;
            }
        }

        private errorLevelEnum _errorLevel = errorLevelEnum.Error;
        public errorLevelEnum errorLevel 
        {
            get { return _errorLevel; } 
            set
            {
                SetProperty(ref _errorLevel, value);
            } 
        }

        public ErrorObject()
        {
            _error = "An Error Has Occured";
            errorType = errorTypeEnum.Unknown;
            errorCategory = errorCategoryEnum.Unknown;
            level = 2;
        }
    }
}
