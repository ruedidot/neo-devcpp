using DevCpp.Models;
using DevCpp.Registry;
using DevCpp.Utils;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Runtime.Serialization;
using System.Xml;

namespace DevCpp.Configuration {
    class ConfigurationSingleton {
        private static ConfigurationSingleton mInstance;
        private DevCpp mConfig;
        private string mFilename;

        private ConfigurationSingleton() {
        }

        public static ConfigurationSingleton Instance {
            get {
                if (mInstance == null) {
                    mInstance = new ConfigurationSingleton();
                }
                return mInstance;
            }
        }

        public DevCpp DevCpp {
            get {
                return Util.DeepClone(mConfig);
            }
            set {
                mConfig = value;
            } // make it private?
        }

        public string Filename {
            get {
                return mFilename;
            }
            set {
                mFilename = value;
            }
        }

        public string Directory {
            get {
                return Path.GetDirectoryName(mFilename);
            }
        }

        public void Save() {
            DataContractSerializer serializer = new DataContractSerializer(typeof(DevCpp));

            XmlWriterSettings settings = new XmlWriterSettings();
            settings.Indent = true;

            //string folder = System.Environment.GetFolderPath(System.Environment.SpecialFolder.ApplicationData) +
            //    @"\" + Constants.ApplicationName;
            //string filename = folder + @"\" + Constants.ConfigurationFilename;

            XmlWriter writer = XmlWriter.Create(mFilename, settings);
            // TODO: add try catch to avoid saving problems...
            serializer.WriteObject(writer, mConfig);
            writer.Close();
        }

        public void Load() {
            DataContractSerializer serializer = new DataContractSerializer(typeof(DevCpp));

            if (!File.Exists(mFilename)) {
                mConfig = new DevCpp();
                mConfig.IsNew = true;
                return;
            }

            FileStream stream = null;
            try {
                stream = new FileStream(mFilename, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite);
                XmlDictionaryReader reader = XmlDictionaryReader.CreateTextReader(stream, new XmlDictionaryReaderQuotas());

                mConfig = (DevCpp)serializer.ReadObject(reader);
            }
            catch (System.Xml.XmlException) {
                // TODO: display message dialog box to inform user about config file corruption
                mConfig = new DevCpp();
                mConfig.IsNew = true;
            }
            catch (SerializationException) {
                mConfig = new DevCpp();
                mConfig.IsNew = true;
            }
            catch (InvalidOperationException) {
                mConfig = new DevCpp();
                mConfig.IsNew = true;
            }
            finally {
                stream.Close();
            }

            // completes config values with parameters from Windows Registry for file associations
            Collection<FileAssociation> files = DefaultFileAssociation.GetDefaultFileAssociations();
            foreach (FileAssociation file in files) {
                bool registered = RegistryHelper.IsRegistered(file);
                file.IsRegistered = registered;
            }
            mConfig.Application.FileAssociationCollection = files;

            // setup default code snippets if new config
            if (mConfig.IsNew) {
                mConfig.Editor.CodeSnippets = DefaultCodeSnippets.GetDefaultCodeSnippets();
            }
        }

        public bool Exists() {
            if (!File.Exists(mFilename)) {
                return false;
            }
            return true;
        }
    }
}
