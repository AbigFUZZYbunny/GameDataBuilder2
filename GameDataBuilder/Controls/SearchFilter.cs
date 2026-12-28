using EFModeling.EntityProperties.FluentAPI.Required;
using GameDataBuilder.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using Microsoft.UI.Xaml;

namespace GameDataBuilder.Controls
{
    public class SearchFilter : BaseBind
    {
        protected bool _isFiltered = false;
        public bool isFiltered
        {
            get { return _isFiltered; }
            set
            {
                SetProperty(ref _isFiltered, value);
                if (_isFiltered)
                    clearFilterVisibility = Visibility.Visible;
                else clearFilterVisibility = Visibility.Collapsed;
            }
        }

        protected string _filterTxt = string.Empty;
        public string filterTxt
        {
            get { return _filterTxt; }
            set
            {
                SetProperty(ref _filterTxt, value);
                checkFiltered();
            }
        }

        protected bool _searchTags = false;
        public bool searchTags
        {
            get { return _searchTags; }
            set
            {
                SetProperty(ref _searchTags, value);
                checkFiltered();
            }
        }

        protected ObservableCollection<DataContainerModel> _containerList = new ObservableCollection<DataContainerModel>();
        public ObservableCollection<DataContainerModel> containerList
        {
            get { return _containerList; }
            set
            {
                SetProperty(ref _containerList, value);
                checkFiltered();
            }
        }

        public void Clear()
        {
            containerList.Clear();
            searchTags = false;
            filterTxt = string.Empty;
            if (checkFiltered())
            {
                _containerList.Clear();
                _searchTags = false;
                _filterTxt = string.Empty;
            }
            clearFilterVisibility = Visibility.Collapsed;
        }

        private bool checkFiltered()
        {
            isFiltered = false;
            if (filterTxt != string.Empty || containerList.Count > 0)
                isFiltered = true;
            return isFiltered;
        }

        // used to make visible the 'clear filters' button
        private Visibility _clearFilterVisibility;
        public Visibility clearFilterVisibility
        {
            get { return _clearFilterVisibility; }
            set { SetProperty(ref _clearFilterVisibility, value); }
        }
    }

    public class AttributeSearchFilter : SearchFilter
    {
        private ObservableCollection<AttributeTypeDefModel> _typeList = new ObservableCollection<AttributeTypeDefModel>();
        public ObservableCollection<AttributeTypeDefModel> typeList
        {
            get { return _typeList; }
            set
            {
                SetProperty(ref _typeList, value);
                checkFiltered();
            }
        }

        private bool _searchAlias = false;
        public bool searchAlias
        {
            get { return _searchAlias; }
            set
            {
                SetProperty(ref _searchAlias, value);
                checkFiltered();
            }
        }

        private bool _treeFilterActive;
        public bool treeFilterActive
        {
            get { return _treeFilterActive; }
            set
            {
                SetProperty(ref _treeFilterActive, value);
                checkFiltered();
            }
        }

        private bool _treeFilterGroups;
        public bool treeFilterGroups
        {
            get { return _treeFilterGroups; }
            set
            {
                SetProperty(ref _treeFilterGroups, value);
                checkFiltered();
            }
        }

        new public void Clear()
        {
            containerList.Clear();
            searchTags = false;
            filterTxt = string.Empty;
            typeList.Clear();
            searchAlias = false;
            treeFilterActive = false;
            treeFilterGroups = false;

            if (checkFiltered())
            {
                _containerList.Clear();
                _searchTags = false;
                _filterTxt = string.Empty;
                _typeList.Clear();
                _searchAlias = false;
                _treeFilterActive = false;
                _treeFilterGroups = false;
            }
            clearFilterVisibility = Visibility.Collapsed;
        }

        private bool checkFiltered()
        {
            isFiltered = false;
            if (filterTxt != string.Empty
                ||
                containerList.Count > 0
                ||
                typeList.Count > 0
                ||
                treeFilterActive
                ||
                treeFilterGroups)
                isFiltered = true;
            return isFiltered;
        }
    }
}
