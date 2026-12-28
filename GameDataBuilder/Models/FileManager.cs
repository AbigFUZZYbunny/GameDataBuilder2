using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameDataBuilder.Views;
using GameDataBuilder.Pages;
using System.Collections.ObjectModel;
using Microsoft.UI.Xaml.Controls;

namespace GameDataBuilder
{
    public class SavedFileModel
    {
        public string FilePath { get; set; }
        public string FileName { get; set; }
        public string ThumbPath { get; set; } = "E:\\Documents\\GameDataBuilder\\GameDataBuilder\\Resources\\missing_thumbnail.png";

        public string ToolTip { get; set; } = string.Empty;
    }

    public class FileManager
    {
        MainView mainView => MainPage.Current.mainView;

        public string? Save_Path { get; set; } = string.Empty;
        public string App_Location = AppDomain.CurrentDomain.BaseDirectory;

        public FileManager()
        {
            Save_Path = ConfigurationManager.AppSettings["SavePath"];

            if (string.IsNullOrEmpty(Save_Path))
                Save_Path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "\\GameDataBuilder\\";
        }
        public void CreateDirectories()
        {
            string Mod_Name = mainView.modName;
            Save_Path = ConfigurationManager.AppSettings["SavePath"];

            if (string.IsNullOrEmpty(Save_Path))
                Save_Path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "\\GameDataBuilder\\";

            if (!Directory.Exists(Save_Path))
            {
                Directory.CreateDirectory(Save_Path);
            }
            if (!Directory.Exists(Save_Path + Mod_Name))
            {
                string m_dir = Save_Path + "\\" + Mod_Name + "\\";
                Directory.CreateDirectory(m_dir);
                Directory.CreateDirectory(m_dir + "Resources\\");
                Directory.CreateDirectory(m_dir + "GFX\\");
                Directory.CreateDirectory(m_dir + "Info\\");
                Directory.CreateDirectory(m_dir + "Export\\");
                return;
            }
            else
            {
                File.Delete(Save_Path + Mod_Name + ".db");
                Directory.Delete(Save_Path + Mod_Name, true);
                Directory.CreateDirectory(Save_Path + Mod_Name);
                Directory.CreateDirectory(Save_Path + Mod_Name + ConfigurationManager.AppSettings["GFXPath"]);
                Directory.CreateDirectory(Save_Path + Mod_Name + ConfigurationManager.AppSettings["IconPath"]);
                Directory.CreateDirectory(Save_Path + Mod_Name + ConfigurationManager.AppSettings["BGPath"]);
                Directory.CreateDirectory(Save_Path + Mod_Name + ConfigurationManager.AppSettings["FontPath"]);
                Directory.CreateDirectory(Save_Path + Mod_Name + ConfigurationManager.AppSettings["ExportPath"]);
                Directory.CreateDirectory(Save_Path + Mod_Name + ConfigurationManager.AppSettings["ExportPath"] + "\\Main");
                return;
            }
        }
        public string GetAppendedModName(string _n)
        {
            if (File.Exists(Save_Path + _n + ".db"))
            {
                for (int i = 0; i < 100; i++)
                {
                    if (!File.Exists(Save_Path + _n + "_" + i + ".db"))
                    {
                        return _n + "_" + i;
                    }
                }
            }
            else
                return _n;
            return string.Empty;
        }
        public bool RenameMod(string _n)
        {
            string _p1 = Save_Path + mainView.modName;
            string _p2 = Save_Path + _n;
            if (!File.Exists(_p2 + ".db"))
                File.Copy(_p1 + ".db", _p2 + ".db");
            if (!Directory.Exists(_p2))
                Directory.Move(_p1, _p2);
            else
            {
                //throw error that the name already exists, and to merge mods if wanted
                return false;
            }
            mainView.modName = _n;
            return true;
        }
        public bool DeleteMod(SavedFileModel _i)
        {
            int ret = 2;
            if (Directory.Exists(System.IO.Path.GetFullPath(_i.FilePath)))
                Directory.Delete(System.IO.Path.GetFullPath(_i.FilePath), true);
            else
                ret -= 1;
            if (File.Exists(_i.FilePath))
                File.Delete(_i.FilePath);
            else
                ret -= 1;
            if (ret > 0)
                return true;
            else
                return false;
        }

        public void ChangeSavePath(string _n, bool _m)
        {
            string _p1 = Save_Path;
            ConfigurationManager.AppSettings["SavePath"] = _n;
            if (_m)
                Directory.Move(_p1, _n);
            CreateDirectories();
        }
        public void ChangeSavePath(string _n)
        {
            string _p1 = Save_Path;
            ConfigurationManager.AppSettings["SavePath"] = _n;
            Directory.Move(_p1, _n);
            CreateDirectories();
        }

        public string GetFullLocalSavePath()
        {
            return Save_Path + mainView.modName;
        }

        public ObservableCollection<SavedFileModel> GetSavedFiles()
        {
            string targetDirectory = Save_Path;
            ObservableCollection<SavedFileModel> ret = new ObservableCollection<SavedFileModel>();
            Directory.GetFiles(targetDirectory, "*.db").ToList().ForEach(file =>
            {
                SavedFileModel sf = new SavedFileModel();
                sf.FilePath = file;
                sf.FileName = System.IO.Path.GetFileNameWithoutExtension(sf.FilePath);
                ret.Add(sf);
            });            

            return ret;
        }
    }
}
