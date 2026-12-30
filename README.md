# Visual Basic Mini-Compiler

A Windows Forms coursework project that scans and checks a small teaching language. The application lets a user enter or load source text, inspect its tokens, and run a syntax check.

## Assignment and purpose

The assignment is to implement the front end of a tiny compiler: recognize the language's tokens and validate that a program follows the expected grammar. It is an exercise in lexical analysis, token representation, and recursive-descent parsing rather than a general-purpose compiler.

## What it does

- Load source text from a file or type it into the form.
- Tokenize keywords such as `start`, `end`, and `print`, along with identifiers, digits, operators, and braces/parentheses.
- Display the tokens found and report syntax errors when the program does not match the grammar.
- Includes sample inputs in `code/` for trying the scanner and parser.

The accepted program shape begins with `start`, contains a braced block of statements, and ends with `end`. The parser supports identifier statements and `print(...)` commands.

## Technology

- Visual Basic .NET
- Windows Forms
- Visual Studio solution: `code/Assignment/Assignment.sln`

## Run

Open `code/Assignment/Assignment.sln` in Visual Studio on Windows, restore/build the solution if prompted, then start the `Assignment` project. Use **Load File** or enter a sample program, then choose the lexical or syntax analysis action.
