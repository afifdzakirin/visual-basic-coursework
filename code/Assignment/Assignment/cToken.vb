

Public Class cToken
    Public kind As Integer
    Public spelling As String = ""

    Public Sub New(ByVal kind As Integer, ByVal spelling As String)
        Me.kind = kind
        Me.spelling = spelling
    End Sub

    'Lexical print design
    Public Overrides Function ToString() As String
        Select Case kind
            Case 1
                Return $"START TOKEN:               {spelling}"
            Case 2
                Return $"DIGIT:                            {spelling}"
            Case 3
                Return $"IDENTIFIER:                   {spelling}"
            Case 4
                Return $"PRINT TOKEN:              {spelling}"
            Case 5
                Return $"COMPARISON:             {spelling}"
            Case 6
                Return $"MATHS OPERATION:   {spelling}"
            Case 7
                Return $"SAME TOKEN:               {spelling}"
            Case 8
                Return $"END TOKEN:                 {spelling}"
            Case 9
                Return $"OPEN CURLY:                {spelling}"
            Case 10
                Return $"CLOSE_CURLY:              {spelling}"
            Case 11
                Return $"OPEN_PARENTHRSIS:  {spelling}"
            Case 12
                Return $"CLOSE_PARENTHRSIS: {spelling}"
            Case 13
                Return $"UNKNOWN:                  {spelling}"
            Case Else
                Return $"Token Error:             {spelling}"
        End Select

    End Function


    Public Shared EOF As Integer = 0
    Public Shared START_TOKEN As Integer = 1
    Public Shared DIGIT As Integer = 2
    Public Shared IDENTIFIER As Integer = 3
    Public Shared PRINT_TOKEN As Integer = 4
    Public Shared COMPARISON As Integer = 5
    Public Shared MATHS_OPERATION As Integer = 6
    Public Shared SAME_TOKEN As Integer = 7
    Public Shared END_TOKEN As Integer = 8
    Public Shared OPEN_CURLY As Integer = 9
    Public Shared CLOSE_CURLY As Integer = 10
    Public Shared OPEN_PARENTHRSIS As Integer = 11
    Public Shared CLOSE_PARENTHRSIS As Integer = 12
    Public Shared UNKNOWN As Integer = 13

End Class
