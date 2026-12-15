namespace DictionaryApp

module SeedData =

    // (word, meaning, partOfSpeech)
    let private entries : (string * string * string) list =
        [ ("Algorithm", "A step-by-step procedure for solving a problem.", "Noun")
          ("Compiler", "A program that translates source code into machine code.", "Noun")
          ("Database", "An organized collection of data that can be stored and queried.", "Noun")
          ("Recursion", "A technique where a function calls itself to solve smaller problems.", "Noun")
          ("Variable", "A named location in memory that stores a value.", "Noun")
          ("Immutable", "Not able to be changed after it has been created.", "Adjective")
          ("Compile", "To translate source code into an executable form.", "Verb")
          ("Debug", "To find and fix errors in a program.", "Verb")
          ("Function", "A reusable block of code that performs a specific task.", "Noun")
          ("Pattern Matching", "A way to check a value against a structure and act on the match.", "Noun") ]

    let create () : Dictionary =
        entries
        |> List.fold
            (fun dict (word, meaning, partOfSpeech) ->
                match Operations.addWord dict word meaning partOfSpeech with
                | Ok updated -> updated
                | Error _ -> dict)
            Domain.empty