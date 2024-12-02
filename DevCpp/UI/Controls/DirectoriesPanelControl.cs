using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Collections.ObjectModel;
using System.IO;
using DevCpp.Build.Entities;

namespace DevCpp.UI.Controls
{
    public partial class DirectoriesPanelControl : UserControl
    {
        private Collection<String> _directories = new Collection<String>();
        private BindingSource _binding = new BindingSource();
        private string _name;
        private string mInitialDirectory;

        public DirectoriesPanelControl() : this("")
        {

        }

        public DirectoriesPanelControl(string name)
        {
            InitializeComponent();
            _name = name;
            AddButton.Enabled = (DirectoryText.TextLength == 0 ? false : true);
            ReplaceButton.Enabled = (DirectoryText.TextLength == 0 ? false : true);
            DeleteButton.Enabled = (DirectoriesList.SelectedIndex == -1 ? false : true);
            DeleteInvalidButton.Enabled = (DirectoriesList.Items.Count == 0 ? false : true);
            UpButton.Enabled = (DirectoriesList.Items.Count == 0 ? false : true);
            DownButton.Enabled = (DirectoriesList.Items.Count == 0 ? false : true);

            mInitialDirectory = Environment.Environment.UserDefaultDirectory;
        }

        public string DisplayName
        {
            get { return _name; }
        }

        public BindingSource DataSource
        {
            get { return _binding; }
            set
            {
                _binding = value;
                DirectoriesList.DataSource = _binding;
                DirectoriesList.DisplayMember = "Name";

                DirectoriesListSelectedIndexChangedEvent(this, null);
            }
        }

        public string InitialDirectory
        {
            set
            {
                mInitialDirectory = value;
            }
        }

        private void DirectoryTextChangedEvent(object sender, EventArgs e)
        {
            AddButton.Enabled = (DirectoryText.TextLength == 0 ? false : true);
            ReplaceButton.Enabled = (DirectoryText.TextLength == 0 || DirectoriesList.SelectedIndex == -1 ? false : true);
        }

        private void BrowseButtonClickEvent(object sender, EventArgs e)
        {
            FolderBrowserDialogEx fbd = new FolderBrowserDialogEx();
            fbd.InitialDirectory = mInitialDirectory;
            bool result = fbd.ShowDialog();

            if (result == true)
            {
                DirectoryText.Text = fbd.FileName;
            }
        }

        private void DeleteInvalidButtonClickEvent(object sender, EventArgs e)
        {
            for (int i = _binding.Count - 1; i >= 0; i--)
            {
                DevCpp.Build.Entities.Directory de = (DevCpp.Build.Entities.Directory)_binding[i];
                if (!System.IO.Directory.Exists(de.Name))
                {
                    _binding.Remove(de);
                }
            }
        }

        private void DirectoriesListSelectedIndexChangedEvent(object sender, EventArgs e)
        {
            DeleteButton.Enabled = (DirectoriesList.SelectedIndex == -1 ? false : true);
            DeleteInvalidButton.Enabled = (_binding.Count == 0 ? false : true);
            UpButton.Enabled = (_binding.Count > 1 && _binding.Position > 0 ? true : false);
            DownButton.Enabled = (_binding.Count > 1 && _binding.Position < _binding.Count - 1 ? true : false);
        }

        private void AddButtonClickEvent(object sender, EventArgs e)
        {
            if (DirectoryText.TextLength == 0)
            {
                return;
            }
            int index = _binding.Add(new DevCpp.Build.Entities.Directory() { Name = DirectoryText.Text.Trim() });
            DirectoryText.Clear();
            DirectoriesList.SelectedIndex = index;
            DirectoriesListSelectedIndexChangedEvent(this, null);
        }

        private void DeleteButtonClickEvent(object sender, EventArgs e)
        {
            if (DirectoriesList.SelectedIndex == -1)
            {
                return;
            }
            _binding.RemoveAt(DirectoriesList.SelectedIndex);
            DirectoriesListSelectedIndexChangedEvent(this, null);
        }

        private void ReplaceButtonClickEvent(object sender, EventArgs e)
        {
            DevCpp.Build.Entities.Directory de = new DevCpp.Build.Entities.Directory() { Name = DirectoryText.Text.Trim() };
            int index = _binding.Position;
            _binding[index] = de;
            DirectoryText.Clear();
        }

        private void UpButtonClickEvent(object sender, EventArgs e)
        {
            int index = _binding.Position;
            if (index == 0)
            {
                return;
            }
            DevCpp.Build.Entities.Directory de = (DevCpp.Build.Entities.Directory)_binding[index];
            _binding.RemoveAt(index);
            _binding.Insert(--index, de);
            DirectoriesList.SelectedIndex = index;
        }

        private void DownButtonClickEvent(object sender, EventArgs e)
        {
            int index = _binding.Position;
            if (index == _binding.Count - 1)
            {
                return;
            }
            DevCpp.Build.Entities.Directory de = (DevCpp.Build.Entities.Directory)_binding[index];
            _binding.RemoveAt(index);
            _binding.Insert(++index, de);
            DirectoriesList.SelectedIndex = index;
        }
    }
}
