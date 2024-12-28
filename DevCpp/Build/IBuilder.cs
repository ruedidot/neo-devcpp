using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Build {
    public interface IBuilder {
        void Compile();

        void Compile(string filename);

        void Rebuild();

        void Clean();

        void SyntaxOnly();
    }
}
