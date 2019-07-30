using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Media3D;


namespace WiCAM.Pn4000.Geometry3D.Model3D.Assembly
{


    public class DisassemblyPart
    {
        public DisassemblyPart()
        {
        }

        public int ID { get; set; }
        public DisassemblyPartHistory PartHistory { get; set; }= DisassemblyPartHistory.NotUsed;
        public DisassemblyPartType PartType { get; set; } = DisassemblyPartType.Unknown;
        public string Name { get; set; }
        public string OriginalName { get; set; }
        public string OriginalGeometryName { get; set; }
        public string MaterialName { get; set; }
        public bool IsAssemblyName { get; set; }
        public int InstanceNumber { get; set; }
        public double LenX { get; set; }
        public double LenY { get; set; }
        public double LenZ { get; set; }

        public double Thickness { get; set; }
        public int PnMaterialID { get; set; }

        public int BendsCount { get; set; }

        public List<string> Instances { get; set; }
        public List<Matrix3D> Matrixes { get; set; }
    }
}
