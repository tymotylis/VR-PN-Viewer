using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using UnityEngine;

namespace WiCAM.Pn4000.Geometry3D.Model3D.Assembly
{
	public static class PartsReaderWriter
	{

        public static bool AssemblyFileExists(string path)
        {
            return File.Exists(path);
        }

        public static void SaveDisassemblyParts(List<DisassemblyPart> disassemblyParts, string path)
		{
			using (FileStream sw = File.Create(path))
			{
				XmlSerializer SerializerObj = new XmlSerializer(typeof(List<DisassemblyPart>));
				SerializerObj.Serialize(sw, disassemblyParts);
			}
		}

		public static List<DisassemblyPart> LoadDisassemblyParts(string path)
		{
			Debug.Log(path);

			using (FileStream ReadFileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
			{
				XmlSerializer SerializerObj = new XmlSerializer(typeof(List<DisassemblyPart>));
				return (List<DisassemblyPart>)SerializerObj.Deserialize(ReadFileStream);
			}
		}
	}
}
