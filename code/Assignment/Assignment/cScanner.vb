Public Class cScanner
    Private currentChar As Char = FrmMyCompiler.txtSentence.Text(0)
    Private currentSpelling As String
    Private currentIndex As Integer = 0
    Private currentKind As Integer

    Private Sub takeIt()
        currentSpelling &= currentChar
        currentIndex += 1
        If currentIndex < FrmMyCompiler.txtSentence.Text.Length Then
            currentChar = FrmMyCompiler.txtSentence.Text(currentIndex)
        Else
            currentChar = ""
        End If
    End Sub

    Public Function scan() As cToken
        While Char.IsWhiteSpace(currentChar)
            takeIt()
        End While
        currentSpelling = ""
        currentKind = scanToken()
        Return New cToken(currentKind, currentSpelling)
    End Function

    Private Function scanToken() As Integer
        Dim state As Integer = 1
        If currentIndex = FrmMyCompiler.txtSentence.Text.Length Then
            Return cToken.EOF
        End If

        If Char.IsDigit(currentChar) Then
            takeIt()
            While Char.IsDigit(currentChar)
                takeIt()
            End While
            state = 2 ' INTEGER
        ElseIf "<>".Contains(currentChar) Then
            takeIt()
            state = 5 ' COMPARISON
        ElseIf "+-*/".Contains(currentChar) Then
            takeIt()
            state = 6 ' MATHS_OPERATION
        ElseIf currentChar = "{"c Then
            takeIt()
            state = 9  ' OPEN CURLY
        ElseIf currentChar = "}"c Then
            takeIt()
            state = 10  ' CLOSE CURLY
        ElseIf currentChar = "("c Then
            takeIt()
            state = 11  ' OPEN PARENTHRSIS
        ElseIf currentChar = ")"c Then
            takeIt()
            state = 12  ' CLOSE PARENTHRSIS
        ElseIf Char.IsLetter(currentChar) Then
            takeIt()
            While Char.IsLetter(currentChar)
                takeIt()
            End While
            Select Case currentSpelling
                Case "start"
                    state = 1 ' start
                Case "print"
                    state = 4 ' print
                Case "same"
                    state = 7 ' same
                Case "end"
                    state = 8 ' end
                Case Else
                    If Not currentSpelling.All(Function(c) "adzADZ".Contains(c)) Then
                        state = 13 ' UNKNOWN
                    Else
                        state = 3 ' IDENTIFIER
                    End If
            End Select
        Else
            takeIt()
            state = 13 ' UNKNOWN
        End If

        Select Case state
            Case 1
                Return cToken.START_TOKEN
            Case 2
                Return cToken.DIGIT
            Case 3
                Return cToken.IDENTIFIER
            Case 4
                Return cToken.PRINT_TOKEN
            Case 5
                Return cToken.COMPARISON
            Case 6
                Return cToken.MATHS_OPERATION
            Case 7
                Return cToken.SAME_TOKEN
            Case 8
                Return cToken.END_TOKEN
            Case 9
                Return cToken.OPEN_CURLY
            Case 10
                Return cToken.CLOSE_CURLY
            Case 11
                Return cToken.OPEN_PARENTHRSIS
            Case 12
                Return cToken.CLOSE_PARENTHRSIS
            Case 13
                Return cToken.UNKNOWN
            Case Else
                Return cToken.UNKNOWN
        End Select
    End Function
End Class
