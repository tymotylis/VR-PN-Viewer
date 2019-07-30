#region Assembly PresentationCore, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35
// C:\Program Files (x86)\Reference Assemblies\Microsoft\Framework\.NETFramework\v4.5.2\PresentationCore.dll
#endregion

using System.ComponentModel;
//using System.Windows.Markup;
//using System.Windows.Media.Media3D.Converters;
using UnityEngine;

namespace System.Windows.Media.Media3D
{
    public struct Matrix3D
    {
        public double M11 { get; set; }
        public double M12 { get; set; }
        public double M13 { get; set; }
        public double M14 { get; set; }
        public double M21 { get; set; }
        public double M23 { get; set; }
        public double M24 { get; set; }
        public double M31 { get; set; }
        public double M32 { get; set; }
        public double M33 { get; set; }
        public double M34 { get; set; }
        public double OffsetX { get; set; }
        public double OffsetY { get; set; }
        public double M22 { get; set; }
        public double OffsetZ { get; set; }
        public double M44 { get; set; }

		public Vector3 ExtractPosition()
		{
			return new Vector3((float)OffsetX, (float)OffsetY, (float)OffsetZ);
		}

		public Quaternion ExtractRotation()
		{
			/*
			qw= √(1 + m11 + m22 + m33) /2
			qx = (m32 - m23)/( 4 *qw)
			qy = (m13 - m31)/( 4 *qw)
			qz = (m21 - m12)/( 4 *qw)
			*/

			/*float qw = Mathf.Sqrt(1 + (float)M11 + (float)M22 + (float)M33) / 2;
			float qx = ((float)M32 - (float)M23) / (4 * qw);
			float qy = ((float)M13 - (float)M31) / (4 * qw);
			float qz = ((float)M21 - (float)M12) / (4 * qw);*/

			Vector3 forward;
			forward.x = (float)M13;
			forward.y = (float)M23;
			forward.z = (float)M33;

			Vector3 upwards;
			upwards.x = (float)M12;
			upwards.y = (float)M22;
			upwards.z = (float)M32;

			return Quaternion.LookRotation(forward, upwards);
		}
    }
}
 