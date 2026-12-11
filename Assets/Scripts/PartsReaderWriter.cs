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

		private static string objectData;

		public static List<DisassemblyPart> LoadDisassemblyParts(string path)
		{
			path += @"\Parts.xml";

			objectData = LoadFile(path);

			var serializer = new XmlSerializer(typeof(List<DisassemblyPart>));
			using (TextReader reader = new StringReader(objectData))
			{
				return (List < DisassemblyPart >)serializer.Deserialize(reader);
			}

			/*
			using (FileStream ReadFileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
			{
				XmlSerializer SerializerObj = new XmlSerializer(typeof(List<DisassemblyPart>));
				return (List<DisassemblyPart>)SerializerObj.Deserialize(ReadFileStream);
			}*/
		}

		private static string LoadFile(string path)
		{
			/*
			UnityWebRequest loader = UnityWebRequest.Get(path);
			yield return loader.SendWebRequest(); // Takes a shit load amount of the time
			return loader.downloadHandler.text;
			if (loader.isNetworkError || loader.isHttpError)
				Debug.Log(loader.error);
			else
				Debug.Log(loader.downloadHandler.text);*/

			StreamReader reader = new StreamReader(path);
			string result = reader.ReadToEnd();

			reader.Close();

			return result;
		}
	}
}
