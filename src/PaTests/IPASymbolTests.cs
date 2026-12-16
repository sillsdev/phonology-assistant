// ---------------------------------------------------------------------------------------------
#region // Copyright (c) 2005-2015, SIL International.
// <copyright from='2005' to='2015' company='SIL International'>
//		Copyright (c) 2005-2015, SIL International.
//    
//		This software is distributed under the MIT License, as specified in the LICENSE.txt file.
// </copyright> 
#endregion
// 
using System.IO;
using System.Xml.Serialization;
using NUnit.Framework;
using SIL.Pa.Model;

namespace SIL.Pa.Tests
{
	/// ----------------------------------------------------------------------------------------
	[TestFixture]
	public class IPASymbolTests
	{
		private const string kSymbolXml =
			"<symbolDefinition code=\"0288\" literal=\"\u0288\">" +
			"<type>consonant</type><isBase>true</isBase>" +
			"<features class=\"descriptive\">" +
			"<feature>consonant</feature><feature>voiceless</feature>" +
			"<feature>retroflex</feature><feature>plosive</feature>" +
			"</features></symbolDefinition>";

		/// ------------------------------------------------------------------------------------
		/// <summary>
		/// The descriptive features of a symbol read from the inventory file are kept. (The
		/// getter used to return a copy of the list, and a serializer that adds the items it
		/// reads to the list the getter returns then lost all of them.)
		/// </summary>
		/// ------------------------------------------------------------------------------------
		[Test]
		public void AFeatures_AreKeptWhenSymbolIsReadFromXml()
		{
			var serializer = new XmlSerializer(typeof(IPASymbol));
			IPASymbol symbol;
			using (var reader = new StringReader(kSymbolXml))
				symbol = (IPASymbol)serializer.Deserialize(reader);

			CollectionAssert.AreEqual(
				new[] { "consonant", "voiceless", "retroflex", "plosive" }, symbol.AFeatures);
		}
	}
}
