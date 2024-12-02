using DevCpp.Build.Entities;
using DevCpp.Build.Helper;
using DevCpp.Project.Entities;
using DevCpp.Release;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace DevCpp.UI.Dialogs {
    public partial class GenerateMakefileDialog : Form {
        private DevProject mProject;
        private CompilerSet mCompilerSet;

        static private MakefileCompiler[] makefileCompilers = new MakefileCompiler[] {
            new MakefileCompiler() {
                Name = "cc",
                Description = "Standard C Compiler (cc)",
                Compiler = MakefileCompilerEnum.Other,
                Enabled = false
            },
            new MakefileCompiler() {
                Name = "g++",
                Description = "GNU C/C++ Compiler (gcc/g++)",
                Compiler = MakefileCompilerEnum.GNUCpp,
                Enabled = true
            },
            new MakefileCompiler() {
                Name = "bcc",
                Description = "Borland C/C++ Compiler (bcc)",
                Compiler = MakefileCompilerEnum.Other,
                Enabled = false
            },
        };

        private class MakefileCompiler {
            internal string Name {
                get; set;
            }

            internal string Description {
                get; set;
            }

            internal MakefileCompilerEnum Compiler {
                get; set;
            }

            internal bool Enabled {
                get; set;
            }
        }

        private enum MakefileCompilerEnum {
            GNUC,
            GNUCpp,
            Other,
        }

        public GenerateMakefileDialog(DevProject project, CompilerSet compilerSet) {
            InitializeComponent();
            mProject = project;
            mCompilerSet = compilerSet;
            GenerateMakefileButton.Enabled = false;

            Font font = ContextMenuStrip.Font;

            foreach (MakefileCompiler compiler in makefileCompilers) {
                ToolStripMenuItem item = new ToolStripMenuItem();

                item.Text = compiler.Description;
                item.Tag = compiler.Name;
                item.Enabled = compiler.Enabled;
                item.Click += CompilerNameToolStripMenuItemClickEvent;

                if (compiler.Compiler == MakefileCompilerEnum.GNUCpp || compiler.Compiler == MakefileCompilerEnum.GNUC) { // force default (bold menu item)
                    item.Font = new Font(font, FontStyle.Bold);
                }
                else if (!mProject.IsCpp && compiler.Compiler == MakefileCompilerEnum.GNUC) {
                    item.Font = new Font(font, FontStyle.Bold);
                }
                else {
                    item.Font = new Font(font, FontStyle.Regular);
                }
                ContextMenuStrip.Items.Add(item);
            }
        }

        private void CloseButtonClickEvent(object sender, EventArgs e) {
            DialogResult = DialogResult.OK;
        }

        private void CompilerNameButtonClickEvent(object sender, EventArgs e) {
            ContextMenuStrip.Show(CompilerNameButton, new Point(CompilerNameButton.Width - ContextMenuStrip.Width, CompilerNameButton.Height));
        }

        private void CompilerNameToolStripMenuItemClickEvent(object sender, EventArgs e) {
            CompilerNameTextBox.Text = (string)((ToolStripMenuItem)sender).Tag;
        }

        private void GenerateMakefileButtonClickEvent(object sender, EventArgs e) {
            try {
                BuildHelper.CreateMakefile(mProject, mCompilerSet, ParametersTextBox.Text.Trim()); // we just support one compiler for now (gcc/g++)
            }
            catch (Exception) {
                MessageBox.Show("Could not create Makefile. Please, check permissions and try again.", BuildConfig.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            DialogResult result = MessageBox.Show("The Makefile has been generated.\nDo you want to view it?", BuildConfig.ApplicationName, MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            if (result == DialogResult.Yes) {
                var process = new Process {
                    StartInfo = new ProcessStartInfo {
                        FileName = @"notepad.exe",
                        UseShellExecute = false,
                        RedirectStandardOutput = false,
                        CreateNoWindow = false,
                        WorkingDirectory = mProject.BaseDir,
                        Arguments = "Makefile.win"
                    }
                };
                process.Start();
            }
            Close();
        }

        private void CompilerNameTextBoxTextChangedEvent(object sender, EventArgs e) {
            if (CompilerNameTextBox.TextLength != 0) {
                GenerateMakefileButton.Enabled = true;
            }
            else {
                GenerateMakefileButton.Enabled = false;
            }
        }
    }
}
