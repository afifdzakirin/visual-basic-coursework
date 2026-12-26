Imports System.IO
Imports System.Linq.Expressions
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class FrmMyCompiler
    Dim nextToken As cToken

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnLoadFile.Click
        Dim FileName As String  'declaring filename to be selected
        Dim sr As StreamReader  'streamreader is used to read text
        Try
            With OpenFileDialog1
                'With statement is used to execute statements using a particular object, here, OpenFileDialog1
                If .ShowDialog() = DialogResult.OK Then
                    'showDialog method makes the dialog box visible at run time
                    FileName = .FileName
                    sr = New StreamReader(.OpenFile)
                    'using streamreader to read the opened text file
                    txtSentence.Text = sr.ReadToEnd()
                    'displaying text from streamreader in textbox
                End If
            End With

        Catch es As Exception
            MessageBox.Show(es.Message)

        Finally
            If Not (sr Is Nothing) Then
                sr.Close()
            End If
        End Try

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

        txtSentence.Text = ""
        lstResults.Items.Clear()
        syntaxResults.Items.Clear()

    End Sub

    Private Sub acceptToken(ByVal k As Integer)
        If nextToken.kind = k Then
            lstResults.Items.Add(nextToken.ToString)
            nextToken = scanner.scan
        Else
            syntaxError = True
        End If
    End Sub

    Private Sub btnLexical_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLexical.Click
        ' Check if the textbox is empty
        If txtSentence.Text = "" Then
            MessageBox.Show("Input is empty!")
        Else
            lstResults.Items.Clear()
            syntaxResults.Items.Clear()
            Dim scanner As cScanner = New cScanner
            Dim currentToken As cToken

            currentToken = scanner.scan

            While currentToken.kind <> cToken.EOF
                lstResults.Items.Add(currentToken.ToString)
                currentToken = scanner.scan
            End While

            lstResults.Items.Insert(0, " ")
            lstResults.Items.Insert(0, "Total Tokens: " & lstResults.Items.Count - 1)
        End If

    End Sub


    Private Sub btnSyntax_Click(sender As Object, e As EventArgs) Handles btnSyntax.Click
        ' Check if the textbox is empty
        If txtSentence.Text = "" Then
            MessageBox.Show("Input is empty!")
        Else
            syntaxResults.Items.Clear()
            syntaxError = False
            scanner = New cScanner
            nextToken = scanner.scan()
            parse_program()

            If syntaxError Then
                syntaxResults.Items.Add("Invalid Sentence!")
            Else
                syntaxResults.Items.Add("Valid Sentence!")
            End If

            lstResults.Items.Clear()

        End If
    End Sub

    Private Sub parse_program()
        acceptToken(cToken.START_TOKEN)
        parse_assignment()
        acceptToken(cToken.END_TOKEN)

        If nextToken.kind <> cToken.EOF Then
            syntaxError = True ' Expecting end of file
        End If
    End Sub

    Private Sub parse_assignment()
        If nextToken.kind = cToken.OPEN_CURLY Then
            acceptToken(cToken.OPEN_CURLY)

            Do
                If nextToken.kind = cToken.IDENTIFIER Then
                    parse_statement()
                ElseIf nextToken.kind = cToken.PRINT_TOKEN Then
                    parse_command()
                Else
                    syntaxError = True ' Expecting either sentence or print
                End If
            Loop While nextToken.kind = cToken.IDENTIFIER Or nextToken.kind = cToken.PRINT_TOKEN

            acceptToken(cToken.CLOSE_CURLY)
        Else
            syntaxError = True ' Expecting open curly brace
        End If
    End Sub


    ' xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx
    '       statement

    Private Sub parse_statement()
        acceptToken(cToken.IDENTIFIER)

        If nextToken.kind = cToken.SAME_TOKEN Then
            acceptToken(cToken.SAME_TOKEN)
            parse_term()
        ElseIf nextToken.kind = cToken.COMPARISON Then
            acceptToken(cToken.COMPARISON)
            parse_term()
        Else
            syntaxError = True ' Expecting either "same" or a comparison operator (<>)
        End If
    End Sub

    ' xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx
    '       command

    Private Sub parse_command()
        acceptToken(cToken.PRINT_TOKEN)

        If nextToken.kind = cToken.OPEN_PARENTHRSIS Then
            parse_P_identifier()
        ElseIf nextToken.kind = cToken.DIGIT Then
            parse_term()
        Else
            syntaxError = True ' Expecting either an sentence or a digit after print
        End If
    End Sub

    ' xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx
    '       identifier, term, maths, digit 


    Private Sub parse_P_identifier()
        acceptToken(cToken.OPEN_PARENTHRSIS)
        acceptToken(cToken.IDENTIFIER)
        acceptToken(cToken.CLOSE_PARENTHRSIS)
    End Sub

    Private Sub parse_term()
        parse_digit()

        While nextToken.kind = cToken.MATHS_OPERATION
            parse_maths()
            parse_digit()
        End While
    End Sub

    Private Sub parse_maths()
        acceptToken(cToken.MATHS_OPERATION)
    End Sub

    Private Sub parse_digit()
        acceptToken(cToken.DIGIT)
    End Sub


    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

End Class
