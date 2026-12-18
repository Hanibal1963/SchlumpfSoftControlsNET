' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelMnemonicTextTests.vb
' Author: Andreas Sauer
' Datum: 17.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System

Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports SchlumpfSoft.ControlsNET.TransparentLabelControl

Namespace SchlumpfSoftControlsNET.Tests.TransparentLabelControl

	''' <summary>Prüft die Abbildung von Tastaturkürzeln auf sichtbare Textpositionen.</summary>
	<TestClass>
	<OSCondition(OperatingSystems.Windows)>
	Public Class TransparentLabelMnemonicTextTests

		''' <summary>Prüft Markierungen und maskierte Und-Zeichen über Textgrenzen hinweg.</summary>
		<TestMethod>
		Public Sub Mapping_PreservesUtf16Boundaries()
			Dim mapping As New TransparentLabelMnemonicText("A&B&&C😀", True)
			Assert.AreEqual("AB&C😀", mapping.Text)
			Assert.AreEqual(1, mapping.Mnemonics.Count)
			Assert.AreEqual(1, mapping.Mnemonics(0))
			Assert.AreEqual(1, mapping.MapPosition(1))
			Assert.AreEqual(1, mapping.MapPosition(2))
			Assert.AreEqual(2, mapping.MapPosition(3))
			Assert.AreEqual(2, mapping.MapPosition(4))
			Assert.AreEqual(3, mapping.MapPosition(5))
			Assert.AreEqual(6, mapping.MapPosition(8))
		End Sub

		''' <summary>Prüft, dass ausgeschaltete Mnemonics unverändert übernommen werden.</summary>
		<TestMethod>
		Public Sub Mapping_LeavesTextUnchangedWhenDisabled()
			Dim mapping As New TransparentLabelMnemonicText("A&&B&C", False)
			Assert.AreEqual("A&&B&C", mapping.Text)
			Assert.AreEqual(0, mapping.Mnemonics.Count)
			Assert.AreEqual(6, mapping.MapPosition(6))
		End Sub

	End Class

End Namespace
