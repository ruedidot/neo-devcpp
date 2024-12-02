using BrightIdeasSoftware;

using DevCpp.Configuration;
using DevCpp.Release;
using DevCpp.Resources.Themes;
using DevCpp.Utils;

using Krypton.Toolkit;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DevCpp.UI.Dialogs {
	public partial class StartDialog : KryptonForm {

		private Form mMainForm;

		private class RecentProject {
			public RecentProject() {
			}

			public string Title {
				get; set; 
			}

			public string Path {
				get; set; 
			}

			public string FullPath {
				get; set; 
			}
		}

		private List<RecentProject> mRecentProjects;

		public StartDialog() {
			InitializeComponent();

			DevCpp.Configuration.DevCpp config = ConfigurationSingleton.Instance.DevCpp;
			BuildVersionLabel.Text = BuildConfig.Version.VersionAsString() + " (" + BuildConfig.BuildMode + ")";

			this.olvColumn1.AspectToStringConverter = delegate (object x) {
				return "";
			};
			mRecentProjects = new List<RecentProject>();
			foreach (var project in config.Application.HistoryProjectsCollection) {
				mRecentProjects.Add(new RecentProject() { Title = System.IO.Path.GetFileNameWithoutExtension(project), Path = System.IO.Path.GetDirectoryName(project), FullPath = project });
			}
			
			ProjectsListView.SetObjects(mRecentProjects);
		}

		private void objectListView1_FormatCell(object sender, BrightIdeasSoftware.FormatCellEventArgs e) {
			if (e.ColumnIndex == 0) {
				RecentProject project = (RecentProject)e.Model;
				NamedDescriptionDecoration decoration = new NamedDescriptionDecoration();
				//decoration.ImageList = this.ImageList;
				decoration.Title = project.Title;
				//decoration.ImageName = "ConsoleToo.ico";
				decoration.Description = project.Path;
				e.SubItem.Decoration = decoration;
			}
		}

		private void LinkLabelLinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {
			OpenDevCppForm(null, false);
		}

		private void MainFormClosed(object sender, FormClosedEventArgs e) {
			mMainForm.FormClosed -= MainFormClosed;
			Show();
		}

		private void NewButtonClickEvent(object sender, EventArgs e) {
			OpenDevCppForm(null, true);
		}

		private void OpenButtonClickEvent(object sender, EventArgs e) {
			OpenFileDialog dialog = new OpenFileDialog();
			dialog.CheckFileExists = true;
			dialog.CheckPathExists = true;
			dialog.Multiselect = false;
			dialog.Title = "Open Project...";

			dialog.InitialDirectory = Environment.Environment.UserDefaultDirectory;

			FilterBuilder fb = new FilterBuilder();
			fb.Append(FileFilterEnum.ProjectFiles);
			dialog.Filter = fb.ToString();
			DialogResult result = dialog.ShowDialog();
			if (result == DialogResult.OK) {
				string filename = dialog.FileName;
				OpenDevCppForm(filename, false);
			}
		}

		private void OpenDevCppForm(string filename, bool showWizard) {
			mMainForm = new DevCppForm(filename, showWizard);
			mMainForm.FormClosed += MainFormClosed;
			Hide(); // hide start dialog
			mMainForm.Show();
		}

		private void ProjectsListViewMouseClickEvent(object sender, MouseEventArgs e) {
			OLVListItem selectedItem = ProjectsListView.SelectedItem;
			if (selectedItem != null) {
				RecentProject recentProject = (RecentProject) selectedItem.RowObject;
				if (recentProject != null) {
					ProjectsListView.SelectedIndex = -1;
					OpenDevCppForm(recentProject.FullPath, false);
				}
			}
		}
	}

	public class NamedDescriptionDecoration : BrightIdeasSoftware.AbstractDecoration {
		public ImageList ImageList;
		public string ImageName;
		public string Title;
		public string Description;

		public Font TitleFont = new Font("Segoe UI", 9, FontStyle.Bold);
		public Color TitleColor = Color.FromArgb(255, 32, 32, 32);
		public Font DescripionFont = new Font("Segoe UI", 9);
		public Color DescriptionColor = Color.FromArgb(255, 96, 96, 96);
		public Size CellPadding = new Size(2, 2);

		public override void Draw(BrightIdeasSoftware.ObjectListView olv, Graphics g, Rectangle r) {
			Rectangle cellBounds = this.CellBounds;
			cellBounds.Inflate(-this.CellPadding.Width, -this.CellPadding.Height);
			Rectangle textBounds = cellBounds;

			if (this.ImageList != null && !String.IsNullOrEmpty(this.ImageName)) {
				g.DrawImage(this.ImageList.Images[this.ImageName], cellBounds.Location);
				textBounds.X += this.ImageList.ImageSize.Width;
				textBounds.Width -= this.ImageList.ImageSize.Width;
			}

			// Draw the title
			using (StringFormat fmt = new StringFormat(StringFormatFlags.NoWrap)) {
				fmt.Trimming = StringTrimming.EllipsisCharacter;
				fmt.Alignment = StringAlignment.Near;
				fmt.LineAlignment = StringAlignment.Near;
				using (SolidBrush b = new SolidBrush(this.TitleColor)) {
					g.DrawString(this.Title, this.TitleFont, b, textBounds, fmt);
				}
				// Draw the description
				SizeF size = g.MeasureString(this.Title, this.TitleFont, (int)textBounds.Width, fmt);
				textBounds.Y += (int)size.Height;
				textBounds.Height -= (int)size.Height;
			}

			// Draw the description
			using (StringFormat fmt2 = new StringFormat()) {
				fmt2.Trimming = StringTrimming.EllipsisCharacter;
				using (SolidBrush b = new SolidBrush(this.DescriptionColor)) {
					g.DrawString(this.Description, this.DescripionFont, b, textBounds, fmt2);
				}
			}
		}
	}
}
