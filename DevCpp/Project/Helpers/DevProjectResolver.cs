using System;
using System.Runtime.Serialization;
using System.Xml;

namespace DevCpp.Project.Helpers {
    public class DevProjectResolver : DataContractResolver {
        public override Type ResolveName(string typeName, string typeNamespace, Type declaredType, DataContractResolver knownTypeResolver) {
            return knownTypeResolver.ResolveName(typeName, typeNamespace, declaredType, null);
        }

        public override bool TryResolveType(Type type, Type declaredType, DataContractResolver knownTypeResolver, out XmlDictionaryString typeName, out XmlDictionaryString typeNamespace) {
            throw new NotImplementedException();
        }
    }
}
