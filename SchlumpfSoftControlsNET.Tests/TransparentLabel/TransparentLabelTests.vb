' --------------------------------------------------------------------------------------------------------
' Datei: TransparentLabelTests.vb
' Author: Andreas Sauer
' Datum: 15.11.2026
' --------------------------------------------------------------------------------------------------------

Imports System
Imports System.Drawing
Imports System.Windows.Forms
Imports Microsoft.VisualStudio.TestTools.UnitTesting
Imports SchlumpfSoft.ControlsNET.TransparentLabelControl

Namespace SchlumpfSoftControlsNET.Tests.TransparentLabelControl
        <TestClass>
        <OSCondition(OperatingSystems.Windows)>
    Public Class TransparentLabelTests
        <TestMethod>
        Public Sub Constructor_SetsExpectedDefaults()
            Using control As New TransparentLabel()
                Assert.AreEqual(NameOf(TransparentLabel), control.Name)
                Assert.AreEqual(Color.Transparent, control.BackColor)
            End Using
        End Sub

        <TestMethod>
        Public Sub BackColor_AllowsTransparentAndEmpty()
            Using control As New TransparentLabel()
                control.BackColor = Color.Empty
                Assert.AreEqual(Color.Transparent, control.BackColor)

                control.BackColor = Color.Transparent
                Assert.AreEqual(Color.Transparent, control.BackColor)
            End Using
        End Sub

        <TestMethod>
        Public Sub BackColor_RejectsNonTransparentColor()
            Using control As New TransparentLabel()
                Dim ex = Assert.Throws(Of ArgumentException)(Sub() control.BackColor = Color.Red)
                Assert.AreEqual("value", ex.ParamName)
                Assert.Contains("nur Color.Transparent", ex.Message)
            End Using
        End Sub

        <TestMethod>
        Public Sub CreateParams_ContainsTransparentExtendedStyle()
            Using control As New TestTransparentLabel()
                Dim cp As CreateParams = control.ExposedCreateParams

                Assert.AreNotEqual(0, cp.ExStyle And &H20)
            End Using
        End Sub

        Private NotInheritable Class TestTransparentLabel
            Inherits TransparentLabel

            Public ReadOnly Property ExposedCreateParams As CreateParams
                Get
                    Return MyBase.CreateParams
                End Get
            End Property
        End Class
    End Class
End Namespace
