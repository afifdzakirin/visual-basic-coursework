<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmMyCompiler
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Label1 = New Label()
        Label2 = New Label()
        txtSentence = New TextBox()
        lstResults = New ListBox()
        btnLexical = New Button()
        btnSyntax = New Button()
        Label3 = New Label()
        syntaxResults = New ListBox()
        btnLoadFile = New Button()
        Button2 = New Button()
        Button3 = New Button()
        Label5 = New Label()
        OpenFileDialog1 = New OpenFileDialog()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(10, 51)
        Label1.Name = "Label1"
        Label1.Size = New Size(38, 15)
        Label1.TabIndex = 0
        Label1.Text = "Input:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(10, 99)
        Label2.Name = "Label2"
        Label2.Size = New Size(86, 15)
        Label2.TabIndex = 1
        Label2.Text = "Lexical Results:"
        ' 
        ' txtSentence
        ' 
        txtSentence.Location = New Point(101, 43)
        txtSentence.Margin = New Padding(3, 2, 3, 2)
        txtSentence.Name = "txtSentence"
        txtSentence.Size = New Size(331, 23)
        txtSentence.TabIndex = 2
        ' 
        ' lstResults
        ' 
        lstResults.FormattingEnabled = True
        lstResults.ItemHeight = 15
        lstResults.Location = New Point(101, 99)
        lstResults.Margin = New Padding(3, 2, 3, 2)
        lstResults.Name = "lstResults"
        lstResults.Size = New Size(331, 379)
        lstResults.TabIndex = 3
        ' 
        ' btnLexical
        ' 
        btnLexical.Location = New Point(118, 545)
        btnLexical.Margin = New Padding(3, 2, 3, 2)
        btnLexical.Name = "btnLexical"
        btnLexical.Size = New Size(82, 45)
        btnLexical.TabIndex = 4
        btnLexical.Text = "Lexical Analysis"
        btnLexical.UseVisualStyleBackColor = True
        ' 
        ' btnSyntax
        ' 
        btnSyntax.Location = New Point(245, 545)
        btnSyntax.Margin = New Padding(3, 2, 3, 2)
        btnSyntax.Name = "btnSyntax"
        btnSyntax.Size = New Size(79, 45)
        btnSyntax.TabIndex = 5
        btnSyntax.Text = "Syntax Analysis"
        btnSyntax.UseVisualStyleBackColor = True
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(10, 488)
        Label3.Name = "Label3"
        Label3.Size = New Size(85, 15)
        Label3.TabIndex = 6
        Label3.Text = "Syntax Results:"
        ' 
        ' syntaxResults
        ' 
        syntaxResults.FormattingEnabled = True
        syntaxResults.ItemHeight = 15
        syntaxResults.Location = New Point(101, 488)
        syntaxResults.Margin = New Padding(3, 2, 3, 2)
        syntaxResults.Name = "syntaxResults"
        syntaxResults.Size = New Size(331, 34)
        syntaxResults.TabIndex = 7
        ' 
        ' btnLoadFile
        ' 
        btnLoadFile.Location = New Point(20, 545)
        btnLoadFile.Name = "btnLoadFile"
        btnLoadFile.Size = New Size(61, 45)
        btnLoadFile.TabIndex = 9
        btnLoadFile.Text = "Load File"
        btnLoadFile.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(357, 556)
        Button2.Name = "Button2"
        Button2.Size = New Size(75, 23)
        Button2.TabIndex = 10
        Button2.Text = "Exit"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Button3
        ' 
        Button3.Location = New Point(101, 71)
        Button3.Name = "Button3"
        Button3.Size = New Size(75, 23)
        Button3.TabIndex = 11
        Button3.Text = "Clear"
        Button3.UseVisualStyleBackColor = True
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(173, 16)
        Label5.Name = "Label5"
        Label5.Size = New Size(132, 15)
        Label5.TabIndex = 12
        Label5.Text = "AFIF language compiler"
        ' 
        ' OpenFileDialog1
        ' 
        OpenFileDialog1.FileName = "OpenFileDialog1"
        ' 
        ' FrmMyCompiler
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(469, 603)
        Controls.Add(Label5)
        Controls.Add(Button3)
        Controls.Add(Button2)
        Controls.Add(btnLoadFile)
        Controls.Add(syntaxResults)
        Controls.Add(Label3)
        Controls.Add(btnSyntax)
        Controls.Add(btnLexical)
        Controls.Add(lstResults)
        Controls.Add(txtSentence)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Margin = New Padding(3, 2, 3, 2)
        Name = "FrmMyCompiler"
        Text = "AFIF language compiler"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtSentence As TextBox
    Friend WithEvents lstResults As ListBox
    Friend WithEvents btnLexical As Button
    Friend WithEvents btnSyntax As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents syntaxResults As ListBox
    Friend WithEvents btnLoadFile As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents OpenFileDialog1 As OpenFileDialog

End Class
