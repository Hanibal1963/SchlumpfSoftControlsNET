' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelDirectWriteFactoryTests.vb
' Author: Andreas Sauer
' Datum: 17.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System

Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports SchlumpfSoft.ControlsNET.TransparentLabelControl

Namespace SchlumpfSoftControlsNET.Tests.TransparentLabelControl

    ''' <summary>Prüft die Erzeugung und Freigabe der nativen DirectWrite-Factory.</summary>
    <STATestClass>
    <OSCondition(OperatingSystems.Windows)>
    Public Class TransparentLabelDirectWriteFactoryTests

        ''' <summary>Prüft, dass die Factory gültig ist und wiederholt sicher freigegeben werden kann.</summary>
        <TestMethod>
        Public Sub Create_ReturnsOwnedFactoryReference()
            Dim factory As TransparentLabelSafeDirectWriteFactoryHandle = TransparentLabelDirectWriteFactory.Create()
            Try
                Assert.IsFalse(factory.IsInvalid)
                Assert.IsFalse(factory.IsClosed)
            Finally
                factory.Dispose()
            End Try
            Assert.IsTrue(factory.IsClosed)
            factory.Dispose()
            Assert.IsTrue(factory.IsClosed)
        End Sub

    End Class

End Namespace