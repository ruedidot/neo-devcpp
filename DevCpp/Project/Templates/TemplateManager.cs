using DevCpp.Support.Templates;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;

namespace DevCpp.Project.Templates {
    public class TemplateManager {
        private static TemplateManager mInstance;
        private Collection<Template> mTemplates;

        private TemplateManager() {
            mTemplates = new Collection<Template>();
            LoadAllTemplates();
        }

        public static TemplateManager Instance {
            get {
                if (mInstance == null) {
                    mInstance = new TemplateManager();
                }
                return mInstance;
            }
        }

        public void ReloadTemplates() {
            mTemplates.Clear();
            LoadAllTemplates();
        }

        private void LoadAllTemplates() {
            LoadCoreTemplates();
            LoadUserTemplates();
        }

        private void LoadCoreTemplates() {
            string folder = Environment.Environment.TemplatesDirectory;
            if (!Directory.Exists(folder)) {
                return;
            }

            IEnumerable<string> templates = Directory.EnumerateFiles(folder, "*.template", SearchOption.AllDirectories);
            foreach (string filename in templates) {
                try {
                    Template template = TemplateLibrary.Load(filename);
                    mTemplates.Add(template);
                }
                catch (Exception e) {
                    // ooops. just skip
                }
            }
        }

        private void LoadUserTemplates() {
            string folder = Environment.Environment.UserTemplatesDirectory;
            if (!Directory.Exists(folder)) {
                return;
            }

            IEnumerable<string> templates = Directory.EnumerateFiles(folder, "*.template", SearchOption.AllDirectories);
            foreach (string filename in templates) {
                try {
                    Template template = TemplateLibrary.Load(filename);
                    mTemplates.Add(template);
                }
                catch (Exception e) {
                    // ooops. just skip
                }
            }
        }

        public void Create(string filename, Template template) {
            TemplateLibrary.Save(filename, template);
        }

        public Collection<Template> TemplatesCollection {
            get {
                return mTemplates;
            }
        }

        public Collection<string> GetAllCategories() {
            Collection<string> categories = new Collection<string>();
            foreach (Template template in mTemplates) {
                if (categories.Contains(template.Category)) {
                    continue;
                }
                categories.Add(template.Category);
            }
            return categories;
        }
    }
}
